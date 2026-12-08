Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports KeyShopByMONSTERMC.Core

''' <summary>إعدادات العميل من config.json بجوار البرنامج. لا تحتوي أي سر (المفتاح العام ليس سراً).</summary>
Public Class AppConfig
    Public Property PublicGist As String = ""
    Public Property PublicKey As String = ""
    Public Property PaymentInfo As String = ""
    Public Property PaymentInfoAr As String = ""

    Public Shared Function Load() As AppConfig
        Dim p As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json")
        If Not File.Exists(p) Then Throw New FileNotFoundException(Loc.T("m_config_missing"))
        Dim d As Dictionary(Of String, Object) = Json.Obj(Json.Parse(File.ReadAllText(p)))
        Dim c As New AppConfig()
        c.PublicGist = Json.S(d, "publicGist")
        c.PublicKey = Json.S(d, "publicKey")
        c.PaymentInfo = Json.S(d, "paymentInfo")
        c.PaymentInfoAr = Json.S(d, "paymentInfoAr")
        Return c
    End Function

    ''' <summary>نص طريقة الدفع باللغة الحالية (يرجع للآخر إن كان فارغاً).</summary>
    Public Function PaymentText() As String
        Dim t As String = If(Loc.Current = "ar", PaymentInfoAr, PaymentInfo)
        If t.Length = 0 Then t = If(PaymentInfoAr.Length > 0, PaymentInfoAr, PaymentInfo)
        Return t
    End Function
End Class

''' <summary>تخزين محلي: الطلبات واللغة وآخر وسيلة تواصل (في %AppData%).</summary>
Public Module LocalStore
    Private Function Folder() As String
        Dim d As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyShopByMONSTERMC_Client")
        Directory.CreateDirectory(d)
        Return d
    End Function

    Public Function LoadOrders() As List(Of LocalOrder)
        Dim p As String = Path.Combine(Folder(), "orders.json")
        If File.Exists(p) Then Return LocalOrder.ListFromJson(File.ReadAllText(p))
        Return New List(Of LocalOrder)
    End Function

    Public Sub SaveOrders(orders As List(Of LocalOrder))
        File.WriteAllText(Path.Combine(Folder(), "orders.json"), LocalOrder.ListToJson(orders))
    End Sub

    Private Function Prefs() As Dictionary(Of String, Object)
        Dim p As String = Path.Combine(Folder(), "prefs.json")
        Try
            If File.Exists(p) Then Return Json.Obj(Json.Parse(File.ReadAllText(p)))
        Catch
        End Try
        Return New Dictionary(Of String, Object)()
    End Function

    Public Function GetPref(key As String, def As String) As String
        Dim v As String = Json.S(Prefs(), key)
        Return If(v.Length > 0, v, def)
    End Function

    Public Sub SetPref(key As String, value As String)
        Dim d As Dictionary(Of String, Object) = Prefs()
        d(key) = value
        File.WriteAllText(Path.Combine(Folder(), "prefs.json"), Json.Stringify(d, True))
    End Sub
End Module
