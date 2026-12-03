param([string]$Method,[string]$Label)
$ErrorActionPreference='Stop'
$log="D:/HollowParry13A1/Evidence/$Label.log"
if(Test-Path $log){throw 'Do not overwrite historical runs'}
$args=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"",'-hollowParry13A1')
$p=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $args -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method=$Method;exit=$p.ExitCode;log=$log;markers=$markers} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "D:/HollowParry13A1/Evidence/$Label-result.json"
Get-Content "D:/HollowParry13A1/Evidence/$Label-result.json"
if($p.ExitCode -ne 0){Get-Content $log -Tail 70;exit 1}
exit 0
