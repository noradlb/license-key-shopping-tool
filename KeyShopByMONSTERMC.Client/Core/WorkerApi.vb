Option Strict On

Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Threading.Tasks

Namespace Core

    ''' <summary>التواصل مع الـ Worker: الطلبات (للعميل) والموافقات (للأدمن).</summary>
    Public Class WorkerApi
        Private ReadOnly _http As New HttpClient()
        Private ReadOnly _base As String

        Public Sub New(workerUrl As String, Optional adminToken As String = "")
            _base = workerUrl.TrimEnd("/"c)
            _http.Timeout = TimeSpan.FromSeconds(60)
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("KeyShopByMONSTERMC/1.0")
            If Not String.IsNullOrEmpty(adminToken) Then
                _http.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", adminToken)
            End If
        End Sub

        Private Shared Function ErrorCode(body As String) As String
            Try
                Return Json.S(Json.Obj(Json.Parse(body)), "error")
            Catch
                Return ""
            End Try
        End Function

        Private Async Function SendAsync(r As HttpResponseMessage) As Task(Of Dictionary(Of String, Object))
            Dim text As String = Await r.Content.ReadAsStringAsync()
            If Not r.IsSuccessStatusCode Then
                Throw New ApiException("Worker", CInt(r.StatusCode), ErrorCode(text), text)
            End If
            Return Json.Obj(Json.Parse(text))
        End Function

        Private Async Function PostAsync(path As String, body As Dictionary(Of String, Object)) As Task(Of Dictionary(Of String, Object))
            Dim req As New StringContent(Json.Stringify(body), Encoding.UTF8, "application/json")
            Return Await SendAsync(Await _http.PostAsync(_base & path, req))
        End Function

        Public Async Function CreateOrderAsync(productId As String, version As String, contact As String, payRef As String) As Task(Of LocalOrder)
            Dim d As Dictionary(Of String, Object) = Await PostAsync("/order", New Dictionary(Of String, Object) From {
                {"productId", productId}, {"version", version}, {"contact", contact}, {"payRef", payRef}})
            Return New LocalOrder With {
                .OrderId = Json.S(d, "orderId"), .ClaimSecret = Json.S(d, "claimSecret"),
                .ProductId = productId, .Version = version, .Status = "pending"
            }
        End Function

        Public Async Function ClaimAsync(orderId As String, secret As String) As Task(Of ClaimResult)
            Dim d As Dictionary(Of String, Object) = Await PostAsync("/claim", New Dictionary(Of String, Object) From {
                {"orderId", orderId}, {"secret", secret}})
            Return New ClaimResult With {.Status = Json.S(d, "status"), .LicenseKey = Json.S(d, "licenseKey"), .FileKey = Json.S(d, "fileKey")}
        End Function

        ' ---------- الأدمن ----------

        Public Async Function ListOrdersAsync(status As String) As Task(Of List(Of AdminOrder))
            Dim r As HttpResponseMessage = Await _http.GetAsync(_base & "/admin/orders?status=" & Uri.EscapeDataString(status))
            Dim text As String = Await r.Content.ReadAsStringAsync()
            If Not r.IsSuccessStatusCode Then Throw New ApiException("Worker", CInt(r.StatusCode), ErrorCode(text), text)
            Dim res As New List(Of AdminOrder)()
            For Each item As Object In Json.Arr(Json.Parse(text))
                res.Add(AdminOrder.FromDict(Json.Obj(item)))
            Next
            Return res
        End Function

        Public Async Function ApproveAsync(orderId As String) As Task
            Await PostAsync("/admin/approve", New Dictionary(Of String, Object) From {{"orderId", orderId}})
        End Function

        Public Async Function RejectAsync(orderId As String) As Task
            Await PostAsync("/admin/reject", New Dictionary(Of String, Object) From {{"orderId", orderId}})
        End Function
    End Class
End Namespace
