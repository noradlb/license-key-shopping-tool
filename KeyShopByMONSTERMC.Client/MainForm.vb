Option Strict On

Imports System.IO
Imports System.Reflection
Imports System.Windows.Forms
Imports KeyShopByMONSTERMC.Core

' المنطق فقط. تصميم النافذة في MainForm.Designer.vb
Public Class MainForm

    Private _config As AppConfig
    Private _updater As UpdateService
    Private _catalog As New Catalog()
    Private _orders As New List(Of LocalOrder)
    Private _busy As Boolean = False
    Private _loading As Boolean = True

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ====================== أدوات مساعدة ======================

    Private Sub SetStatus(text As String)
        lblStatus.Text = text
    End Sub

    Private Sub ShowError(ex As Exception)
        Dim msg As String = Errors.Describe(ex)
        SetStatus(msg)
        MessageBox.Show(msg, Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Function CurrentVersion() As String
        Dim v As Version = Assembly.GetExecutingAssembly().GetName().Version
        Return v.Major.ToString() & "." & v.Minor.ToString() & "." & Math.Max(v.Build, 0).ToString()
    End Function

    Private Sub ApplyLanguage()
        UiLoc.Apply(Me, tip)
        txtHelp.Text = Loc.T("m_help")
        If _config IsNot Nothing Then lblPayInfo.Text = _config.PaymentText()
        RefreshProductsList()
        RefreshOrdersList()
    End Sub

    ' ====================== البدء ======================

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        cmbLanguage.Items.Clear()
        cmbLanguage.Items.Add("English")
        cmbLanguage.Items.Add("العربية")
        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLanguage.SelectedIndex = Loc.IndexFromCode(Loc.Current)
        _loading = False
        ApplyLanguage()
        SetStatus(Loc.T("m_ready"))
    End Sub

    Private Sub cmbLanguage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLanguage.SelectedIndexChanged
        If _loading Then Return
        Loc.Current = Loc.CodeFromIndex(cmbLanguage.SelectedIndex)
        LocalStore.SetPref("language", Loc.Current)
        ApplyLanguage()
    End Sub

    Private Async Sub MainForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            _config = AppConfig.Load()
            _updater = New UpdateService(_config.PublicGist, _config.PublicKey)
            _orders = LocalStore.LoadOrders()
            lblPayInfo.Text = _config.PaymentText()
            RefreshOrdersList()
        Catch ex As Exception
            ShowError(ex)
            Return
        End Try

        Try
            SetStatus(Loc.T("m_checking_update"))
            Dim info As UpdateInfo = Await _updater.CheckAsync(CurrentVersion())
            If info IsNot Nothing Then
                Dim msg As String = Loc.TF("m_update_available", info.Version, CurrentVersion()) & vbCrLf &
                                    info.Notes & vbCrLf & vbCrLf & Loc.T("m_update_ask")
                If MessageBox.Show(msg, Loc.T("m_title_update"), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    SetStatus(Loc.T("m_update_downloading"))
                    Dim zip As Byte() = Await _updater.DownloadVerifiedAsync(info)
                    UpdateService.ApplyAndRestart(zip, AppDomain.CurrentDomain.BaseDirectory.TrimEnd("\"c), Application.ExecutablePath)
                    Application.Exit()
                    Return
                End If
            End If
        Catch ex As Exception
            ' فشل التحديث لا يمنع استعمال البرنامج
            SetStatus(Loc.TF("m_update_failed", Errors.Describe(ex)))
        End Try

        Try
            SetStatus(Loc.T("m_loading_products"))
            _catalog = Await _updater.GetCatalogAsync()
            RefreshProductsList()
            SetStatus(Loc.T("m_ready"))
        Catch ex As Exception
            ShowError(ex)
        End Try

        tmrPoll.Start()
    End Sub

    ' ====================== القوائم ======================

    Private Sub RefreshProductsList()
        lvProducts.Items.Clear()
        For Each p As Product In _catalog.Products
            For Each v As ProductVersion In p.Versions
                Dim item As New ListViewItem(p.Name)
                item.SubItems.Add(v.Version)
                item.SubItems.Add(p.Description & If(v.Label.Length > 0, " — " & v.Label, ""))
                item.SubItems.Add(p.Price)
                item.Tag = p.Id & "|" & v.Version
                lvProducts.Items.Add(item)
            Next
        Next
    End Sub

    Private Function StatusText(s As String) As String
        Select Case s
            Case "pending", "approved", "rejected" : Return Loc.T("status_" & s)
            Case Else : Return s
        End Select
    End Function

    Private Sub RefreshOrdersList()
        Dim selId As String = If(lvOrders.SelectedItems.Count > 0, CStr(lvOrders.SelectedItems(0).Tag), "")
        lvOrders.Items.Clear()
        For Each o As LocalOrder In _orders
            Dim item As New ListViewItem(If(o.ProductName.Length > 0, o.ProductName, o.ProductId))
            item.SubItems.Add(o.Version)
            item.SubItems.Add(StatusText(o.Status))
            item.Tag = o.OrderId
            If o.Status = "approved" Then item.ForeColor = Drawing.Color.DarkGreen
            If o.Status = "rejected" Then item.ForeColor = Drawing.Color.Firebrick
            lvOrders.Items.Add(item)
            If o.OrderId = selId Then item.Selected = True
        Next
    End Sub

    Private Function SelectedOrder() As LocalOrder
        If lvOrders.SelectedItems.Count = 0 Then Return Nothing
        Dim id As String = CStr(lvOrders.SelectedItems(0).Tag)
        For Each o As LocalOrder In _orders
            If o.OrderId = id Then Return o
        Next
        Return Nothing
    End Function

    Private Sub lvOrders_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvOrders.SelectedIndexChanged
        Dim o As LocalOrder = SelectedOrder()
        txtKey.Text = If(o IsNot Nothing AndAlso o.Status = "approved", o.LicenseKey, "")
    End Sub

    ' ====================== الشراء ======================

    Private Sub btnBuy_Click(sender As Object, e As EventArgs) Handles btnBuy.Click
        If lvProducts.SelectedItems.Count = 0 Then
            MessageBox.Show(Loc.T("m_select_product"), Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If _config Is Nothing Then Return
        Try
            Dim parts As String() = CStr(lvProducts.SelectedItems(0).Tag).Split("|"c)
            Dim name As String = lvProducts.SelectedItems(0).Text
            Dim price As String = lvProducts.SelectedItems(0).SubItems(3).Text
            Dim desc As String = name & " " & parts(1) & If(price.Length > 0, " — " & price, "")

            Using f As New BuyForm(desc, _config.PaymentText(), LocalStore.GetPref("contact", ""))
                If f.ShowDialog(Me) <> DialogResult.OK Then Return
                LocalStore.SetPref("contact", f.Contact)

                ' مفتاح خاص جديد لهذا الطلب فقط؛ لا يغادر هذا الجهاز. العام يذهب في رمز الطلب
                Dim priv As String = "", pub As String = ""
                Crypto.NewSigningKeys(priv, pub)
                Dim req As New OrderRequest With {.OrderId = Guid.NewGuid().ToString("N"), .ProductId = parts(0), .Version = parts(1),
                                                  .Contact = f.Contact, .PayRef = f.PayRef, .PublicKey = pub}
                Dim code As String = req.ToCode()
                Dim order As New LocalOrder With {.OrderId = req.OrderId, .ClaimSecret = priv, .ProductId = parts(0), .ProductName = name,
                                                  .Version = parts(1), .Status = "pending", .RequestCode = code}
                _orders.Add(order)
                LocalStore.SaveOrders(_orders)
                RefreshOrdersList()
                tabs.SelectedTab = tabShop
                Clipboard.SetText(code)
                SetStatus(Loc.T("m_order_sent"))
                MessageBox.Show(Loc.T("m_code_copied"), Loc.T("m_title_update"), MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btnCopyCode_Click(sender As Object, e As EventArgs) Handles btnCopyCode.Click
        Dim o As LocalOrder = SelectedOrder()
        If o Is Nothing OrElse o.RequestCode.Length = 0 Then
            MessageBox.Show(Loc.T("m_select_order"), Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Clipboard.SetText(o.RequestCode)
        SetStatus(Loc.T("m_code_copied_short"))
    End Sub

    Private Async Function RefreshStatusAsync(silent As Boolean) As Task
        If _busy OrElse _updater Is Nothing Then Return
        _busy = True
        Try
            If Not silent Then SetStatus(Loc.T("m_refreshing"))
            Dim newlyApproved As Boolean = False
            For Each o As LocalOrder In _orders
                If o.Status = "pending" Then
                    Dim text As String = Await _updater.FetchDeliveryAsync(o.OrderId)
                    If text Is Nothing Then Continue For
                    If text = "rejected" Then
                        o.Status = "rejected"
                    Else
                        Try
                            Dim d As Dictionary(Of String, Object) = Json.Obj(Json.Parse(Crypto.OpenSealed(text, o.ClaimSecret)))
                            o.LicenseKey = Json.S(d, "licenseKey")
                            o.FileKey = Json.S(d, "fileKey")
                            o.Status = "approved"
                            newlyApproved = True
                        Catch
                            ' نص غير موجّه لهذا الطلب أو معدّل: نتجاهله ويبقى الطلب معلّقاً
                        End Try
                    End If
                End If
            Next
            LocalStore.SaveOrders(_orders)
            RefreshOrdersList()
            If newlyApproved Then
                Media.SystemSounds.Asterisk.Play()
                SetStatus(Loc.T("m_order_approved"))
            ElseIf Not silent Then
                SetStatus(Loc.T("m_refreshed"))
            End If
        Catch ex As Exception
            If Not silent Then ShowError(ex)
        Finally
            _busy = False
        End Try
    End Function

    Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Await RefreshStatusAsync(False)
    End Sub

    Private Async Sub tmrPoll_Tick(sender As Object, e As EventArgs) Handles tmrPoll.Tick
        Dim anyPending As Boolean = False
        For Each o As LocalOrder In _orders
            If o.Status = "pending" Then anyPending = True
        Next
        If anyPending Then Await RefreshStatusAsync(True)
    End Sub

    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        If txtKey.Text.Length > 0 Then
            Clipboard.SetText(txtKey.Text)
            SetStatus(Loc.T("m_copied"))
        Else
            SetStatus(Loc.T("m_select_approved"))
        End If
    End Sub

    ' ====================== الملفات ======================

    Private Sub btnUnpack_Click(sender As Object, e As EventArgs) Handles btnUnpack.Click
        Try
            Dim o As LocalOrder = SelectedOrder()
            If o Is Nothing OrElse o.Status <> "approved" Then
                MessageBox.Show(Loc.T("m_select_approved"), Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim payload As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "payloads", o.ProductId & "_" & o.Version & ".bin")
            If Not File.Exists(payload) Then
                MessageBox.Show(Loc.T("m_payload_missing"), Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using d As New FolderBrowserDialog()
                d.Description = Loc.T("m_choose_folder")
                If d.ShowDialog() <> DialogResult.OK Then Return
                Crypto.UnpackTo(File.ReadAllBytes(payload), Convert.FromBase64String(o.FileKey), d.SelectedPath)
                SetStatus(Loc.TF("m_extracted", d.SelectedPath))
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub
End Class
