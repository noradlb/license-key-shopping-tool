Option Strict On

Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports KeyShopByMONSTERMC.Core

' المنطق فقط. تصميم النافذة في MainForm.Designer.vb
' النصوص ثنائية اللغة في AdminStrings.vb
Public Class MainForm

    Private _s As New AdminSettings()
    Private _catalog As New Catalog()
    Private _loading As Boolean = True
    Private _busy As Boolean = False
    Private _orders As New List(Of AdminOrder)()

    Private Shared ReadOnly IdPattern As New Regex("^[A-Za-z0-9._-]{1,64}$")
    Private Shared ReadOnly ProgVersionPattern As New Regex("^\d+\.\d+\.\d+$")
    Public Sub New()
        InitializeComponent()
    End Sub

    ' ====================== أدوات مساعدة ======================

    Private Sub SetStatus(text As String)
        lblStatus.Text = text
    End Sub

    Private Sub Info(text As String)
        MessageBox.Show(text, Loc.T("m_title_info"), MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Warn(text As String)
        MessageBox.Show(text, Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Function Confirm(text As String) As Boolean
        Return MessageBox.Show(text, Loc.T("m_title_confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    Private Sub ShowError(ex As Exception)
        Dim msg As String = Errors.Describe(ex)
        SetStatus(msg)
        MessageBox.Show(msg, Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>يمنع الضغط المزدوج أثناء عمليات الشبكة.</summary>
    Private Sub SetBusy(value As Boolean)
        _busy = value
        tabs.Enabled = Not value
        Cursor = If(value, Cursors.WaitCursor, Cursors.Default)
    End Sub

    Private Function Gh() As GitHubApi
        Return New GitHubApi(_s.GitHubToken)
    End Function

    Private Function IsB64Len(b64 As String, len As Integer) As Boolean
        Try
            Return Convert.FromBase64String(b64).Length = len
        Catch
            Return False
        End Try
    End Function

    ' ====================== البدء واللغة ======================

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        _s = AdminSettings.Load()
        _catalog = AdminSettings.LoadCatalog()
        _orders = AdminSettings.LoadOrders()

        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLanguage.Items.Clear()
        cmbLanguage.Items.Add("English")
        cmbLanguage.Items.Add("العربية")
        cmbLanguage.SelectedIndex = Loc.IndexFromCode(Loc.Current)

        cmbOrderFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKeyProduct.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKeyVersion.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFileProduct.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFileVersion.DropDownStyle = ComboBoxStyle.DropDownList

        txtGuide.ReadOnly = True
        txtTestLog.ReadOnly = True
        txtNewVersion.Text = "1.0.1"
        txtBuildDir.Text = ""

        SettingsToUi()
        _loading = False
        ApplyLanguage()
        SetStatus(Loc.T("m_ready"))
        If _s.PrivateGist.Length = 0 Then tabs.SelectedTab = tabGuide
    End Sub

    Private Sub ApplyLanguage()
        Dim wasLoading As Boolean = _loading
        _loading = True
        Try
            ApplyLanguageCore()
        Finally
            _loading = wasLoading
        End Try
    End Sub

    Private Sub ApplyLanguageCore()
        Dim filterIndex As Integer = Math.Max(cmbOrderFilter.SelectedIndex, 0)
        UiLoc.Apply(Me, tip)
        txtGuide.Text = Loc.T("m_guide")
        txtGuide.SelectionStart = 0

        cmbOrderFilter.Items.Clear()
        cmbOrderFilter.Items.Add(Loc.T("m_filter_pending"))
        cmbOrderFilter.Items.Add(Loc.T("m_filter_approved"))
        cmbOrderFilter.Items.Add(Loc.T("m_filter_rejected"))
        cmbOrderFilter.Items.Add(Loc.T("m_filter_all"))
        cmbOrderFilter.SelectedIndex = filterIndex

        RefreshProductLists()
        UpdateSetupProgress()
        RefreshOrdersList()
        UpdateKeysCount()
        UpdateSecretVisibility()
    End Sub

    Private Sub cmbLanguage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLanguage.SelectedIndexChanged
        If _loading Then Return
        Loc.Current = Loc.CodeFromIndex(cmbLanguage.SelectedIndex)
        _s.Language = Loc.Current
        Try
            _s.Save()
        Catch
        End Try
        ApplyLanguage()
    End Sub

    ' ====================== الإعدادات ======================

    Private Sub SettingsToUi()
        txtPrivateGist.Text = _s.PrivateGist
        txtPublicGist.Text = _s.PublicGist
        txtToken.Text = _s.GitHubToken
        txtMaster.Text = _s.MasterKey
        txtSignPriv.Text = _s.SigningPrivateKey
        txtSignPub.Text = _s.SigningPublicKey
        txtSignPub.ReadOnly = True
    End Sub

    Private Sub UiToSettings()
        _s.PrivateGist = txtPrivateGist.Text.Trim()
        _s.PublicGist = txtPublicGist.Text.Trim()
        _s.GitHubToken = txtToken.Text.Trim()
        _s.MasterKey = txtMaster.Text.Trim()
        _s.SigningPrivateKey = txtSignPriv.Text.Trim()
        _s.SigningPublicKey = txtSignPub.Text.Trim()
        _s.Language = Loc.Current
    End Sub

    Private Sub UpdateSecretVisibility()
        Dim hide As Boolean = Not chkShowSecrets.Checked
        txtToken.UseSystemPasswordChar = hide
        txtMaster.UseSystemPasswordChar = hide
        txtSignPriv.UseSystemPasswordChar = hide
    End Sub

    Private Sub chkShowSecrets_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowSecrets.CheckedChanged
        UpdateSecretVisibility()
    End Sub

    Private Sub UpdateSetupProgress()
        Dim fields As String() = {txtPrivateGist.Text, txtPublicGist.Text, txtToken.Text, txtMaster.Text, txtSignPriv.Text}
        Dim done As Integer = 0
        For Each f As String In fields
            If f.Trim().Length > 0 Then done += 1
        Next
        If done = fields.Length Then
            lblSetup.Text = Loc.T("m_setup_done")
            lblSetup.ForeColor = Drawing.Color.DarkGreen
        Else
            lblSetup.Text = Loc.TF("m_setup_progress", done, fields.Length)
            lblSetup.ForeColor = Drawing.Color.DarkOrange
        End If
    End Sub

    Private Sub SettingField_TextChanged(sender As Object, e As EventArgs) Handles txtPrivateGist.TextChanged, txtPublicGist.TextChanged,
            txtToken.TextChanged, txtMaster.TextChanged, txtSignPriv.TextChanged
        If Not _loading Then UpdateSetupProgress()
    End Sub

    Private Sub btnGenMaster_Click(sender As Object, e As EventArgs) Handles btnGenMaster.Click
        If txtMaster.Text.Trim().Length > 0 AndAlso Not Confirm(Loc.T("m_master_exists")) Then Return
        txtMaster.Text = Crypto.NewMasterKey()
        chkShowSecrets.Checked = True
        Info(Loc.T("m_master_generated"))
    End Sub

    Private Sub CopyText(text As String)
        If text.Trim().Length = 0 Then
            SetStatus(Loc.T("m_nothing_to_copy"))
            Return
        End If
        Clipboard.SetText(text.Trim())
        SetStatus(Loc.T("m_copied"))
    End Sub

    Private Sub btnCopyMaster_Click(sender As Object, e As EventArgs) Handles btnCopyMaster.Click
        CopyText(txtMaster.Text)
    End Sub

    Private Sub btnGenSign_Click(sender As Object, e As EventArgs) Handles btnGenSign.Click
        If txtSignPriv.Text.Trim().Length > 0 AndAlso Not Confirm(Loc.T("m_sign_exists")) Then Return
        Dim priv As String = "", pub As String = ""
        Crypto.NewSigningKeys(priv, pub)
        txtSignPriv.Text = priv
        txtSignPub.Text = pub
    End Sub

    Private Sub btnCopyPub_Click(sender As Object, e As EventArgs) Handles btnCopyPub.Click
        CopyText(txtSignPub.Text)
    End Sub

    Private Sub btnSaveSettings_Click(sender As Object, e As EventArgs) Handles btnSaveSettings.Click
        Try
            UiToSettings()
            _s.Save()
            UpdateSetupProgress()
            SetStatus(Loc.T("m_saved"))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        Try
            UiToSettings()
            If _s.MasterKey.Length = 0 AndAlso _s.SigningPrivateKey.Length = 0 Then
                Info(Loc.T("m_backup_empty"))
                Return
            End If
            Using d As New SaveFileDialog()
                d.Title = Loc.T("m_backup_title")
                d.FileName = "KeyShopByMONSTERMC-secret-backup.txt"
                d.Filter = "Text|*.txt"
                If d.ShowDialog() <> DialogResult.OK Then Return
                Dim sb As New StringBuilder()
                sb.AppendLine(Loc.T("m_backup_header"))
                sb.AppendLine()
                sb.AppendLine("MASTER_KEY=" & _s.MasterKey)
                sb.AppendLine("SIGNING_PRIVATE_KEY=" & _s.SigningPrivateKey)
                sb.AppendLine("SIGNING_PUBLIC_KEY=" & _s.SigningPublicKey)
                File.WriteAllText(d.FileName, sb.ToString(), Encoding.UTF8)
                Info(Loc.TF("m_backup_saved", d.FileName))
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub Log(line As String)
        txtTestLog.AppendText(line & vbCrLf)
    End Sub

    Private Async Sub btnTest_Click(sender As Object, e As EventArgs) Handles btnTest.Click
        UiToSettings()
        txtTestLog.Clear()
        SetStatus(Loc.T("m_test_running"))
        SetBusy(True)
        Try
            ' المفتاح الرئيسي
            If _s.MasterKey.Length = 0 Then
                Log(Loc.TF("m_test_not_set", Loc.T("t_lblMaster").TrimEnd(":"c)))
            ElseIf IsB64Len(_s.MasterKey, 32) Then
                Log(Loc.T("m_test_master_ok"))
            Else
                Log(Loc.T("m_test_master_bad"))
            End If

            ' التوقيع
            Dim signOk As Boolean = False
            Try
                If _s.SigningPrivateKey.Length > 0 AndAlso _s.SigningPublicKey.Length > 0 Then
                    Dim msg As Byte() = Encoding.UTF8.GetBytes("test")
                    signOk = Crypto.Verify(_s.SigningPublicKey, msg, Crypto.Sign(_s.SigningPrivateKey, msg))
                End If
            Catch
                signOk = False
            End Try
            Log(If(signOk, Loc.T("m_test_sign_ok"), Loc.T("m_test_sign_bad")))

            ' المستودعات
            If _s.GitHubToken.Length = 0 Then
                Log(Loc.TF("m_test_not_set", Loc.T("t_lblToken").TrimEnd(":"c)))
            Else
                Await TestRepoAsync(_s.PrivateGist, True)
                Await TestRepoAsync(_s.PublicGist, False)
            End If

            Log("")
            Log(Loc.T("m_test_done"))
            SetStatus(Loc.T("m_test_done"))
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Async Function TestRepoAsync(repo As String, mustBePrivate As Boolean) As Task
        Dim label As String = If(mustBePrivate, Loc.T("t_lblPrivateGist"), Loc.T("t_lblPublicGist")).TrimEnd(":"c)
        If repo.Length = 0 Then
            Log(Loc.TF("m_test_not_set", label))
            Return
        End If
        If Not mustBePrivate AndAlso repo.IndexOf("/"c) < 0 Then
            Log(Loc.T("m_test_public_owner"))
            Return
        End If
        Try
            Dim r As RepoInfo = Await Gh().GetGistInfoAsync(repo)
            If Not r.Exists Then
                Log(Loc.T(If(mustBePrivate, "m_test_private_missing", "m_test_public_missing")))
            ElseIf Not r.CanPush Then
                Log(Loc.T(If(mustBePrivate, "m_test_private_nowrite", "m_test_public_nowrite")))
            ElseIf mustBePrivate AndAlso Not r.IsPrivate Then
                Log(Loc.T("m_test_private_public"))
            ElseIf Not mustBePrivate AndAlso r.IsPrivate Then
                Log(Loc.T("m_test_public_private"))
            Else
                Log(Loc.T(If(mustBePrivate, "m_test_private_ok", "m_test_public_ok")))
            End If
        Catch ex As Exception
            Log(Loc.TF("m_test_failed_line", label, Errors.Describe(ex)))
        End Try
    End Function

    ' ====================== المنتجات ======================

    Private Function SelectedProduct() As Product
        If lstProducts.SelectedIndex < 0 OrElse lstProducts.SelectedIndex >= _catalog.Products.Count Then Return Nothing
        Return _catalog.Products(lstProducts.SelectedIndex)
    End Function

    Private Function FindProduct(id As String) As Product
        For Each p As Product In _catalog.Products
            If String.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase) Then Return p
        Next
        Return Nothing
    End Function

    Private Shared Function ProductText(p As Product) As String
        Return p.Name & "  [" & p.Id & "]"
    End Function

    Private Sub RefreshProductLists()
        Dim selId As String = If(SelectedProduct() IsNot Nothing, SelectedProduct().Id, "")
        Dim keyId As String = CurrentComboProductId(cmbKeyProduct)
        Dim fileId As String = CurrentComboProductId(cmbFileProduct)

        lstProducts.Items.Clear()
        cmbKeyProduct.Items.Clear()
        cmbFileProduct.Items.Clear()
        For Each p As Product In _catalog.Products
            lstProducts.Items.Add(ProductText(p))
            cmbKeyProduct.Items.Add(ProductText(p))
            cmbFileProduct.Items.Add(ProductText(p))
        Next
        SelectProductById(lstProducts, selId)
        SelectProductById(cmbKeyProduct, keyId)
        SelectProductById(cmbFileProduct, fileId)
        If cmbKeyProduct.SelectedIndex < 0 AndAlso cmbKeyProduct.Items.Count > 0 Then cmbKeyProduct.SelectedIndex = 0
        If cmbFileProduct.SelectedIndex < 0 AndAlso cmbFileProduct.Items.Count > 0 Then cmbFileProduct.SelectedIndex = 0
        RefreshVersionsList()
        FillVersionCombo(cmbKeyProduct, cmbKeyVersion)
        FillVersionCombo(cmbFileProduct, cmbFileVersion)
    End Sub

    Private Function CurrentComboProductId(cmb As ComboBox) As String
        If cmb.SelectedIndex >= 0 AndAlso cmb.SelectedIndex < _catalog.Products.Count Then Return _catalog.Products(cmb.SelectedIndex).Id
        Return ""
    End Function

    Private Sub SelectProductById(ctl As ListControl, id As String)
        For i As Integer = 0 To _catalog.Products.Count - 1
            If _catalog.Products(i).Id = id Then
                ctl.SelectedIndex = i
                Return
            End If
        Next
    End Sub

    Private Sub RefreshVersionsList()
        lstVersions.Items.Clear()
        Dim p As Product = SelectedProduct()
        If p Is Nothing Then Return
        For Each v As ProductVersion In p.Versions
            lstVersions.Items.Add(v.Version & If(v.Label.Length > 0, "  —  " & v.Label, ""))
        Next
    End Sub

    Private Sub FillVersionCombo(cmbP As ComboBox, cmbV As ComboBox)
        Dim keep As String = If(cmbV.SelectedItem IsNot Nothing, cmbV.SelectedItem.ToString(), "")
        cmbV.Items.Clear()
        If cmbP.SelectedIndex < 0 OrElse cmbP.SelectedIndex >= _catalog.Products.Count Then Return
        For Each v As ProductVersion In _catalog.Products(cmbP.SelectedIndex).Versions
            cmbV.Items.Add(v.Version)
        Next
        Dim i As Integer = cmbV.Items.IndexOf(keep)
        If i >= 0 Then
            cmbV.SelectedIndex = i
        ElseIf cmbV.Items.Count > 0 Then
            cmbV.SelectedIndex = cmbV.Items.Count - 1
        End If
    End Sub

    Private Sub lstProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstProducts.SelectedIndexChanged
        Dim p As Product = SelectedProduct()
        If p IsNot Nothing Then
            txtPid.Text = p.Id
            txtPname.Text = p.Name
            txtPdesc.Text = p.Description
            txtPprice.Text = p.Price
        End If
        RefreshVersionsList()
    End Sub

    Private Sub btnAddProduct_Click(sender As Object, e As EventArgs) Handles btnAddProduct.Click
        Dim id As String = txtPid.Text.Trim()
        If Not IdPattern.IsMatch(id) Then
            Warn(Loc.T("m_id_invalid"))
            txtPid.Focus()
            Return
        End If
        Dim p As Product = FindProduct(id)
        If p Is Nothing Then
            p = New Product With {.Id = id}
            _catalog.Products.Add(p)
        End If
        p.Name = If(txtPname.Text.Trim().Length > 0, txtPname.Text.Trim(), id)
        p.Description = txtPdesc.Text.Trim()
        p.Price = txtPprice.Text.Trim()
        SaveCatalogLocal()
        RefreshProductLists()
        SelectProductById(lstProducts, id)
        SetStatus(Loc.TF("m_product_saved", p.Name))
    End Sub

    Private Sub btnAddVersion_Click(sender As Object, e As EventArgs) Handles btnAddVersion.Click
        Dim p As Product = SelectedProduct()
        If p Is Nothing Then
            Warn(Loc.T("m_select_product"))
            Return
        End If
        Dim ver As String = txtVer.Text.Trim()
        If Not IdPattern.IsMatch(ver) Then
            Warn(Loc.T("m_ver_invalid"))
            txtVer.Focus()
            Return
        End If
        For Each v As ProductVersion In p.Versions
            If String.Equals(v.Version, ver, StringComparison.OrdinalIgnoreCase) Then
                Warn(Loc.T("m_ver_exists"))
                Return
            End If
        Next
        p.Versions.Add(New ProductVersion With {.Version = ver, .Label = txtVerLabel.Text.Trim()})
        SaveCatalogLocal()
        txtVer.Clear()
        txtVerLabel.Clear()
        RefreshProductLists()
        SetStatus(Loc.TF("m_version_added", ver))
    End Sub

    Private Sub btnDeleteProduct_Click(sender As Object, e As EventArgs) Handles btnDeleteProduct.Click
        Dim p As Product = SelectedProduct()
        If p Is Nothing Then
            Warn(Loc.T("m_select_product"))
            Return
        End If
        If Not Confirm(Loc.TF("m_confirm_del_product", p.Name)) Then Return
        _catalog.Products.Remove(p)
        SaveCatalogLocal()
        RefreshProductLists()
        SetStatus(Loc.T("m_deleted"))
    End Sub

    Private Sub btnDeleteVersion_Click(sender As Object, e As EventArgs) Handles btnDeleteVersion.Click
        Dim p As Product = SelectedProduct()
        If p Is Nothing OrElse lstVersions.SelectedIndex < 0 Then
            Warn(Loc.T("m_select_version"))
            Return
        End If
        Dim v As ProductVersion = p.Versions(lstVersions.SelectedIndex)
        If Not Confirm(Loc.TF("m_confirm_del_version", v.Version)) Then Return
        p.Versions.Remove(v)
        SaveCatalogLocal()
        RefreshProductLists()
        SetStatus(Loc.T("m_deleted"))
    End Sub

    Private Sub SaveCatalogLocal()
        AdminSettings.SaveCatalog(_catalog)
    End Sub

    Private Async Sub btnPublishCatalog_Click(sender As Object, e As EventArgs) Handles btnPublishCatalog.Click
        UiToSettings()
        If _s.PublicGist.Length = 0 OrElse _s.GitHubToken.Length = 0 Then
            Warn(Loc.T("m_need_public_settings"))
            tabs.SelectedTab = tabSettings
            Return
        End If
        SetStatus(Loc.T("m_catalog_publishing"))
        SetBusy(True)
        Try
            Await New PublishService(Gh(), _s.PublicGist, _s.SigningPrivateKey).PublishCatalogAsync(_catalog)
            SetStatus(Loc.T("m_catalog_published"))
        Catch ex As Exception
            ShowError(ex)
        Finally
            SetBusy(False)
        End Try
    End Sub

    ' ====================== المفاتيح ======================

    Private Sub cmbKeyProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKeyProduct.SelectedIndexChanged
        FillVersionCombo(cmbKeyProduct, cmbKeyVersion)
    End Sub

    Private Sub cmbFileProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFileProduct.SelectedIndexChanged
        FillVersionCombo(cmbFileProduct, cmbFileVersion)
    End Sub

    Private Function KeyLines() As List(Of String)
        Dim res As New List(Of String)()
        For Each line As String In txtKeys.Text.Split({vbCr, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            If line.Trim().Length > 0 Then res.Add(line.Trim())
        Next
        Return res
    End Function

    Private Sub UpdateKeysCount()
        lblKeysCount.Text = Loc.TF("m_keys_count", KeyLines().Count)
    End Sub

    Private Sub txtKeys_TextChanged(sender As Object, e As EventArgs) Handles txtKeys.TextChanged
        UpdateKeysCount()
    End Sub

    Private Function KeyService() As KeyStoreService
        Return New KeyStoreService(Gh(), _s.PrivateGist, _s.MasterKey)
    End Function

    Private Function KeySettingsOk() As Boolean
        UiToSettings()
        If _s.PrivateGist.Length = 0 OrElse _s.GitHubToken.Length = 0 OrElse _s.MasterKey.Length = 0 Then
            Warn(Loc.T("m_need_key_settings"))
            tabs.SelectedTab = tabSettings
            Return False
        End If
        Return True
    End Function

    Private Async Sub btnAddKeys_Click(sender As Object, e As EventArgs) Handles btnAddKeys.Click
        If cmbKeyProduct.SelectedIndex < 0 OrElse cmbKeyVersion.SelectedIndex < 0 Then
            Warn(Loc.T("m_choose_pv"))
            Return
        End If
        Dim keys As List(Of String) = KeyLines()
        If keys.Count = 0 Then Return
        If Not KeySettingsOk() Then Return
        Dim pid As String = _catalog.Products(cmbKeyProduct.SelectedIndex).Id
        Dim ver As String = cmbKeyVersion.SelectedItem.ToString()
        SetStatus(Loc.T("m_encrypting"))
        SetBusy(True)
        Try
            Dim added As Integer = Await KeyService().AddKeysAsync(pid, ver, keys)
            txtKeys.Clear()
            SetStatus(Loc.TF("m_keys_added", added))
        Catch ex As Exception
            ShowError(ex)
        Finally
            SetBusy(False)
        End Try
        Await LoadStockAsync()
    End Sub

    Private Async Sub btnRefreshStock_Click(sender As Object, e As EventArgs) Handles btnRefreshStock.Click
        Await LoadStockAsync()
    End Sub

    Private Async Function LoadStockAsync() As Task
        If Not KeySettingsOk() Then Return
        SetStatus(Loc.T("m_stock_loading"))
        SetBusy(True)
        Try
            lvStock.Items.Clear()
            Dim svc As KeyStoreService = KeyService()
            For Each p As Product In _catalog.Products
                For Each v As ProductVersion In p.Versions
                    Dim n As Integer = Await svc.CountAsync(p.Id, v.Version)
                    Dim item As New ListViewItem(p.Name)
                    item.SubItems.Add(v.Version)
                    item.SubItems.Add(n.ToString())
                    If n <= 3 Then item.ForeColor = Drawing.Color.Firebrick
                    lvStock.Items.Add(item)
                Next
            Next
            SetStatus(Loc.T("m_stock_done"))
        Catch ex As Exception
            ShowError(ex)
        Finally
            SetBusy(False)
        End Try
    End Function

    ' ====================== الملفات ======================

    Private Sub BrowseInto(box As TextBox)
        Using d As New FolderBrowserDialog()
            If box.Text.Length > 0 AndAlso Directory.Exists(box.Text) Then d.SelectedPath = box.Text
            If d.ShowDialog() = DialogResult.OK Then box.Text = d.SelectedPath
        End Using
    End Sub

    Private Sub btnBrowseSrc_Click(sender As Object, e As EventArgs) Handles btnBrowseSrc.Click
        BrowseInto(txtFileSrc)
    End Sub

    Private Sub btnBrowseOut_Click(sender As Object, e As EventArgs) Handles btnBrowseOut.Click
        BrowseInto(txtFileOut)
    End Sub

    Private Sub btnBrowseBuild_Click(sender As Object, e As EventArgs) Handles btnBrowseBuild.Click
        BrowseInto(txtBuildDir)
    End Sub

    Private Sub btnPack_Click(sender As Object, e As EventArgs) Handles btnPack.Click
        Try
            If cmbFileProduct.SelectedIndex < 0 OrElse cmbFileVersion.SelectedIndex < 0 Then
                Warn(Loc.T("m_choose_pv"))
                Return
            End If
            If Not Directory.Exists(txtFileSrc.Text.Trim()) OrElse txtFileOut.Text.Trim().Length = 0 Then
                Warn(Loc.T("m_files_choose"))
                Return
            End If
            UiToSettings()
            If Not IsB64Len(_s.MasterKey, 32) Then
                Warn(Loc.T("m_need_master"))
                tabs.SelectedTab = tabSettings
                Return
            End If
            Dim pid As String = _catalog.Products(cmbFileProduct.SelectedIndex).Id
            Dim ver As String = cmbFileVersion.SelectedItem.ToString()
            Directory.CreateDirectory(txtFileOut.Text.Trim())
            Dim blob As Byte() = Crypto.PackFolder(txtFileSrc.Text.Trim(), Crypto.DeriveKey(_s.MasterKey, Crypto.FilePurpose(pid, ver)))
            Dim outPath As String = Path.Combine(txtFileOut.Text.Trim(), pid & "_" & ver & ".bin")
            File.WriteAllBytes(outPath, blob)
            SetStatus(Loc.TF("m_packed", outPath, (blob.Length \ 1024).ToString()))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    ' ====================== الطلبات ======================

    Private Shared ReadOnly FilterCodes As String() = {"pending", "approved", "rejected", "all"}

    Private Function SelectedOrderItem() As AdminOrder
        If lvOrders.SelectedItems.Count = 0 Then Return Nothing
        Return TryCast(lvOrders.SelectedItems(0).Tag, AdminOrder)
    End Function

    Private Function PendingCount() As Integer
        Dim n As Integer = 0
        For Each o As AdminOrder In _orders
            If o.Status = "pending" Then n += 1
        Next
        Return n
    End Function

    Private Sub UpdateOrdersTabTitle()
        Dim t As String = Loc.T("t_tabOrders")
        Dim n As Integer = PendingCount()
        tabOrders.Text = If(n > 0, t & " (" & n.ToString() & ")", t)
    End Sub

    Private Function StatusText(s As String) As String
        Select Case s
            Case "pending", "approved", "rejected" : Return Loc.T("status_" & s)
            Case Else : Return s
        End Select
    End Function

    Private Sub RefreshOrdersList()
        Dim code As String = FilterCodes(Math.Max(cmbOrderFilter.SelectedIndex, 0))
        Dim selId As String = If(SelectedOrderItem() IsNot Nothing, SelectedOrderItem().OrderId, "")
        lvOrders.BeginUpdate()
        lvOrders.Items.Clear()
        Dim sorted As New List(Of AdminOrder)(_orders)
        sorted.Sort(Function(a As AdminOrder, b As AdminOrder) String.CompareOrdinal(b.Created, a.Created))
        For Each o As AdminOrder In sorted
            If code <> "all" AndAlso o.Status <> code Then Continue For
            Dim item As New ListViewItem(o.OrderId.Substring(0, Math.Min(8, o.OrderId.Length)))
            item.SubItems.Add(o.ProductId)
            item.SubItems.Add(o.Version)
            item.SubItems.Add(o.Contact)
            item.SubItems.Add(o.PayRef)
            item.SubItems.Add(StatusText(o.Status))
            item.SubItems.Add(o.Created)
            item.Tag = o
            If o.Status = "approved" Then item.ForeColor = Drawing.Color.DarkGreen
            If o.Status = "rejected" Then item.ForeColor = Drawing.Color.Firebrick
            lvOrders.Items.Add(item)
            If o.OrderId = selId Then item.Selected = True
        Next
        lvOrders.EndUpdate()
        UpdateOrdersTabTitle()
    End Sub

    Private Sub SaveOrdersLocal()
        AdminSettings.SaveOrders(_orders)
    End Sub

    Private Sub cmbOrderFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbOrderFilter.SelectedIndexChanged
        If _loading Then Return
        RefreshOrdersList()
    End Sub

    Private Sub btnImportOrder_Click(sender As Object, e As EventArgs) Handles btnImportOrder.Click
        Try
            Dim added As Integer = 0
            Dim lines As String() = txtOrderCode.Text.Split({vbCr, vbLf, " "c}, StringSplitOptions.RemoveEmptyEntries)
            If lines.Length = 0 Then
                Warn(Loc.T("m_paste_code"))
                Return
            End If
            For Each line As String In lines
                Dim r As OrderRequest = OrderRequest.FromCode(line)
                Dim exists As Boolean = False
                For Each o As AdminOrder In _orders
                    If o.OrderId = r.OrderId Then exists = True
                Next
                If exists Then Continue For
                _orders.Add(New AdminOrder With {.OrderId = r.OrderId, .ProductId = r.ProductId, .Version = r.Version, .Contact = r.Contact,
                                                  .PayRef = r.PayRef, .PublicKey = r.PublicKey, .Status = "pending",
                                                  .Created = DateTime.Now.ToString("yyyy-MM-dd HH:mm")})
                added += 1
            Next
            SaveOrdersLocal()
            txtOrderCode.Clear()
            cmbOrderFilter.SelectedIndex = 0
            RefreshOrdersList()
            SetStatus(Loc.TF("m_order_imported", added))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Async Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Dim o As AdminOrder = SelectedOrderItem()
        If o Is Nothing Then
            Warn(Loc.T("m_select_order"))
            Return
        End If
        If o.Status <> "pending" Then
            Warn(Loc.T("m_not_pending"))
            Return
        End If
        If Not KeySettingsOk() Then Return
        If Not IsB64Len(_s.MasterKey, 32) OrElse _s.PublicGist.IndexOf("/"c) < 0 Then
            Warn(Loc.T("m_need_public_settings"))
            tabs.SelectedTab = tabSettings
            Return
        End If
        If Not Confirm(Loc.TF("m_confirm_approve", o.ProductId, o.Version, o.Contact, o.PayRef)) Then Return
        SetStatus(Loc.T("m_approving"))
        SetBusy(True)
        Try
            ' 1) يسحب مفتاحاً من المخزن ويغلّفه للعميل فقط (قبل أي شيء، ويحفظ محلياً لإعادة النشر إن فشل الرفع)
            If o.Delivery.Length = 0 Then
                Dim key As String = Await KeyService().PopKeyAsync(o.ProductId, o.Version)
                Dim fileKey As String = Convert.ToBase64String(Crypto.DeriveKey(_s.MasterKey, Crypto.FilePurpose(o.ProductId, o.Version)))
                Dim payload As String = Json.Stringify(New Dictionary(Of String, Object) From {{"licenseKey", key}, {"fileKey", fileKey}})
                o.Delivery = Crypto.Seal(payload, o.PublicKey)
                SaveOrdersLocal()
            End If
            ' 2) ينشر التسليم في الـ Gist العام
            Await New PublishService(Gh(), _s.PublicGist, _s.SigningPrivateKey).PublishDeliveryAsync(o.OrderId, o.Delivery)
            o.Status = "approved"
            SaveOrdersLocal()
            SetStatus(Loc.T("m_approved"))
        Catch ex As Exception
            ShowError(ex)
        Finally
            SetBusy(False)
        End Try
        RefreshOrdersList()
    End Sub

    Private Async Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click
        Dim o As AdminOrder = SelectedOrderItem()
        If o Is Nothing Then
            Warn(Loc.T("m_select_order"))
            Return
        End If
        If o.Status <> "pending" Then
            Warn(Loc.T("m_not_pending"))
            Return
        End If
        SetBusy(True)
        Try
            If _s.PublicGist.IndexOf("/"c) >= 0 AndAlso _s.GitHubToken.Length > 0 Then
                Await New PublishService(Gh(), _s.PublicGist, _s.SigningPrivateKey).PublishDeliveryAsync(o.OrderId, "rejected")
            End If
            o.Status = "rejected"
            SaveOrdersLocal()
            SetStatus(Loc.T("m_rejected"))
        Catch ex As Exception
            ShowError(ex)
        Finally
            SetBusy(False)
        End Try
        RefreshOrdersList()
    End Sub

    ' يعيد نشر تسليم طلب تمت الموافقة عليه (إن لم يصل للعميل) أو ينسخ نص التسليم ليرسله البائع مباشرة
    Private Sub btnCopyDelivery_Click(sender As Object, e As EventArgs) Handles btnCopyDelivery.Click
        Dim o As AdminOrder = SelectedOrderItem()
        If o Is Nothing OrElse o.Delivery.Length = 0 Then
            Warn(Loc.T("m_no_delivery"))
            Return
        End If
        Clipboard.SetText(o.Delivery)
        SetStatus(Loc.T("m_delivery_copied"))
    End Sub

    ' ====================== نشر التحديث ======================

    Private Async Sub btnPublish_Click(sender As Object, e As EventArgs) Handles btnPublish.Click
        UiToSettings()
        If Not Directory.Exists(txtBuildDir.Text.Trim()) Then
            Warn(Loc.T("m_choose_build"))
            Return
        End If
        Dim ver As String = txtNewVersion.Text.Trim()
        If Not ProgVersionPattern.IsMatch(ver) Then
            Warn(Loc.T("m_version_bad"))
            txtNewVersion.Focus()
            Return
        End If
        If _s.PublicGist.IndexOf("/"c) < 0 Then
            Warn(Loc.T("err_gist_owner"))
            tabs.SelectedTab = tabSettings
            Return
        End If
        If _s.PublicGist.Length = 0 OrElse _s.GitHubToken.Length = 0 OrElse _s.SigningPrivateKey.Length = 0 Then
            Warn(Loc.T("m_need_public_settings"))
            tabs.SelectedTab = tabSettings
            Return
        End If
        If Not Confirm(Loc.TF("m_publish_confirm", ver)) Then Return
        SetStatus(Loc.T("m_publishing"))
        SetBusy(True)
        Try
            Await New PublishService(Gh(), _s.PublicGist, _s.SigningPrivateKey).PublishUpdateAsync(txtBuildDir.Text.Trim(), ver, txtNotes.Text.Trim())
            SetStatus(Loc.TF("m_published", ver))
            Info(Loc.T("m_publish_done"))
        Catch ex As Exception
            ShowError(ex)
        Finally
            SetBusy(False)
        End Try
    End Sub

End Class
