param([string]$Method, [int]$Gate=0, [string]$Label)
$ErrorActionPreference='Stop'
$log="D:/HollowConnected12C6/Evidence/$Label.log"
$args=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"",'-hollowConnected')
if($Gate -gt 0){$args+=@('-hollowGate',"$Gate")}
$p=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $args -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method=$Method;gate=$Gate;exit=$p.ExitCode;log=$log;markers=$markers} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "D:/HollowConnected12C6/Evidence/$Label-result.json"
Get-Content "D:/HollowConnected12C6/Evidence/$Label-result.json"
if($p.ExitCode -ne 0){Get-Content $log -Tail 70;exit 1}
exit 0
