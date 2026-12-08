Option Strict On

Imports System.Collections.Generic
Imports System.IO
Imports KeyShopByMONSTERMC.Core

''' <summary>إعدادات الأدمن (تُحفظ في %AppData%\KeyShopByMONSTERMC_Admin، على جهازك فقط).</summary>
Public Class AdminSettings
    Public Property PrivateGist As String = ""
    Public Property PublicGist As String = ""
    Public Property GitHubToken As String = ""
    Public Property MasterKey As String = ""
    Public Property SigningPrivateKey As String = ""
    Public Property SigningPublicKey As String = ""
    Public Property Language As String = ""

    Public Shared ReadOnly Property Folder As String
        Get
            Dim d As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KeyShopByMONSTERMC_Admin")
            Directory.CreateDirectory(d)
            Return d
        End Get
    End Property

    Public Shared Function Load() As AdminSettings
        Dim s As New AdminSettings()
        Dim p As String = Path.Combine(Folder, "settings.json")
        If Not File.Exists(p) Then Return s
        Try
            Dim d As Dictionary(Of String, Object) = Json.Obj(Json.Parse(File.ReadAllText(p)))
            s.PrivateGist = Json.S(d, "privateGist")
            s.PublicGist = Json.S(d, "publicGist")
            s.GitHubToken = Json.S(d, "gitHubToken")
            s.MasterKey = Json.S(d, "masterKey")
            s.SigningPrivateKey = Json.S(d, "signingPrivateKey")
            s.SigningPublicKey = Json.S(d, "signingPublicKey")
            s.Language = Json.S(d, "language")
        Catch
            ' ملف تالف: نبدأ بإعدادات فارغة بدل إيقاف البرنامج
        End Try
        Return s
    End Function

    Public Sub Save()
        Dim d As New Dictionary(Of String, Object)()
        d("privateGist") = PrivateGist
        d("publicGist") = PublicGist
        d("gitHubToken") = GitHubToken
        d("masterKey") = MasterKey
        d("signingPrivateKey") = SigningPrivateKey
        d("signingPublicKey") = SigningPublicKey
        d("language") = Language
        File.WriteAllText(Path.Combine(Folder, "settings.json"), Json.Stringify(d, True))
    End Sub

    Public Shared Function LoadOrders() As List(Of AdminOrder)
        Dim p As String = Path.Combine(Folder, "orders.json")
        If File.Exists(p) Then
            Try
                Return AdminOrder.ListFromJson(File.ReadAllText(p))
            Catch
            End Try
        End If
        Return New List(Of AdminOrder)()
    End Function

    Public Shared Sub SaveOrders(orders As List(Of AdminOrder))
        File.WriteAllText(Path.Combine(Folder, "orders.json"), AdminOrder.ListToJson(orders))
    End Sub

    Public Shared Function LoadCatalog() As Catalog
        Dim p As String = Path.Combine(Folder, "catalog.json")
        If File.Exists(p) Then
            Try
                Return Catalog.FromJson(File.ReadAllText(p))
            Catch
            End Try
        End If
        Return New Catalog()
    End Function

    Public Shared Sub SaveCatalog(c As Catalog)
        File.WriteAllText(Path.Combine(Folder, "catalog.json"), c.ToJson())
    End Sub
End Class
