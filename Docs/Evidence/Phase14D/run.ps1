param([Parameter(Mandatory=$true)][string]$Method,
      [Parameter(Mandatory=$true)][string]$Label,
      [switch]$Quit,[switch]$Parry,[switch]$NoCapture)
$ErrorActionPreference='Stop'

function Assert-Label([string]$Value) {
    if($Value -cnotmatch '^[a-z0-9][a-z0-9-]{0,79}$' -or $Value -match '^(con|prn|aux|nul|com[0-9]|lpt[0-9])$') {
        throw 'Unsafe evidence label (lowercase letters/digits/hyphens only; no reserved device names)'
    }
}
function Test-Editor($Process) {
    if($Process.Name -ine 'Unity.exe'){return $false}
    if($Process.ExecutablePath -match '[\\/]Editor[\\/]Unity\.exe$' -or $Process.CommandLine -match '-projectPath\b'){return $true}
    # Fail closed on inaccessible/unknown Unity. Exclude only identified Hub serve.
    return !($Process.ExecutablePath -match 'Unity Hub[\\/]resources[\\/]unity\.exe$' -and $Process.CommandLine -match '(^|\s)serve(\s|$)')
}
function Assert-Unused([string]$Dir,[string]$RunLabel) {
    foreach($suffix in @('.log','-launch.json','-result.json','')) {
        if(Test-Path -LiteralPath "$Dir/$RunLabel$suffix"){throw 'Refuse evidence overwrite/colliding label'}
    }
}
function Assert-Mode([string]$Entry,[bool]$Quitting,[bool]$ParryMode) {
    $edit=@('FourRegionChecks.RunContracts','FourRegionSetup.GenerateRegions','FourRegionSetup.GenerateBootstrap','FourRegionSetup.Validate','FourRegionSetup.RepairInactiveGateBake')
    $play=@('FourRegionLifecycleChecks.Run','FourRegionChecks.RunWorld','FourRegionChecks.RunBoss','FourRegionChecks.RunTimeline','FourRegionChecks.RunLifecycle','FourRegionChecks.Run','WorldFoundationChecks.Run','FirstConnectionChecks.Run','ThreeRegionChecks.Run','DarkUIChecks.Run','AttackParryChecks.Run','CombatChecks.Run','EnemyParryChecks.Run','ParryAnimationChecks.RunIntegrated')
    if($Entry -cnotin ($edit+$play)){throw 'Unknown/unreviewed method'}
    if(($Entry -cin $edit) -ne $Quitting){throw 'EditMode requires -Quit; PlayMode must omit -Quit'}
    if(($Entry -ceq 'ParryAnimationChecks.RunIntegrated') -ne $ParryMode){throw 'Integrated legacy requires -Parry; other suites omit it'}
}
function Write-UniqueJson([string]$Path,$Data) {
    $stream=[IO.File]::Open($Path,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::Read)
    try {
        $writer=New-Object IO.StreamWriter($stream,(New-Object Text.UTF8Encoding($false)))
        try{$writer.WriteLine(($Data | ConvertTo-Json -Depth 12));$writer.Flush()}finally{$writer.Dispose()}
    } finally {$stream.Dispose()}
}

$root='D:/the hollow'
$dir="$root/Docs/Evidence/Phase14D"
$editor='D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe'
$verifier="$dir/verify.py"
Assert-Label $Label
Assert-Mode $Method ([bool]$Quit) ([bool]$Parry)
Assert-Unused $dir $Label
# A named OS mutex prevents two wrappers racing between check and launch. No lock-file cleanup.
$mutex=New-Object Threading.Mutex($false,'Local\Hollow14DRunner')
$held=$false
try {
    try {$held=$mutex.WaitOne(0)} catch [Threading.AbandonedMutexException] {$held=$true}
    if(!$held){throw 'Another14D runner is active; no concurrent launch'}
    & python $verifier preflight
    if($LASTEXITCODE -ne 0){throw 'Preflight failed; no Unity launch'}
    & python $verifier contract --scope all
    if($LASTEXITCODE -ne 0){throw 'Routing contract failed; no Unity launch'}
    $fingerprint=(& python $verifier fingerprint | Out-String).Trim()
    if($LASTEXITCODE -ne 0 -or $fingerprint -notmatch '^[0-9a-f]{64}$'){throw 'Cannot fingerprint source'}
    # Recheck immediately before EVERY invocation, after potentially slow hashing.
    $editors=@(Get-CimInstance Win32_Process -ErrorAction Stop | Where-Object {Test-Editor $_})
    if($editors.Count){throw ('Actual/unknown Unity Editor already running; do not kill/remove locks: '+($editors | ConvertTo-Json -Compress))}
    Assert-Unused $dir $Label
    $log="$dir/$Label.log"
    $arguments=@('-batchmode','-projectPath',('"'+$root+'"'),'-executeMethod',"TheHollowBelow.Editor.$Method",'-logFile',('"'+$log+'"'),'-hollow14D','-hollow15B','-hollowRun',$Label)
    if($Quit){$arguments+='-quit'}
    if($Parry){$arguments+='-hollowParry13A1'}
    if($NoCapture){$arguments+='-hollow15BNoCapture'}
    $started=[DateTimeOffset]::Now
    $launch=[ordered]@{label=$Label;method=$Method;started=$started.ToString('o');editor=$editor;command=$arguments;sourceFingerprint=$fingerprint;noCapture=[bool]$NoCapture;quit=[bool]$Quit;parry=[bool]$Parry;editorProcessCountBefore=$editors.Count;status='STARTING'}
    Write-UniqueJson "$dir/$Label-launch.json" $launch
    New-Item -ItemType Directory -Path "$dir/$Label" -ErrorAction Stop | Out-Null
    $actualExit=$null;$launchError=$null
    try {
        # Harness watchdog exits itself. Host waits; never kill Editor on timeout.
        $process=Start-Process -FilePath $editor -ArgumentList $arguments -WorkingDirectory $root -PassThru -Wait
        $actualExit=$process.ExitCode
    } catch {$launchError=$_.Exception.Message}
    $finished=[DateTimeOffset]::Now
    $after=(& python $verifier fingerprint | Out-String).Trim()
    if($LASTEXITCODE -ne 0){$after=$null}
    $text=if(Test-Path -LiteralPath $log){[IO.File]::ReadAllText($log)}else{''}
    $logHash=if(Test-Path -LiteralPath $log){(Get-FileHash -LiteralPath $log -Algorithm SHA256).Hash.ToLowerInvariant()}else{$null}
    $markers=@([regex]::Matches($text,'HOLLOW_\w+(?:OK|FAILED)[^\r\n]*') | ForEach-Object {$_.Value} | Sort-Object -Unique)
    Write-UniqueJson "$dir/$Label-result.json" ([ordered]@{label=$Label;method=$Method;exit=$actualExit;started=$started.ToString('o');finished=$finished.ToString('o');durationSeconds=($finished-$started).TotalSeconds;command=$arguments;editor=$editor;noCapture=[bool]$NoCapture;sourceFingerprint=$fingerprint;sourceFingerprintAfter=$after;logPath=$log;logSHA256=$logHash;markers=$markers;launchError=$launchError;acceptance='PENDING'})
    & python $verifier run-result --label $Label
    $verificationExit=$LASTEXITCODE
    if($null -eq $actualExit -or $actualExit -ne 0 -or $verificationExit -ne 0){exit 1}
    exit 0
} finally {
    if($held){$mutex.ReleaseMutex()};$mutex.Dispose()
}
