<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.tabs = New System.Windows.Forms.TabControl()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.tip = New System.Windows.Forms.ToolTip(Me.components)
        Me.lblLanguage = New System.Windows.Forms.Label()
        Me.cmbLanguage = New System.Windows.Forms.ComboBox()
        Me.lblSetup = New System.Windows.Forms.Label()
        Me.tabGuide = New System.Windows.Forms.TabPage()
        Me.txtGuide = New System.Windows.Forms.TextBox()
        Me.tabSettings = New System.Windows.Forms.TabPage()
        Me.tblSettings = New System.Windows.Forms.TableLayoutPanel()
        Me.lblPrivateGist = New System.Windows.Forms.Label()
        Me.txtPrivateGist = New System.Windows.Forms.TextBox()
        Me.lblPublicGist = New System.Windows.Forms.Label()
        Me.txtPublicGist = New System.Windows.Forms.TextBox()
        Me.lblToken = New System.Windows.Forms.Label()
        Me.txtToken = New System.Windows.Forms.TextBox()
        Me.lblMaster = New System.Windows.Forms.Label()
        Me.txtMaster = New System.Windows.Forms.TextBox()
        Me.lblSignPriv = New System.Windows.Forms.Label()
        Me.txtSignPriv = New System.Windows.Forms.TextBox()
        Me.lblSignPub = New System.Windows.Forms.Label()
        Me.txtSignPub = New System.Windows.Forms.TextBox()
        Me.flowMaster = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnGenMaster = New System.Windows.Forms.Button()
        Me.btnCopyMaster = New System.Windows.Forms.Button()
        Me.flowSign = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnGenSign = New System.Windows.Forms.Button()
        Me.flowSignPub = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnCopyPub = New System.Windows.Forms.Button()
        Me.flowSettingsButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnSaveSettings = New System.Windows.Forms.Button()
        Me.btnTest = New System.Windows.Forms.Button()
        Me.btnBackup = New System.Windows.Forms.Button()
        Me.chkShowSecrets = New System.Windows.Forms.CheckBox()
        Me.txtTestLog = New System.Windows.Forms.TextBox()
        Me.lblSettingsNote = New System.Windows.Forms.Label()
        Me.tabProducts = New System.Windows.Forms.TabPage()
        Me.tblProducts = New System.Windows.Forms.TableLayoutPanel()
        Me.lblProductsTitle = New System.Windows.Forms.Label()
        Me.lblVersionsTitle = New System.Windows.Forms.Label()
        Me.lstProducts = New System.Windows.Forms.ListBox()
        Me.lstVersions = New System.Windows.Forms.ListBox()
        Me.btnDeleteProduct = New System.Windows.Forms.Button()
        Me.btnDeleteVersion = New System.Windows.Forms.Button()
        Me.lblPid = New System.Windows.Forms.Label()
        Me.lblPname = New System.Windows.Forms.Label()
        Me.txtPid = New System.Windows.Forms.TextBox()
        Me.txtPname = New System.Windows.Forms.TextBox()
        Me.lblPdesc = New System.Windows.Forms.Label()
        Me.lblPprice = New System.Windows.Forms.Label()
        Me.txtPdesc = New System.Windows.Forms.TextBox()
        Me.txtPprice = New System.Windows.Forms.TextBox()
        Me.btnAddProduct = New System.Windows.Forms.Button()
        Me.lblVer = New System.Windows.Forms.Label()
        Me.lblVerLabel = New System.Windows.Forms.Label()
        Me.txtVer = New System.Windows.Forms.TextBox()
        Me.txtVerLabel = New System.Windows.Forms.TextBox()
        Me.btnAddVersion = New System.Windows.Forms.Button()
        Me.btnPublishCatalog = New System.Windows.Forms.Button()
        Me.lblCatalogHint = New System.Windows.Forms.Label()
        Me.tabKeys = New System.Windows.Forms.TabPage()
        Me.tblKeys = New System.Windows.Forms.TableLayoutPanel()
        Me.lblKeyProduct = New System.Windows.Forms.Label()
        Me.cmbKeyProduct = New System.Windows.Forms.ComboBox()
        Me.lblKeyVersion = New System.Windows.Forms.Label()
        Me.cmbKeyVersion = New System.Windows.Forms.ComboBox()
        Me.lblKeysHint = New System.Windows.Forms.Label()
        Me.txtKeys = New System.Windows.Forms.TextBox()
        Me.lblKeysCount = New System.Windows.Forms.Label()
        Me.btnAddKeys = New System.Windows.Forms.Button()
        Me.lblStockTitle = New System.Windows.Forms.Label()
        Me.btnRefreshStock = New System.Windows.Forms.Button()
        Me.lvStock = New System.Windows.Forms.ListView()
        Me.colStkProduct = New System.Windows.Forms.ColumnHeader()
        Me.colStkVersion = New System.Windows.Forms.ColumnHeader()
        Me.colStkCount = New System.Windows.Forms.ColumnHeader()
        Me.tabFiles = New System.Windows.Forms.TabPage()
        Me.tblFiles = New System.Windows.Forms.TableLayoutPanel()
        Me.lblFileProduct = New System.Windows.Forms.Label()
        Me.cmbFileProduct = New System.Windows.Forms.ComboBox()
        Me.lblFileVersion = New System.Windows.Forms.Label()
        Me.cmbFileVersion = New System.Windows.Forms.ComboBox()
        Me.lblFileSrc = New System.Windows.Forms.Label()
        Me.txtFileSrc = New System.Windows.Forms.TextBox()
        Me.btnBrowseSrc = New System.Windows.Forms.Button()
        Me.lblFileOut = New System.Windows.Forms.Label()
        Me.txtFileOut = New System.Windows.Forms.TextBox()
        Me.btnBrowseOut = New System.Windows.Forms.Button()
        Me.btnPack = New System.Windows.Forms.Button()
        Me.lblFilesNote = New System.Windows.Forms.Label()
        Me.tabOrders = New System.Windows.Forms.TabPage()
        Me.tblOrders = New System.Windows.Forms.TableLayoutPanel()
        Me.lblOrderCode = New System.Windows.Forms.Label()
        Me.txtOrderCode = New System.Windows.Forms.TextBox()
        Me.btnImportOrder = New System.Windows.Forms.Button()
        Me.flowOrderButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.btnReject = New System.Windows.Forms.Button()
        Me.btnCopyDelivery = New System.Windows.Forms.Button()
        Me.lblOrderFilter = New System.Windows.Forms.Label()
        Me.cmbOrderFilter = New System.Windows.Forms.ComboBox()
        Me.lvOrders = New System.Windows.Forms.ListView()
        Me.colOrdId = New System.Windows.Forms.ColumnHeader()
        Me.colOrdProduct = New System.Windows.Forms.ColumnHeader()
        Me.colOrdVersion = New System.Windows.Forms.ColumnHeader()
        Me.colOrdContact = New System.Windows.Forms.ColumnHeader()
        Me.colOrdPayRef = New System.Windows.Forms.ColumnHeader()
        Me.colOrdStatus = New System.Windows.Forms.ColumnHeader()
        Me.colOrdDate = New System.Windows.Forms.ColumnHeader()
        Me.tabPublish = New System.Windows.Forms.TabPage()
        Me.tblPublish = New System.Windows.Forms.TableLayoutPanel()
        Me.lblBuildDir = New System.Windows.Forms.Label()
        Me.txtBuildDir = New System.Windows.Forms.TextBox()
        Me.btnBrowseBuild = New System.Windows.Forms.Button()
        Me.lblNewVersion = New System.Windows.Forms.Label()
        Me.txtNewVersion = New System.Windows.Forms.TextBox()
        Me.lblNotes = New System.Windows.Forms.Label()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.btnPublish = New System.Windows.Forms.Button()
        Me.lblPublishNote = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'tabs
        '
        Me.tabs.Name = "tabs"
        Me.tabs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Controls.Add(Me.tabs)
        '
        'pnlTop
        '
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Height = 42
        Me.Controls.Add(Me.pnlTop)
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblStatus.Height = 26
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(6, 5, 0, 0)
        Me.Controls.Add(Me.lblStatus)
        '
        'tip
        '
        Me.tip.AutoPopDelay = 20000
        Me.tip.InitialDelay = 400
        Me.tip.ReshowDelay = 200
        '
        'lblLanguage
        '
        Me.lblLanguage.Name = "lblLanguage"
        Me.lblLanguage.Left = 15
        Me.lblLanguage.Top = 13
        Me.lblLanguage.AutoSize = True
        Me.pnlTop.Controls.Add(Me.lblLanguage)
        '
        'cmbLanguage
        '
        Me.cmbLanguage.Name = "cmbLanguage"
        Me.cmbLanguage.Left = 100
        Me.cmbLanguage.Top = 10
        Me.cmbLanguage.Width = 140
        Me.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLanguage.Items.AddRange(New Object() {"English", "العربية"})
        Me.pnlTop.Controls.Add(Me.cmbLanguage)
        '
        'lblSetup
        '
        Me.lblSetup.Name = "lblSetup"
        Me.lblSetup.Left = 270
        Me.lblSetup.Top = 13
        Me.lblSetup.AutoSize = True
        Me.lblSetup.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pnlTop.Controls.Add(Me.lblSetup)
        '
        'tabGuide
        '
        Me.tabGuide.Name = "tabGuide"
        Me.tabGuide.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabGuide)
        '
        'txtGuide
        '
        Me.txtGuide.Name = "txtGuide"
        Me.txtGuide.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtGuide.Multiline = True
        Me.txtGuide.ReadOnly = True
        Me.txtGuide.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtGuide.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtGuide.BackColor = System.Drawing.Color.White
        Me.tabGuide.Controls.Add(Me.txtGuide)
        '
        'tabSettings
        '
        Me.tabSettings.Name = "tabSettings"
        Me.tabSettings.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabSettings)
        '
        'tblSettings
        '
        Me.tblSettings.Name = "tblSettings"
        Me.tblSettings.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblSettings.ColumnCount = 3
        Me.tblSettings.RowCount = 9
        Me.tblSettings.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblSettings.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblSettings.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblSettings.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52.0!))
        Me.tabSettings.Controls.Add(Me.tblSettings)
        '
        'lblPrivateGist
        '
        Me.lblPrivateGist.Name = "lblPrivateGist"
        Me.lblPrivateGist.AutoSize = True
        Me.lblPrivateGist.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPrivateGist.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblSettings.Controls.Add(Me.lblPrivateGist, 0, 0)
        '
        'txtPrivateGist
        '
        Me.txtPrivateGist.Name = "txtPrivateGist"
        Me.txtPrivateGist.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPrivateGist.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblSettings.Controls.Add(Me.txtPrivateGist, 1, 0)
        '
        'lblPublicGist
        '
        Me.lblPublicGist.Name = "lblPublicGist"
        Me.lblPublicGist.AutoSize = True
        Me.lblPublicGist.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPublicGist.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblSettings.Controls.Add(Me.lblPublicGist, 0, 1)
        '
        'txtPublicGist
        '
        Me.txtPublicGist.Name = "txtPublicGist"
        Me.txtPublicGist.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPublicGist.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblSettings.Controls.Add(Me.txtPublicGist, 1, 1)
        '
        'lblToken
        '
        Me.lblToken.Name = "lblToken"
        Me.lblToken.AutoSize = True
        Me.lblToken.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblToken.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblSettings.Controls.Add(Me.lblToken, 0, 2)
        '
        'txtToken
        '
        Me.txtToken.Name = "txtToken"
        Me.txtToken.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtToken.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.txtToken.UseSystemPasswordChar = True
        Me.tblSettings.Controls.Add(Me.txtToken, 1, 2)
        '
        'lblMaster
        '
        Me.lblMaster.Name = "lblMaster"
        Me.lblMaster.AutoSize = True
        Me.lblMaster.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblMaster.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblSettings.Controls.Add(Me.lblMaster, 0, 3)
        '
        'txtMaster
        '
        Me.txtMaster.Name = "txtMaster"
        Me.txtMaster.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtMaster.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.txtMaster.UseSystemPasswordChar = True
        Me.tblSettings.Controls.Add(Me.txtMaster, 1, 3)
        '
        'lblSignPriv
        '
        Me.lblSignPriv.Name = "lblSignPriv"
        Me.lblSignPriv.AutoSize = True
        Me.lblSignPriv.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblSignPriv.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblSettings.Controls.Add(Me.lblSignPriv, 0, 4)
        '
        'txtSignPriv
        '
        Me.txtSignPriv.Name = "txtSignPriv"
        Me.txtSignPriv.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtSignPriv.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.txtSignPriv.UseSystemPasswordChar = True
        Me.tblSettings.Controls.Add(Me.txtSignPriv, 1, 4)
        '
        'lblSignPub
        '
        Me.lblSignPub.Name = "lblSignPub"
        Me.lblSignPub.AutoSize = True
        Me.lblSignPub.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblSignPub.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblSettings.Controls.Add(Me.lblSignPub, 0, 5)
        '
        'txtSignPub
        '
        Me.txtSignPub.Name = "txtSignPub"
        Me.txtSignPub.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtSignPub.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.txtSignPub.ReadOnly = True
        Me.tblSettings.Controls.Add(Me.txtSignPub, 1, 5)
        '
        'flowMaster
        '
        Me.flowMaster.Name = "flowMaster"
        Me.flowMaster.AutoSize = True
        Me.flowMaster.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowMaster.WrapContents = False
        Me.flowMaster.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowMaster.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.tblSettings.Controls.Add(Me.flowMaster, 2, 3)
        '
        'btnGenMaster
        '
        Me.btnGenMaster.Name = "btnGenMaster"
        Me.btnGenMaster.AutoSize = True
        Me.btnGenMaster.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnGenMaster.MinimumSize = New System.Drawing.Size(90, 32)
        Me.btnGenMaster.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnGenMaster.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowMaster.Controls.Add(Me.btnGenMaster)
        '
        'btnCopyMaster
        '
        Me.btnCopyMaster.Name = "btnCopyMaster"
        Me.btnCopyMaster.AutoSize = True
        Me.btnCopyMaster.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCopyMaster.MinimumSize = New System.Drawing.Size(90, 32)
        Me.btnCopyMaster.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnCopyMaster.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowMaster.Controls.Add(Me.btnCopyMaster)
        '
        'flowSign
        '
        Me.flowSign.Name = "flowSign"
        Me.flowSign.AutoSize = True
        Me.flowSign.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowSign.WrapContents = False
        Me.flowSign.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowSign.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.tblSettings.Controls.Add(Me.flowSign, 2, 4)
        '
        'btnGenSign
        '
        Me.btnGenSign.Name = "btnGenSign"
        Me.btnGenSign.AutoSize = True
        Me.btnGenSign.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnGenSign.MinimumSize = New System.Drawing.Size(90, 32)
        Me.btnGenSign.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnGenSign.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowSign.Controls.Add(Me.btnGenSign)
        '
        'flowSignPub
        '
        Me.flowSignPub.Name = "flowSignPub"
        Me.flowSignPub.AutoSize = True
        Me.flowSignPub.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowSignPub.WrapContents = False
        Me.flowSignPub.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowSignPub.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.tblSettings.Controls.Add(Me.flowSignPub, 2, 5)
        '
        'btnCopyPub
        '
        Me.btnCopyPub.Name = "btnCopyPub"
        Me.btnCopyPub.AutoSize = True
        Me.btnCopyPub.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCopyPub.MinimumSize = New System.Drawing.Size(90, 32)
        Me.btnCopyPub.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnCopyPub.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowSignPub.Controls.Add(Me.btnCopyPub)
        '
        'flowSettingsButtons
        '
        Me.flowSettingsButtons.Name = "flowSettingsButtons"
        Me.flowSettingsButtons.AutoSize = True
        Me.flowSettingsButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowSettingsButtons.WrapContents = False
        Me.flowSettingsButtons.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowSettingsButtons.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.tblSettings.Controls.Add(Me.flowSettingsButtons, 0, 6)
        Me.tblSettings.SetColumnSpan(Me.flowSettingsButtons, 3)
        '
        'btnSaveSettings
        '
        Me.btnSaveSettings.Name = "btnSaveSettings"
        Me.btnSaveSettings.AutoSize = True
        Me.btnSaveSettings.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnSaveSettings.MinimumSize = New System.Drawing.Size(140, 32)
        Me.btnSaveSettings.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnSaveSettings.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowSettingsButtons.Controls.Add(Me.btnSaveSettings)
        '
        'btnTest
        '
        Me.btnTest.Name = "btnTest"
        Me.btnTest.AutoSize = True
        Me.btnTest.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnTest.MinimumSize = New System.Drawing.Size(160, 32)
        Me.btnTest.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnTest.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowSettingsButtons.Controls.Add(Me.btnTest)
        '
        'btnBackup
        '
        Me.btnBackup.Name = "btnBackup"
        Me.btnBackup.AutoSize = True
        Me.btnBackup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnBackup.MinimumSize = New System.Drawing.Size(190, 32)
        Me.btnBackup.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnBackup.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowSettingsButtons.Controls.Add(Me.btnBackup)
        '
        'chkShowSecrets
        '
        Me.chkShowSecrets.Name = "chkShowSecrets"
        Me.chkShowSecrets.AutoSize = True
        Me.chkShowSecrets.Margin = New System.Windows.Forms.Padding(12, 9, 3, 3)
        Me.flowSettingsButtons.Controls.Add(Me.chkShowSecrets)
        '
        'txtTestLog
        '
        Me.txtTestLog.Name = "txtTestLog"
        Me.txtTestLog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtTestLog.Multiline = True
        Me.txtTestLog.ReadOnly = True
        Me.txtTestLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtTestLog.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtTestLog.BackColor = System.Drawing.Color.White
        Me.txtTestLog.Margin = New System.Windows.Forms.Padding(3, 6, 3, 3)
        Me.tblSettings.Controls.Add(Me.txtTestLog, 0, 7)
        Me.tblSettings.SetColumnSpan(Me.txtTestLog, 3)
        '
        'lblSettingsNote
        '
        Me.lblSettingsNote.Name = "lblSettingsNote"
        Me.lblSettingsNote.AutoSize = False
        Me.lblSettingsNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSettingsNote.ForeColor = System.Drawing.Color.DarkRed
        Me.tblSettings.Controls.Add(Me.lblSettingsNote, 0, 8)
        Me.tblSettings.SetColumnSpan(Me.lblSettingsNote, 3)
        '
        'tabProducts
        '
        Me.tabProducts.Name = "tabProducts"
        Me.tabProducts.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabProducts)
        '
        'tblProducts
        '
        Me.tblProducts.Name = "tblProducts"
        Me.tblProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblProducts.ColumnCount = 2
        Me.tblProducts.RowCount = 12
        Me.tblProducts.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblProducts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblProducts.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblProducts.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tabProducts.Controls.Add(Me.tblProducts)
        '
        'lblProductsTitle
        '
        Me.lblProductsTitle.Name = "lblProductsTitle"
        Me.lblProductsTitle.AutoSize = True
        Me.lblProductsTitle.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblProductsTitle.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblProductsTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblProducts.Controls.Add(Me.lblProductsTitle, 0, 0)
        '
        'lblVersionsTitle
        '
        Me.lblVersionsTitle.Name = "lblVersionsTitle"
        Me.lblVersionsTitle.AutoSize = True
        Me.lblVersionsTitle.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblVersionsTitle.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblVersionsTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblProducts.Controls.Add(Me.lblVersionsTitle, 1, 0)
        '
        'lstProducts
        '
        Me.lstProducts.Name = "lstProducts"
        Me.lstProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstProducts.IntegralHeight = False
        Me.lstProducts.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.lstProducts, 0, 1)
        '
        'lstVersions
        '
        Me.lstVersions.Name = "lstVersions"
        Me.lstVersions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstVersions.IntegralHeight = False
        Me.lstVersions.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.lstVersions, 1, 1)
        '
        'btnDeleteProduct
        '
        Me.btnDeleteProduct.Name = "btnDeleteProduct"
        Me.btnDeleteProduct.AutoSize = True
        Me.btnDeleteProduct.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnDeleteProduct.MinimumSize = New System.Drawing.Size(160, 32)
        Me.btnDeleteProduct.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnDeleteProduct.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblProducts.Controls.Add(Me.btnDeleteProduct, 0, 2)
        '
        'btnDeleteVersion
        '
        Me.btnDeleteVersion.Name = "btnDeleteVersion"
        Me.btnDeleteVersion.AutoSize = True
        Me.btnDeleteVersion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnDeleteVersion.MinimumSize = New System.Drawing.Size(160, 32)
        Me.btnDeleteVersion.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnDeleteVersion.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblProducts.Controls.Add(Me.btnDeleteVersion, 1, 2)
        '
        'lblPid
        '
        Me.lblPid.Name = "lblPid"
        Me.lblPid.AutoSize = True
        Me.lblPid.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPid.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblProducts.Controls.Add(Me.lblPid, 0, 3)
        '
        'lblPname
        '
        Me.lblPname.Name = "lblPname"
        Me.lblPname.AutoSize = True
        Me.lblPname.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPname.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblProducts.Controls.Add(Me.lblPname, 1, 3)
        '
        'txtPid
        '
        Me.txtPid.Name = "txtPid"
        Me.txtPid.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPid.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.txtPid, 0, 4)
        '
        'txtPname
        '
        Me.txtPname.Name = "txtPname"
        Me.txtPname.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPname.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.txtPname, 1, 4)
        '
        'lblPdesc
        '
        Me.lblPdesc.Name = "lblPdesc"
        Me.lblPdesc.AutoSize = True
        Me.lblPdesc.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPdesc.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblProducts.Controls.Add(Me.lblPdesc, 0, 5)
        '
        'lblPprice
        '
        Me.lblPprice.Name = "lblPprice"
        Me.lblPprice.AutoSize = True
        Me.lblPprice.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPprice.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblProducts.Controls.Add(Me.lblPprice, 1, 5)
        '
        'txtPdesc
        '
        Me.txtPdesc.Name = "txtPdesc"
        Me.txtPdesc.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPdesc.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.txtPdesc, 0, 6)
        '
        'txtPprice
        '
        Me.txtPprice.Name = "txtPprice"
        Me.txtPprice.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPprice.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.txtPprice, 1, 6)
        '
        'btnAddProduct
        '
        Me.btnAddProduct.Name = "btnAddProduct"
        Me.btnAddProduct.AutoSize = True
        Me.btnAddProduct.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnAddProduct.MinimumSize = New System.Drawing.Size(200, 32)
        Me.btnAddProduct.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnAddProduct.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblProducts.Controls.Add(Me.btnAddProduct, 0, 7)
        '
        'lblVer
        '
        Me.lblVer.Name = "lblVer"
        Me.lblVer.AutoSize = True
        Me.lblVer.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblVer.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblProducts.Controls.Add(Me.lblVer, 0, 8)
        '
        'lblVerLabel
        '
        Me.lblVerLabel.Name = "lblVerLabel"
        Me.lblVerLabel.AutoSize = True
        Me.lblVerLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblVerLabel.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblProducts.Controls.Add(Me.lblVerLabel, 1, 8)
        '
        'txtVer
        '
        Me.txtVer.Name = "txtVer"
        Me.txtVer.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtVer.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.txtVer, 0, 9)
        '
        'txtVerLabel
        '
        Me.txtVerLabel.Name = "txtVerLabel"
        Me.txtVerLabel.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtVerLabel.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblProducts.Controls.Add(Me.txtVerLabel, 1, 9)
        '
        'btnAddVersion
        '
        Me.btnAddVersion.Name = "btnAddVersion"
        Me.btnAddVersion.AutoSize = True
        Me.btnAddVersion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnAddVersion.MinimumSize = New System.Drawing.Size(200, 32)
        Me.btnAddVersion.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnAddVersion.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblProducts.Controls.Add(Me.btnAddVersion, 0, 10)
        '
        'btnPublishCatalog
        '
        Me.btnPublishCatalog.Name = "btnPublishCatalog"
        Me.btnPublishCatalog.AutoSize = True
        Me.btnPublishCatalog.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnPublishCatalog.MinimumSize = New System.Drawing.Size(220, 32)
        Me.btnPublishCatalog.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnPublishCatalog.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnPublishCatalog.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblProducts.Controls.Add(Me.btnPublishCatalog, 1, 10)
        '
        'lblCatalogHint
        '
        Me.lblCatalogHint.Name = "lblCatalogHint"
        Me.lblCatalogHint.AutoSize = False
        Me.lblCatalogHint.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblCatalogHint.ForeColor = System.Drawing.Color.DimGray
        Me.tblProducts.Controls.Add(Me.lblCatalogHint, 0, 11)
        Me.tblProducts.SetColumnSpan(Me.lblCatalogHint, 2)
        '
        'tabKeys
        '
        Me.tabKeys.Name = "tabKeys"
        Me.tabKeys.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabKeys)
        '
        'tblKeys
        '
        Me.tblKeys.Name = "tblKeys"
        Me.tblKeys.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblKeys.ColumnCount = 4
        Me.tblKeys.RowCount = 6
        Me.tblKeys.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblKeys.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblKeys.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblKeys.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblKeys.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblKeys.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblKeys.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblKeys.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tblKeys.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblKeys.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblKeys.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tabKeys.Controls.Add(Me.tblKeys)
        '
        'lblKeyProduct
        '
        Me.lblKeyProduct.Name = "lblKeyProduct"
        Me.lblKeyProduct.AutoSize = True
        Me.lblKeyProduct.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblKeyProduct.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblKeys.Controls.Add(Me.lblKeyProduct, 0, 0)
        '
        'cmbKeyProduct
        '
        Me.cmbKeyProduct.Name = "cmbKeyProduct"
        Me.cmbKeyProduct.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.cmbKeyProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKeyProduct.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblKeys.Controls.Add(Me.cmbKeyProduct, 1, 0)
        '
        'lblKeyVersion
        '
        Me.lblKeyVersion.Name = "lblKeyVersion"
        Me.lblKeyVersion.AutoSize = True
        Me.lblKeyVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblKeyVersion.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblKeys.Controls.Add(Me.lblKeyVersion, 2, 0)
        '
        'cmbKeyVersion
        '
        Me.cmbKeyVersion.Name = "cmbKeyVersion"
        Me.cmbKeyVersion.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.cmbKeyVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKeyVersion.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblKeys.Controls.Add(Me.cmbKeyVersion, 3, 0)
        '
        'lblKeysHint
        '
        Me.lblKeysHint.Name = "lblKeysHint"
        Me.lblKeysHint.AutoSize = True
        Me.lblKeysHint.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblKeysHint.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblKeys.Controls.Add(Me.lblKeysHint, 0, 1)
        Me.tblKeys.SetColumnSpan(Me.lblKeysHint, 4)
        '
        'txtKeys
        '
        Me.txtKeys.Name = "txtKeys"
        Me.txtKeys.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtKeys.Multiline = True
        Me.txtKeys.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtKeys.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtKeys.WordWrap = False
        Me.txtKeys.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblKeys.Controls.Add(Me.txtKeys, 0, 2)
        Me.tblKeys.SetColumnSpan(Me.txtKeys, 4)
        '
        'lblKeysCount
        '
        Me.lblKeysCount.Name = "lblKeysCount"
        Me.lblKeysCount.AutoSize = True
        Me.lblKeysCount.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblKeysCount.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblKeys.Controls.Add(Me.lblKeysCount, 0, 3)
        Me.tblKeys.SetColumnSpan(Me.lblKeysCount, 2)
        '
        'btnAddKeys
        '
        Me.btnAddKeys.Name = "btnAddKeys"
        Me.btnAddKeys.AutoSize = True
        Me.btnAddKeys.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnAddKeys.MinimumSize = New System.Drawing.Size(220, 32)
        Me.btnAddKeys.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnAddKeys.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnAddKeys.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblKeys.Controls.Add(Me.btnAddKeys, 2, 3)
        Me.tblKeys.SetColumnSpan(Me.btnAddKeys, 2)
        '
        'lblStockTitle
        '
        Me.lblStockTitle.Name = "lblStockTitle"
        Me.lblStockTitle.AutoSize = True
        Me.lblStockTitle.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblStockTitle.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblStockTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblKeys.Controls.Add(Me.lblStockTitle, 0, 4)
        Me.tblKeys.SetColumnSpan(Me.lblStockTitle, 3)
        '
        'btnRefreshStock
        '
        Me.btnRefreshStock.Name = "btnRefreshStock"
        Me.btnRefreshStock.AutoSize = True
        Me.btnRefreshStock.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnRefreshStock.MinimumSize = New System.Drawing.Size(160, 32)
        Me.btnRefreshStock.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnRefreshStock.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnRefreshStock.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.tblKeys.Controls.Add(Me.btnRefreshStock, 3, 4)
        '
        'lvStock
        '
        Me.lvStock.Name = "lvStock"
        Me.lvStock.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvStock.View = System.Windows.Forms.View.Details
        Me.lvStock.FullRowSelect = True
        Me.lvStock.MultiSelect = False
        Me.lvStock.HideSelection = False
        Me.lvStock.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.colStkProduct.Name = "colStkProduct"
        Me.colStkProduct.Text = ""
        Me.colStkProduct.Width = 220
        Me.colStkVersion.Name = "colStkVersion"
        Me.colStkVersion.Text = ""
        Me.colStkVersion.Width = 120
        Me.colStkCount.Name = "colStkCount"
        Me.colStkCount.Text = ""
        Me.colStkCount.Width = 120
        Me.lvStock.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colStkProduct, Me.colStkVersion, Me.colStkCount})
        Me.tblKeys.Controls.Add(Me.lvStock, 0, 5)
        Me.tblKeys.SetColumnSpan(Me.lvStock, 4)
        '
        'tabFiles
        '
        Me.tabFiles.Name = "tabFiles"
        Me.tabFiles.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabFiles)
        '
        'tblFiles
        '
        Me.tblFiles.Name = "tblFiles"
        Me.tblFiles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblFiles.ColumnCount = 5
        Me.tblFiles.RowCount = 7
        Me.tblFiles.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblFiles.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblFiles.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblFiles.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblFiles.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tabFiles.Controls.Add(Me.tblFiles)
        '
        'lblFileProduct
        '
        Me.lblFileProduct.Name = "lblFileProduct"
        Me.lblFileProduct.AutoSize = True
        Me.lblFileProduct.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblFileProduct.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblFiles.Controls.Add(Me.lblFileProduct, 0, 0)
        '
        'cmbFileProduct
        '
        Me.cmbFileProduct.Name = "cmbFileProduct"
        Me.cmbFileProduct.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.cmbFileProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFileProduct.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblFiles.Controls.Add(Me.cmbFileProduct, 1, 0)
        '
        'lblFileVersion
        '
        Me.lblFileVersion.Name = "lblFileVersion"
        Me.lblFileVersion.AutoSize = True
        Me.lblFileVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblFileVersion.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblFiles.Controls.Add(Me.lblFileVersion, 2, 0)
        '
        'cmbFileVersion
        '
        Me.cmbFileVersion.Name = "cmbFileVersion"
        Me.cmbFileVersion.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.cmbFileVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFileVersion.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblFiles.Controls.Add(Me.cmbFileVersion, 3, 0)
        Me.tblFiles.SetColumnSpan(Me.cmbFileVersion, 2)
        '
        'lblFileSrc
        '
        Me.lblFileSrc.Name = "lblFileSrc"
        Me.lblFileSrc.AutoSize = True
        Me.lblFileSrc.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblFileSrc.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblFiles.Controls.Add(Me.lblFileSrc, 0, 1)
        Me.tblFiles.SetColumnSpan(Me.lblFileSrc, 5)
        '
        'txtFileSrc
        '
        Me.txtFileSrc.Name = "txtFileSrc"
        Me.txtFileSrc.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtFileSrc.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblFiles.Controls.Add(Me.txtFileSrc, 0, 2)
        Me.tblFiles.SetColumnSpan(Me.txtFileSrc, 4)
        '
        'btnBrowseSrc
        '
        Me.btnBrowseSrc.Name = "btnBrowseSrc"
        Me.btnBrowseSrc.AutoSize = True
        Me.btnBrowseSrc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnBrowseSrc.MinimumSize = New System.Drawing.Size(120, 32)
        Me.btnBrowseSrc.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnBrowseSrc.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblFiles.Controls.Add(Me.btnBrowseSrc, 4, 2)
        '
        'lblFileOut
        '
        Me.lblFileOut.Name = "lblFileOut"
        Me.lblFileOut.AutoSize = True
        Me.lblFileOut.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblFileOut.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblFiles.Controls.Add(Me.lblFileOut, 0, 3)
        Me.tblFiles.SetColumnSpan(Me.lblFileOut, 5)
        '
        'txtFileOut
        '
        Me.txtFileOut.Name = "txtFileOut"
        Me.txtFileOut.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtFileOut.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblFiles.Controls.Add(Me.txtFileOut, 0, 4)
        Me.tblFiles.SetColumnSpan(Me.txtFileOut, 4)
        '
        'btnBrowseOut
        '
        Me.btnBrowseOut.Name = "btnBrowseOut"
        Me.btnBrowseOut.AutoSize = True
        Me.btnBrowseOut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnBrowseOut.MinimumSize = New System.Drawing.Size(120, 32)
        Me.btnBrowseOut.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnBrowseOut.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblFiles.Controls.Add(Me.btnBrowseOut, 4, 4)
        '
        'btnPack
        '
        Me.btnPack.Name = "btnPack"
        Me.btnPack.AutoSize = True
        Me.btnPack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnPack.MinimumSize = New System.Drawing.Size(240, 32)
        Me.btnPack.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnPack.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnPack.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPack.Margin = New System.Windows.Forms.Padding(3, 12, 3, 3)
        Me.tblFiles.Controls.Add(Me.btnPack, 0, 5)
        Me.tblFiles.SetColumnSpan(Me.btnPack, 3)
        '
        'lblFilesNote
        '
        Me.lblFilesNote.Name = "lblFilesNote"
        Me.lblFilesNote.AutoSize = False
        Me.lblFilesNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblFilesNote.ForeColor = System.Drawing.Color.DimGray
        Me.tblFiles.Controls.Add(Me.lblFilesNote, 0, 6)
        Me.tblFiles.SetColumnSpan(Me.lblFilesNote, 5)
        '
        'tabOrders
        '
        Me.tabOrders.Name = "tabOrders"
        Me.tabOrders.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabOrders)
        '
        'tblOrders
        '
        Me.tblOrders.Name = "tblOrders"
        Me.tblOrders.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblOrders.ColumnCount = 2
        Me.tblOrders.RowCount = 4
        Me.tblOrders.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblOrders.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblOrders.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblOrders.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblOrders.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64.0!))
        Me.tblOrders.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblOrders.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tabOrders.Controls.Add(Me.tblOrders)
        '
        'lblOrderCode
        '
        Me.lblOrderCode.Name = "lblOrderCode"
        Me.lblOrderCode.AutoSize = True
        Me.lblOrderCode.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblOrderCode.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblOrderCode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblOrders.Controls.Add(Me.lblOrderCode, 0, 0)
        Me.tblOrders.SetColumnSpan(Me.lblOrderCode, 2)
        '
        'txtOrderCode
        '
        Me.txtOrderCode.Name = "txtOrderCode"
        Me.txtOrderCode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtOrderCode.Multiline = True
        Me.txtOrderCode.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtOrderCode.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtOrderCode.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblOrders.Controls.Add(Me.txtOrderCode, 0, 1)
        '
        'btnImportOrder
        '
        Me.btnImportOrder.Name = "btnImportOrder"
        Me.btnImportOrder.AutoSize = True
        Me.btnImportOrder.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnImportOrder.MinimumSize = New System.Drawing.Size(130, 32)
        Me.btnImportOrder.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnImportOrder.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnImportOrder.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnImportOrder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblOrders.Controls.Add(Me.btnImportOrder, 1, 1)
        '
        'flowOrderButtons
        '
        Me.flowOrderButtons.Name = "flowOrderButtons"
        Me.flowOrderButtons.AutoSize = True
        Me.flowOrderButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowOrderButtons.WrapContents = False
        Me.flowOrderButtons.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowOrderButtons.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.tblOrders.Controls.Add(Me.flowOrderButtons, 0, 2)
        Me.tblOrders.SetColumnSpan(Me.flowOrderButtons, 2)
        '
        'btnApprove
        '
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.AutoSize = True
        Me.btnApprove.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnApprove.MinimumSize = New System.Drawing.Size(190, 32)
        Me.btnApprove.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnApprove.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnApprove.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.flowOrderButtons.Controls.Add(Me.btnApprove)
        '
        'btnReject
        '
        Me.btnReject.Name = "btnReject"
        Me.btnReject.AutoSize = True
        Me.btnReject.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnReject.MinimumSize = New System.Drawing.Size(100, 32)
        Me.btnReject.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnReject.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowOrderButtons.Controls.Add(Me.btnReject)
        '
        'btnCopyDelivery
        '
        Me.btnCopyDelivery.Name = "btnCopyDelivery"
        Me.btnCopyDelivery.AutoSize = True
        Me.btnCopyDelivery.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCopyDelivery.MinimumSize = New System.Drawing.Size(170, 32)
        Me.btnCopyDelivery.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnCopyDelivery.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowOrderButtons.Controls.Add(Me.btnCopyDelivery)
        '
        'lblOrderFilter
        '
        Me.lblOrderFilter.Name = "lblOrderFilter"
        Me.lblOrderFilter.AutoSize = True
        Me.lblOrderFilter.Margin = New System.Windows.Forms.Padding(20, 10, 3, 3)
        Me.flowOrderButtons.Controls.Add(Me.lblOrderFilter)
        '
        'cmbOrderFilter
        '
        Me.cmbOrderFilter.Name = "cmbOrderFilter"
        Me.cmbOrderFilter.Width = 140
        Me.cmbOrderFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbOrderFilter.Margin = New System.Windows.Forms.Padding(3, 7, 3, 3)
        Me.flowOrderButtons.Controls.Add(Me.cmbOrderFilter)
        '
        'lvOrders
        '
        Me.lvOrders.Name = "lvOrders"
        Me.lvOrders.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvOrders.View = System.Windows.Forms.View.Details
        Me.lvOrders.FullRowSelect = True
        Me.lvOrders.MultiSelect = False
        Me.lvOrders.HideSelection = False
        Me.lvOrders.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.colOrdId.Name = "colOrdId"
        Me.colOrdId.Text = ""
        Me.colOrdId.Width = 80
        Me.colOrdProduct.Name = "colOrdProduct"
        Me.colOrdProduct.Text = ""
        Me.colOrdProduct.Width = 110
        Me.colOrdVersion.Name = "colOrdVersion"
        Me.colOrdVersion.Text = ""
        Me.colOrdVersion.Width = 80
        Me.colOrdContact.Name = "colOrdContact"
        Me.colOrdContact.Text = ""
        Me.colOrdContact.Width = 170
        Me.colOrdPayRef.Name = "colOrdPayRef"
        Me.colOrdPayRef.Text = ""
        Me.colOrdPayRef.Width = 190
        Me.colOrdStatus.Name = "colOrdStatus"
        Me.colOrdStatus.Text = ""
        Me.colOrdStatus.Width = 100
        Me.colOrdDate.Name = "colOrdDate"
        Me.colOrdDate.Text = ""
        Me.colOrdDate.Width = 140
        Me.lvOrders.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colOrdId, Me.colOrdProduct, Me.colOrdVersion, Me.colOrdContact, Me.colOrdPayRef, Me.colOrdStatus, Me.colOrdDate})
        Me.tblOrders.Controls.Add(Me.lvOrders, 0, 3)
        Me.tblOrders.SetColumnSpan(Me.lvOrders, 2)
        '
        'tabPublish
        '
        Me.tabPublish.Name = "tabPublish"
        Me.tabPublish.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabPublish)
        '
        'tblPublish
        '
        Me.tblPublish.Name = "tblPublish"
        Me.tblPublish.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblPublish.ColumnCount = 2
        Me.tblPublish.RowCount = 8
        Me.tblPublish.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblPublish.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblPublish.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblPublish.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.tabPublish.Controls.Add(Me.tblPublish)
        '
        'lblBuildDir
        '
        Me.lblBuildDir.Name = "lblBuildDir"
        Me.lblBuildDir.AutoSize = True
        Me.lblBuildDir.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBuildDir.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblPublish.Controls.Add(Me.lblBuildDir, 0, 0)
        Me.tblPublish.SetColumnSpan(Me.lblBuildDir, 2)
        '
        'txtBuildDir
        '
        Me.txtBuildDir.Name = "txtBuildDir"
        Me.txtBuildDir.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtBuildDir.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblPublish.Controls.Add(Me.txtBuildDir, 0, 1)
        '
        'btnBrowseBuild
        '
        Me.btnBrowseBuild.Name = "btnBrowseBuild"
        Me.btnBrowseBuild.AutoSize = True
        Me.btnBrowseBuild.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnBrowseBuild.MinimumSize = New System.Drawing.Size(120, 32)
        Me.btnBrowseBuild.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnBrowseBuild.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblPublish.Controls.Add(Me.btnBrowseBuild, 1, 1)
        '
        'lblNewVersion
        '
        Me.lblNewVersion.Name = "lblNewVersion"
        Me.lblNewVersion.AutoSize = True
        Me.lblNewVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblNewVersion.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblPublish.Controls.Add(Me.lblNewVersion, 0, 2)
        Me.tblPublish.SetColumnSpan(Me.lblNewVersion, 2)
        '
        'txtNewVersion
        '
        Me.txtNewVersion.Name = "txtNewVersion"
        Me.txtNewVersion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.txtNewVersion.Width = 160
        Me.txtNewVersion.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblPublish.Controls.Add(Me.txtNewVersion, 0, 3)
        Me.tblPublish.SetColumnSpan(Me.txtNewVersion, 2)
        '
        'lblNotes
        '
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.AutoSize = True
        Me.lblNotes.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblNotes.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblPublish.Controls.Add(Me.lblNotes, 0, 4)
        Me.tblPublish.SetColumnSpan(Me.lblNotes, 2)
        '
        'txtNotes
        '
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNotes.Multiline = True
        Me.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNotes.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblPublish.Controls.Add(Me.txtNotes, 0, 5)
        Me.tblPublish.SetColumnSpan(Me.txtNotes, 2)
        '
        'btnPublish
        '
        Me.btnPublish.Name = "btnPublish"
        Me.btnPublish.AutoSize = True
        Me.btnPublish.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnPublish.MinimumSize = New System.Drawing.Size(260, 32)
        Me.btnPublish.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnPublish.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnPublish.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPublish.Margin = New System.Windows.Forms.Padding(3, 10, 3, 3)
        Me.tblPublish.Controls.Add(Me.btnPublish, 0, 6)
        Me.tblPublish.SetColumnSpan(Me.btnPublish, 2)
        '
        'lblPublishNote
        '
        Me.lblPublishNote.Name = "lblPublishNote"
        Me.lblPublishNote.AutoSize = False
        Me.lblPublishNote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPublishNote.ForeColor = System.Drawing.Color.DimGray
        Me.tblPublish.Controls.Add(Me.lblPublishNote, 0, 7)
        Me.tblPublish.SetColumnSpan(Me.lblPublishNote, 2)
        '
        'MainForm
        '
        Me.Name = "MainForm"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ClientSize = New System.Drawing.Size(940, 700)
        Me.MinimumSize = New System.Drawing.Size(840, 660)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tabs As System.Windows.Forms.TabControl
    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents tip As System.Windows.Forms.ToolTip
    Friend WithEvents lblLanguage As System.Windows.Forms.Label
    Friend WithEvents cmbLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents lblSetup As System.Windows.Forms.Label
    Friend WithEvents tabGuide As System.Windows.Forms.TabPage
    Friend WithEvents txtGuide As System.Windows.Forms.TextBox
    Friend WithEvents tabSettings As System.Windows.Forms.TabPage
    Friend WithEvents tblSettings As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblPrivateGist As System.Windows.Forms.Label
    Friend WithEvents txtPrivateGist As System.Windows.Forms.TextBox
    Friend WithEvents lblPublicGist As System.Windows.Forms.Label
    Friend WithEvents txtPublicGist As System.Windows.Forms.TextBox
    Friend WithEvents lblToken As System.Windows.Forms.Label
    Friend WithEvents txtToken As System.Windows.Forms.TextBox
    Friend WithEvents lblMaster As System.Windows.Forms.Label
    Friend WithEvents txtMaster As System.Windows.Forms.TextBox
    Friend WithEvents lblSignPriv As System.Windows.Forms.Label
    Friend WithEvents txtSignPriv As System.Windows.Forms.TextBox
    Friend WithEvents lblSignPub As System.Windows.Forms.Label
    Friend WithEvents txtSignPub As System.Windows.Forms.TextBox
    Friend WithEvents flowMaster As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnGenMaster As System.Windows.Forms.Button
    Friend WithEvents btnCopyMaster As System.Windows.Forms.Button
    Friend WithEvents flowSign As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnGenSign As System.Windows.Forms.Button
    Friend WithEvents flowSignPub As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnCopyPub As System.Windows.Forms.Button
    Friend WithEvents flowSettingsButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnSaveSettings As System.Windows.Forms.Button
    Friend WithEvents btnTest As System.Windows.Forms.Button
    Friend WithEvents btnBackup As System.Windows.Forms.Button
    Friend WithEvents chkShowSecrets As System.Windows.Forms.CheckBox
    Friend WithEvents txtTestLog As System.Windows.Forms.TextBox
    Friend WithEvents lblSettingsNote As System.Windows.Forms.Label
    Friend WithEvents tabProducts As System.Windows.Forms.TabPage
    Friend WithEvents tblProducts As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblProductsTitle As System.Windows.Forms.Label
    Friend WithEvents lblVersionsTitle As System.Windows.Forms.Label
    Friend WithEvents lstProducts As System.Windows.Forms.ListBox
    Friend WithEvents lstVersions As System.Windows.Forms.ListBox
    Friend WithEvents btnDeleteProduct As System.Windows.Forms.Button
    Friend WithEvents btnDeleteVersion As System.Windows.Forms.Button
    Friend WithEvents lblPid As System.Windows.Forms.Label
    Friend WithEvents lblPname As System.Windows.Forms.Label
    Friend WithEvents txtPid As System.Windows.Forms.TextBox
    Friend WithEvents txtPname As System.Windows.Forms.TextBox
    Friend WithEvents lblPdesc As System.Windows.Forms.Label
    Friend WithEvents lblPprice As System.Windows.Forms.Label
    Friend WithEvents txtPdesc As System.Windows.Forms.TextBox
    Friend WithEvents txtPprice As System.Windows.Forms.TextBox
    Friend WithEvents btnAddProduct As System.Windows.Forms.Button
    Friend WithEvents lblVer As System.Windows.Forms.Label
    Friend WithEvents lblVerLabel As System.Windows.Forms.Label
    Friend WithEvents txtVer As System.Windows.Forms.TextBox
    Friend WithEvents txtVerLabel As System.Windows.Forms.TextBox
    Friend WithEvents btnAddVersion As System.Windows.Forms.Button
    Friend WithEvents btnPublishCatalog As System.Windows.Forms.Button
    Friend WithEvents lblCatalogHint As System.Windows.Forms.Label
    Friend WithEvents tabKeys As System.Windows.Forms.TabPage
    Friend WithEvents tblKeys As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblKeyProduct As System.Windows.Forms.Label
    Friend WithEvents cmbKeyProduct As System.Windows.Forms.ComboBox
    Friend WithEvents lblKeyVersion As System.Windows.Forms.Label
    Friend WithEvents cmbKeyVersion As System.Windows.Forms.ComboBox
    Friend WithEvents lblKeysHint As System.Windows.Forms.Label
    Friend WithEvents txtKeys As System.Windows.Forms.TextBox
    Friend WithEvents lblKeysCount As System.Windows.Forms.Label
    Friend WithEvents btnAddKeys As System.Windows.Forms.Button
    Friend WithEvents lblStockTitle As System.Windows.Forms.Label
    Friend WithEvents btnRefreshStock As System.Windows.Forms.Button
    Friend WithEvents lvStock As System.Windows.Forms.ListView
    Friend colStkProduct As System.Windows.Forms.ColumnHeader
    Friend colStkVersion As System.Windows.Forms.ColumnHeader
    Friend colStkCount As System.Windows.Forms.ColumnHeader
    Friend WithEvents tabFiles As System.Windows.Forms.TabPage
    Friend WithEvents tblFiles As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblFileProduct As System.Windows.Forms.Label
    Friend WithEvents cmbFileProduct As System.Windows.Forms.ComboBox
    Friend WithEvents lblFileVersion As System.Windows.Forms.Label
    Friend WithEvents cmbFileVersion As System.Windows.Forms.ComboBox
    Friend WithEvents lblFileSrc As System.Windows.Forms.Label
    Friend WithEvents txtFileSrc As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowseSrc As System.Windows.Forms.Button
    Friend WithEvents lblFileOut As System.Windows.Forms.Label
    Friend WithEvents txtFileOut As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowseOut As System.Windows.Forms.Button
    Friend WithEvents btnPack As System.Windows.Forms.Button
    Friend WithEvents lblFilesNote As System.Windows.Forms.Label
    Friend WithEvents tabOrders As System.Windows.Forms.TabPage
    Friend WithEvents tblOrders As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblOrderCode As System.Windows.Forms.Label
    Friend WithEvents txtOrderCode As System.Windows.Forms.TextBox
    Friend WithEvents btnImportOrder As System.Windows.Forms.Button
    Friend WithEvents flowOrderButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnApprove As System.Windows.Forms.Button
    Friend WithEvents btnReject As System.Windows.Forms.Button
    Friend WithEvents btnCopyDelivery As System.Windows.Forms.Button
    Friend WithEvents lblOrderFilter As System.Windows.Forms.Label
    Friend WithEvents cmbOrderFilter As System.Windows.Forms.ComboBox
    Friend WithEvents lvOrders As System.Windows.Forms.ListView
    Friend colOrdId As System.Windows.Forms.ColumnHeader
    Friend colOrdProduct As System.Windows.Forms.ColumnHeader
    Friend colOrdVersion As System.Windows.Forms.ColumnHeader
    Friend colOrdContact As System.Windows.Forms.ColumnHeader
    Friend colOrdPayRef As System.Windows.Forms.ColumnHeader
    Friend colOrdStatus As System.Windows.Forms.ColumnHeader
    Friend colOrdDate As System.Windows.Forms.ColumnHeader
    Friend WithEvents tabPublish As System.Windows.Forms.TabPage
    Friend WithEvents tblPublish As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblBuildDir As System.Windows.Forms.Label
    Friend WithEvents txtBuildDir As System.Windows.Forms.TextBox
    Friend WithEvents btnBrowseBuild As System.Windows.Forms.Button
    Friend WithEvents lblNewVersion As System.Windows.Forms.Label
    Friend WithEvents txtNewVersion As System.Windows.Forms.TextBox
    Friend WithEvents lblNotes As System.Windows.Forms.Label
    Friend WithEvents txtNotes As System.Windows.Forms.TextBox
    Friend WithEvents btnPublish As System.Windows.Forms.Button
    Friend WithEvents lblPublishNote As System.Windows.Forms.Label

End Class
