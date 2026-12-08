Option Strict On

Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.IO
Imports System.Net.Http
Imports System.Text
Imports System.Threading.Tasks

Namespace Core

    ''' <summary>إدارة المفاتيح المشفّرة في Gist سري (جانب الأدمن). كل منتج/إصدار ملف نصي مشفّر.</summary>
    Public Class KeyStoreService
        Private ReadOnly _gh As GitHubApi
        Private ReadOnly _gist As String
        Private ReadOnly _master As String

        Public Sub New(gh As GitHubApi, privateGist As String, masterKeyB64 As String)
            _gh = gh
            _gist = privateGist
            _master = masterKeyB64
        End Sub

        ''' <summary>اسم الملف داخل الـ Gist (الـ Gist لا يقبل / في الأسماء).</summary>
        Public Shared Function FileFor(productId As String, version As String) As String
            Return "keys__" & productId & "__" & version & ".enc"
        End Function

        Private Async Function LoadAsync(productId As String, version As String) As Task(Of KeyStore)
            Dim text As String = Await _gh.GetGistFileAsync(_gist, FileFor(productId, version))
            If text Is Nothing OrElse text.Trim().Length = 0 Then Return New KeyStore()
            Dim json As String = DecryptText(text.Trim(), DeriveKey(_master, KeyStorePurpose(productId, version)))
            Return KeyStore.FromJson(json)
        End Function

        Public Async Function CountAsync(productId As String, version As String) As Task(Of Integer)
            Dim s As KeyStore = Await LoadAsync(productId, version)
            Return s.Keys.Count
        End Function

        ''' <summary>يسحب أول مفتاح من المخزن ويحذفه منه (عند الموافقة على طلب). يرمي InvalidOperationException إن نفد المخزون.</summary>
        Public Async Function PopKeyAsync(productId As String, version As String) As Task(Of String)
            Dim s As KeyStore = Await LoadAsync(productId, version)
            If s.Keys.Count = 0 Then Throw New InvalidOperationException(Loc.T("err_stock_empty"))
            Dim key As String = s.Keys(0)
            s.Keys.RemoveAt(0)
            Dim enc As String = EncryptText(s.ToJson(), DeriveKey(_master, KeyStorePurpose(productId, version)))
            Await _gh.PatchGistAsync(_gist, New Dictionary(Of String, String) From {{FileFor(productId, version), enc}})
            Return key
        End Function

        ''' <summary>يضيف مفاتيح جديدة ويتجاهل المكرر. يعيد عدد المفاتيح المضافة فعلاً.</summary>
        Public Async Function AddKeysAsync(productId As String, version As String, newKeys As IEnumerable(Of String)) As Task(Of Integer)
            Dim s As KeyStore = Await LoadAsync(productId, version)
            Dim existing As New HashSet(Of String)(s.Keys)
            Dim added As Integer = 0
            For Each k As String In newKeys
                Dim t As String = k.Trim()
                If t.Length > 0 AndAlso existing.Add(t) Then
                    s.Keys.Add(t)
                    added += 1
                End If
            Next
            If added = 0 Then Return 0
            Dim enc As String = EncryptText(s.ToJson(), DeriveKey(_master, KeyStorePurpose(productId, version)))
            Await _gh.PatchGistAsync(_gist, New Dictionary(Of String, String) From {{FileFor(productId, version), enc}})
            Return added
        End Function
    End Class

    ''' <summary>نشر التحديثات وقائمة المنتجات في Gist عام (جانب الأدمن). الملفات: catalog.json وversion.json وupdate-الإصدار.b64.</summary>
    Public Class PublishService
        Private ReadOnly _gh As GitHubApi
        Private ReadOnly _publicGist As String
        Private ReadOnly _signingPrivateKey As String
        Private ReadOnly _rawBase As String

        ''' <summary>publicGist بصيغة owner/id (المالك مطلوب لبناء رابط التحميل العام).</summary>
        Public Sub New(gh As GitHubApi, publicGist As String, signingPrivateKeyB64 As String, Optional rawBase As String = "https://gist.githubusercontent.com")
            _gh = gh
            _publicGist = publicGist
            _signingPrivateKey = signingPrivateKeyB64
            _rawBase = rawBase.TrimEnd("/"c)
        End Sub

        Public Shared Function RawUrl(rawBase As String, gistRef As String, fileName As String) As String
            Dim parts As String() = gistRef.Trim().TrimEnd("/"c).Split("/"c)
            If parts.Length < 2 Then Throw New InvalidOperationException(Loc.T("err_gist_owner"))
            Return rawBase.TrimEnd("/"c) & "/" & parts(parts.Length - 2) & "/" & parts(parts.Length - 1) & "/raw/" & fileName
        End Function

        Public Async Function PublishUpdateAsync(buildFolder As String, version As String, notes As String) As Task(Of UpdateInfo)
            Dim zipBytes As Byte() = ZipUtil.FolderToBytes(buildFolder)
            Dim sha As String = Sha256Hex(zipBytes)
            Dim sig As String = Sign(_signingPrivateKey, UpdateMessage(version, sha))

            Dim fileName As String = "update-" & version & ".b64"
            Dim info As New UpdateInfo With {.Version = version, .Url = RawUrl(_rawBase, _publicGist, fileName), .Sha256 = sha, .Signature = sig, .Notes = notes}

            Dim changes As New Dictionary(Of String, String)()
            For Each existing As String In Await _gh.ListGistFilesAsync(_publicGist)
                If existing.StartsWith("update-", StringComparison.Ordinal) AndAlso existing <> fileName Then changes(existing) = Nothing
            Next
            changes(fileName) = Convert.ToBase64String(zipBytes)
            changes("version.json") = info.ToJson()
            Await _gh.PatchGistAsync(_publicGist, changes)
            Return info
        End Function

        Public Shared Function DeliveryFile(orderId As String) As String
            Return "d-" & orderId & ".txt"
        End Function

        ''' <summary>ينشر تسليم طلب (نص مغلّف لا يفتحه إلا العميل صاحب الطلب، أو كلمة rejected).</summary>
        Public Async Function PublishDeliveryAsync(orderId As String, text As String) As Task
            Await _gh.PatchGistAsync(_publicGist, New Dictionary(Of String, String) From {{DeliveryFile(orderId), text}})
        End Function

        Public Async Function PublishCatalogAsync(cat As Catalog) As Task
            Await _gh.PatchGistAsync(_publicGist, New Dictionary(Of String, String) From {{"catalog.json", cat.ToJson()}})
        End Function
    End Class

    ''' <summary>التحقق من التحديثات وتطبيقها (جانب العميل). لا يُنفَّذ أي تحديث توقيعه غير صحيح.</summary>
    Public Class UpdateService
        Private ReadOnly _http As New HttpClient()
        Private ReadOnly _publicGist As String
        Private ReadOnly _publicKey As String
        Private ReadOnly _rawBase As String

        ''' <summary>publicGist بصيغة owner/id.</summary>
        Public Sub New(publicGist As String, signingPublicKeyB64 As String, Optional rawBase As String = "https://gist.githubusercontent.com")
            _rawBase = rawBase.TrimEnd("/"c)
            _publicGist = publicGist
            _publicKey = signingPublicKeyB64
            _http.Timeout = TimeSpan.FromMinutes(10)
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("KeyShopByMONSTERMC/1.0")
        End Sub

        Public Async Function FetchRawAsync(fileName As String) As Task(Of String)
            Return Await _http.GetStringAsync(PublishService.RawUrl(_rawBase, _publicGist, fileName))
        End Function

        ''' <summary>يجلب تسليم الطلب من الـ Gist العام. يعيد Nothing إن لم يُنشر بعد.</summary>
        Public Async Function FetchDeliveryAsync(orderId As String) As Task(Of String)
            Dim r As HttpResponseMessage = Await _http.GetAsync(PublishService.RawUrl(_rawBase, _publicGist, PublishService.DeliveryFile(orderId)))
            If r.StatusCode = System.Net.HttpStatusCode.NotFound Then Return Nothing
            r.EnsureSuccessStatusCode()
            Return (Await r.Content.ReadAsStringAsync()).Trim()
        End Function

        Public Async Function GetCatalogAsync() As Task(Of Catalog)
            Return Catalog.FromJson(Await FetchRawAsync("catalog.json"))
        End Function

        ''' <summary>يعيد معلومات التحديث إن وُجد إصدار أحدث، وإلا Nothing.</summary>
        Public Async Function CheckAsync(currentVersion As String) As Task(Of UpdateInfo)
            Dim info As UpdateInfo = UpdateInfo.FromJson(Await FetchRawAsync("version.json"))
            If IsNewer(info.Version, currentVersion) Then Return info
            Return Nothing
        End Function

        Public Shared Function IsNewer(remote As String, current As String) As Boolean
            Dim r As Version = Nothing, c As Version = Nothing
            If Not Version.TryParse(remote, r) OrElse Not Version.TryParse(current, c) Then Return False
            Return r > c
        End Function

        ''' <summary>ينزّل التحديث (نص Base64) ويتحقق من البصمة والتوقيع. يرمي InvalidOperationException إن فشل أي تحقق.</summary>
        Public Async Function DownloadVerifiedAsync(info As UpdateInfo) As Task(Of Byte())
            Dim data As Byte()
            Try
                data = Convert.FromBase64String((Await _http.GetStringAsync(info.Url)).Trim())
            Catch ex As FormatException
                Throw New InvalidOperationException(Loc.T("err_update_hash"))
            End Try
            If Not String.Equals(Sha256Hex(data), info.Sha256, StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidOperationException(Loc.T("err_update_hash"))
            End If
            If Not Verify(_publicKey, UpdateMessage(info.Version, info.Sha256), info.Signature) Then
                Throw New InvalidOperationException(Loc.T("err_update_sig"))
            End If
            Return data
        End Function

        ''' <summary>
        ''' يفك التحديث في مجلد مؤقت ثم يشغّل سكربت يغلق البرنامج، ينسخ الملفات الجديدة فوق القديمة،
        ''' ثم يعيد تشغيل البرنامج. على المستدعي إغلاق البرنامج بعد الاستدعاء مباشرة.
        ''' </summary>
        Public Shared Sub ApplyAndRestart(zipBytes As Byte(), appDir As String, exePath As String)
            Dim staging As String = Path.Combine(appDir, "_update")
            If Directory.Exists(staging) Then Directory.Delete(staging, True)
            ZipUtil.ExtractBytes(zipBytes, staging)

            Dim script As String = Path.Combine(appDir, "_apply_update.cmd")
            Dim sb As New StringBuilder()
            sb.AppendLine("@echo off")
            sb.AppendLine("timeout /t 2 /nobreak >nul")
            sb.AppendLine("xcopy /e /y /q """ & staging & "\*"" """ & appDir & "\"" >nul")
            sb.AppendLine("rmdir /s /q """ & staging & """")
            sb.AppendLine("start """" """ & exePath & """")
            sb.AppendLine("del ""%~f0""")
            File.WriteAllText(script, sb.ToString(), Encoding.ASCII)

            Dim psi As New ProcessStartInfo("cmd.exe", "/c """ & script & """")
            psi.CreateNoWindow = True
            psi.UseShellExecute = False
            psi.WorkingDirectory = appDir
            Process.Start(psi)
        End Sub
    End Class
End Namespace
