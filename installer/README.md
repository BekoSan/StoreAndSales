# المثبّت (Inno Setup)

يُنتج ملفاً واحداً `installer\Output\StoreAndSales-Setup-<الإصدار>-<full|update>.exe`.

| النوع | محتواه | متى |
|---|---|---|
| `update` | البرنامج فقط، **لا يمس** قاعدة العميل ولا التفعيل | تحديث عميل قائم |
| `full` | البرنامج + قاعدة نظيفة (`payload\DB`) | عميل جديد |

في الحالتين: إن وُجدت قاعدة العميل لا تُستبدل أبداً (حتى في النسخة full). وعند أول تشغيل بعد التحديث يرقّي البرنامج القاعدة تلقائياً (بنسخة احتياطية قبلها).

## ما يفعله المثبّت

- يتطلب مسؤولاً، ويثبّت في `C:\StoreAndSales` افتراضياً (مجلد قابل للكتابة لأن القاعدة والتفعيل والسجل والنسخ الاحتياطية بجوار البرنامج).
- يغلق البرنامج إن كان يعمل.
- يحفظ نسخة من `StoreAndSalesApp.exe.config` القديمة بجانبها (`.bak`) قبل استبدالها.
- يتحقق من: .NET Framework 4.7.1، SQL Server LocalDB (2016 أو أحدث)، Crystal Reports Runtime 13.0.4000. إن غاب أحدها وكان ملف MSI في `payload\prereq` ثبّته، وإلا أوقف التثبيت برسالة واضحة.
- الحذف لا يمس البيانات (`DB`، `Backups`، ملف التفعيل).

## بناء مثبّت

1. ابنِ المشروع بوضع Release (`bin\Release` يجب أن يحتوي `StoreAndSalesApp.exe`).
2. ثبّت Inno Setup 6 ثم نفّذ: `ISCC.exe installer\StoreAndSales.iss` (يمكن تمرير الإصدار: `/DAppVersion=1.2.0`).

## مجلد `payload` (لا يُرفع إلى GitHub)

كل شيء فيه اختياري، وهو في `.gitignore` لأنه كبير ويحوي بيانات:

    installer\payload\DB\ProStoreAndSalesDB.mdf      <- قاعدة نظيفة (ينتج مثبّت full)
    installer\payload\DB\ProStoreAndSalesDB_log.ldf
    installer\payload\prereq\SqlLocalDB.msi           <- SQL Server 2022 Express LocalDB
    installer\payload\prereq\CRRuntime_64bit.msi      <- Crystal Reports Runtime 13.0.4000
    installer\payload\prereq\CRRuntime_32bit.msi      <- إن كان عملاؤك على ويندوز 32 بت

### إصدار المحرّك: قاعدة القالب لا تُفتح بمحرّك أقدم

ملف القاعدة **لا يمكن تخفيضه**: ما أُنشئ على SQL Server 2022 لا يفتحه LocalDB 2019 (الخطأ `database version 957 ... supports 904`).
لذلك **أنشئ قاعدة القالب على أقدم محرّك تدعمه عند عملائك** (يفتحها الأحدث ويرقّيها تلقائياً):

| الإصدار الداخلي | SQL Server | LocalDB |
|---|---|---|
| 852 | 2016 | 13.x |
| 869 | 2017 | 14.x |
| 904 | 2019 | 15.x |
| 957 | 2022 | 16.x |

- لمعرفة محرّك نسخة LocalDB: `sqllocaldb info MSSQLLocalDB` (يعرض Version) أو من SSMS: `SELECT @@VERSION`.
- النسخة التلقائية `(localdb)\MSSQLLocalDB` تبقى على الإصدار الذي أُنشئت به أول مرة، حتى لو ثبّتّ لاحقاً LocalDB أحدث بجانبها.
- المثبّت الكامل يشترط LocalDB 15 فأحدث (غيّره بـ `/DMinLocalDbMajor=16` إن أنشأت القالب على 2022).
- اختبار مؤقت فقط على جهازك: غيّر `Server=` في سلسلة `Release` داخل `StoreAndSalesApp.exe.config` إلى `(localdb)\LocalDB2022`.

### تجهيز القاعدة النظيفة

1. أنشئ قاعدة جديدة بنشر مشروع `StoreAndSalesDB`، وأضف البيانات الأولية فقط: الأدوار (1 مدير، 2، 3)، المخزن الافتراضي، الوحدة الافتراضية (رقم 1)، ومستخدم مدير. لا بيانات عملاء ولا حركات.
1. أنشئ قاعدة جديدة **على المحرّك الأقدم أعلاه** بنشر مشروع `StoreAndSalesDB`، وأضف البيانات الأولية فقط: الأدوار (1 مدير، 2، 3)، المخزن الافتراضي، الوحدة الافتراضية (رقم 1)، ومستخدم مدير. لا بيانات عملاء ولا حركات.
2. افصلها ثم انسخ الملفين:

       EXEC sp_detach_db N'ProStoreAndSalesDB';

3. ضع `.mdf` و`.ldf` في `payload\DB`. عند أول تشغيل عند العميل يُحدّثها المُرقّي إلى آخر إصدار.

## الترجمة العربية للمعالج

الرسائل الرئيسية معرّبة داخل السكربت. وللمعالج كاملاً بالعربية ضع ملف `Arabic.isl` (من ترجمات Inno Setup غير الرسمية) في `installer\Languages\` فيُستخدم تلقائياً.

## تثبيت صامت

    StoreAndSales-Setup-1.0.0.0-update.exe /VERYSILENT /SUPPRESSMSGBOXES /DIR="C:\StoreAndSales"

للتحديث اختر مجلد البرنامج الحالي نفسه ليبقى ملف القاعدة والتفعيل.

## Visual C++ Redistributable

البرنامج و LocalDB يحتاجان `VCRUNTIME140_1.dll` من **Microsoft Visual C++ Redistributable 2015-2022 (x64)**. يفحص المثبّت وجودها (مفتاح `HKLM\SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\X64` أو الملف في System32) ويثبّتها تلقائياً إن وُجد الملف:

    installer\payload\prereq\vc_redist.x64.exe      <- من https://aka.ms/vs/17/release/vc_redist.x64.exe

إن غاب الملف وكانت الحزمة ناقصة عند العميل أوقف المثبّت التثبيت برسالة توضح الرابط.
