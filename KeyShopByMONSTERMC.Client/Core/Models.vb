Option Strict On

Imports System.Collections.Generic

Namespace Core

    Public Class ProductVersion
        Public Property Version As String = ""
        Public Property Label As String = ""

        Friend Function ToDict() As Dictionary(Of String, Object)
            Return New Dictionary(Of String, Object) From {{"version", Version}, {"label", Label}}
        End Function

        Friend Shared Function FromDict(d As Dictionary(Of String, Object)) As ProductVersion
            Return New ProductVersion With {.Version = Json.S(d, "version"), .Label = Json.S(d, "label")}
        End Function
    End Class

    Public Class Product
        Public Property Id As String = ""
        Public Property Name As String = ""
        Public Property Description As String = ""
        Public Property Price As String = ""
        Public Property Versions As New List(Of ProductVersion)

        Friend Function ToDict() As Dictionary(Of String, Object)
            Dim vs As New List(Of Object)()
            For Each v As ProductVersion In Versions
                vs.Add(v.ToDict())
            Next
            Return New Dictionary(Of String, Object) From {
                {"id", Id}, {"name", Name}, {"description", Description}, {"price", Price}, {"versions", vs}
            }
        End Function

        Friend Shared Function FromDict(d As Dictionary(Of String, Object)) As Product
            Dim p As New Product With {.Id = Json.S(d, "id"), .Name = Json.S(d, "name"),
                                       .Description = Json.S(d, "description"), .Price = Json.S(d, "price")}
            Dim v As Object = Nothing
            If d.TryGetValue("versions", v) Then
                For Each item As Object In Json.Arr(v)
                    p.Versions.Add(ProductVersion.FromDict(Json.Obj(item)))
                Next
            End If
            Return p
        End Function
    End Class

    ''' <summary>قائمة المنتجات المنشورة علناً (لا تحتوي أي سر).</summary>
    Public Class Catalog
        Public Property Products As New List(Of Product)

        Public Function ToJson() As String
            Dim ps As New List(Of Object)()
            For Each p As Product In Products
                ps.Add(p.ToDict())
            Next
            Return Json.Stringify(New Dictionary(Of String, Object) From {{"products", ps}}, True)
        End Function

        Public Shared Function FromJson(text As String) As Catalog
            Dim c As New Catalog()
            Dim v As Object = Nothing
            Dim root As Dictionary(Of String, Object) = Json.Obj(Json.Parse(text))
            If root.TryGetValue("products", v) Then
                For Each item As Object In Json.Arr(v)
                    c.Products.Add(Product.FromDict(Json.Obj(item)))
                Next
            End If
            Return c
        End Function
    End Class

    ''' <summary>محتوى version.json المنشور مع كل تحديث.</summary>
    Public Class UpdateInfo
        Public Property Version As String = ""
        Public Property Url As String = ""
        Public Property Sha256 As String = ""
        Public Property Signature As String = ""
        Public Property Notes As String = ""

        Public Function ToJson() As String
            Return Json.Stringify(New Dictionary(Of String, Object) From {
                {"version", Version}, {"url", Url}, {"sha256", Sha256}, {"signature", Signature}, {"notes", Notes}
            }, True)
        End Function

        Public Shared Function FromJson(text As String) As UpdateInfo
            Dim d As Dictionary(Of String, Object) = Json.Obj(Json.Parse(text))
            Return New UpdateInfo With {.Version = Json.S(d, "version"), .Url = Json.S(d, "url"),
                                        .Sha256 = Json.S(d, "sha256"), .Signature = Json.S(d, "signature"), .Notes = Json.S(d, "notes")}
        End Function
    End Class

    ''' <summary>محتوى مخزن المفاتيح قبل التشفير: {"keys":[...]}</summary>
    Public Class KeyStore
        Public Property Keys As New List(Of String)

        Public Function ToJson() As String
            Dim l As New List(Of Object)()
            For Each k As String In Keys
                l.Add(k)
            Next
            Return Json.Stringify(New Dictionary(Of String, Object) From {{"keys", l}})
        End Function

        Public Shared Function FromJson(text As String) As KeyStore
            Dim s As New KeyStore()
            Dim v As Object = Nothing
            Dim root As Dictionary(Of String, Object) = Json.Obj(Json.Parse(text))
            If root.TryGetValue("keys", v) Then
                For Each item As Object In Json.Arr(v)
                    s.Keys.Add(Convert.ToString(item))
                Next
            End If
            Return s
        End Function
    End Class

    ''' <summary>طلب الشراء المحفوظ محلياً عند العميل.</summary>
    Public Class LocalOrder
        Public Property OrderId As String = ""
        ''' <summary>المفتاح الخاص (RSA) لهذا الطلب، يبقى على جهاز العميل فقط ولا يُرسل لأحد.</summary>
        Public Property ClaimSecret As String = ""
        Public Property ProductId As String = ""
        Public Property ProductName As String = ""
        Public Property Version As String = ""
        Public Property Status As String = "pending"
        Public Property LicenseKey As String = ""
        Public Property FileKey As String = ""
        ''' <summary>رمز الطلب الذي يُرسَل للبائع (لإعادة نسخه).</summary>
        Public Property RequestCode As String = ""

        Friend Function ToDict() As Dictionary(Of String, Object)
            Return New Dictionary(Of String, Object) From {
                {"requestCode", RequestCode}, {"orderId", OrderId}, {"claimSecret", ClaimSecret}, {"productId", ProductId}, {"productName", ProductName},
                {"version", Version}, {"status", Status}, {"licenseKey", LicenseKey}, {"fileKey", FileKey}
            }
        End Function

        Friend Shared Function FromDict(d As Dictionary(Of String, Object)) As LocalOrder
            Return New LocalOrder With {.OrderId = Json.S(d, "orderId"), .ClaimSecret = Json.S(d, "claimSecret"),
                .ProductId = Json.S(d, "productId"), .ProductName = Json.S(d, "productName"), .Version = Json.S(d, "version"),
                .Status = Json.S(d, "status"), .LicenseKey = Json.S(d, "licenseKey"), .FileKey = Json.S(d, "fileKey"),
                .RequestCode = Json.S(d, "requestCode")}
        End Function

        Public Shared Function ListToJson(orders As List(Of LocalOrder)) As String
            Dim l As New List(Of Object)()
            For Each o As LocalOrder In orders
                l.Add(o.ToDict())
            Next
            Return Json.Stringify(l, True)
        End Function

        Public Shared Function ListFromJson(text As String) As List(Of LocalOrder)
            Dim res As New List(Of LocalOrder)()
            For Each item As Object In Json.Arr(Json.Parse(text))
                res.Add(FromDict(Json.Obj(item)))
            Next
            Return res
        End Function
    End Class

    Public Class ClaimResult
        Public Property Status As String = ""
        Public Property LicenseKey As String = ""
        Public Property FileKey As String = ""
    End Class

    ''' <summary>طلب كما يراه الأدمن (محفوظ محلياً على جهازه).</summary>
    Public Class AdminOrder
        Public Property OrderId As String = ""
        Public Property ProductId As String = ""
        Public Property Version As String = ""
        Public Property Contact As String = ""
        Public Property PayRef As String = ""
        Public Property Status As String = "pending"
        Public Property Created As String = ""
        Public Property PublicKey As String = ""
        ''' <summary>نص التسليم المغلّف الجاهز للنشر (يحفظ لإعادة النشر إن فشل الرفع).</summary>
        Public Property Delivery As String = ""

        Friend Function ToDict() As Dictionary(Of String, Object)
            Return New Dictionary(Of String, Object) From {
                {"orderId", OrderId}, {"productId", ProductId}, {"version", Version}, {"contact", Contact}, {"payRef", PayRef},
                {"status", Status}, {"created", Created}, {"publicKey", PublicKey}, {"delivery", Delivery}
            }
        End Function

        Friend Shared Function FromDict(d As Dictionary(Of String, Object)) As AdminOrder
            Return New AdminOrder With {.OrderId = Json.S(d, "orderId"), .ProductId = Json.S(d, "productId"),
                .Version = Json.S(d, "version"), .Contact = Json.S(d, "contact"), .PayRef = Json.S(d, "payRef"),
                .Status = Json.S(d, "status"), .Created = Json.S(d, "created"), .PublicKey = Json.S(d, "publicKey"),
                .Delivery = Json.S(d, "delivery")}
        End Function

        Public Shared Function ListToJson(orders As List(Of AdminOrder)) As String
            Dim l As New List(Of Object)()
            For Each o As AdminOrder In orders
                l.Add(o.ToDict())
            Next
            Return Json.Stringify(l, True)
        End Function

        Public Shared Function ListFromJson(text As String) As List(Of AdminOrder)
            Dim res As New List(Of AdminOrder)()
            For Each item As Object In Json.Arr(Json.Parse(text))
                res.Add(FromDict(Json.Obj(item)))
            Next
            Return res
        End Function
    End Class

    ''' <summary>
    ''' رمز الطلب الذي يرسله العميل للبائع (واتساب/تيليجرام...). يحتوي المنتج ووسيلة التواصل ومرجع الدفع
    ''' والمفتاح العام لهذا الطلب فقط. لا يحتوي أي سر.
    ''' </summary>
    Public Class OrderRequest
        Public Property OrderId As String = ""
        Public Property ProductId As String = ""
        Public Property Version As String = ""
        Public Property Contact As String = ""
        Public Property PayRef As String = ""
        Public Property PublicKey As String = ""

        Public Const Prefix As String = "KS1-"
        Private Shared ReadOnly IdRe As New System.Text.RegularExpressions.Regex("^[A-Za-z0-9._-]{1,64}$")

        Public Function ToCode() As String
            Dim d As New Dictionary(Of String, Object) From {
                {"i", OrderId}, {"p", ProductId}, {"v", Version}, {"c", Contact}, {"r", PayRef}, {"k", PublicKey}}
            Return Prefix & Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(Json.Stringify(d)))
        End Function

        ''' <summary>يقرأ رمز طلب. يرمي InvalidOperationException برسالة مفهومة إن كان الرمز غير صالح.</summary>
        Public Shared Function FromCode(code As String) As OrderRequest
            Dim t As String = If(code, "").Trim()
            Try
                If Not t.StartsWith(Prefix, StringComparison.Ordinal) Then Throw New FormatException()
                Dim d As Dictionary(Of String, Object) = Json.Obj(Json.Parse(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(t.Substring(Prefix.Length)))))
                Dim r As New OrderRequest With {.OrderId = Json.S(d, "i"), .ProductId = Json.S(d, "p"), .Version = Json.S(d, "v"),
                    .Contact = Json.S(d, "c"), .PayRef = Json.S(d, "r"), .PublicKey = Json.S(d, "k")}
                If Not IdRe.IsMatch(r.OrderId) OrElse Not IdRe.IsMatch(r.ProductId) OrElse Not IdRe.IsMatch(r.Version) _
                   OrElse r.PublicKey.Length < 100 Then Throw New FormatException()
                Return r
            Catch ex As Exception
                Throw New InvalidOperationException(Loc.T("err_bad_code"))
            End Try
        End Function
    End Class

    Public Class RepoInfo
        Public Property Exists As Boolean
        Public Property IsPrivate As Boolean
        Public Property CanPush As Boolean
    End Class

    ''' <summary>خطأ من خدمة خارجية (GitHub أو الـ Worker) مع رمز الحالة.</summary>
    Public Class ApiException
        Inherits Exception
        Public ReadOnly Property Service As String
        Public ReadOnly Property StatusCode As Integer
        Public ReadOnly Property Code As String

        Public Sub New(service As String, statusCode As Integer, code As String, body As String)
            MyBase.New(service & " " & statusCode.ToString() & ": " & body)
            Me.Service = service
            Me.StatusCode = statusCode
            Me.Code = code
        End Sub
    End Class
End Namespace
