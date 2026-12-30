; ============================================================
;  مثبّت StoreAndSales (Inno Setup 6)
;  البناء:  ISCC.exe installer\StoreAndSales.iss
;  التعليمات الكاملة في installer\README.md
; ============================================================

#define AppName      "StoreAndSales"
#define AppExe       "StoreAndSalesApp.exe"
#define AppPublisher "Hatsumei Softwares"
#define BuildDir     "..\StoreAndSalesUI\bin\Release"
; نفس اسم Mutex في Program.cs (القوس الأول مهرَّب كما في AppId)
#define AppMutex     "{{2852D432-AD18-45B4-A4CA-F57341E99F13}"

; الإصدار: يُمرَّر من سطر الأوامر (/DAppVersion=1.2.0) وإلا يُقرأ من ملف البرنامج المبني
#ifndef AppVersion
  #define AppVersion GetFileVersion(BuildDir + "\" + AppExe)
#endif

; نسخة كاملة (للعميل الجديد): تحتوي قاعدة بيانات نظيفة. نسخة تحديث: بلا قاعدة (لا تمس بيانات العملاء)
#ifexist "payload\DB\ProStoreAndSalesDB.mdf"
  #define Edition "full"
#else
  #define Edition "update"
#endif

; الحد الأدنى لإصدار LocalDB (الرقم الرئيسي: 13=2016، 14=2017، 15=2019، 16=2022).
; النسخة الكاملة تحمل قاعدة أنشئت بمحرّك معيّن: ارفع القيمة إن أنشأت القالب بمحرّك أحدث (/DMinLocalDbMajor=16)
#ifndef MinLocalDbMajor
  #if Edition == "full"
    #define MinLocalDbMajor 15
  #else
    #define MinLocalDbMajor 13
  #endif
#endif

#ifexist "payload\prereq\vc_redist.x64.exe"
  #define HasVcRedist
#endif
#ifexist "payload\prereq\SqlLocalDB.msi"
  #define HasLocalDbMsi
#endif
#ifexist "payload\prereq\CRRuntime_64bit.msi"
  #define HasCrystal64Msi
#endif
#ifexist "payload\prereq\CRRuntime_32bit.msi"
  #define HasCrystal32Msi
#endif

