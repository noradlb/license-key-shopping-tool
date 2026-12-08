Option Strict On

Imports System.Windows.Forms
Imports KeyShopByMONSTERMC.Core

''' <summary>
''' يطبّق اللغة الحالية على أي نافذة: يضع t_اسم على النص، وtip_اسم على التلميح،
''' ويعكس الاتجاه (RTL) للعربية. ملف مشترك بين Admin وClient.
''' </summary>
Public Module UiLoc

    Public Sub Apply(form As Form, tip As ToolTip)
        Dim rtl As Boolean = Loc.IsRtl
        form.RightToLeft = If(rtl, RightToLeft.Yes, RightToLeft.No)
        form.RightToLeftLayout = rtl
        SetText(form, "t_" & form.Name)
        Walk(form.Controls, tip, rtl)
    End Sub

    Private Sub SetText(c As Control, key As String)
        Dim s As String = Loc.T(key)
        If s <> key Then c.Text = s
    End Sub

    Private Sub Walk(items As Control.ControlCollection, tip As ToolTip, rtl As Boolean)
        For Each c As Control In items
            If c.Name.Length > 0 Then
                SetText(c, "t_" & c.Name)
                Dim k As String = "tip_" & c.Name
                Dim tt As String = Loc.T(k)
                If tip IsNot Nothing AndAlso tt <> k Then tip.SetToolTip(c, tt)
            End If

            Dim tb As TextBox = TryCast(c, TextBox)
            If tb IsNot Nothing AndAlso Not tb.Multiline Then
                ' الحقول القصيرة (مفاتيح، روابط، أرقام) تبقى من اليسار لليمين
                tb.RightToLeft = RightToLeft.No
            End If
            Dim lv As ListView = TryCast(c, ListView)
            If lv IsNot Nothing Then
                lv.RightToLeftLayout = rtl
                For Each col As ColumnHeader In lv.Columns
                    Dim s As String = Loc.T("t_" & col.Name)
                    If s <> "t_" & col.Name Then col.Text = s
                Next
            End If
            If c.HasChildren Then Walk(c.Controls, tip, rtl)
        Next
    End Sub

End Module
