param([string]$Method,[string]$Label,[switch]$Parry)
$ErrorActionPreference='Stop'
$log="D:/the hollow/Docs/Evidence/ProjectCleanup/$Label.log"
if(Test-Path $log){throw 'Refuse overwrite'}
$args=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"",'-hollowCleanup')
if($Parry){$args+='-hollowParry13A1'}
$p=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $args -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method=$Method;exit=$p.ExitCode;markers=$markers} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "D:/the hollow/Docs/Evidence/ProjectCleanup/$Label-result.json"
Get-Content "D:/the hollow/Docs/Evidence/ProjectCleanup/$Label-result.json"
if($p.ExitCode -ne 0){Get-Content $log -Tail 50;exit 1}
