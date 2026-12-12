; 2KSpeak's Windows installer. TStore installs and updates it silently (/VERYSILENT); people can also run it by hand.
; Build: ISCC /DAppVersion=<x.y.z> /DPublishDir=<dotnet publish output> /DRedist=<vc_redist.x64.exe> installer\2kspeak.iss
; (the Release workflow does this). Needs Inno Setup 6.6 or newer for the dark wizard.
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "..\publish"
#endif
#ifndef Redist
  #define Redist "..\vc_redist.x64.exe"
#endif
#define AppName "2KSpeak"
#define AppExe "2KSpeak.exe"
#define RunKey "Software\Microsoft\Windows\CurrentVersion\Run"

[Setup]
AppId={{09D81CB8-CDB4-4A54-8B91-0BEC5CD31A78}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Teous
; TStore finds the installed app by this name, so it must stay the app's name in TStore and TID.
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}
DefaultDirName={localappdata}\Programs\{#AppName}
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\installer-out
OutputBaseFilename={#AppName}-{#AppVersion}-Setup
SetupIconFile=..\src\TwoKSpeak.App\Assets\2KSpeak.ico
Compression=lzma2/max
SolidCompression=yes
; Dark wizard on black. The Welcome and Finished pages show the 2K art as their background (see [Code]); Inno picks
; the image that fits the screen's scaling. The sidebar image stays blank so the art runs the window's full height.
WizardStyle=modern dark hidebevels
WizardBackColor=#000000
WizardImageFile=
WizardSmallImageFile=art\header-58x58.bmp,art\header-77x77.bmp,art\header-97x97.bmp,art\header-124x124.bmp
DisableWelcomePage=no
CloseApplications=yes
RestartApplications=no
; Czech on a Czech Windows, English otherwise.
LanguageDetectionMethod=uilanguage
ShowLanguageDialog=no

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "cs"; MessagesFile: "compiler:Languages\Czech.isl"

; Inno's Czech is formal; T's apps speak to people with "ty".
[Messages]
cs.WelcomeLabel1=Vítej v instalaci [name]
cs.WelcomeLabel2=Do počítače se nainstaluje [name/ver].%n%nNež budeš pokračovat, zavři ostatní aplikace.
cs.ClickNext=Pokračuj tlačítkem Další, nebo instalaci ukonči tlačítkem Zrušit.
cs.ReadyLabel1=Všechno je připravené k instalaci [name].
cs.ReadyLabel2a=Klikni na Instalovat. Když chceš něco změnit, klikni na Zpět.
cs.ReadyLabel2b=Klikni na Instalovat.
cs.FinishedHeadingLabel=Hotovo
cs.FinishedLabelNoIcons=[name] je nainstalovaný.
cs.FinishedLabel=[name] je nainstalovaný. Najdeš ho v nabídce Start a v oznamovací oblasti vedle hodin.
cs.ClickFinish=Instalaci zavřeš tlačítkem Dokončit.
cs.ExitSetupMessage=Instalace není dokončená. Když ji teď ukončíš, [name] se nenainstaluje.%n%nInstalaci můžeš spustit znovu kdykoli později.%n%nUkončit instalaci?
cs.ConfirmUninstall=Opravdu chceš odinstalovat %1 i se staženými modely a nastavením?
en.FinishedLabel=[name] is installed. It's in the Start menu, and in the tray next to the clock.
en.ConfirmUninstall=Remove %1 with its downloaded models and settings?

[CustomMessages]
en.OpenApp=Open 2KSpeak
cs.OpenApp=Spustit 2KSpeak
en.InstallingRuntime=Installing the Microsoft Visual C++ runtime…
cs.InstallingRuntime=Instaluje se Microsoft Visual C++ runtime…

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#Redist}"; DestDir: "{tmp}"; DestName: "vc_redist.x64.exe"; Flags: deleteafterinstall; Check: RuntimeMissing
; The Welcome and Finished art, one per screen scaling; Setup reads it and installs none of it.
Source: "art\welcome-*.png"; DestDir: "{tmp}"; Flags: dontcopy noencryption

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"

[Registry]
; Start with Windows on a first install, as the setting's default says; an update leaves the person's choice alone.
Root: HKCU; Subkey: "{#RunKey}"; ValueType: string; ValueName: "{#AppName}"; ValueData: """{app}\{#AppExe}"""; Check: FirstInstall

[Run]
; ONNX Runtime and llama.cpp need the Visual C++ runtime; Windows asks for admin rights only when it's missing.
Filename: "{tmp}\vc_redist.x64.exe"; Parameters: "/install /quiet /norestart"; StatusMsg: "{cm:InstallingRuntime}"; Flags: waituntilterminated; Check: RuntimeMissing
Filename: "{app}\{#AppExe}"; Description: "{cm:OpenApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Models, runtimes, logs and downloads (several GB), then settings and history.
Type: filesandordirs; Name: "{localappdata}\{#AppName}"
Type: filesandordirs; Name: "{userappdata}\{#AppName}"

[Code]
var
  WelcomeArt: TArrayOfGraphic;
  WasInstalled: Boolean;

function InitializeSetup: Boolean;
begin
  WasInstalled := RegKeyExists(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{09D81CB8-CDB4-4A54-8B91-0BEC5CD31A78}_is1');
  Result := True;
end;

function FirstInstall: Boolean;
begin
  Result := (not WasInstalled) and (not RegValueExists(HKCU, '{#RunKey}', '{#AppName}'));
end;

// The Visual Studio 2015-2022 runtime, 14.30 or newer.
function RuntimeMissing: Boolean;
var
  Installed, Minor: Cardinal;
begin
  Result := not (RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Installed', Installed)
    and (Installed = 1)
    and RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Minor', Minor)
    and (Minor >= 30));
end;

// 2KSpeak with its speech worker and cleanup server, which it starts as child processes. Other llama-server
// processes on the PC aren't 2KSpeak's and stay.
procedure StopApp;
var
  Code: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /T /IM {#AppExe}', '', SW_HIDE, ewWaitUntilTerminated, Code);
  Sleep(500);
end;

// Versions up to 0.7 were installed by Velopack into %LOCALAPPDATA%\2KSpeak.App and updated themselves. This copy
// takes their place: the old app folder, its entry in Installed apps and its shortcuts go. Models and settings live
// in %LOCALAPPDATA%\2KSpeak and %APPDATA%\2KSpeak, outside it, and stay.
procedure RemoveVelopackCopy;
var
  Old: String;
begin
  Old := ExpandConstant('{localappdata}\2KSpeak.App');
  if not DirExists(Old) then
    Exit;
  DelTree(Old, True, True, True);
  RegDeleteKeyIncludingSubkeys(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\2KSpeak.App');
  DeleteFile(ExpandConstant('{userprograms}\{#AppName}.lnk'));
  DeleteFile(ExpandConstant('{userdesktop}\{#AppName}.lnk'));
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  StopApp;
  RemoveVelopackCopy;
  Result := '';
end;

procedure InitializeWizard;
var
  Names: TArrayOfString;
  I: Integer;
begin
  Names := ['welcome-596x432.png', 'welcome-796x576.png', 'welcome-994x720.png', 'welcome-1193x864.png', 'welcome-1272x922.png'];
  SetLength(WelcomeArt, GetArrayLength(Names));
  for I := 0 to GetArrayLength(Names) - 1 do begin
    ExtractTemporaryFile(Names[I]);
    WelcomeArt[I] := TPngImage.Create;
    WelcomeArt[I].LoadFromFile(ExpandConstant('{tmp}\' + Names[I]));
  end;
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if (CurPageID = wpWelcome) or (CurPageID = wpFinished) then
    WizardSetBackImage(WelcomeArt, True, True, 255)
  else
    WizardSetBackImage([], True, True, 255);
end;

function InitializeUninstall: Boolean;
begin
  StopApp;
  Result := True;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usUninstall then
    RegDeleteValue(HKCU, '{#RunKey}', '{#AppName}');
end;
