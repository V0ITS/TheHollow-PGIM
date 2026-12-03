param([string]$Method,[string]$Label,[switch]$Quit,[switch]$Parry,[switch]$Baseline,[switch]$NoCapture)
$ErrorActionPreference='Stop'
$dir='D:/the hollow/Docs/Evidence/Phase15B'
$log="$dir/$Label.log"
if((Test-Path $log) -or (Test-Path "$dir/$Label") -or (Test-Path "$dir/$Label-result.json")){throw 'Refuse evidence overwrite'}
$editors=@(Get-CimInstance Win32_Process | Where-Object { $_.Name -eq 'Unity.exe' -and ($_.ExecutablePath -match '[\\/]Editor[\\/]Unity.exe$' -or $_.CommandLine -match '-projectPath') })
if($editors.Count){$editors | Select-Object ProcessId,ExecutablePath,CommandLine | Format-List;throw 'Actual Unity Editor already running; do not kill or remove locks'}
$arguments=@('-batchmode','-projectPath','"D:/the hollow"','-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',"`"$log`"",'-hollow15B','-hollowRun',$Label)
if($Quit){$arguments+='-quit'}
if($Parry){$arguments+='-hollowParry13A1';New-Item -ItemType Directory -Path "$dir/$Label" | Out-Null}
if($NoCapture){$arguments+='-hollow15BNoCapture'}
if($Baseline){$arguments+='-hollow15BBaseline'}
$process=Start-Process -FilePath 'D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe' -ArgumentList $arguments -PassThru -Wait
$markers=@(Select-String -Path $log -Pattern 'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*' | ForEach-Object {$_.Matches.Value} | Sort-Object -Unique)
[pscustomobject]@{method=$Method;exit=$process.ExitCode;noCapture=[bool]$NoCapture;markers=$markers} | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 "$dir/$Label-result.json"
Get-Content "$dir/$Label-result.json"
if($process.ExitCode -ne 0){Get-Content $log -Tail 35;exit 1}
exit 0
