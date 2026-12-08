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
        Me.tmrPoll = New System.Windows.Forms.Timer(Me.components)
        Me.tabShop = New System.Windows.Forms.TabPage()
        Me.tblShop = New System.Windows.Forms.TableLayoutPanel()
        Me.lblPayInfo = New System.Windows.Forms.Label()
        Me.lblProducts = New System.Windows.Forms.Label()
        Me.lvProducts = New System.Windows.Forms.ListView()
        Me.colPName = New System.Windows.Forms.ColumnHeader()
        Me.colPVersion = New System.Windows.Forms.ColumnHeader()
        Me.colPDesc = New System.Windows.Forms.ColumnHeader()
        Me.colPPrice = New System.Windows.Forms.ColumnHeader()
        Me.btnBuy = New System.Windows.Forms.Button()
        Me.lblOrders = New System.Windows.Forms.Label()
        Me.lvOrders = New System.Windows.Forms.ListView()
        Me.colOName = New System.Windows.Forms.ColumnHeader()
        Me.colOVersion = New System.Windows.Forms.ColumnHeader()
        Me.colOStatus = New System.Windows.Forms.ColumnHeader()
        Me.flowOrderButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnCopyCode = New System.Windows.Forms.Button()
        Me.btnUnpack = New System.Windows.Forms.Button()
        Me.lblKey = New System.Windows.Forms.Label()
        Me.txtKey = New System.Windows.Forms.TextBox()
        Me.btnCopy = New System.Windows.Forms.Button()
        Me.tabHelp = New System.Windows.Forms.TabPage()
        Me.txtHelp = New System.Windows.Forms.TextBox()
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
        'tmrPoll
        '
        Me.tmrPoll.Interval = 30000
        '
        'tabShop
        '
        Me.tabShop.Name = "tabShop"
        Me.tabShop.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabShop)
        '
        'tblShop
        '
        Me.tblShop.Name = "tblShop"
        Me.tblShop.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblShop.ColumnCount = 2
        Me.tblShop.RowCount = 9
        Me.tblShop.Padding = New System.Windows.Forms.Padding(12, 12, 12, 12)
        Me.tblShop.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblShop.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58.0!))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblShop.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tabShop.Controls.Add(Me.tblShop)
        '
        'lblPayInfo
        '
        Me.lblPayInfo.Name = "lblPayInfo"
        Me.lblPayInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPayInfo.AutoSize = False
        Me.lblPayInfo.BackColor = System.Drawing.Color.LightYellow
        Me.lblPayInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblPayInfo.Padding = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.lblPayInfo.Margin = New System.Windows.Forms.Padding(3, 3, 3, 8)
        Me.tblShop.Controls.Add(Me.lblPayInfo, 0, 0)
        Me.tblShop.SetColumnSpan(Me.lblPayInfo, 2)
        '
        'lblProducts
        '
        Me.lblProducts.Name = "lblProducts"
        Me.lblProducts.AutoSize = True
        Me.lblProducts.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblProducts.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblProducts.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblShop.Controls.Add(Me.lblProducts, 0, 1)
        Me.tblShop.SetColumnSpan(Me.lblProducts, 2)
        '
        'lvProducts
        '
        Me.lvProducts.Name = "lvProducts"
        Me.lvProducts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvProducts.View = System.Windows.Forms.View.Details
        Me.lvProducts.FullRowSelect = True
        Me.lvProducts.MultiSelect = False
        Me.lvProducts.HideSelection = False
        Me.lvProducts.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.colPName.Name = "colPName"
        Me.colPName.Text = ""
        Me.colPName.Width = 240
        Me.colPVersion.Name = "colPVersion"
        Me.colPVersion.Text = ""
        Me.colPVersion.Width = 90
        Me.colPDesc.Name = "colPDesc"
        Me.colPDesc.Text = ""
        Me.colPDesc.Width = 330
        Me.colPPrice.Name = "colPPrice"
        Me.colPPrice.Text = ""
        Me.colPPrice.Width = 110
        Me.lvProducts.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colPName, Me.colPVersion, Me.colPDesc, Me.colPPrice})
        Me.tblShop.Controls.Add(Me.lvProducts, 0, 2)
        Me.tblShop.SetColumnSpan(Me.lvProducts, 2)
        '
        'btnBuy
        '
        Me.btnBuy.Name = "btnBuy"
        Me.btnBuy.AutoSize = True
        Me.btnBuy.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnBuy.MinimumSize = New System.Drawing.Size(220, 32)
        Me.btnBuy.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnBuy.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnBuy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblShop.Controls.Add(Me.btnBuy, 0, 3)
        Me.tblShop.SetColumnSpan(Me.btnBuy, 2)
        '
        'lblOrders
        '
        Me.lblOrders.Name = "lblOrders"
        Me.lblOrders.AutoSize = True
        Me.lblOrders.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblOrders.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblOrders.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblShop.Controls.Add(Me.lblOrders, 0, 4)
        Me.tblShop.SetColumnSpan(Me.lblOrders, 2)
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
        Me.colOName.Name = "colOName"
        Me.colOName.Text = ""
        Me.colOName.Width = 280
        Me.colOVersion.Name = "colOVersion"
        Me.colOVersion.Text = ""
        Me.colOVersion.Width = 100
        Me.colOStatus.Name = "colOStatus"
        Me.colOStatus.Text = ""
        Me.colOStatus.Width = 240
        Me.lvOrders.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colOName, Me.colOVersion, Me.colOStatus})
        Me.tblShop.Controls.Add(Me.lvOrders, 0, 5)
        Me.tblShop.SetColumnSpan(Me.lvOrders, 2)
        '
        'flowOrderButtons
        '
        Me.flowOrderButtons.Name = "flowOrderButtons"
        Me.flowOrderButtons.AutoSize = True
        Me.flowOrderButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowOrderButtons.WrapContents = False
        Me.flowOrderButtons.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowOrderButtons.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.tblShop.Controls.Add(Me.flowOrderButtons, 0, 6)
        Me.tblShop.SetColumnSpan(Me.flowOrderButtons, 2)
        '
        'btnRefresh
        '
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.AutoSize = True
        Me.btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnRefresh.MinimumSize = New System.Drawing.Size(190, 32)
        Me.btnRefresh.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowOrderButtons.Controls.Add(Me.btnRefresh)
        '
        'btnCopyCode
        '
        Me.btnCopyCode.Name = "btnCopyCode"
        Me.btnCopyCode.AutoSize = True
        Me.btnCopyCode.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCopyCode.MinimumSize = New System.Drawing.Size(170, 32)
        Me.btnCopyCode.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnCopyCode.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowOrderButtons.Controls.Add(Me.btnCopyCode)
        '
        'btnUnpack
        '
        Me.btnUnpack.Name = "btnUnpack"
        Me.btnUnpack.AutoSize = True
        Me.btnUnpack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnUnpack.MinimumSize = New System.Drawing.Size(190, 32)
        Me.btnUnpack.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnUnpack.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.flowOrderButtons.Controls.Add(Me.btnUnpack)
        '
        'lblKey
        '
        Me.lblKey.Name = "lblKey"
        Me.lblKey.AutoSize = True
        Me.lblKey.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblKey.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.lblKey.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.tblShop.Controls.Add(Me.lblKey, 0, 7)
        Me.tblShop.SetColumnSpan(Me.lblKey, 2)
        '
        'txtKey
        '
        Me.txtKey.Name = "txtKey"
        Me.txtKey.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtKey.ReadOnly = True
        Me.txtKey.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.txtKey.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblShop.Controls.Add(Me.txtKey, 0, 8)
        '
        'btnCopy
        '
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.AutoSize = True
        Me.btnCopy.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCopy.MinimumSize = New System.Drawing.Size(150, 32)
        Me.btnCopy.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnCopy.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.tblShop.Controls.Add(Me.btnCopy, 1, 8)
        '
        'tabHelp
        '
        Me.tabHelp.Name = "tabHelp"
        Me.tabHelp.UseVisualStyleBackColor = True
        Me.tabs.TabPages.Add(Me.tabHelp)
        '
        'txtHelp
        '
        Me.txtHelp.Name = "txtHelp"
        Me.txtHelp.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHelp.Multiline = True
        Me.txtHelp.ReadOnly = True
        Me.txtHelp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtHelp.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHelp.BackColor = System.Drawing.Color.White
        Me.tabHelp.Controls.Add(Me.txtHelp)
        '
        'MainForm
        '
        Me.Name = "MainForm"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ClientSize = New System.Drawing.Size(880, 700)
        Me.MinimumSize = New System.Drawing.Size(760, 640)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tabs As System.Windows.Forms.TabControl
    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents tip As System.Windows.Forms.ToolTip
    Friend WithEvents lblLanguage As System.Windows.Forms.Label
    Friend WithEvents cmbLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents tmrPoll As System.Windows.Forms.Timer
    Friend WithEvents tabShop As System.Windows.Forms.TabPage
    Friend WithEvents tblShop As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblPayInfo As System.Windows.Forms.Label
    Friend WithEvents lblProducts As System.Windows.Forms.Label
    Friend WithEvents lvProducts As System.Windows.Forms.ListView
    Friend colPName As System.Windows.Forms.ColumnHeader
    Friend colPVersion As System.Windows.Forms.ColumnHeader
    Friend colPDesc As System.Windows.Forms.ColumnHeader
    Friend colPPrice As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnBuy As System.Windows.Forms.Button
    Friend WithEvents lblOrders As System.Windows.Forms.Label
    Friend WithEvents lvOrders As System.Windows.Forms.ListView
    Friend colOName As System.Windows.Forms.ColumnHeader
    Friend colOVersion As System.Windows.Forms.ColumnHeader
    Friend colOStatus As System.Windows.Forms.ColumnHeader
    Friend WithEvents flowOrderButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnCopyCode As System.Windows.Forms.Button
    Friend WithEvents btnUnpack As System.Windows.Forms.Button
    Friend WithEvents lblKey As System.Windows.Forms.Label
    Friend WithEvents txtKey As System.Windows.Forms.TextBox
    Friend WithEvents btnCopy As System.Windows.Forms.Button
    Friend WithEvents tabHelp As System.Windows.Forms.TabPage
    Friend WithEvents txtHelp As System.Windows.Forms.TextBox

End Class
