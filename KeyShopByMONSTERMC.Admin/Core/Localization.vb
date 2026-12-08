Option Strict On

Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Threading.Tasks

Namespace Core

    ''' <summary>
    ''' نظام اللغات (English / العربية). كل نص مفتاح له قيمتان: الإنجليزية ثم العربية.
    ''' الاستعمال: Loc.T("key") أو Loc.TF("key", arg0, arg1) للنصوص التي فيها {0} {1}.
    ''' </summary>
    Public Module Loc
        Private ReadOnly _table As New Dictionary(Of String, String())()
        Private _coreLoaded As Boolean = False

        ''' <summary>رمز اللغة الحالية: "en" أو "ar".</summary>
        Public Property Current As String = "en"

        Public ReadOnly Property IsRtl As Boolean
            Get
                Return Current = "ar"
            End Get
        End Property

        ''' <summary>تسجيل نص بلغتيه. التسجيل مرة ثانية بنفس المفتاح يستبدل القيمة.</summary>
        Public Sub Add(key As String, en As String, ar As String)
            _table(key) = New String() {en, ar}
        End Sub

        Public Function T(key As String) As String
            If Not _coreLoaded Then LoadCore()
            Dim v As String() = Nothing
            If _table.TryGetValue(key, v) Then Return If(Current = "ar", v(1), v(0))
            Return key
        End Function

        Public Function TF(key As String, ParamArray args As Object()) As String
            Return String.Format(T(key), args)
        End Function

        ''' <summary>رمز اللغة من الفهرس في القائمة المنسدلة (0 = English، 1 = العربية).</summary>
        Public Function CodeFromIndex(index As Integer) As String
            Return If(index = 1, "ar", "en")
        End Function

        Public Function IndexFromCode(code As String) As Integer
            Return If(code = "ar", 1, 0)
        End Function

        Private Sub LoadCore()
            _coreLoaded = True
            Add("status_pending", "Waiting for seller approval", "بانتظار موافقة البائع")
            Add("status_approved", "Approved", "تمت الموافقة")
            Add("status_rejected", "Rejected", "مرفوض")
            Add("status_all", "All", "الكل")

            Add("err_network", "Cannot reach the server. Check your internet connection and try again.",
                               "تعذّر الاتصال بالخادم. تحقق من اتصالك بالإنترنت وأعد المحاولة.")
            Add("err_github_401", "GitHub rejected the token (invalid or expired). Create a new CLASSIC token with the ""gist"" permission and save it in Settings.",
                                  "رفض GitHub التوكن (غير صالح أو منتهي). أنشئ توكن Classic جديداً بصلاحية gist واحفظه في الإعدادات.")
            Add("err_github_403", "GitHub refused the request: the token has no permission for this Gist (use a Classic token with the ""gist"" scope), or the rate limit was reached.",
                                  "رفض GitHub الطلب: التوكن لا يملك صلاحية على هذا الـ Gist (استعمل توكن Classic بصلاحية gist)، أو تم تجاوز الحد المسموح.")
            Add("err_github_404", "Gist not found. Check the Gist ID (owner/id) and that it belongs to the token's account.",
                                  "الـ Gist غير موجود. تحقق من المعرّف (owner/id) ومن أنه يتبع حساب التوكن.")
            Add("err_github_conflict", "The file changed on GitHub while saving (two changes at the same time). Please try again.",
                                       "تغيّر الملف على GitHub أثناء الحفظ (تعديلان في نفس اللحظة). أعد المحاولة.")
            Add("err_github_other", "GitHub error {0}.", "خطأ من GitHub رقم {0}.")

            Add("err_worker_unauthorized", "The Worker rejected the Admin Token. It must be identical to the ADMIN_TOKEN secret in the Worker.",
                                           "رفض الـ Worker رمز الأدمن. يجب أن يطابق السر ADMIN_TOKEN الموجود في الـ Worker.")
            Add("err_worker_out_of_stock", "Out of stock: there are no more keys for this product/version. Add keys in the Keys tab.",
                                           "نفد المخزون: لا توجد مفاتيح لهذا المنتج/الإصدار. أضف مفاتيح من تبويب المفاتيح.")
            Add("err_worker_not_found", "Order or Worker address not found.", "الطلب أو عنوان الـ Worker غير موجود.")
            Add("err_worker_bad_secret", "This order does not belong to this installation.", "هذا الطلب لا يخص هذه النسخة.")
            Add("err_worker_too_many", "Too many orders from your connection. Please wait an hour and try again.",
                                       "طلبات كثيرة من اتصالك. انتظر ساعة ثم أعد المحاولة.")
            Add("err_worker_bad_input", "The product or version is invalid.", "المنتج أو الإصدار غير صالح.")
            Add("err_worker_fields", "Contact and payment reference are required.", "وسيلة التواصل ومرجع الدفع مطلوبان.")
            Add("err_worker_busy", "The server is busy. Please try again in a moment.", "الخادم مشغول. أعد المحاولة بعد قليل.")
            Add("err_worker_other", "Server error: {0}", "خطأ من الخادم: {0}")

            Add("err_gist_owner", "The public Gist must be written as owner/id (your GitHub username, a slash, then the Gist ID).", "يجب كتابة الـ Gist العام بصيغة owner/id (اسم مستخدمك في GitHub ثم / ثم معرّف الـ Gist).")
            Add("err_bad_code", "This is not a valid order request code. Ask the customer to copy it again.", "رمز الطلب غير صالح. اطلب من العميل نسخه مرة أخرى.")
            Add("err_stock_empty", "Out of stock: there are no more keys for this product/version. Add keys in the Keys tab.", "نفد المخزون: لا توجد مفاتيح لهذا المنتج/الإصدار. أضف مفاتيح من تبويب المفاتيح.")
            Add("err_update_hash", "The update file checksum does not match. The update was rejected.",
                                   "بصمة ملف التحديث غير مطابقة. تم رفض التحديث.")
            Add("err_update_sig", "The update signature is invalid. The update was rejected.",
                                  "توقيع التحديث غير صحيح. تم رفض التحديث.")
        End Sub
    End Module

    ''' <summary>يحوّل الاستثناءات التقنية إلى رسالة مفهومة بلغة المستخدم.</summary>
    Public Module Errors
        Public Function Describe(ex As Exception) As String
            Dim api As ApiException = TryCast(ex, ApiException)
            If api IsNot Nothing Then
                If api.Service = "GitHub" Then
                    Select Case api.StatusCode
                        Case 401 : Return Loc.T("err_github_401")
                        Case 403 : Return Loc.T("err_github_403")
                        Case 404 : Return Loc.T("err_github_404")
                        Case 409, 422 : Return Loc.T("err_github_conflict")
                        Case Else : Return Loc.TF("err_github_other", api.StatusCode)
                    End Select
                End If
                Select Case api.Code
                    Case "out_of_stock" : Return Loc.T("err_worker_out_of_stock")
                    Case "bad_secret" : Return Loc.T("err_worker_bad_secret")
                    Case "too_many_orders" : Return Loc.T("err_worker_too_many")
                    Case "bad_product" : Return Loc.T("err_worker_bad_input")
                    Case "contact_and_payref_required" : Return Loc.T("err_worker_fields")
                    Case "busy_try_again" : Return Loc.T("err_worker_busy")
                End Select
                If api.StatusCode = 401 Then Return Loc.T("err_worker_unauthorized")
                If api.StatusCode = 404 Then Return Loc.T("err_worker_not_found")
                Return Loc.TF("err_worker_other", If(api.Code.Length > 0, api.Code, api.StatusCode.ToString()))
            End If
            If TypeOf ex Is HttpRequestException OrElse TypeOf ex Is TaskCanceledException OrElse TypeOf ex Is System.Net.WebException Then
                Return Loc.T("err_network") & vbCrLf & "(" & ex.Message & ")"
            End If
            Return ex.Message
        End Function
    End Module
End Namespace
