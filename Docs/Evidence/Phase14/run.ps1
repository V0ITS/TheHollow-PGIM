param([string]$Label='gate-a-probe')
$ErrorActionPreference='Stop'
$log="D:/HollowOneWorld14/Evidence/$Label.log"
if(Test-Path $log){throw 'Do not overwrite historical runs'}
$args=@('-batchmode','-projectPath','"D:/HollowOneWorld14/UnityAudit"','-executeMethod','TheHollowBelow.Editor.OneWorld14Audit.Run','-logFile',"`"$log`"")
$p=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $args -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_ONE_WORLD_14_[A-Z_]+' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method='OneWorld14Audit.Run';exit=$p.ExitCode;log=$log;markers=$markers;kind='Negative feasibility probe, not integrated acceptance'} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "D:/HollowOneWorld14/Evidence/$Label-result.json"
Get-Content "D:/HollowOneWorld14/Evidence/$Label-result.json"
if($p.ExitCode -ne 0){Get-Content $log -Tail 70;exit 1}
