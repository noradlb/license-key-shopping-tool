<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BuyForm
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
        Me.tip = New System.Windows.Forms.ToolTip(Me.components)
        Me.tblBuy = New System.Windows.Forms.TableLayoutPanel()
        Me.lblSelected = New System.Windows.Forms.Label()
        Me.lblPayTitle = New System.Windows.Forms.Label()
        Me.txtPayInfo = New System.Windows.Forms.TextBox()
        Me.lblContact = New System.Windows.Forms.Label()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.lblPayRef = New System.Windows.Forms.Label()
        Me.txtPayRef = New System.Windows.Forms.TextBox()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.flowBuyButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'tip
        '
        Me.tip.AutoPopDelay = 20000
        Me.tip.InitialDelay = 400
        '
        'tblBuy
        '
        Me.tblBuy.Name = "tblBuy"
        Me.tblBuy.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tblBuy.ColumnCount = 1
        Me.tblBuy.RowCount = 9
        Me.tblBuy.Padding = New System.Windows.Forms.Padding(14, 14, 14, 14)
        Me.tblBuy.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48.0!))
        Me.tblBuy.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize))
        Me.Controls.Add(Me.tblBuy)
        '
        'lblSelected
        '
        Me.lblSelected.Name = "lblSelected"
        Me.lblSelected.AutoSize = True
        Me.lblSelected.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblSelected.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSelected.Margin = New System.Windows.Forms.Padding(3, 3, 3, 8)
        Me.tblBuy.Controls.Add(Me.lblSelected, 0, 0)
        '
        'lblPayTitle
        '
        Me.lblPayTitle.Name = "lblPayTitle"
        Me.lblPayTitle.AutoSize = True
        Me.lblPayTitle.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPayTitle.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblBuy.Controls.Add(Me.lblPayTitle, 0, 1)
        '
        'txtPayInfo
        '
        Me.txtPayInfo.Name = "txtPayInfo"
        Me.txtPayInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPayInfo.Multiline = True
        Me.txtPayInfo.ReadOnly = True
        Me.txtPayInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtPayInfo.BackColor = System.Drawing.Color.LightYellow
        Me.txtPayInfo.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblBuy.Controls.Add(Me.txtPayInfo, 0, 2)
        '
        'lblContact
        '
        Me.lblContact.Name = "lblContact"
        Me.lblContact.AutoSize = True
        Me.lblContact.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblContact.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblBuy.Controls.Add(Me.lblContact, 0, 3)
        '
        'txtContact
        '
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtContact.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblBuy.Controls.Add(Me.txtContact, 0, 4)
        '
        'lblPayRef
        '
        Me.lblPayRef.Name = "lblPayRef"
        Me.lblPayRef.AutoSize = True
        Me.lblPayRef.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPayRef.Margin = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.tblBuy.Controls.Add(Me.lblPayRef, 0, 5)
        '
        'txtPayRef
        '
        Me.txtPayRef.Name = "txtPayRef"
        Me.txtPayRef.Anchor = System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.txtPayRef.Margin = New System.Windows.Forms.Padding(3, 3, 3, 3)
        Me.tblBuy.Controls.Add(Me.txtPayRef, 0, 6)
        '
        'lblHint
        '
        Me.lblHint.Name = "lblHint"
        Me.lblHint.AutoSize = False
        Me.lblHint.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHint.ForeColor = System.Drawing.Color.DimGray
        Me.tblBuy.Controls.Add(Me.lblHint, 0, 7)
        '
        'flowBuyButtons
        '
        Me.flowBuyButtons.Name = "flowBuyButtons"
        Me.flowBuyButtons.AutoSize = True
        Me.flowBuyButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flowBuyButtons.WrapContents = False
        Me.flowBuyButtons.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.flowBuyButtons.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.tblBuy.Controls.Add(Me.flowBuyButtons, 0, 8)
        '
        'btnOk
        '
        Me.btnOk.Name = "btnOk"
        Me.btnOk.AutoSize = True
        Me.btnOk.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnOk.MinimumSize = New System.Drawing.Size(170, 32)
        Me.btnOk.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnOk.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnOk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.flowBuyButtons.Controls.Add(Me.btnOk)
        '
        'btnCancel
        '
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.AutoSize = True
        Me.btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnCancel.MinimumSize = New System.Drawing.Size(110, 32)
        Me.btnCancel.Padding = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.flowBuyButtons.Controls.Add(Me.btnCancel)
        '
        'BuyForm
        '
        Me.Name = "BuyForm"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ClientSize = New System.Drawing.Size(540, 500)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.AcceptButton = Me.btnOk
        Me.CancelButton = Me.btnCancel
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tip As System.Windows.Forms.ToolTip
    Friend WithEvents tblBuy As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblSelected As System.Windows.Forms.Label
    Friend WithEvents lblPayTitle As System.Windows.Forms.Label
    Friend WithEvents txtPayInfo As System.Windows.Forms.TextBox
    Friend WithEvents lblContact As System.Windows.Forms.Label
    Friend WithEvents txtContact As System.Windows.Forms.TextBox
    Friend WithEvents lblPayRef As System.Windows.Forms.Label
    Friend WithEvents txtPayRef As System.Windows.Forms.TextBox
    Friend WithEvents lblHint As System.Windows.Forms.Label
    Friend WithEvents flowBuyButtons As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnOk As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button

End Class
