param([Parameter(Mandatory=$true)][string]$Label)
$ErrorActionPreference='Stop'
if($Label -cnotmatch '^[a-z0-9][a-z0-9-]{0,49}$'){throw 'Unsafe regression label'}
$root='D:/the hollow'
$freeze=Get-Content "$root/Docs/Evidence/Phase14D/$Label-freeze-check.json" -Raw | ConvertFrom-Json
if($freeze.status -ne 'PASS'){throw 'Missing passing source freeze'}
$cases=@(
    @('foundation','WorldFoundationChecks.Run'),
    @('connection','FirstConnectionChecks.Run'),
    @('three-region','ThreeRegionChecks.Run'),
    @('dark-ui','DarkUIChecks.Run'),
    @('focused','AttackParryChecks.Run'),
    @('combat','CombatChecks.Run'),
    @('enemy-parry','EnemyParryChecks.Run'),
    @('integrated-legacy','ParryAnimationChecks.RunIntegrated')
)
foreach($case in $cases){
    $current=(& python "$root/Docs/Evidence/Phase14D/verify.py" fingerprint | Out-String).Trim()
    if($LASTEXITCODE -ne 0 -or $current -ne $freeze.data.fingerprint){throw 'Source differs from freeze'}
    $arguments=@('-NoProfile','-File',"$root/Docs/Evidence/Phase14D/run.ps1",'-Method',$case[1],'-Label',"$Label-$($case[0])",'-NoCapture')
    if($case[0] -eq 'integrated-legacy'){$arguments+='-Parry'}
    # Child PowerShell isolates the runner's explicit exit; never parallelize Unity.
    & powershell.exe @arguments
    if($LASTEXITCODE -ne 0){throw "Regression failed: $($case[0]); retain evidence, stop"}
}
& python "$root/Docs/Evidence/Phase14D/verify.py" regression --label $Label --report "$Label-regression"
exit $LASTEXITCODE
