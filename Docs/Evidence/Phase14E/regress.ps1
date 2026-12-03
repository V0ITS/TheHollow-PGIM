param([Parameter(Mandatory=$true)][string]$Label)
$ErrorActionPreference='Stop'
if($Label -cnotmatch '^[a-z0-9][a-z0-9-]{0,49}$'){throw 'Unsafe label'}
$dir='D:/the hollow/Docs/Evidence/Phase14E'
$cases=@(
    @('five-region','FiveRegionChecks.Run','HOLLOW_14E_RUNTIME_GATES_OK'),
    @('lifecycle','FiveRegionChecks.RunLifecycle','HOLLOW_14E_LIFECYCLE_OK'),
    @('four-region','FourRegionChecks.Run','HOLLOW_14D_RUNTIME_GATES_OK'),
    @('foundation','WorldFoundationChecks.Run','HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK'),
    @('connection','FirstConnectionChecks.Run','HOLLOW_14B_RUNTIME_GATES_OK'),
    @('three-region','ThreeRegionChecks.Run','HOLLOW_14C_RUNTIME_GATES_OK'),
    @('dark-ui','DarkUIChecks.Run','HOLLOW_UI15A_RUNTIME_OK'),
    @('focused','AttackParryChecks.Run','HOLLOW_15B_FOCUSED_OK'),
    @('combat','CombatChecks.Run','HOLLOW_COMBAT_CHECKS_OK'),
    @('enemy-parry','EnemyParryChecks.Run','HOLLOW_ENEMY_PARRY_CHECKS_OK'),
    @('integrated-legacy','ParryAnimationChecks.RunIntegrated','HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK')
)
foreach($case in $cases){
    & python "$dir/verify.py" frozen --label $Label
    if($LASTEXITCODE -ne 0){throw 'Frozen source/tool mismatch'}
    $arguments=@('-NoProfile','-File',"$dir/run.ps1",'-Method',$case[1],'-Label',"$Label-$($case[0])",'-Marker',$case[2],'-NoCapture')
    if($case[0] -eq 'integrated-legacy'){$arguments+='-Parry'}
    & powershell.exe @arguments
    if($LASTEXITCODE -ne 0){throw "Suite failed: $($case[0]); evidence retained, stop"}
}
& python "$dir/verify.py" aggregate --label $Label
exit $LASTEXITCODE
