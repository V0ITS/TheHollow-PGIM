param([Parameter(Mandatory=$true)][string]$Label)
$ErrorActionPreference='Stop'
$dir='D:/the hollow/Docs/Evidence/Phase15D'
$cases=@(
 @('focused','FiveRegionChecks.RunPolish','HOLLOW_15D_FOCUSED_OK'),
 @('five-region','FiveRegionChecks.Run','HOLLOW_14E_RUNTIME_GATES_OK'),
 @('lifecycle','FiveRegionChecks.RunLifecycle','HOLLOW_14E_LIFECYCLE_OK'),
 @('journey','FiveRegionChecks.RunJourney','HOLLOW_14F_JOURNEY_OK'),
 @('four-region','FourRegionChecks.Run','HOLLOW_14D_RUNTIME_GATES_OK'),
 @('foundation','WorldFoundationChecks.Run','HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK'),
 @('connection','FirstConnectionChecks.Run','HOLLOW_14B_RUNTIME_GATES_OK'),
 @('three-region','ThreeRegionChecks.Run','HOLLOW_14C_RUNTIME_GATES_OK'),
 @('dark-ui','DarkUIChecks.Run','HOLLOW_UI15A_RUNTIME_OK'),
 @('attack-parry','AttackParryChecks.Run','HOLLOW_15B_FOCUSED_OK'),
 @('combat','CombatChecks.Run','HOLLOW_COMBAT_CHECKS_OK'),
 @('enemy-parry','EnemyParryChecks.Run','HOLLOW_ENEMY_PARRY_CHECKS_OK'),
 @('integrated-legacy','ParryAnimationChecks.RunIntegrated','HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK')
)
$frozen=(& python "$dir/verify.py" fingerprint|Out-String).Trim()
if($LASTEXITCODE -ne 0){throw 'Fingerprint failed'}
foreach($case in $cases){
 $now=(& python "$dir/verify.py" fingerprint|Out-String).Trim()
 if($LASTEXITCODE -ne 0 -or $now -cne $frozen){throw 'Source changed during regressions'}
 $arguments=@('-NoProfile','-ExecutionPolicy','Bypass','-File',"$dir/run.ps1",'-Method',$case[1],'-Label',"$Label-$($case[0])",'-Marker',$case[2])
 if($case[0] -eq 'integrated-legacy'){$arguments+='-Parry'}
 & powershell.exe @arguments
 if($LASTEXITCODE -ne 0){throw "Suite failed: $($case[0]); evidence retained"}
}
exit 0
