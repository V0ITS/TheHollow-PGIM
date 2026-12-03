param([string]$Method,[string]$Label,[switch]$Quit,[switch]$Video,[switch]$Parry)
$ErrorActionPreference='Stop'
$dir='D:/the hollow/Docs/Evidence/Phase14C'
$log="$dir/$Label.log"
if(Test-Path $log){throw 'Refuse evidence overwrite'}
if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Unity already running; do not touch project'}
$arguments=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"",'-hollow14C','-hollowRun',$Label)
if($Quit){$arguments+='-quit'}
if($Parry){$arguments+='-hollowParry13A1';New-Item -ItemType Directory -Force -Path "$dir/RegressionCaptures" | Out-Null}
if($Video){$arguments+=@('-hollowVideoEncoder',('"'+(Get-Command ffmpeg).Source+'"'))}
$process=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $arguments -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method=$Method;exit=$process.ExitCode;markers=$markers} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "$dir/$Label-result.json"
Get-Content "$dir/$Label-result.json"
if($process.ExitCode -ne 0){Get-Content $log -Tail 40;exit 1}
