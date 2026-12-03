param([string]$Method,[string]$Label,[switch]$Parry,[switch]$Video)
$ErrorActionPreference='Stop'
$dir='D:/the hollow/Docs/Evidence/Phase14B'
$log="$dir/$Label.log"
if(Test-Path $log){throw 'Refuse evidence overwrite'}
if($Parry){New-Item -ItemType Directory -Force -Path "$dir/RegressionCaptures" | Out-Null}
$arguments=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"",'-hollow14B','-hollowRun',$Label)
if($Parry){$arguments+='-hollowParry13A1'}
if($Video){$arguments+=@('-hollowVideoEncoder',('"'+(Get-Command ffmpeg).Source+'"'))}
$process=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $arguments -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method=$Method;exit=$process.ExitCode;markers=$markers} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "$dir/$Label-result.json"
Get-Content "$dir/$Label-result.json"
if($process.ExitCode -ne 0){Get-Content $log -Tail 30;exit 1}
