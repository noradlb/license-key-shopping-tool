Option Strict On

Imports System.Collections.Generic
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Threading.Tasks

Namespace Core

    ''' <summary>
    ''' عميل بسيط لـ GitHub Gist. المرجع gist يكتب بصيغة "owner/id" أو "id" فقط.
    ''' ملاحظة: Gist لا يعمل مع توكنات Fine-grained، يلزم توكن Classic بصلاحية gist.
    ''' </summary>
    Public Class GitHubApi
        Private ReadOnly _http As HttpClient
        Private ReadOnly _api As String

        ' apiBase للاختبار فقط (خادم GitHub محاكى)
        Public Sub New(token As String, Optional apiBase As String = "https://api.github.com")
            _api = apiBase.TrimEnd("/"c)
            _http = New HttpClient()
            _http.Timeout = TimeSpan.FromMinutes(10)
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("KeyShopByMONSTERMC/1.0")
            _http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json")
            If Not String.IsNullOrEmpty(token) Then
                _http.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", token)
            End If
        End Sub

        ''' <summary>يستخرج معرّف الـ Gist من "owner/id" أو من رابط كامل أو من "id".</summary>
        Public Shared Function GistId(gistRef As String) As String
            Dim t As String = gistRef.Trim().TrimEnd("/"c)
            Dim i As Integer = t.LastIndexOf("/"c)
            Return If(i >= 0, t.Substring(i + 1), t)
        End Function

        Private Shared Async Function Check(r As HttpResponseMessage) As Task
            If r.IsSuccessStatusCode Then Return
            Dim body As String = Await r.Content.ReadAsStringAsync()
            Throw New ApiException("GitHub", CInt(r.StatusCode), "", body)
        End Function

        Private Async Function GetGistJsonAsync(gistRef As String) As Task(Of Dictionary(Of String, Object))
            Dim r As HttpResponseMessage = Await _http.GetAsync(_api & "/gists/" & GistId(gistRef))
            If r.StatusCode = HttpStatusCode.NotFound Then Return Nothing
            Await Check(r)
            Return Json.Obj(Json.Parse(Await r.Content.ReadAsStringAsync()))
        End Function

        ''' <summary>هل الـ Gist موجود، هل هو عام، وهل التوكن يملكه (يستطيع الكتابة).</summary>
        Public Async Function GetGistInfoAsync(gistRef As String) As Task(Of RepoInfo)
            Dim d As Dictionary(Of String, Object) = Await GetGistJsonAsync(gistRef)
            If d Is Nothing Then Return New RepoInfo With {.Exists = False}

            Dim isPublic As Boolean = d.ContainsKey("public") AndAlso TypeOf d("public") Is Boolean AndAlso CBool(d("public"))
            Dim ownerLogin As String = Json.S(Json.Obj(If(d.ContainsKey("owner"), d("owner"), Nothing)), "login")

            Dim canPush As Boolean = False
            Dim ur As HttpResponseMessage = Await _http.GetAsync(_api & "/user")
            If ur.IsSuccessStatusCode Then
                Dim me1 As String = Json.S(Json.Obj(Json.Parse(Await ur.Content.ReadAsStringAsync())), "login")
                canPush = me1.Length > 0 AndAlso String.Equals(me1, ownerLogin, StringComparison.OrdinalIgnoreCase)
            ElseIf ur.StatusCode = HttpStatusCode.Unauthorized Then
                Await Check(ur)
            End If
            Return New RepoInfo With {.Exists = True, .IsPrivate = Not isPublic, .CanPush = canPush}
        End Function

        ''' <summary>أسماء الملفات الموجودة في الـ Gist.</summary>
        Public Async Function ListGistFilesAsync(gistRef As String) As Task(Of List(Of String))
            Dim d As Dictionary(Of String, Object) = Await GetGistJsonAsync(gistRef)
            Dim res As New List(Of String)()
            If d Is Nothing Then Return res
            Dim files As Dictionary(Of String, Object) = Json.Obj(If(d.ContainsKey("files"), d("files"), Nothing))
            For Each k As String In files.Keys
                res.Add(k)
            Next
            Return res
        End Function

        ''' <summary>يقرأ نص ملف من الـ Gist. يعيد Nothing إذا لم يوجد الملف.</summary>
        Public Async Function GetGistFileAsync(gistRef As String, fileName As String) As Task(Of String)
            Dim d As Dictionary(Of String, Object) = Await GetGistJsonAsync(gistRef)
            If d Is Nothing Then Throw New ApiException("GitHub", 404, "", "gist not found")
            Dim files As Dictionary(Of String, Object) = Json.Obj(If(d.ContainsKey("files"), d("files"), Nothing))
            If Not files.ContainsKey(fileName) Then Return Nothing
            Dim f As Dictionary(Of String, Object) = Json.Obj(files(fileName))
            Dim truncated As Boolean = f.ContainsKey("truncated") AndAlso TypeOf f("truncated") Is Boolean AndAlso CBool(f("truncated"))
            If truncated Then
                Dim rr As HttpResponseMessage = Await _http.GetAsync(Json.S(f, "raw_url"))
                Await Check(rr)
                Return Await rr.Content.ReadAsStringAsync()
            End If
            Return Json.S(f, "content")
        End Function

        ''' <summary>ينشئ أو يحدّث ملفات (الاسم -> المحتوى) ويحذف الملفات التي قيمتها Nothing.</summary>
        Public Async Function PatchGistAsync(gistRef As String, changes As Dictionary(Of String, String)) As Task
            Dim files As New Dictionary(Of String, Object)()
            For Each kv As KeyValuePair(Of String, String) In changes
                If kv.Value Is Nothing Then
                    files(kv.Key) = Nothing
                Else
                    files(kv.Key) = New Dictionary(Of String, Object) From {{"content", kv.Value}}
                End If
            Next
            Dim body As New Dictionary(Of String, Object) From {{"files", files}}
            Dim req As New StringContent(Json.Stringify(body), Encoding.UTF8, "application/json")
            Dim m As New HttpRequestMessage(New HttpMethod("PATCH"), _api & "/gists/" & GistId(gistRef))
            m.Content = req
            Dim r As HttpResponseMessage = Await _http.SendAsync(m)
            Await Check(r)
        End Function
    End Class
End Namespace
