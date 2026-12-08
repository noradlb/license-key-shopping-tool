Option Strict On

Imports System.Globalization
Imports System.Net
Imports System.Windows.Forms
Imports KeyShopByMONSTERMC.Core

Module Program
    <STAThread>
    Sub Main()
        ' TLS 1.2 مطلوب لـ GitHub وCloudflare على .NET Framework (القيمة 12288 = TLS 1.3 إن كان مدعوماً)
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Try
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or CType(12288, SecurityProtocolType)
        Catch
        End Try

        ClientStrings.Register()
        ' أول تشغيل: لغة النظام. بعده: آخر لغة اختارها المستخدم
        Dim def As String = If(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName = "ar", "ar", "en")
        Loc.Current = LocalStore.GetPref("language", def)

        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New MainForm())
    End Sub
End Module