[Setup]
AppId={{3EE17789-AA23-4FCF-AD2A-8D4E75134D57}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
; مجلد قابل للكتابة: القاعدة والتفعيل والسجل والنسخ الاحتياطية كلها بجوار البرنامج
DefaultDirName=C:\{#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64
OutputDir=Output
OutputBaseFilename=StoreAndSales-Setup-{#AppVersion}-{#Edition}
SetupIconFile=..\StoreAndSalesUI\ShoppingBasket.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ShowLanguageDialog=no
; يمنع التثبيت والبرنامج يعمل (نفس الـ Mutex الذي يستخدمه البرنامج)
AppMutex={#AppMutex}
CloseApplications=yes
RestartApplications=no

[Languages]
#ifexist "Languages\Arabic.isl"
Name: "arabic"; MessagesFile: "Languages\Arabic.isl"
#endif
Name: "english"; MessagesFile: "compiler:Default.isl"

; نصوص عربية للرسائل الرئيسية في الإنجليزية الافتراضية (إن وُضع ملف Languages\Arabic.isl استُخدم هو)
[Messages]
english.WelcomeLabel1=مرحباً بك في معالج تثبيت [name]
english.WelcomeLabel2=سيتم تثبيت [name/ver] على جهازك.%n%nأغلق البرنامج إن كان يعمل، ثم اضغط التالي.%n%nبيانات النظام الحالية (القاعدة والتفعيل) لا تُمسّ عند التحديث.
english.SelectDirLabel3=سيُثبَّت البرنامج في المجلد التالي.
english.SelectDirBrowseLabel=عند التحديث اختر مجلد البرنامج الحالي نفسه لتبقى بياناتك كما هي. اضغط التالي للمتابعة.
english.ReadyLabel1=أصبح المثبّت جاهزاً لتثبيت [name] على جهازك.
english.FinishedHeadingLabel=اكتمل تثبيت [name]
english.FinishedLabelNoIcons=تم تثبيت [name] على جهازك.
english.FinishedLabel=تم تثبيت [name] على جهازك. يمكنك تشغيله من الاختصار.
english.ButtonBack=رجوع
english.ButtonNext=التالي
english.ButtonInstall=تثبيت
english.ButtonFinish=إنهاء
english.ButtonCancel=إلغاء
english.ButtonBrowse=استعراض...

[CustomMessages]
NeedDotNet=يتطلب البرنامج .NET Framework 4.7.1 أو أحدث. ثبّته من موقع مايكروسوفت ثم أعد تشغيل المثبّت.
NeedLocalDb=لم يُعثر على SQL Server LocalDB (الإصدار {#MinLocalDbMajor}.0 أو أحدث) على هذا الجهاز.%nثبّته (SqlLocalDB.msi من SQL Server Express 2022) ثم أعد تشغيل المثبّت، أو ضع الملف في installer\payload\prereq قبل بناء المثبّت.
NeedVcRedist=لم يُعثر على Microsoft Visual C++ Redistributable 2015-2022 (x64) على هذا الجهاز، وهو لازم لتشغيل البرنامج وSQL Server LocalDB.%nيُثبَّت تلقائياً إن وُجد vc_redist.x64.exe في installer\\payload\\prereq، وإلا ثبّته من aka.ms/vs/17/release/vc_redist.x64.exe ثم أعد تشغيل المثبّت.
InstallingVcRedist=جاري تثبيت Visual C++ Redistributable...
NeedCrystal=لم يُعثر على Crystal Reports Runtime (13.0.4000) على هذا الجهاز، وهو لازم للتقارير والفواتير.%nثبّته ثم أعد تشغيل المثبّت، أو ضع ملف MSI المناسب في installer\payload\prereq قبل بناء المثبّت.
InstallingLocalDb=جاري تثبيت SQL Server LocalDB...
InstallingCrystal=جاري تثبيت Crystal Reports Runtime...
DataKept=تم حذف البرنامج، لكن بياناتك (مجلد DB والنسخ الاحتياطية وملف التفعيل) بقيت في مجلد التثبيت. احذف المجلد يدوياً إن لم تعد تحتاجها.
LaunchApp=تشغيل البرنامج الآن
DesktopIcon=إنشاء اختصار على سطح المكتب

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"

[Dirs]
Name: "{app}"; Permissions: users-modify
Name: "{app}\DB"; Permissions: users-modify
Name: "{app}\Backups"; Permissions: users-modify

[Files]
; ملفات البرنامج المبنية. لا نشحن قاعدة أو تفعيلاً أو سجلاً أو نسخاً احتياطية من جهاز البناء
Source: "{#BuildDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.vshost.*,DB\*,Backups\*,*.lic,log.txt"; Flags: ignoreversion recursesubdirs createallsubdirs

#ifexist "payload\DB\ProStoreAndSalesDB.mdf"
; قاعدة نظيفة للعميل الجديد فقط. لا تُنسخ إن وُجدت قاعدة العميل (الشرط FreshInstall يُحسب مرة واحدة قبل النسخ)
Source: "payload\DB\*"; DestDir: "{app}\DB"; Flags: uninsneveruninstall; Permissions: users-modify; Check: FreshInstall
#endif

#ifdef HasVcRedist
Source: "payload\prereq\vc_redist.x64.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: NeedVcRedist
#endif
#ifdef HasLocalDbMsi
Source: "payload\prereq\SqlLocalDB.msi"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: NeedLocalDb
#endif
#ifdef HasCrystal64Msi
Source: "payload\prereq\CRRuntime_64bit.msi"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: NeedCrystal and Is64BitInstallMode
#endif
#ifdef HasCrystal32Msi
Source: "payload\prereq\CRRuntime_32bit.msi"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: NeedCrystal and not Is64BitInstallMode
#endif

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
#ifdef HasVcRedist
; cmd ... & exit /b 0: الرمز 3010 (يلزم إعادة تشغيل) لا يُعد فشلاً
Filename: "{cmd}"; Parameters: "/c """"{tmp}\vc_redist.x64.exe"" /install /quiet /norestart & exit /b 0"""; StatusMsg: "{cm:InstallingVcRedist}"; Flags: runhidden waituntilterminated; Check: NeedVcRedist
#endif
#ifdef HasLocalDbMsi
Filename: "msiexec.exe"; Parameters: "/i ""{tmp}\SqlLocalDB.msi"" /qn /norestart IACCEPTSQLLOCALDBLICENSETERMS=YES"; StatusMsg: "{cm:InstallingLocalDb}"; Flags: waituntilterminated; Check: NeedLocalDb
#endif
#ifdef HasCrystal64Msi
Filename: "msiexec.exe"; Parameters: "/i ""{tmp}\CRRuntime_64bit.msi"" /qn /norestart"; StatusMsg: "{cm:InstallingCrystal}"; Flags: waituntilterminated; Check: NeedCrystal and Is64BitInstallMode
#endif
#ifdef HasCrystal32Msi
Filename: "msiexec.exe"; Parameters: "/i ""{tmp}\CRRuntime_32bit.msi"" /qn /norestart"; StatusMsg: "{cm:InstallingCrystal}"; Flags: waituntilterminated; Check: NeedCrystal and not Is64BitInstallMode
#endif
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[Code]
var
  IsFreshInstall: Boolean;

function IsDotNet471Installed(): Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release)
            and (Release >= 461308);
end;

// LocalDB بالإصدار الأدنى المطلوب (13 على الأقل لأن مُرقّي القاعدة يستخدم CREATE OR ALTER)
// LocalDB بإصدار 13 (2016) أو أحدث، وهو الحد الذي يشترطه مُرقّي قاعدة البيانات (CREATE OR ALTER)
function IsLocalDbInstalled(): Boolean;
var
  Versions: TArrayOfString;
  I, Major: Integer;
begin
  Result := False;
  if RegGetSubkeyNames(HKLM, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Versions) then
  begin
    for I := 0 to GetArrayLength(Versions) - 1 do
    begin
      Major := StrToIntDef(Copy(Versions[I], 1, Pos('.', Versions[I]) - 1), 0);
      if Major >= {#MinLocalDbMajor} then Result := True;
      if Major >= 13 then Result := True;
    end;
  end;
end;

function IsCrystalRuntimeInstalled(): Boolean;
begin
  Result := DirExists(ExpandConstant('{win}\Microsoft.NET\assembly\GAC_MSIL\CrystalDecisions.CrystalReports.Engine\v4.0_13.0.4000.0__692fbea5521e1304'));
end;

// الحزمة تضع المفتاح Installed = 1 وتضع VCRUNTIME140_1.dll في System32. نتحقق من الاثنين
function IsVcRedistInstalled(): Boolean;
var
  Installed: Cardinal;
begin
  Result := (RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\X64', 'Installed', Installed)
             and (Installed = 1))
            or FileExists(ExpandConstant('{sys}\VCRUNTIME140_1.dll'));
end;

function NeedVcRedist(): Boolean;
begin
  Result := not IsVcRedistInstalled();
end;

function NeedLocalDb(): Boolean;
begin
  Result := not IsLocalDbInstalled();
end;

function NeedCrystal(): Boolean;
begin
  Result := not IsCrystalRuntimeInstalled();
end;

function FreshInstall(): Boolean;
begin
  Result := IsFreshInstall;
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not IsDotNet471Installed() then
  begin
    MsgBox(CustomMessage('NeedDotNet'), mbCriticalError, MB_OK);
    Result := False;
  end;
end;

// يُستدعى بعد اختيار المجلد وقبل نسخ أي ملف: إن أعادت نصاً توقف التثبيت وعُرض النص
function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  IsFreshInstall := not FileExists(ExpandConstant('{app}\DB\ProStoreAndSalesDB.mdf'));

#ifndef HasVcRedist
  if not IsVcRedistInstalled() then
    Result := CustomMessage('NeedVcRedist');
#endif

#ifndef HasLocalDbMsi
  if not IsLocalDbInstalled() then
    Result := CustomMessage('NeedLocalDb');
#endif

#if !defined(HasCrystal64Msi) || !defined(HasCrystal32Msi)
  if (Result = '') and (not IsCrystalRuntimeInstalled()) then
  begin
#ifdef HasCrystal64Msi
    if not Is64BitInstallMode then
#endif
#ifdef HasCrystal32Msi
    if Is64BitInstallMode then
#endif
      Result := CustomMessage('NeedCrystal');
  end;
#endif
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ConfigFile: String;
begin
  if CurStep = ssInstall then
  begin
    // نسخة من إعدادات العميل قبل أن تُستبدل بإعدادات الإصدار الجديد
    ConfigFile := ExpandConstant('{app}\{#AppExe}.config');
    if FileExists(ConfigFile) then
      FileCopy(ConfigFile, ConfigFile + '.' + GetDateTimeString('yyyymmdd_hhnnss', #0, #0) + '.bak', False);
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
    MsgBox(CustomMessage('DataKept'), mbInformation, MB_OK);
end;
