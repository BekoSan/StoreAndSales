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

### تجهيز القاعدة النظيفة

1. أنشئ قاعدة جديدة بنشر مشروع `StoreAndSalesDB`، وأضف البيانات الأولية فقط: الأدوار (1 مدير، 2، 3)، المخزن الافتراضي، الوحدة الافتراضية (رقم 1)، ومستخدم مدير. لا بيانات عملاء ولا حركات.
2. افصلها ثم انسخ الملفين:

       EXEC sp_detach_db N'ProStoreAndSalesDB';

3. ضع `.mdf` و`.ldf` في `payload\DB`. عند أول تشغيل عند العميل يُحدّثها المُرقّي إلى آخر إصدار.

## الترجمة العربية للمعالج

الرسائل الرئيسية معرّبة داخل السكربت. وللمعالج كاملاً بالعربية ضع ملف `Arabic.isl` (من ترجمات Inno Setup غير الرسمية) في `installer\Languages\` فيُستخدم تلقائياً.

## تثبيت صامت

    StoreAndSales-Setup-1.0.0.0-update.exe /VERYSILENT /SUPPRESSMSGBOXES /DIR="C:\StoreAndSales"

للتحديث اختر مجلد البرنامج الحالي نفسه ليبقى ملف القاعدة والتفعيل.
