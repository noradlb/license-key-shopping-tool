Option Strict On

Imports KeyShopByMONSTERMC.Core

''' <summary>
''' كل نصوص لوحة الأدمن بالإنجليزية والعربية.
''' المفاتيح: t_اسم_العنصر = نص العنصر، tip_اسم_العنصر = التلميح عند تمرير الفأرة، m_... = رسائل البرنامج.
''' لإضافة لغة أو تعديل نص عدّل هذا الملف فقط.
''' </summary>
Public Module AdminStrings

    Private Sub T(name As String, en As String, ar As String)
        Loc.Add("t_" & name, en, ar)
    End Sub

    Private Sub Tip(name As String, en As String, ar As String)
        Loc.Add("tip_" & name, en, ar)
    End Sub

    Private Sub M(key As String, en As String, ar As String)
        Loc.Add("m_" & key, en, ar)
    End Sub

    Private Function J(ParamArray lines As String()) As String
        Return String.Join(vbCrLf, lines)
    End Function

    Public Sub Register()
        RegisterTexts()
        RegisterTips()
        RegisterMessages()
        RegisterGuide()
    End Sub

    ' ====================== نصوص العناصر ======================

    Private Sub RegisterTexts()
        T("MainForm", "KeyShopByMONSTERMC — Admin", "KeyShopByMONSTERMC — لوحة الأدمن")
        T("lblLanguage", "Language:", "اللغة:")
        T("tabGuide", "Guide", "الدليل")
        T("tabSettings", "Settings", "الإعدادات")
        T("tabProducts", "Products", "المنتجات")
        T("tabKeys", "Keys", "المفاتيح")
        T("tabFiles", "Files", "الملفات")
        T("tabOrders", "Orders", "الطلبات")
        T("tabPublish", "Publish update", "نشر التحديث")

        ' الإعدادات
        T("lblPrivateGist", "Secret Gist for the keys (ID or owner/id):", "Gist سري للمفاتيح (المعرّف أو owner/id):")
        T("lblPublicGist", "Public Gist for the list and updates (owner/id):", "Gist عام للقائمة والتحديثات (owner/id):")
        T("lblToken", "GitHub token (admin):", "توكن GitHub (للأدمن):")
        T("lblMaster", "Master key:", "المفتاح الرئيسي:")
        T("lblSignPriv", "Signing key (private):", "مفتاح التوقيع (خاص):")
        T("lblSignPub", "Signing key (public) for the client:", "مفتاح التوقيع (عام) للعميل:")
        T("btnGenMaster", "Generate", "توليد")
        T("btnCopyMaster", "Copy", "نسخ")
        T("btnGenSign", "Generate", "توليد")
        T("btnCopyPub", "Copy public key", "نسخ المفتاح العام")
        T("btnSaveSettings", "Save settings", "حفظ الإعدادات")
        T("btnTest", "Test connections", "اختبار الاتصالات")
        T("btnBackup", "Back up secret keys", "نسخة احتياطية للمفاتيح السرية")
        T("chkShowSecrets", "Show secrets", "إظهار الأسرار")
        T("lblSettingsNote", "Keep an offline backup of the Master key and the private Signing key. If the Master key is lost, stored keys can never be decrypted; if the Signing key is lost, customers will not accept your updates.",
                             "احتفظ بنسخة احتياطية خارج الجهاز من المفتاح الرئيسي ومفتاح التوقيع الخاص. إن ضاع المفتاح الرئيسي فلن تُفك المفاتيح المخزنة أبداً، وإن ضاع مفتاح التوقيع فلن يقبل العملاء تحديثاتك.")

        ' المنتجات
        T("lblProductsTitle", "Products", "المنتجات")
        T("lblVersionsTitle", "Versions", "الإصدارات")
        T("btnDeleteProduct", "Delete selected product", "حذف المنتج المحدد")
        T("btnDeleteVersion", "Delete version", "حذف الإصدار")
        T("lblPid", "Product ID (English letters, digits . _ -):", "معرّف المنتج (أحرف إنجليزية وأرقام . _ -):")
        T("lblPname", "Name shown to customers:", "الاسم الظاهر للعملاء:")
        T("lblPdesc", "Description:", "الوصف:")
        T("lblPprice", "Price:", "السعر:")
        T("btnAddProduct", "Add / update product", "إضافة / تحديث المنتج")
        T("lblVer", "New version for the selected product (e.g. 1.0):", "إصدار جديد للمنتج المحدد (مثل 1.0):")
        T("lblVerLabel", "Version note:", "ملاحظة الإصدار:")
        T("btnAddVersion", "Add version", "إضافة الإصدار")
        T("btnPublishCatalog", "Publish list to customers", "نشر القائمة للعملاء")
        T("lblCatalogHint", "Changes here are saved on your computer. Customers only see them after you press 'Publish list to customers'.",
                            "التغييرات هنا تُحفظ على جهازك. لا يراها العملاء إلا بعد الضغط على «نشر القائمة للعملاء».")

        ' المفاتيح
        T("lblKeyProduct", "Product:", "المنتج:")
        T("lblKeyVersion", "Version:", "الإصدار:")
        T("lblKeysHint", "Paste the keys here, one key per line:", "ألصق المفاتيح هنا، مفتاح واحد في كل سطر:")
        T("btnAddKeys", "Encrypt and upload keys", "تشفير ورفع المفاتيح")
        T("lblStockTitle", "Stock (keys left):", "المخزون (المفاتيح المتبقية):")
        T("btnRefreshStock", "Refresh stock", "تحديث المخزون")
        T("colStkProduct", "Product", "المنتج")
        T("colStkVersion", "Version", "الإصدار")
        T("colStkCount", "Keys left", "المتبقي")

        ' الملفات
        T("lblFileProduct", "Product:", "المنتج:")
        T("lblFileVersion", "Version:", "الإصدار:")
        T("lblFileSrc", "Folder with the product files (what the customer receives):", "مجلد ملفات المنتج (ما يستلمه العميل):")
        T("btnBrowseSrc", "Browse...", "استعراض...")
        T("lblFileOut", "'payloads' folder inside the customer program build you will publish:", "مجلد payloads داخل نسخة برنامج العميل التي ستنشرها:")
        T("btnBrowseOut", "Browse...", "استعراض...")
        T("btnPack", "Compress and encrypt files", "ضغط وتشفير الملفات")
        T("lblFilesNote", "The result is an encrypted file named product_version.bin. Put it in the 'payloads' folder of the customer program, then publish an update from the 'Publish update' tab. To replace the files of a version, run this again with the new files and publish a new, higher program version.",
                          "الناتج ملف مشفّر باسم المنتج_الإصدار.bin. ضعه في مجلد payloads داخل برنامج العميل ثم انشر تحديثاً من تبويب «نشر التحديث». لتبديل ملفات إصدار: أعد التنفيذ بالملفات الجديدة ثم انشر تحديثاً جديداً بإصدار أعلى للبرنامج.")

        ' الطلبات
        T("btnApprove", "Approve (deliver key)", "موافقة (تسليم المفتاح)")
        T("btnReject", "Reject", "رفض")
        T("lblOrderCode", "Paste the customer's request code(s) here (one per line), then press Import:", "الصق هنا رمز طلب العميل (رمز في كل سطر) ثم اضغط استيراد:")
        T("btnImportOrder", "Import order", "استيراد الطلب")
        T("btnCopyDelivery", "Copy delivery text", "نسخ نص التسليم")
        T("lblOrderFilter", "Show:", "عرض:")
        T("colOrdId", "No.", "الرقم")
        T("colOrdProduct", "Product", "المنتج")
        T("colOrdVersion", "Version", "الإصدار")
        T("colOrdContact", "Customer contact", "تواصل العميل")
        T("colOrdPayRef", "Payment reference", "مرجع الدفع")
        T("colOrdStatus", "Status", "الحالة")
        T("colOrdDate", "Date", "التاريخ")

        ' النشر
        T("lblBuildDir", "Customer program folder (output of 'dotnet publish' or the Release folder, with config.json and payloads):",
                         "مجلد برنامج العميل الجاهز (ناتج publish أو مجلد Release، مع config.json وpayloads):")
        T("btnBrowseBuild", "Browse...", "استعراض...")
        T("lblNewVersion", "New program version (e.g. 1.0.1):", "رقم إصدار البرنامج الجديد (مثل 1.0.1):")
        T("lblNotes", "Update notes (shown to customers):", "ملاحظات التحديث (تظهر للعملاء):")
        T("btnPublish", "Compress, sign and publish", "ضغط وتوقيع ونشر")
        T("lblPublishNote", "The version number here must equal <Version> in the customer project file before you build it, and be higher than the previously published one. Customer programs verify the digital signature before applying any update.",
                            "يجب أن يطابق رقم الإصدار هنا قيمة Version في ملف مشروع العميل قبل بنائه، وأن يكون أعلى من الإصدار المنشور سابقاً. تتحقق نسخ العملاء من التوقيع الرقمي قبل تطبيق أي تحديث.")
    End Sub

    ' ====================== التلميحات (شرح كل خاصية) ======================

    Private Sub RegisterTips()
        Tip("cmbLanguage", "Switch the interface language. Your choice is remembered.", "غيّر لغة الواجهة. يتم تذكر اختيارك.")

        Tip("txtPrivateGist", "A SECRET GitHub Gist that stores your encrypted keys. Paste its ID (the long code at the end of its address) or owner/id. Create it once at gist.github.com as a secret gist.",
                              "Gist سري من GitHub تُخزَّن فيه مفاتيحك مشفّرة. الصق معرّفه (الرمز الطويل في آخر عنوانه) أو owner/id. أنشئه مرة واحدة من gist.github.com كـ Secret gist.")
        Tip("txtPublicGist", "A PUBLIC GitHub Gist that holds the product list and the signed program updates. Write it as owner/id (your GitHub username, a slash, the Gist ID). Customers read it, so it must contain no secrets.",
                             "Gist عام من GitHub يحمل قائمة المنتجات وتحديثات البرنامج الموقّعة. اكتبه بصيغة owner/id (اسم مستخدمك في GitHub ثم / ثم معرّف الـ Gist). يقرؤه العملاء لذلك يجب ألا يحوي أي سر.")
        Tip("txtToken", "A GitHub CLASSIC personal access token with only the ""gist"" permission. (Fine-grained tokens do not support Gists.) Stored only on this computer.",
                        "توكن GitHub من نوع Classic بصلاحية gist فقط. (توكنات Fine-grained لا تدعم Gist.) يُحفظ على هذا الجهاز فقط.")
        Tip("txtMaster", "The master key that encrypts all keys and files. Press Generate once, then back it up. It never leaves this computer.",
                         "المفتاح الرئيسي الذي يشفّر كل المفاتيح والملفات. اضغط توليد مرة واحدة ثم احفظ نسخة منه. لا يغادر هذا الجهاز أبداً.")
        Tip("btnGenMaster", "Create a new random master key. Warning: keys encrypted with the old master key can no longer be read.",
                            "ينشئ مفتاحاً رئيسياً عشوائياً جديداً. تحذير: المفاتيح المشفّرة بالمفتاح القديم لن تُقرأ بعد ذلك.")
        Tip("btnCopyMaster", "Copy the master key to the clipboard (for your own backup).",
                             "ينسخ المفتاح الرئيسي إلى الحافظة (لنسختك الاحتياطية).")
        Tip("txtSignPriv", "Your PRIVATE signing key. It signs every update you publish. Never share it.",
                           "مفتاح التوقيع الخاص بك. يوقّع كل تحديث تنشره. لا تشاركه مع أحد.")
        Tip("btnGenSign", "Create a new signing key pair. Warning: customer programs built with the old public key will reject your future updates.",
                          "ينشئ زوج مفاتيح توقيع جديداً. تحذير: برامج العملاء المبنية بالمفتاح العام القديم سترفض تحديثاتك القادمة.")
        Tip("txtSignPub", "The PUBLIC signing key (not secret). Put it in Client\config.json as publicKey so customer programs can verify your updates.",
                          "مفتاح التوقيع العام (ليس سراً). ضعه في Client\config.json في الحقل publicKey لتتحقق برامج العملاء من تحديثاتك.")
        Tip("btnCopyPub", "Copy the public signing key to paste into config.json.", "ينسخ مفتاح التوقيع العام لتلصقه في config.json.")
        Tip("btnSaveSettings", "Save all settings on this computer (folder %AppData%\KeyShopByMONSTERMC_Admin).",
                               "يحفظ كل الإعدادات على هذا الجهاز (المجلد %AppData%\KeyShopByMONSTERMC_Admin).")
        Tip("btnTest", "Checks both Gists, the master key and the signing keys, and prints a report below. Run it after changing settings.",
                       "يفحص الـ Gistين والمفتاح الرئيسي ومفاتيح التوقيع ويعرض تقريراً بالأسفل. شغّله بعد أي تغيير في الإعدادات.")
        Tip("btnBackup", "Save the Master key and the signing keys to a text file. Store that file OFFLINE (USB drive); anyone who gets it can read your keys.",
                         "يحفظ المفتاح الرئيسي ومفاتيح التوقيع في ملف نصي. احفظه خارج الجهاز (فلاشة)؛ من يملكه يستطيع قراءة مفاتيحك.")
        Tip("chkShowSecrets", "Show or hide the secret values in the fields above.", "يُظهر أو يُخفي القيم السرية في الحقول أعلاه.")

        Tip("lstProducts", "Your products. Click one to edit it or to see its versions.", "منتجاتك. اضغط على منتج لتعديله أو لرؤية إصداراته.")
        Tip("lstVersions", "Versions of the selected product. Each version has its own keys and its own files.", "إصدارات المنتج المحدد. لكل إصدار مفاتيحه وملفاته الخاصة.")
        Tip("btnDeleteProduct", "Remove the product from the list. Keys already uploaded stay on GitHub. Publish the list afterwards.",
                                "يحذف المنتج من القائمة. المفاتيح المرفوعة تبقى على GitHub. انشر القائمة بعد ذلك.")
        Tip("btnDeleteVersion", "Remove the selected version from the product. Publish the list afterwards.", "يحذف الإصدار المحدد من المنتج. انشر القائمة بعد ذلك.")
        Tip("txtPid", "A short internal ID used in file names (letters, digits, dot, underscore, dash; no spaces). Cannot be changed later without re-uploading keys.",
                      "معرّف داخلي قصير يُستعمل في أسماء الملفات (أحرف وأرقام ونقطة وشرطة؛ بلا مسافات). لا يمكن تغييره لاحقاً دون إعادة رفع المفاتيح.")
        Tip("txtPname", "The product name customers see.", "اسم المنتج كما يراه العملاء.")
        Tip("txtPdesc", "A short description shown next to the product.", "وصف قصير يظهر بجانب المنتج.")
        Tip("txtPprice", "The price text shown to customers, e.g. 15$ or 150000 SYP.", "نص السعر الذي يراه العملاء، مثل 15$ أو 150000 ل.س.")
        Tip("btnAddProduct", "Create the product, or update it if the ID already exists.", "ينشئ المنتج، أو يحدّثه إن كان المعرّف موجوداً.")
        Tip("txtVer", "A version name such as 1.0 or 2024 (letters, digits, dot, underscore, dash).", "اسم إصدار مثل 1.0 أو 2024 (أحرف وأرقام ونقطة وشرطة).")
        Tip("txtVerLabel", "Optional note shown next to the version (e.g. 1 year license).", "ملاحظة اختيارية بجانب الإصدار (مثل ترخيص سنة).")
        Tip("btnAddVersion", "Add this version to the selected product.", "يضيف هذا الإصدار للمنتج المحدد.")
        Tip("btnPublishCatalog", "Upload the product list to the public Gist so customers see it.", "يرفع قائمة المنتجات إلى الـ Gist العام ليراها العملاء.")

        Tip("cmbKeyProduct", "Choose the product the keys belong to.", "اختر المنتج الذي تخصه المفاتيح.")
        Tip("cmbKeyVersion", "Choose the version the keys belong to.", "اختر الإصدار الذي تخصه المفاتيح.")
        Tip("txtKeys", "Paste license keys, one per line. Blank lines and duplicates are ignored.", "ألصق مفاتيح الترخيص، مفتاح في كل سطر. الأسطر الفارغة والمكررة تُتجاهل.")
        Tip("btnAddKeys", "Encrypts the keys with your master key and uploads them to the secret Gist.", "يشفّر المفاتيح بمفتاحك الرئيسي ويرفعها إلى الـ Gist السري.")
        Tip("lvStock", "How many unsold keys remain for each product and version. Red means 3 or fewer.", "عدد المفاتيح غير المباعة لكل منتج وإصدار. الأحمر يعني 3 أو أقل.")
        Tip("btnRefreshStock", "Read the stock of every product and version from GitHub.", "يقرأ مخزون كل منتج وإصدار من GitHub.")

        Tip("cmbFileProduct", "Choose the product whose files you are packing.", "اختر المنتج الذي ستجهّز ملفاته.")
        Tip("cmbFileVersion", "Choose the version whose files you are packing.", "اختر الإصدار الذي ستجهّز ملفاته.")
        Tip("txtFileSrc", "The folder containing everything the customer should receive after buying.", "المجلد الذي فيه كل ما يجب أن يستلمه العميل بعد الشراء.")
        Tip("btnBrowseSrc", "Pick the product files folder.", "اختر مجلد ملفات المنتج.")
        Tip("txtFileOut", "Where to write the encrypted file: the 'payloads' folder next to the customer program.", "مكان كتابة الملف المشفّر: مجلد payloads بجوار برنامج العميل.")
        Tip("btnBrowseOut", "Pick the output folder.", "اختر مجلد الإخراج.")
        Tip("btnPack", "Zips the folder and encrypts it. Customers can only open it with the key delivered to them after approval.",
                       "يضغط المجلد ويشفّره. لا يفتحه العميل إلا بالمفتاح الذي يُسلَّم له بعد الموافقة.")

        Tip("txtOrderCode", "The customer sends you a long code starting with KS1- (by WhatsApp or Telegram). Paste it here.", "يرسل لك العميل رمزاً طويلاً يبدأ بـ KS1- (عبر واتساب أو تيليجرام). الصقه هنا.")
        Tip("btnImportOrder", "Add the pasted request(s) to the Orders list as Pending.", "يضيف الطلبات الملصقة إلى القائمة بحالة معلّق.")
        Tip("btnCopyDelivery", "Copy the sealed key text of the selected approved order, to send it to the customer directly if needed. Only that customer can open it.", "ينسخ نص المفتاح المغلّف للطلب المحدد، لترسله للعميل مباشرة عند الحاجة. لا يفتحه غير ذلك العميل.")
        Tip("btnApprove", "Use ONLY after you confirmed the payment arrived. Takes one key from stock, seals it for that customer and publishes it; the customer program picks it up by itself.",
                          "استعمله فقط بعد التأكد من وصول الدفع. يسحب مفتاحاً من المخزون ويسلّمه للعميل.")
        Tip("btnReject", "Reject the selected pending order (wrong or missing payment).", "يرفض الطلب المعلّق المحدد (دفع خاطئ أو غير موجود).")
        Tip("cmbOrderFilter", "Which orders to show.", "أي الطلبات تُعرض.")
        Tip("lvOrders", "Imported customer orders. Compare the payment reference with your Sham Cash history before approving.", "طلبات العملاء. قارن مرجع الدفع مع سجل شام كاش قبل الموافقة.")

        Tip("txtBuildDir", "The finished customer program folder (with the .exe, config.json and payloads).", "مجلد برنامج العميل الجاهز (فيه ملف exe وconfig.json وpayloads).")
        Tip("btnBrowseBuild", "Pick the customer program folder.", "اختر مجلد برنامج العميل.")
        Tip("txtNewVersion", "The new program version, higher than the last published (format 1.0.1).", "رقم إصدار البرنامج الجديد، أعلى من آخر إصدار منشور (الشكل 1.0.1).")
        Tip("txtNotes", "What changed. Customers read this before updating.", "ما الذي تغيّر. يقرؤه العملاء قبل التحديث.")
        Tip("btnPublish", "Zips the folder, signs it with your private key and publishes it. Customer programs update themselves on next start.",
                          "يضغط المجلد ويوقّعه بمفتاحك الخاص وينشره. تحدّث برامج العملاء نفسها عند التشغيل التالي.")
    End Sub

    ' ====================== رسائل البرنامج ======================

    Private Sub RegisterMessages()
        M("ready", "Ready", "جاهز")
        M("title_error", "Error", "خطأ")
        M("title_confirm", "Confirm", "تأكيد")
        M("title_info", "Information", "معلومات")
        M("setup_progress", "Setup: {0} of {1} settings complete — see the Guide and Settings tabs", "الإعداد: اكتمل {0} من {1} — راجع تبويبي الدليل والإعدادات")
        M("setup_done", "✓ Setup complete", "✓ الإعداد مكتمل")
        M("saved", "Settings saved", "تم حفظ الإعدادات")
        M("master_exists", "A master key already exists. Generating a new one makes previously stored keys unreadable. Continue?",
                           "يوجد مفتاح رئيسي حالياً. توليد مفتاح جديد سيجعل المفاتيح المخزنة سابقاً غير قابلة للفك. متابعة؟")
        M("master_generated", "Generated. Copy it now and store an offline backup (button below).",
                              "تم التوليد. انسخه الآن واحفظ نسخة احتياطية خارج الجهاز (الزر بالأسفل).")
        M("sign_exists", "A signing key already exists. If you change it, customer programs built before will reject your updates. Continue?",
                         "يوجد مفتاح توقيع حالياً. إن غيّرته فلن تقبل نسخ العملاء الحالية تحديثاتك. متابعة؟")
        M("copied", "Copied to clipboard", "تم النسخ إلى الحافظة")
        M("nothing_to_copy", "Nothing to copy yet.", "لا يوجد ما يُنسخ بعد.")

        M("id_invalid", "The ID must contain only English letters, digits and . _ - (up to 64 characters).",
                        "المعرّف يجب أن يكون أحرفاً إنجليزية وأرقاماً و . _ - فقط (حتى 64 حرفاً).")
        M("select_product", "Select a product from the list first.", "اختر منتجاً من القائمة أولاً.")
        M("ver_invalid", "Version: English letters, digits and . _ - only.", "رقم الإصدار: أحرف إنجليزية وأرقام و . _ - فقط.")
        M("ver_exists", "This version already exists.", "هذا الإصدار موجود.")
        M("product_saved", "Product saved: {0}", "تم حفظ المنتج: {0}")
        M("version_added", "Version added: {0}", "تمت إضافة الإصدار: {0}")
        M("confirm_del_product", "Delete product '{0}' from the list? (Keys already uploaded stay on GitHub.)", "حذف المنتج '{0}' من القائمة؟ (المفاتيح المرفوعة تبقى على GitHub.)")
        M("confirm_del_version", "Delete version '{0}'?", "حذف الإصدار '{0}'؟")
        M("deleted", "Deleted. Remember to publish the list.", "تم الحذف. لا تنس نشر القائمة.")
        M("select_version", "Select a version first.", "اختر إصداراً أولاً.")
        M("catalog_publishing", "Publishing the list...", "جارٍ نشر القائمة...")
        M("catalog_published", "Product list published", "تم نشر قائمة المنتجات")
        M("need_public_settings", "Complete the Settings first (public Gist as owner/id, token and signing key) and save them.",
                                  "أكمل الإعدادات أولاً (الـ Gist العام بصيغة owner/id والتوكن ومفتاح التوقيع) واحفظها.")
        M("need_key_settings", "Complete the Settings first (secret Gist, token and master key) and save them.",
                               "أكمل الإعدادات أولاً (الـ Gist السري والتوكن والمفتاح الرئيسي) واحفظها.")

        M("choose_pv", "Choose the product and the version.", "اختر المنتج والإصدار.")
        M("keys_count", "Keys entered: {0}", "عدد المفاتيح المُدخلة: {0}")
        M("encrypting", "Encrypting and uploading...", "جارٍ التشفير والرفع...")
        M("keys_added", "{0} key(s) added (duplicates ignored)", "تمت إضافة {0} مفتاح (المكرر تم تجاهله)")
        M("stock_loading", "Reading stock...", "جارٍ قراءة المخزون...")
        M("stock_done", "Stock updated", "تم تحديث المخزون")

        M("files_choose", "Choose the files folder and the output folder.", "اختر مجلد الملفات ومجلد الإخراج.")
        M("need_master", "Add the master key in Settings first.", "أضف المفتاح الرئيسي في الإعدادات أولاً.")
        M("packed", "Done: {0} ({1} KB)", "تم: {0} ({1} KB)")

        M("orders_loading", "Loading orders...", "جارٍ جلب الطلبات...")
        M("orders_count", "Orders shown: {0}", "الطلبات المعروضة: {0}")
        M("new_orders", "New order received!", "وصل طلب جديد!")
        M("paste_code", "Paste a request code first.", "الصق رمز الطلب أولاً.")
        M("order_imported", "Orders imported: {0}", "عدد الطلبات المستوردة: {0}")
        M("approving", "Approving and publishing...", "جارٍ الموافقة والنشر...")
        M("no_delivery", "This order has no delivery text yet (approve it first).", "لا يوجد نص تسليم لهذا الطلب بعد (وافق عليه أولاً).")
        M("delivery_copied", "Delivery text copied", "تم نسخ نص التسليم")
        M("select_order", "Select an order first.", "اختر طلباً أولاً.")
        M("not_pending", "Only pending orders can be approved or rejected.", "يمكن فقط قبول أو رفض الطلبات المعلّقة.")
        M("confirm_approve", "Did the payment arrive in your account?" & vbCrLf & "This takes one key from stock and delivers it to the customer." & vbCrLf & vbCrLf & "Product: {0} {1}" & vbCrLf & "Customer: {2}" & vbCrLf & "Payment reference: {3}",
                             "هل وصل الدفع إلى حسابك؟" & vbCrLf & "سيُسحب مفتاح من المخزون ويُسلَّم للعميل." & vbCrLf & vbCrLf & "المنتج: {0} {1}" & vbCrLf & "العميل: {2}" & vbCrLf & "مرجع الدفع: {3}")
        M("approved", "Approved and key delivered", "تمت الموافقة وتسليم المفتاح")
        M("rejected", "Order rejected", "تم رفض الطلب")

        M("choose_build", "Choose the customer program folder.", "اختر مجلد برنامج العميل.")
        M("version_bad", "Invalid version number. Use the form 1.0.1", "رقم الإصدار غير صالح. استخدم الشكل 1.0.1")
        M("publish_confirm", "Version {0} will be published to ALL customers. Continue?", "سيُنشر الإصدار {0} لجميع العملاء. متابعة؟")
        M("publishing", "Compressing, signing and uploading...", "جارٍ الضغط والتوقيع والرفع...")
        M("published", "Version {0} published", "تم نشر الإصدار {0}")
        M("publish_done", "Published successfully.", "تم النشر بنجاح.")

        M("test_running", "Testing...", "جارٍ الاختبار...")
        M("test_not_set", "✗ {0}: not set", "✗ {0}: غير مُدخل")
        M("test_private_ok", "✓ Keys Gist OK (secret, you own it)", "✓ Gist المفاتيح سليم (سري وتملكه)")
        M("test_private_missing", "✗ Keys Gist not found, or the token cannot see it", "✗ Gist المفاتيح غير موجود أو أن التوكن لا يصل إليه")
        M("test_private_public", "⚠ The keys Gist is PUBLIC (listed on your profile). Keys are encrypted, but create a SECRET Gist instead.", "⚠ Gist المفاتيح عام (يظهر في ملفك). المفاتيح مشفّرة لكن الأفضل إنشاء Gist سري.")
        M("test_private_nowrite", "✗ This Gist does not belong to the account of the token (cannot write)", "✗ هذا الـ Gist لا يتبع حساب التوكن (لا يمكن الكتابة)")
        M("test_public_ok", "✓ Updates Gist OK (you own it)", "✓ Gist التحديثات سليم (وتملكه)")
        M("test_public_missing", "✗ Updates Gist not found, or the token cannot see it", "✗ Gist التحديثات غير موجود أو أن التوكن لا يصل إليه")
        M("test_public_private", "⚠ The updates Gist is SECRET: it works for anyone with the link, but a Public Gist is recommended.", "⚠ Gist التحديثات سري: يعمل لمن لديه الرابط، لكن يُفضّل أن يكون عاماً.")
        M("test_public_owner", "✗ Write the public Gist as owner/id (your GitHub username, a slash, the Gist ID).", "✗ اكتب الـ Gist العام بصيغة owner/id (اسم مستخدمك في GitHub ثم / ثم المعرّف).")
        M("test_public_nowrite", "✗ This Gist does not belong to the account of the token (cannot write)", "✗ هذا الـ Gist لا يتبع حساب التوكن (لا يمكن الكتابة)")
        M("test_master_ok", "✓ Master key format is valid", "✓ صيغة المفتاح الرئيسي سليمة")
        M("test_master_bad", "✗ The master key is not valid (it must be 32 random bytes in Base64). Press Generate.", "✗ المفتاح الرئيسي غير صالح (يجب أن يكون 32 بايت عشوائياً بصيغة Base64). اضغط توليد.")
        M("test_sign_ok", "✓ Signing keys work (sign and verify test passed)", "✓ مفاتيح التوقيع تعمل (نجح اختبار التوقيع والتحقق)")
        M("test_sign_bad", "✗ Signing keys are invalid. Press Generate next to the private signing key.", "✗ مفاتيح التوقيع غير صالحة. اضغط توليد بجانب مفتاح التوقيع الخاص.")
        M("test_done", "Test finished.", "انتهى الاختبار.")
        M("test_failed_line", "✗ {0}: {1}", "✗ {0}: {1}")

        M("backup_title", "Save the backup of your secret keys", "حفظ النسخة الاحتياطية للمفاتيح السرية")
        M("backup_saved", "Backup saved: {0}" & vbCrLf & "Keep this file OFFLINE and private.", "تم حفظ النسخة: {0}" & vbCrLf & "احتفظ بهذا الملف خارج الجهاز وبشكل خاص.")
        M("backup_empty", "There are no secret keys to back up yet.", "لا توجد مفاتيح سرية لعمل نسخة منها بعد.")
        M("backup_header", "KeyShopByMONSTERMC — SECRET KEYS BACKUP. Keep offline. Anyone with this file can read your stored keys and sign updates.",
                           "KeyShopByMONSTERMC — نسخة احتياطية للمفاتيح السرية. احتفظ بها خارج الجهاز. من يملك هذا الملف يستطيع قراءة مفاتيحك المخزنة وتوقيع التحديثات.")
        M("filter_pending", "Pending", "المعلّقة")
        M("filter_approved", "Approved", "الموافق عليها")
        M("filter_rejected", "Rejected", "المرفوضة")
        M("filter_all", "All", "الكل")
    End Sub

    ' ====================== دليل الاستخدام الكامل ======================

    Private Sub RegisterGuide()
        Dim en As String =
            J("KeyShopByMONSTERMC — ADMIN GUIDE",
              "=================================",
              "",
              "WHAT THIS PROGRAM DOES",
              "This is the seller's control panel. You add the software products you resell, store their license keys encrypted in a GitHub Gist, approve customer orders after you receive the payment, and publish updates to the customer program. No server is needed: everything lives in these two programs and two Gists.",
              "",
              "HOW A SALE WORKS",
              "  1. The customer chooses a product in the customer program, pays you (Sham Cash), and enters their contact and the payment transaction number.",
              "  2. The customer program makes a long REQUEST CODE (starts with KS1-) and copies it. The customer sends it to you by WhatsApp/Telegram.",
              "  3. You paste the code in the Orders tab and press Import. You check the payment in Sham Cash, then press Approve.",
              "  4. The panel takes one key from stock, seals it so ONLY that customer can open it, and publishes it in the public Gist.",
              "  5. The customer program finds it by itself (every 30 s) and shows the key and unlocks the product files.",
              "",
              "FIRST-TIME SETUP (the bar at the top shows your progress)",
              "  1. At gist.github.com create two Gists with any file inside: one SECRET (keys) and one PUBLIC (list, updates and deliveries). Copy the ID of each (the code at the end of the address).",
              "  2. Create ONE GitHub token: Settings > Developer settings > Personal access tokens > Tokens (classic) > permission 'gist' only. (Fine-grained tokens do NOT work with Gists.)",
              "  3. In the Settings tab fill every field, press Generate for the Master key and the Signing key, then Save.",
              "  4. Press 'Back up secret keys' and keep the file OFFLINE (USB drive).",
              "  5. Press 'Test connections'. Every line should start with a check mark.",
              "  6. Copy the public signing key into Client\config.json (publicKey), and the public Gist (owner/id) into publicGist, then build the customer program.",
              "",
              "SETTINGS TAB — every field",
              "  • Secret Gist for the keys: where encrypted keys are stored (ID or owner/id).",
              "  • Public Gist for the list and updates: write it as owner/id (your GitHub username, a slash, the Gist ID).",
              "  • GitHub token: Classic token with the gist permission. Stored only on this computer, never put in the customer program.",
              "  • Master key: encrypts the keys and the product files. Only on this computer.",
              "  • Signing key (private): signs your updates. Never share it.",
              "  • Signing key (public): goes into the customer program so it can verify updates are really yours.",
              "  • Buttons: Save settings | Test connections (full health check) | Back up secret keys | Show secrets.",
              "",
              "PRODUCTS TAB",
              "  1. Type a Product ID (letters/digits, no spaces), a name, a description and a price, then 'Add / update product'.",
              "  2. Select the product, type a version (for example 1.0) and press 'Add version'. Every version has its own keys and files.",
              "  3. Press 'Publish list to customers' so customers can see the changes.",
              "  • Deleting a product or version only removes it from the list; keys already uploaded stay in the Gist.",
              "",
              "KEYS TAB",
              "  • Choose product and version, paste the keys (one per line), press 'Encrypt and upload keys'. Duplicates and blank lines are ignored.",
              "  • The Stock table shows the keys left for every product/version. Red = 3 or fewer: add more soon.",
              "",
              "FILES TAB (only for products that include files)",
              "  • Choose product and version, pick the folder with the files, pick the 'payloads' folder next to the customer program, press 'Compress and encrypt files'.",
              "  • The encrypted file is useless without the key delivered to the customer after approval.",
              "  • To replace the files of a version: pack again, then publish a new program version in the Publish tab.",
              "",
              "ORDERS TAB",
              "  • Paste the customer's request code and press 'Import order' (you can paste several, one per line).",
              "  • Select the order, check the payment, press 'Approve' (or 'Reject').",
              "  • 'Copy delivery text' copies the sealed key so you can also send it to the customer directly.",
              "  • Orders are saved on this computer only. Use the filter to see approved/rejected/all.",
              "",
              "PUBLISH UPDATE TAB",
              "  1. Build the customer program (Release) and put the encrypted payloads into its 'payloads' folder.",
              "  2. Select that folder, enter a version higher than the last one (it must equal AssemblyVersion of the Client project), add notes.",
              "  3. Press 'Compress, sign and publish'. Customers are offered the update when they open their program.",
              "",
              "SECURITY RULES",
              "  • Never share the Master key, the private Signing key or the token. Keep the offline backup.",
              "  • Keep the keys Gist link private. Approve an order ONLY after you saw the money.",
              "  • Use two-factor authentication on GitHub.",
              "",
              "TROUBLESHOOTING",
              "  • 'GitHub rejected the token': create a new Classic token with the gist permission and save it in Settings.",
              "  • 'Out of stock': add keys for that product/version in the Keys tab.",
              "  • 'Not a valid order request code': ask the customer to copy the code again, whole.",
              "  • 'Cannot reach the server': check your internet connection.",
              "  • Customers do not see a new product: press 'Publish list to customers'.",
              "  • The customer does not see the key: wait a few minutes (GitHub caches), and check their config.json publicGist is the same public Gist.")
        Dim ar As String =
            J("KeyShopByMONSTERMC — Admin Guide",
              "=================================",
              "",
              "ماذا يفعل هذا البرنامج",
              "هذه لوحة تحكم البائع. تضيف المنتجات التي تبيعها، وتخزّن مفاتيح ترخيصها مشفّرة في GitHub Gist، وتوافق على طلبات العملاء بعد وصول الدفع، وتنشر تحديثات برنامج العميل. لا حاجة لأي خادم: كل شيء في هذين البرنامجين وGistين.",
              "",
              "كيف تتم البيعة",
              "  1. يختار العميل منتجاً في برنامجه، ويدفع لك (شام كاش)، ويكتب وسيلة تواصله ورقم عملية الدفع.",
              "  2. ينشئ برنامج العميل «رمز طلب» طويلاً (يبدأ بـ KS1-) وينسخه. يرسله لك العميل عبر واتساب/تيليجرام.",
              "  3. تلصق الرمز في تبويب الطلبات وتضغط استيراد. تتحقق من الدفع في شام كاش ثم تضغط موافقة.",
              "  4. تسحب اللوحة مفتاحاً من المخزون وتغلّفه بحيث لا يفتحه إلا ذلك العميل، وتنشره في الـ Gist العام.",
              "  5. يجده برنامج العميل تلقائياً (كل 30 ثانية) فيعرض المفتاح ويفتح ملفات المنتج.",
              "",
              "الإعداد لأول مرة (الشريط في الأعلى يعرض تقدّمك)",
              "  1. من gist.github.com أنشئ Gistين بأي ملف داخلهما: واحد سري (Secret) للمفاتيح وواحد عام (Public) للقائمة والتحديثات والتسليم. انسخ معرّف كل منهما (الرمز في آخر العنوان).",
              "  2. أنشئ توكناً واحداً: Settings > Developer settings > Personal access tokens > Tokens (classic) > صلاحية gist فقط. (توكنات Fine-grained لا تعمل مع Gist.)",
              "  3. في تبويب الإعدادات املأ كل الحقول، واضغط توليد للمفتاح الرئيسي ولمفتاح التوقيع، ثم احفظ.",
              "  4. اضغط «نسخة احتياطية للمفاتيح السرية» واحتفظ بالملف خارج الجهاز (فلاشة).",
              "  5. اضغط «اختبار الاتصالات». يجب أن يبدأ كل سطر بعلامة صح.",
              "  6. انسخ مفتاح التوقيع العام إلى Client\config.json (publicKey) والـ Gist العام (owner/id) إلى publicGist، ثم ابنِ برنامج العميل.",
              "",
              "تبويب الإعدادات — كل حقل",
              "  • Gist السري للمفاتيح: مكان تخزين المفاتيح المشفّرة (المعرّف أو owner/id).",
              "  • Gist العام للقائمة والتحديثات: اكتبه بصيغة owner/id (اسم مستخدمك في GitHub ثم / ثم المعرّف).",
              "  • توكن GitHub: توكن Classic بصلاحية gist. يُحفظ على هذا الجهاز فقط ولا يوضع أبداً في برنامج العميل.",
              "  • المفتاح الرئيسي: يشفّر المفاتيح وملفات المنتجات. على هذا الجهاز فقط.",
              "  • مفتاح التوقيع (خاص): يوقّع تحديثاتك. لا تشاركه مع أحد.",
              "  • مفتاح التوقيع (عام): يوضع في برنامج العميل ليتحقق أن التحديث منك فعلاً.",
              "  • الأزرار: حفظ الإعدادات | اختبار الاتصالات (فحص شامل) | نسخة احتياطية للمفاتيح السرية | إظهار الأسرار.",
              "",
              "تبويب المنتجات",
              "  1. اكتب معرّف المنتج (أحرف وأرقام بلا مسافات) والاسم والوصف والسعر، ثم «إضافة / تحديث المنتج».",
              "  2. حدّد المنتج واكتب إصداراً (مثل 1.0) واضغط «إضافة الإصدار». لكل إصدار مفاتيحه وملفاته.",
              "  3. اضغط «نشر القائمة للعملاء» ليرى العملاء التغييرات.",
              "  • حذف منتج أو إصدار يزيله من القائمة فقط؛ المفاتيح المرفوعة سابقاً تبقى في الـ Gist.",
              "",
              "تبويب المفاتيح",
              "  • اختر المنتج والإصدار، والصق المفاتيح (مفتاح في كل سطر)، واضغط «تشفير ورفع المفاتيح». المكرر والأسطر الفارغة تُتجاهل.",
              "  • جدول المخزون يعرض المتبقي لكل منتج/إصدار. اللون الأحمر = 3 أو أقل: أضف المزيد قريباً.",
              "",
              "تبويب الملفات (للمنتجات التي تتضمن ملفات فقط)",
              "  • اختر المنتج والإصدار، واختر مجلد الملفات، واختر مجلد payloads بجوار برنامج العميل، ثم «ضغط وتشفير الملفات».",
              "  • الملف المشفّر لا قيمة له بدون المفتاح الذي يُسلَّم للعميل بعد الموافقة.",
              "  • لتبديل ملفات إصدار: أعد التجهيز ثم انشر إصداراً جديداً للبرنامج من تبويب النشر.",
              "",
              "تبويب الطلبات",
              "  • الصق رمز طلب العميل واضغط «استيراد الطلب» (يمكن لصق عدة رموز، رمز في كل سطر).",
              "  • حدّد الطلب، تحقق من الدفع، ثم اضغط «موافقة» (أو «رفض»).",
              "  • «نسخ نص التسليم» ينسخ المفتاح المغلّف لترسله للعميل مباشرة أيضاً إن أردت.",
              "  • الطلبات محفوظة على هذا الجهاز فقط. المرشّح يعرض الموافق عليها/المرفوضة/الكل.",
              "",
              "تبويب نشر التحديث",
              "  1. ابنِ برنامج العميل (Release) وضع ملفات payloads المشفّرة في مجلد payloads بداخله.",
              "  2. حدّد هذا المجلد، واكتب إصداراً أعلى من السابق (يجب أن يساوي AssemblyVersion في مشروع Client)، وأضف ملاحظات.",
              "  3. اضغط «ضغط وتوقيع ونشر». يُعرض التحديث على العملاء عند فتح برنامجهم.",
              "",
              "قواعد الأمان",
              "  • لا تشارك المفتاح الرئيسي ولا مفتاح التوقيع الخاص ولا التوكن. احتفظ بالنسخة الاحتياطية خارج الجهاز.",
              "  • أبقِ رابط Gist المفاتيح سرياً. لا توافق على طلب إلا بعد رؤية المال فعلاً.",
              "  • فعّل المصادقة الثنائية على GitHub.",
              "",
              "حل المشاكل",
              "  • «رفض GitHub التوكن»: أنشئ توكن Classic جديداً بصلاحية gist واحفظه في الإعدادات.",
              "  • «نفد المخزون»: أضف مفاتيح لذلك المنتج/الإصدار من تبويب المفاتيح.",
              "  • «رمز الطلب غير صالح»: اطلب من العميل نسخ الرمز كاملاً مرة أخرى.",
              "  • «تعذّر الاتصال بالخادم»: تحقق من الإنترنت.",
              "  • العملاء لا يرون منتجاً جديداً: اضغط «نشر القائمة للعملاء».",
              "  • العميل لا يرى المفتاح: انتظر بضع دقائق (كاش GitHub)، وتأكد أن publicGist في config.json هو نفس الـ Gist العام.")
        Loc.Add("m_guide", en, ar)
    End Sub
End Module
