param([Parameter(Mandatory=$true)][string]$Method,
      [Parameter(Mandatory=$true)][string]$Label,
      [Parameter(Mandatory=$true)][string]$Marker,
      [switch]$Quit,[switch]$Generation,[switch]$Parry,[switch]$NoCapture)
$ErrorActionPreference='Stop'
if($Label -cnotmatch '^[a-z0-9][a-z0-9-]{0,79}$' -or $Label -match '^(con|prn|aux|nul|com[0-9]|lpt[0-9])$'){throw 'Unsafe label'}
$edit=@('FiveRegionSetup.Audit','FiveRegionSetup.Generate','FiveRegionSetup.Validate')
$play=@('FiveRegionChecks.Run','FiveRegionChecks.RunLifecycle','FourRegionChecks.Run','WorldFoundationChecks.Run','FirstConnectionChecks.Run','ThreeRegionChecks.Run','DarkUIChecks.Run','AttackParryChecks.Run','CombatChecks.Run','EnemyParryChecks.Run','ParryAnimationChecks.RunIntegrated')
if($Method -cnotin ($edit+$play) -or (($Method -cin $edit) -ne [bool]$Quit)){throw 'Unreviewed method/mode'}
if(($Method -ceq 'ParryAnimationChecks.RunIntegrated') -ne [bool]$Parry){throw 'Integrated flag mismatch'}
if($Marker -cnotmatch '^HOLLOW_[A-Z0-9_]+(?:OK|PASSED)$'){throw 'Invalid expected marker'}
function Write-UniqueJson([string]$Path,$Data){
    $stream=[IO.File]::Open($Path,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::Read)
    try{$writer=New-Object IO.StreamWriter($stream,(New-Object Text.UTF8Encoding($false)));try{$writer.WriteLine(($Data|ConvertTo-Json -Depth 12))}finally{$writer.Dispose()}}finally{$stream.Dispose()}
}
function Assert-Unused {foreach($suffix in @('.log','-launch.json','-result.json','')){if(Test-Path -LiteralPath "$dir/$Label$suffix"){throw 'Refuse evidence overwrite'}}}
$root='D:/the hollow';$dir="$root/Docs/Evidence/Phase14E";$verifier="$dir/verify.py"
$editor='D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe'
$mutex=New-Object Threading.Mutex($false,'Local\Hollow14DRunner');$held=$false
try {
    try{$held=$mutex.WaitOne(0)}catch [Threading.AbandonedMutexException]{$held=$true}
    if(!$held){throw 'Another runner active'}
    Assert-Unused
    & python $verifier preflight
    if($LASTEXITCODE -ne 0){throw 'Preflight failed'}
    $fingerprint=(& python $verifier fingerprint|Out-String).Trim()
    if($LASTEXITCODE -ne 0 -or $fingerprint -notmatch '^[0-9a-f]{64}$'){throw 'Cannot fingerprint'}
    & python $verifier preflight
    if($LASTEXITCODE -ne 0){throw 'Editor started during preflight'}
    Assert-Unused
    $log="$dir/$Label.log"
    $arguments=@('-batchmode','-projectPath',('"'+$root+'"'),'-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',('"'+$log+'"'),'-hollow14E','-hollow14D','-hollow15B','-hollowRun',$Label)
    if($Quit){$arguments+='-quit'}
    if($Parry){$arguments+='-hollowParry13A1'}
    if($NoCapture){$arguments+='-hollow15BNoCapture'}
    $started=[DateTimeOffset]::Now
    Write-UniqueJson "$dir/$Label-launch.json" ([ordered]@{label=$Label;method=$Method;started=$started.ToString('o');editor=$editor;command=$arguments;sourceFingerprint=$fingerprint;generation=[bool]$Generation;expectedMarker=$Marker})
    New-Item -ItemType Directory -Path "$dir/$Label" -ErrorAction Stop|Out-Null
    $actualExit=$null;$launchError=$null
    try{$process=Start-Process -FilePath $editor -ArgumentList $arguments -WorkingDirectory $root -PassThru -Wait;$actualExit=$process.ExitCode}catch{$launchError=$_.Exception.Message}
    $finished=[DateTimeOffset]::Now;$after=(& python $verifier fingerprint|Out-String).Trim()
    if($LASTEXITCODE -ne 0){$after=$null}
    $hash=if(Test-Path -LiteralPath $log){(Get-FileHash -LiteralPath $log -Algorithm SHA256).Hash.ToLowerInvariant()}else{$null}
    Write-UniqueJson "$dir/$Label-result.json" ([ordered]@{label=$Label;method=$Method;exit=$actualExit;started=$started.ToString('o');finished=$finished.ToString('o');durationSeconds=($finished-$started).TotalSeconds;command=$arguments;editor=$editor;sourceFingerprint=$fingerprint;sourceFingerprintAfter=$after;logSHA256=$hash;marker=$Marker;generation=[bool]$Generation;launchError=$launchError})
    & python $verifier result --label $Label
    if($LASTEXITCODE -ne 0 -or $null -eq $actualExit -or $actualExit -ne 0){exit 1}
    exit 0
}finally{if($held){$mutex.ReleaseMutex()};$mutex.Dispose()}
