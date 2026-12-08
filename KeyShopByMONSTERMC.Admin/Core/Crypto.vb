Option Strict On

Imports System.IO
Imports System.IO.Compression
Imports System.Security.Cryptography
Imports System.Text

Namespace Core

    ''' <summary>
    ''' التشفير والتوقيع بواجهات متوفرة في .NET Framework 4.8:
    '''   • اشتقاق المفاتيح: HKDF-SHA256 (RFC 5869)
    '''   • التشفير: AES-256-CBC + HMAC-SHA256 (Encrypt-then-MAC)
    '''     الصيغة: iv(16) | ciphertext | tag(32)  (متوافقة مع WebCrypto)
    '''   • التوقيع: RSA-2048 / SHA-256 / PKCS#1 v1.5
    ''' </summary>
    Public Module Crypto
        Private ReadOnly HkdfSalt As Byte() = Encoding.UTF8.GetBytes("keyshop-v1")
        Private Const IvLen As Integer = 16
        Private Const TagLen As Integer = 32

        ' ---------- عشوائية وبصمات ----------

        Public Function RandomBytes(count As Integer) As Byte()
            Dim b(count - 1) As Byte
            Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
                rng.GetBytes(b)
            End Using
            Return b
        End Function

        Public Function Sha256Hex(data As Byte()) As String
            Using h As SHA256 = SHA256.Create()
                Return BitConverter.ToString(h.ComputeHash(data)).Replace("-", "").ToLowerInvariant()
            End Using
        End Function

        ' ---------- المفتاح الرئيسي والاشتقاق ----------

        Public Function NewMasterKey() As String
            Return Convert.ToBase64String(RandomBytes(32))
        End Function

        ''' <summary>HKDF (استخراج + توسيع) بمخرج 32 بايت، متوافق مع WebCrypto HKDF.</summary>
        Private Function Hkdf32(ikm As Byte(), info As Byte()) As Byte()
            Dim prk As Byte()
            Using h As New HMACSHA256(HkdfSalt)
                prk = h.ComputeHash(ikm)
            End Using
            Dim msg(info.Length) As Byte
            Buffer.BlockCopy(info, 0, msg, 0, info.Length)
            msg(info.Length) = 1
            Using h As New HMACSHA256(prk)
                Return h.ComputeHash(msg)
            End Using
        End Function

        ''' <summary>يشتق مفتاحاً مستقلاً لكل غرض (مثل keys:منتج:إصدار) من المفتاح الرئيسي.</summary>
        Public Function DeriveKey(masterB64 As String, purpose As String) As Byte()
            Return Hkdf32(Convert.FromBase64String(masterB64), Encoding.UTF8.GetBytes(purpose))
        End Function

        Public Function KeyStorePurpose(productId As String, version As String) As String
            Return "keys:" & productId & ":" & version
        End Function

        Public Function FilePurpose(productId As String, version As String) As String
            Return "file:" & productId & ":" & version
        End Function

        ' ---------- التشفير ----------

        Private Sub SubKeys(rootKey As Byte(), ByRef encKey As Byte(), ByRef macKey As Byte())
            encKey = Hkdf32(rootKey, Encoding.UTF8.GetBytes("enc"))
            macKey = Hkdf32(rootKey, Encoding.UTF8.GetBytes("mac"))
        End Sub

        Public Function Encrypt(data As Byte(), rootKey As Byte()) As Byte()
            Dim encKey As Byte() = Nothing, macKey As Byte() = Nothing
            SubKeys(rootKey, encKey, macKey)
            Dim iv As Byte() = RandomBytes(IvLen)
            Dim ct As Byte()
            Using aes As Aes = Aes.Create()
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.Key = encKey
                aes.IV = iv
                Using enc As ICryptoTransform = aes.CreateEncryptor()
                    ct = enc.TransformFinalBlock(data, 0, data.Length)
                End Using
            End Using
            Dim result(IvLen + ct.Length + TagLen - 1) As Byte
            Buffer.BlockCopy(iv, 0, result, 0, IvLen)
            Buffer.BlockCopy(ct, 0, result, IvLen, ct.Length)
            Dim tag As Byte()
            Using h As New HMACSHA256(macKey)
                tag = h.ComputeHash(result, 0, IvLen + ct.Length)
            End Using
            Buffer.BlockCopy(tag, 0, result, IvLen + ct.Length, TagLen)
            Return result
        End Function

        Private Function ConstantTimeEquals(a As Byte(), b As Byte()) As Boolean
            If a.Length <> b.Length Then Return False
            Dim d As Integer = 0
            For i As Integer = 0 To a.Length - 1
                d = d Or (CInt(a(i)) Xor CInt(b(i)))
            Next
            Return d = 0
        End Function

        ''' <summary>يرمي CryptographicException إذا كان المفتاح خاطئاً أو البيانات معدّلة.</summary>
        Public Function Decrypt(blob As Byte(), rootKey As Byte()) As Byte()
            If blob Is Nothing OrElse blob.Length < IvLen + 16 + TagLen Then
                Throw New CryptographicException("Encrypted data is too short")
            End If
            Dim encKey As Byte() = Nothing, macKey As Byte() = Nothing
            SubKeys(rootKey, encKey, macKey)
            Dim ctLen As Integer = blob.Length - IvLen - TagLen
            Dim expected As Byte()
            Using h As New HMACSHA256(macKey)
                expected = h.ComputeHash(blob, 0, IvLen + ctLen)
            End Using
            Dim tag(TagLen - 1) As Byte
            Buffer.BlockCopy(blob, IvLen + ctLen, tag, 0, TagLen)
            If Not ConstantTimeEquals(expected, tag) Then
                Throw New CryptographicException("Authentication failed (wrong key or modified data)")
            End If
            Dim iv(IvLen - 1) As Byte
            Buffer.BlockCopy(blob, 0, iv, 0, IvLen)
            Using aes As Aes = Aes.Create()
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.Key = encKey
                aes.IV = iv
                Using dec As ICryptoTransform = aes.CreateDecryptor()
                    Return dec.TransformFinalBlock(blob, IvLen, ctLen)
                End Using
            End Using
        End Function

        Public Function EncryptText(text As String, rootKey As Byte()) As String
            Return Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(text), rootKey))
        End Function

        Public Function DecryptText(b64 As String, rootKey As Byte()) As String
            Return Encoding.UTF8.GetString(Decrypt(Convert.FromBase64String(b64), rootKey))
        End Function

        ' ---------- التوقيع الرقمي ----------

        ''' <summary>
        ''' يولّد زوج مفاتيح RSA-2048. الخاص يبقى عند الأدمن، والعام يوضع في config.json للعميل.
        ''' (يُحفظان كنص Base64 لملف XML)
        ''' </summary>
        Public Sub NewSigningKeys(ByRef privateB64 As String, ByRef publicB64 As String)
            Using rsa As RSA = RSA.Create()
                rsa.KeySize = 2048
                privateB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(rsa.ToXmlString(True)))
                publicB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(rsa.ToXmlString(False)))
            End Using
        End Sub

        Public Function Sign(privateB64 As String, data As Byte()) As String
            Using rsa As RSA = RSA.Create()
                rsa.FromXmlString(Encoding.UTF8.GetString(Convert.FromBase64String(privateB64)))
                Return Convert.ToBase64String(rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            End Using
        End Function

        Public Function Verify(publicB64 As String, data As Byte(), signatureB64 As String) As Boolean
            Try
                Using rsa As RSA = RSA.Create()
                    rsa.FromXmlString(Encoding.UTF8.GetString(Convert.FromBase64String(publicB64)))
                    Return rsa.VerifyData(data, Convert.FromBase64String(signatureB64), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                End Using
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' يغلّف نصاً لمستلم واحد: مفتاح AES عشوائي يُشفَّر بالمفتاح العام (RSA-OAEP) والنص يُشفَّر بذلك المفتاح.
        ''' الصيغة: Base64(مفتاح مغلّف) . نص مشفّر. لا يفتحه إلا صاحب المفتاح الخاص.
        ''' </summary>
        Public Function Seal(plain As String, recipientPublicB64 As String) As String
            Dim rootKey As Byte() = RandomBytes(32)
            Using rsa As RSA = RSA.Create()
                rsa.FromXmlString(Encoding.UTF8.GetString(Convert.FromBase64String(recipientPublicB64)))
                Dim wrapped As Byte() = rsa.Encrypt(rootKey, RSAEncryptionPadding.OaepSHA1)
                Return Convert.ToBase64String(wrapped) & "." & EncryptText(plain, rootKey)
            End Using
        End Function

        ''' <summary>يفتح ما أنتجه Seal بالمفتاح الخاص. يرمي استثناءً إن لم يكن موجهاً لهذا المفتاح أو عُبث به.</summary>
        Public Function OpenSealed(sealed As String, privateB64 As String) As String
            Dim dot As Integer = sealed.IndexOf("."c)
            If dot <= 0 Then Throw New CryptographicException("bad sealed text")
            Using rsa As RSA = RSA.Create()
                rsa.FromXmlString(Encoding.UTF8.GetString(Convert.FromBase64String(privateB64)))
                Dim rootKey As Byte() = rsa.Decrypt(Convert.FromBase64String(sealed.Substring(0, dot)), RSAEncryptionPadding.OaepSHA1)
                Return DecryptText(sealed.Substring(dot + 1).Trim(), rootKey)
            End Using
        End Function

        ''' <summary>الرسالة التي يُوقَّع عليها التحديث: الإصدار + بصمة الملف.</summary>
        Public Function UpdateMessage(version As String, sha256 As String) As Byte()
            Return Encoding.UTF8.GetBytes(version & "|" & sha256)
        End Function

        ' ---------- حزم الملفات المشفّرة ----------

        ''' <summary>يضغط مجلداً بصيغة zip ثم يشفّره. هذه هي الملفات التي تُسلَّم للعميل بعد الشراء.</summary>
        Public Function PackFolder(folder As String, key As Byte()) As Byte()
            Return Encrypt(ZipUtil.FolderToBytes(folder), key)
        End Function

        Public Sub UnpackTo(blob As Byte(), key As Byte(), destFolder As String)
            ZipUtil.ExtractBytes(Decrypt(blob, key), destFolder)
        End Sub
    End Module

    ''' <summary>ضغط وفك ضغط بواجهات .NET Framework، مع حماية من مسارات الخروج (Zip Slip).</summary>
    Public Module ZipUtil

        Public Function FolderToBytes(folder As String) As Byte()
            Dim root As String = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) & Path.DirectorySeparatorChar
            Using ms As New MemoryStream()
                Using zip As New ZipArchive(ms, ZipArchiveMode.Create, True)
                    For Each f As String In Directory.GetFiles(root, "*", SearchOption.AllDirectories)
                        Dim rel As String = f.Substring(root.Length).Replace("\"c, "/"c)
                        zip.CreateEntryFromFile(f, rel, CompressionLevel.Optimal)
                    Next
                End Using
                Return ms.ToArray()
            End Using
        End Function

        Public Sub ExtractBytes(zipBytes As Byte(), destFolder As String)
            Dim root As String = Path.GetFullPath(destFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) & Path.DirectorySeparatorChar
            Directory.CreateDirectory(root)
            Using ms As New MemoryStream(zipBytes)
                Using zip As New ZipArchive(ms, ZipArchiveMode.Read)
                    For Each entry As ZipArchiveEntry In zip.Entries
                        Dim target As String = Path.GetFullPath(Path.Combine(root, entry.FullName))
                        If Not target.StartsWith(root, StringComparison.OrdinalIgnoreCase) Then
                            Throw New InvalidDataException("Unsafe path inside archive: " & entry.FullName)
                        End If
                        If entry.FullName.EndsWith("/") OrElse entry.FullName.EndsWith("\") Then
                            Directory.CreateDirectory(target)
                        Else
                            Directory.CreateDirectory(Path.GetDirectoryName(target))
                            Using src As Stream = entry.Open()
                                Using dst As FileStream = File.Create(target)
                                    src.CopyTo(dst)
                                End Using
                            End Using
                        End If
                    Next
                End Using
            End Using
        End Sub
    End Module
End Namespace
