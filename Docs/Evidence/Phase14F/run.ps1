param([Parameter(Mandatory=$true)][string]$Label)
$ErrorActionPreference='Stop'
if($Label -cnotmatch '^[a-z0-9][a-z0-9-]{0,60}$'){throw 'Unsafe label'}
$root='D:/the hollow';$dir="$root/Docs/Evidence/Phase14F";$editor='D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe'
function Save-Unique($path,$data){$s=[IO.File]::Open($path,[IO.FileMode]::CreateNew);try{$w=New-Object IO.StreamWriter($s);try{$w.WriteLine(($data|ConvertTo-Json -Depth 8))}finally{$w.Dispose()}}finally{$s.Dispose()}}
$mutex=New-Object Threading.Mutex($false,'Local\Hollow14DRunner');$held=$false
try{
    try{$held=$mutex.WaitOne(0)}catch [Threading.AbandonedMutexException]{$held=$true}
    if(!$held){throw 'Runner active'}
    foreach($suffix in @('','.log','-launch.json','-result.json')){if(Test-Path "$dir/$Label$suffix"){throw 'Evidence already exists'}}
    & python "$dir/verify.py" preflight
    if($LASTEXITCODE -ne 0){throw 'Preflight failed'}
    $before=(& python "$dir/verify.py" fingerprint|Out-String).Trim()
    if($LASTEXITCODE -ne 0){throw 'Fingerprint failed'}
    $argsUnity=@('-batchmode','-projectPath',('"'+$root+'"'),'-executeMethod','TheHollowBelow.Editor.FiveRegionChecks.RunJourney','-logFile',('"'+$dir+'/'+$Label+'.log"'),'-hollow14F','-hollowRun',$Label)
    Save-Unique "$dir/$Label-launch.json" @{editor=$editor;command=$argsUnity;sourceFingerprint=$before;started=[DateTimeOffset]::Now.ToString('o')}
    New-Item -ItemType Directory "$dir/$Label"|Out-Null
    $p=Start-Process -FilePath $editor -ArgumentList $argsUnity -WorkingDirectory $root -PassThru -Wait
    $after=(& python "$dir/verify.py" fingerprint|Out-String).Trim()
    Save-Unique "$dir/$Label-result.json" @{editor=$editor;command=$argsUnity;exit=$p.ExitCode;sourceFingerprint=$before;sourceFingerprintAfter=$after;logSHA256=(Get-FileHash "$dir/$Label.log" -Algorithm SHA256).Hash.ToLowerInvariant();marker='HOLLOW_14F_JOURNEY_OK';finished=[DateTimeOffset]::Now.ToString('o')}
    & python "$dir/verify.py" result $Label
    exit $LASTEXITCODE
}finally{if($held){$mutex.ReleaseMutex()};$mutex.Dispose()}
