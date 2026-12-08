Option Strict On

Imports System.Windows.Forms
Imports KeyShopByMONSTERMC.Core

' المنطق فقط. تصميم النافذة في BuyForm.Designer.vb
Public Class BuyForm

    Private ReadOnly _selected As String
    Private ReadOnly _payText As String

    Public ReadOnly Property Contact As String
        Get
            Return txtContact.Text.Trim()
        End Get
    End Property

    Public ReadOnly Property PayRef As String
        Get
            Return txtPayRef.Text.Trim()
        End Get
    End Property

    Public Sub New(selectedText As String, payText As String, lastContact As String)
        InitializeComponent()
        _selected = selectedText
        _payText = payText
        txtContact.Text = lastContact
    End Sub

    Private Sub BuyForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        UiLoc.Apply(Me, tip)
        lblSelected.Text = _selected
        txtPayInfo.Text = _payText
    End Sub

    Private Sub BuyForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If DialogResult <> DialogResult.OK Then Return
        If Contact.Length = 0 OrElse PayRef.Length = 0 Then
            MessageBox.Show(Loc.T("m_fields_required"), Loc.T("m_title_error"), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            e.Cancel = True
            If Contact.Length = 0 Then txtContact.Focus() Else txtPayRef.Focus()
        End If
    End Sub
End Class
