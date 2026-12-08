Option Strict On

Imports System.Globalization
Imports System.Net
Imports System.Windows.Forms
Imports KeyShopByMONSTERMC.Core

Module Program
    <STAThread>
    Sub Main()
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Try
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or CType(12288, SecurityProtocolType)
        Catch
        End Try

        AdminStrings.Register()
        Dim def As String = If(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName = "ar", "ar", "en")
        Dim saved As String = AdminSettings.Load().Language
        Loc.Current = If(saved = "ar" OrElse saved = "en", saved, def)

        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New MainForm())
    End Sub
End Module
