Option Strict On

Imports KeyShopByMONSTERMC.Core

''' <summary>كل نصوص برنامج العميل بالإنجليزية والعربية (t_ = نص عنصر، tip_ = تلميح، m_ = رسالة).</summary>
Public Module ClientStrings

    Private Sub T(name As String, en As String, ar As String)
        Loc.Add("t_" & name, en, ar)
    End Sub

    Private Sub Tip(name As String, en As String, ar As String)
        Loc.Add("tip_" & name, en, ar)
    End Sub

    Private Sub M(key As String, en As String, ar As String)
        Loc.Add("m_" & key, en, ar)
    End Sub

    Public Sub Register()
        T("MainForm", "KeyShopByMONSTERMC", "KeyShopByMONSTERMC")
        T("lblLanguage", "Language:", "اللغة:")
        T("tabShop", "Shop", "المتجر")
        T("tabHelp", "Help", "المساعدة")
        T("lblProducts", "1) Choose a product:", "1) اختر منتجاً:")
        T("colPName", "Product", "المنتج")
        T("colPVersion", "Version", "الإصدار")
        T("colPDesc", "Description", "الوصف")
        T("colPPrice", "Price", "السعر")
        T("btnBuy", "2) Buy the selected product", "2) شراء المنتج المحدد")
        T("lblOrders", "3) My orders:", "3) طلباتي:")
        T("colOName", "Product", "المنتج")
        T("colOVersion", "Version", "الإصدار")
        T("colOStatus", "Status", "الحالة")
        T("btnRefresh", "Check order status", "تحديث حالة الطلبات")
        T("btnUnpack", "Extract product files", "استخراج ملفات المنتج")
        T("lblKey", "Your license key:", "مفتاح الترخيص الخاص بك:")
        T("btnCopyCode", "Copy request code", "نسخ رمز الطلب")
        T("btnCopy", "Copy key", "نسخ المفتاح")

        T("BuyForm", "Purchase request", "طلب شراء")
        T("lblPayTitle", "How to pay:", "طريقة الدفع:")
        T("lblContact", "Your contact (phone number or Telegram username):", "وسيلة تواصل معك (رقم هاتف أو معرّف تيليجرام):")
        T("lblPayRef", "Payment transaction number:", "رقم عملية الدفع:")
        T("lblHint", "Pay first, then enter the transaction number. The seller checks the payment and approves your order.", "ادفع أولاً ثم أدخل رقم العملية. يتحقق البائع من الدفع ويوافق على طلبك.")
        T("btnOk", "Send request", "إرسال الطلب")
        T("btnCancel", "Cancel", "إلغاء")

        Tip("cmbLanguage", "Switch the interface language.", "غيّر لغة الواجهة.")
        Tip("lvProducts", "The products you can buy. Click one to select it.", "المنتجات المتاحة للشراء. اضغط على منتج لتحديده.")
        Tip("btnBuy", "Opens the purchase form: you see how to pay, then send your request.", "يفتح نموذج الشراء: ترى طريقة الدفع ثم ترسل طلبك.")
        Tip("lvOrders", "Your orders. Select an approved order to see its key.", "طلباتك. حدّد طلباً تمت الموافقة عليه لترى مفتاحه.")
        Tip("btnRefresh", "Ask the server whether the seller has approved your pending orders. This also happens automatically every 30 seconds.", "يسأل الخادم هل وافق البائع على طلباتك المعلّقة. يحدث ذلك تلقائياً كل 30 ثانية أيضاً.")
        Tip("btnUnpack", "Decrypt the product files of the selected approved order into a folder you choose.", "يفك تشفير ملفات المنتج للطلب المحدد ويضعها في مجلد تختاره.")
        Tip("txtKey", "The license key of the selected approved order.", "مفتاح الترخيص للطلب المحدد الذي تمت الموافقة عليه.")
        Tip("btnCopyCode", "Copy the request code of the selected order again, to send it to the seller.", "ينسخ رمز طلبك المحدد مرة أخرى لترسله للبائع.")
        Tip("btnCopy", "Copy the key to the clipboard.", "ينسخ المفتاح إلى الحافظة.")
        Tip("txtContact", "How the seller can reach you if there is a problem.", "كيف يتواصل معك البائع إن وُجدت مشكلة.")
        Tip("txtPayRef", "The transaction number you received after paying.", "رقم العملية الذي حصلت عليه بعد الدفع.")
        Tip("btnOk", "Send the purchase request to the seller.", "يرسل طلب الشراء إلى البائع.")

        M("ready", "Ready", "جاهز")
        M("title_error", "Error", "خطأ")
        M("title_update", "Update", "تحديث")
        M("config_missing", "config.json was not found next to the program.", "ملف config.json غير موجود بجوار البرنامج.")
        M("checking_update", "Checking for updates...", "جارٍ التحقق من التحديثات...")
        M("update_available", "A new version {0} is available (current {1}).", "يتوفر إصدار جديد {0} (الحالي {1}).")
        M("update_ask", "Update now?", "هل تريد التحديث الآن؟")
        M("update_downloading", "Downloading the update and verifying its signature...", "جارٍ تنزيل التحديث والتحقق من توقيعه...")
        M("update_failed", "Could not check for updates: {0}", "تعذّر التحقق من التحديث: {0}")
        M("loading_products", "Loading the product list...", "جارٍ جلب قائمة المنتجات...")
        M("select_product", "Select a product from the list first.", "اختر منتجاً من القائمة أولاً.")
        M("order_sending", "Sending your request...", "جارٍ إرسال الطلب...")
        M("order_sent", "Request created. Send the request code to the seller.", "تم إنشاء الطلب. أرسل رمز الطلب للبائع.")
        M("code_copied", "Your request code was copied. Paste it in a message to the seller (WhatsApp / Telegram). After the seller approves, your key appears here automatically.", "تم نسخ رمز طلبك. الصقه في رسالة للبائع (واتساب / تيليجرام). بعد موافقته يظهر مفتاحك هنا تلقائياً.")
        M("code_copied_short", "Request code copied", "تم نسخ رمز الطلب")
        M("select_order", "Select an order first.", "اختر طلباً أولاً.")
        M("fields_required", "Please fill in both fields.", "يرجى تعبئة الحقلين.")
        M("refreshing", "Updating orders...", "جارٍ تحديث الطلبات...")
        M("refreshed", "Updated", "تم التحديث")
        M("order_approved", "Your order was approved! Select it to see your key.", "تمت الموافقة على طلبك! حدّده لترى مفتاحك.")
        M("copied", "Key copied", "تم نسخ المفتاح")
        M("select_approved", "Select an approved order first.", "اختر طلباً تمت الموافقة عليه.")
        M("payload_missing", "The files of this version are not in your copy. Update the program and try again.", "ملفات هذا الإصدار غير موجودة في نسختك. حدّث البرنامج ثم أعد المحاولة.")
        M("choose_folder", "Choose the folder to extract the files into", "اختر المجلد الذي ستُستخرج إليه الملفات")
        M("extracted", "Files extracted to {0}", "تم استخراج الملفات إلى {0}")

        Dim en As String = String.Join(vbCrLf, New String() {
            "HOW TO BUY",
            "  1. In the Shop tab, select a product.",
            "  2. Press 'Buy'. Pay as shown, then enter your contact and the payment transaction number. A request code is copied: send it to the seller (WhatsApp/Telegram). Use 'Copy request code' to copy it again.",
            "  3. Wait for the seller to approve. The status updates by itself within a few minutes (or press 'Check order status').",
            "  4. When approved, select the order: your license key appears. Press 'Copy key'.",
            "  5. If the product includes files, press 'Extract product files' and choose a folder.",
            "",
            "GOOD TO KNOW",
            "  • Your orders are saved on this computer, so you can close the program and come back later.",
            "  • The program updates itself: when a new version exists you will be asked. Updates are digitally signed and checked before use.",
            "  • Wrong payment number or no payment: the seller will reject the order.",
            "  • Keep your key private. Do not share it."})
        Dim ar As String = String.Join(vbCrLf, New String() {
            "طريقة الشراء",
            "  1. في تبويب المتجر اختر منتجاً.",
            "  2. اضغط «شراء». ادفع كما هو موضّح ثم أدخل وسيلة تواصلك ورقم عملية الدفع. سيُنسخ رمز الطلب: أرسله للبائع (واتساب/تيليجرام). يمكنك نسخه مرة أخرى بزر «نسخ رمز الطلب».",
            "  3. انتظر موافقة البائع. تتحدث الحالة تلقائياً خلال دقائق (أو اضغط «تحديث حالة الطلبات»).",
            "  4. عند الموافقة حدّد الطلب فيظهر مفتاح الترخيص. اضغط «نسخ المفتاح».",
            "  5. إن كان المنتج يتضمن ملفات اضغط «استخراج ملفات المنتج» واختر مجلداً.",
            "",
            "معلومات مفيدة",
            "  • طلباتك محفوظة على هذا الجهاز، يمكنك إغلاق البرنامج والعودة لاحقاً.",
            "  • البرنامج يحدّث نفسه: عند وجود إصدار جديد سيُطلب منك التحديث. التحديثات موقّعة رقمياً ويُتحقق منها قبل التطبيق.",
            "  • إن كان رقم الدفع خاطئاً أو لم يتم الدفع فسيرفض البائع الطلب.",
            "  • أبقِ مفتاحك سرياً ولا تشاركه."})
        Loc.Add("m_help", en, ar)
    End Sub
End Module
