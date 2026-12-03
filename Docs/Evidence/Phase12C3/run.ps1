param([string]$Method, [int]$Gate=0, [string]$Label)
$ErrorActionPreference='Stop'
$log="D:/HollowMonster12C3/Evidence/$Label.log"
$args=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"")
if($Gate -gt 0){$args+=@('-hollowGate',"$Gate")}
$p=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $args -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
$result=[pscustomobject]@{method=$Method;gate=$Gate;exit=$p.ExitCode;log=$log;markers=$markers}
$result | ConvertTo-Json -Depth 4 | Tee-Object -FilePath "D:/HollowMonster12C3/Evidence/$Label-result.json"
if($p.ExitCode -ne 0){Get-Content $log -Tail 90;exit 1}
