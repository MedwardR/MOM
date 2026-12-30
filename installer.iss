[Setup]
; General information about the installation.
AppName=Membership & Offering Manager (MOM)
AppVersion=2.1.0
ArchitecturesInstallIn64BitMode=x64compatible
DefaultDirName={autopf}\MOM
DefaultGroupName=MOM
DisableProgramGroupPage=yes
DisableFinishedPage=yes
OutputDir=Installer
OutputBaseFilename=MOM-Installer
Compression=lzma
SolidCompression=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: ".\\App\\bin\\Publish\\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\\MOM"; Filename: "{app}\\MOM.exe"
Name: "{commondesktop}\\MOM"; Filename: "{app}\\MOM.exe"

[Run]
Filename: "{app}\\MOM.exe"; Description: "{cm:LaunchProgram,MOM}"; Flags: nowait postinstall
