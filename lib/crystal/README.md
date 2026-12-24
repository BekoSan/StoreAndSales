# lib/crystal

مكتبات Crystal Reports المُدارة (إصدار 13.0.4000.0) للترجمة على GitHub Actions فقط.

- المشروع يقرؤها من هنا عند البناء (`Private=False`: لا تُنسخ إلى مجلد التشغيل).
- وقت التشغيل عند العميل يعتمد على Crystal Reports Runtime المثبّت في ويندوز كما هو.

لجلبها من جهاز فيه Crystal Reports (PowerShell):

    $dst = "<مسار المستودع>\lib\crystal"
    New-Item -ItemType Directory -Force $dst | Out-Null
    Get-ChildItem "C:\Windows\Microsoft.NET\assembly\GAC_MSIL" -Recurse -Filter "CrystalDecisions*.dll" |
        Where-Object { $_.FullName -like "*13.0.4000.0*" } | Copy-Item -Destination $dst

> مكتبات SAP لها شروط ترخيص لإعادة التوزيع: استخدمها في مستودع خاص (Private) فقط.
