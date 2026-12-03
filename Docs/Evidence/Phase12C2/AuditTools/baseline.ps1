$ErrorActionPreference = 'Stop'
$root = 'D:/the hollow'
$out = 'D:/HollowMonster12C2'
New-Item -ItemType Directory -Force "$out/Evidence","$out/Backup" | Out-Null
Get-CimInstance Win32_Process | Where-Object { $_.Name -match 'Unity|opencode' } | Select-Object ProcessId,ParentProcessId,Name,CommandLine | ConvertTo-Json -Depth 4 | Set-Content "$out/Evidence/process-preflight.json"
$files = @('Assets','Packages','ProjectSettings','.planning','Docs','DEVELOPMENT_PROGRESS.md') | ForEach-Object { Get-ChildItem "$root/$_" -File -Recurse -Force }
$manifest = foreach ($f in $files) {
    $relative = $f.FullName.Substring($root.Length+1).Replace('\','/')
    $dest = "$out/Backup/$relative"
    New-Item -ItemType Directory -Force (Split-Path $dest) | Out-Null
    Copy-Item -LiteralPath $f.FullName -Destination $dest
    $hash = (Get-FileHash -LiteralPath $f.FullName -Algorithm SHA256).Hash
    if ($hash -ne (Get-FileHash -LiteralPath $dest -Algorithm SHA256).Hash) { throw "Unstable backup $relative" }
    $guid = if ($f.Extension -eq '.meta') { (Select-String -LiteralPath $f.FullName -Pattern '^guid: (.+)$').Matches.Groups[1].Value } else { '' }
    [pscustomobject]@{path=$relative;sha256=$hash;guid=$guid;bytes=$f.Length}
}
$manifest | ConvertTo-Json -Depth 4 | Set-Content "$out/Evidence/project-baseline.json"
$source = Get-ChildItem 'D:/THEHOLLOWmonster' -Recurse -File | ForEach-Object { [pscustomobject]@{path=$_.FullName.Substring('D:/THEHOLLOWmonster'.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash;bytes=$_.Length} }
$source | ConvertTo-Json -Depth 4 | Set-Content "$out/Evidence/source-baseline.json"
$unstable = @($manifest | Where-Object { (Get-FileHash -LiteralPath "$root/$($_.path)" -Algorithm SHA256).Hash -ne $_.sha256 })
if ($unstable.Count) { throw 'Project changed during baseline' }
[pscustomobject]@{time=(Get-Date -Format o);projectFiles=$manifest.Count;sourceFiles=$source.Count;unstable=$unstable.Count;backup="$out/Backup"} | ConvertTo-Json | Tee-Object -FilePath "$out/Evidence/baseline-result.json"
