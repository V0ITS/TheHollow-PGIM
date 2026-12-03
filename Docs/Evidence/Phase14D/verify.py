"""Read-only preservation + task-local contracts; write only unique 14D evidence.

Static routing checks reconstruct the original bytes IN MEMORY by reversing only
the reviewed selections, then compare the immutable baseline SHA256. They are not
Unity gameplay/compile passes. Aggregation/freeze/final gates belong to plans07/08.
"""
import argparse
import base64
import copy
import csv
import datetime as dt
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[3]
EVIDENCE = ROOT / "Docs/Evidence/Phase14D"
PHASE = ROOT / ".planning/phases/14d-broken-sanctum"
BASELINE_HASH = "c00238d2f1329189e38d093e657106bef9fa896aa2568b72df16695ed5c4bd93"
FOCUSED = ("ParryAnimationChecks", "AttackParryChecks", "DarkUIChecks")
WORLD = ("FirstConnectionChecks", "ThreeRegionChecks", "ComboCombatChecks")
MARKERS = {
    "FourRegionLifecycleChecks.Run": "HOLLOW_14D_LIFECYCLE_OK",
    "FourRegionChecks.RunContracts": "HOLLOW_14D_CONTRACTS_OK",
    "FourRegionSetup.Generate": "HOLLOW_14D_DERIVED_VALIDATED_OK",
    "FourRegionSetup.GenerateRegions": "HOLLOW_14D_REGIONS_CREATED_OK",
    "FourRegionSetup.GenerateBootstrap": "HOLLOW_14D_DERIVED_CREATED_OK",
    "FourRegionSetup.Validate": "HOLLOW_14D_DERIVED_VALIDATED_OK",
    "FourRegionSetup.RepairInactiveGateBake": "HOLLOW_14D_NAV_REPAIR_OK",
    "FourRegionChecks.RunWorld": "HOLLOW_14D_WORLD_OK",
    "FourRegionChecks.RunBoss": "HOLLOW_14D_BOSS_OK",
    "FourRegionChecks.RunTimeline": "HOLLOW_14D_TIMELINE_OK",
    "FourRegionChecks.RunLifecycle": "HOLLOW_14D_LIFECYCLE_OK",
    "FourRegionChecks.Run": "HOLLOW_14D_RUNTIME_GATES_OK",
    "WorldFoundationChecks.Run": "HOLLOW_ONE_WORLD_14A_POSITIVE_GATES_OK",
    "FirstConnectionChecks.Run": "HOLLOW_14B_RUNTIME_GATES_OK",
    "ThreeRegionChecks.Run": "HOLLOW_14C_RUNTIME_GATES_OK",
    "DarkUIChecks.Run": "HOLLOW_UI15A_RUNTIME_OK",
    "AttackParryChecks.Run": "HOLLOW_15B_FOCUSED_OK",
    "CombatChecks.Run": "HOLLOW_COMBAT_CHECKS_OK",
    "EnemyParryChecks.Run": "HOLLOW_ENEMY_PARRY_CHECKS_OK",
    "ParryAnimationChecks.RunIntegrated": "HOLLOW_PARRY_ANIMATION_13A1_CHECKS_OK",
}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def digest(data):
    return hashlib.sha256(data).hexdigest()


def load(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def valid_label(label):
    return (isinstance(label, str) and re.fullmatch(r"[a-z0-9][a-z0-9-]{0,79}", label) is not None
            and re.fullmatch(r"con|prn|aux|nul|com[0-9]|lpt[0-9]", label, re.I) is None)


def safe_path(path):
    require(path.is_relative_to(ROOT), "Outside project: " + str(path))
    for part in (path, *path.parents):
        if part == ROOT:
            break
        require(not part.is_symlink() and not (part.exists() and
                getattr(part.stat(follow_symlinks=False), "st_file_attributes", 0) & 0x400),
                "Reparse point not permitted: " + str(part))


def exclusive_json(path, data):
    safe_path(path)
    with path.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(data, stream, indent=2, ensure_ascii=False)
        stream.write("\n")


def inventory():
    paths = [p for p in ROOT.iterdir() if p.is_file()]
    for folder in ("Assets", "Packages", "ProjectSettings", "Docs", ".planning"):
        for base, dirs, files in os.walk(ROOT / folder, followlinks=False):
            for name in dirs:
                safe_path(Path(base) / name)
            paths.extend(Path(base) / name for name in files)
    result = {}
    for path in sorted(paths):
        safe_path(path)
        result[path.relative_to(ROOT).as_posix()] = {"bytes": path.stat().st_size, "sha256": sha(path)}
    return result


def fingerprint_files():
    # Includes all source/assets/settings/packages and execution tools, never Library.
    files = {p.relative_to(ROOT).as_posix(): sha(p)
             for folder in ("Assets", "Packages", "ProjectSettings")
             for p in (ROOT / folder).rglob("*") if p.is_file()}
    for name in ("run.ps1", "verify.py", "allowlist.json", "regress.ps1"):
        files["Docs/Evidence/Phase14D/" + name] = sha(EVIDENCE / name)
    return files


def fingerprint():
    return digest(json.dumps(fingerprint_files(), sort_keys=True, separators=(",", ":")).encode())


def routing_edits(name):
    """Exact reviewed old/new selection hunks; no test-body changes allowed."""
    flag = 'Environment.GetCommandLineArgs().Contains("-hollow14D")'
    if name == "ParryAnimationChecks":
        return [
            ('return "Docs/Evidence/Phase15B/"+', 'return (args.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":"Docs/Evidence/Phase15B/")+'),
            ('public static string Evidence=>', 'public static string Evidence=>' + flag + '?Phase15BEvidence:'),
        ]
    if name == "ComboCombatChecks":
        return [('string evidence=', 'string evidence=' + flag + '||')]
    if name == "AttackParryChecks":
        return [('return "Docs/Evidence/Phase15B/"+', 'return (a.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":"Docs/Evidence/Phase15B/")+')]
    variable = "a" if name == "DarkUIChecks" else "args"
    old = 'return (' + variable + '.Contains("-hollow15B")'
    return [(old, 'return (' + variable + '.Contains("-hollow14D")?"Docs/Evidence/Phase14D/":' + variable + '.Contains("-hollow15B")')]


def undo_routing(name, data):
    for old, new in routing_edits(name):
        require(data.count(new.encode()) == 1, name + ": missing/incorrect owned branch")
        data = data.replace(new.encode(), old.encode(), 1)
    return data


def check_routing(name, data, expected):
    require(digest(undo_routing(name, data)) == expected,
            name + ": assertion/control-flow/legacy behavior changed outside reviewed selection")


def is_editor(process):
    if process.get("Name", "").lower() != "unity.exe":
        return False
    path = process.get("ExecutablePath") or ""
    command = process.get("CommandLine") or ""
    if re.search(r"[\\/]Editor[\\/]Unity\.exe$", path, re.I) or re.search(r"-projectPath\b", command, re.I):
        return True
    # Only positively identified Hub serve is excluded; inaccessible/unknown Unity fails closed.
    return not (re.search(r"Unity Hub[\\/]resources[\\/]unity\.exe$", path, re.I)
                and re.search(r"(?:^|\s)serve(?:\s|$)", command, re.I))


def process_check():
    command = "@((Get-CimInstance Win32_Process -ErrorAction Stop | Where-Object {$_.Name -ieq 'Unity.exe'} | Select-Object Name,ProcessId,ExecutablePath,CommandLine)) | ConvertTo-Json -Compress"
    proc = subprocess.run(["powershell.exe", "-NoProfile", "-Command", command], capture_output=True, text=True)
    require(proc.returncode == 0, "Process query failed: " + proc.stderr)
    processes = json.loads(proc.stdout or "[]")
    if isinstance(processes, dict):
        processes = [processes]
    editors = [p for p in processes if is_editor(p)]
    require(not editors, "Actual/unknown Unity Editor running; do not kill or clean locks: " + json.dumps(editors))
    return {"actualEditors": 0, "hubServeProcesses": len(processes)}


def log_check(text, markers):
    require(bool(text.strip()), "Missing/empty complete log")
    require(all(marker in text for marker in markers), "Missing required markers")
    require(not re.search(r"Exception:|error CS\d+|HOLLOW_\w+_FAILED|Assertion failed|Aborting batchmode", text, re.I),
            "Failure in complete log")
    warnings = sorted(set(line for line in text.splitlines() if re.search(r"warning CS\d+", line)))
    # Existing immutable navigation sources emit these Unity6 deprecations on a runtime recompile.
    require(all(re.search(r"Assets[\\/]_Project[\\/]Editor[\\/]EnemyVisualChecks\.cs\(84,(?:31|109)\): warning CS0618:", line)
                or re.search(r"Assets[\\/]_Project[\\/]Scripts[\\/]World[\\/](?:ArchiveNavigationLinks\.cs\(15,(?:37|49|67|80)\)|ConnectionNavigationLinks\.cs\(14,(?:37|49|67|80)\)): warning CS0618: 'NavMeshLinkInstance\.(?:valid|Remove\(\))' is obsolete:", line)
                for line in warnings), "Unreviewed C# warning: " + repr(warnings))
    return warnings


def result_check(result, text, expected_fingerprint, markers):
    require(type(result.get("exit")) is int and result["exit"] == 0, "Nonzero/missing actual exit")
    require(result.get("sourceFingerprint") == expected_fingerprint and
            result.get("sourceFingerprintAfter") == expected_fingerprint, "Stale/changed source fingerprint")
    require(result.get("logSHA256") == digest(text.encode()), "Complete log hash mismatch")
    return log_check(text, markers)


def schema_check(data):
    require(data["schema"] == 1 and data["status"] in ("PENDING", "AUTOMATED_RUNTIME_PASS", "awaiting_human_verify"), "Known acceptance status")
    require([s["id"] for s in data["scenarios"]] == [f"14D-S{i:02}" for i in range(1, 39)], "Canonical38 IDs")
    require([g["id"] for g in data["gates"]] == [f"D{i}" for i in range(1, 11)], "Ten gates")
    for scenario in data["scenarios"]:
        require(scenario["status"] in ("PENDING", "PASS"), "Known scenario status")
        if scenario["status"] == "PASS":
            require(bool(scenario.get("proofs")) and bool(scenario.get("sourceFingerprint")), "PASS requires process/assertion provenance")
    source = (PHASE / "14d-SOURCE-AUDIT.md").read_text(encoding="utf-8")
    for scenario in data["scenarios"]:
        line = next(line for line in source.splitlines() if line.startswith("| " + scenario["id"] + " |"))
        fields = [v.strip() for v in line.split("|")][1:-1]
        gates, fixture = fields[2].split()
        require(scenario["gates"] == gates.split("/") and scenario["fixtureType"] == fixture, "Gate/fixture crosswalk " + fields[0])
        research = []
        for part in fields[3].replace("R", "").split(","):
            nums = part.split("–")
            research.extend(range(int(nums[0]), int(nums[-1]) + 1))
        require(scenario["research"] == research and bool(scenario["assertion"]), "Research crosswalk " + fields[0])
    covered = {n for s in data["scenarios"] for n in s["research"]} | {1, 2, 3, 37, 38}
    require(covered == set(range(1, 39)), "Research rows omitted")


def audit_check(policy):
    require(sha(EVIDENCE / "baseline.json") == BASELINE_HASH == policy["baselineSHA256"], "Immutable baseline changed")
    baseline = load(EVIDENCE / "baseline.json")["files"]
    require(len(baseline) == policy["baselineCount"] == 4973, "Baseline count")
    for name, expected in policy["immutableAdded"].items():
        require((ROOT / name).is_file() and sha(ROOT / name) == expected, "Audit provenance changed: " + name)
    result = load(EVIDENCE / "initial-scene-audit-result.json")
    require(result["exit"] == 0 and result["editorProcessCountBefore"] == 0 and result["sceneSaveRequested"] is False, "Initial audit provenance")
    warnings = log_check((EVIDENCE / "initial-scene-audit.log").read_text(errors="replace"), ["HOLLOW_14D_INITIAL_SCENE_AUDIT_OK originals never saved"])
    text = (EVIDENCE / "initial-scene-audit.tsv").read_text()
    require(text.count("missingScripts=0;dirty=False") == 5, "Five read-only scenes")
    return baseline, warnings


def allowed_additions(policy):
    assets = set(policy["newAssetsLater"])
    return (set(policy["immutableAdded"]) | assets | {n + ".meta" for n in assets | set(policy["newDirectoriesLater"])}
            | set(policy["docs"]) | {".planning/phases/14d-broken-sanctum/" + n for n in policy["planning"]}
            | {"Docs/Evidence/Phase14D/" + n for n in policy["evidenceAuthored"]})


def evidence_addition(name, policy, names):
    prefix = "Docs/Evidence/Phase14D/"
    if not name.startswith(prefix):
        return False
    rel = name[len(prefix):]
    if "/" not in rel:
        for suffix in ("-check.json", "-launch.json", "-result.json", ".log"):
            if rel.endswith(suffix) and valid_label(rel[:-len(suffix)]):
                # Logs/results require a launch reservation; standalone check reports do not.
                return suffix in ("-check.json", "-launch.json") or prefix + rel[:-len(suffix)] + "-launch.json" in names
        return False
    label, leaf = rel.split("/", 1)
    return (valid_label(label) and prefix + label + "-launch.json" in names and
            Path(leaf).suffix in policy["evidenceLeafExtensions"] and ".." not in Path(leaf).parts)


def deltas(old, current, approved_edits, approved_new):
    deleted = sorted(set(old) - set(current))
    changed = sorted(n for n in old if n in current and old[n]["sha256"] != current[n]["sha256"])
    added = sorted(set(current) - set(old))
    require(not deleted, "Deleted protected files: " + repr(deleted))
    require(set(changed) <= approved_edits, "Unapproved edits: " + repr(sorted(set(changed) - approved_edits)))
    require(set(added) <= approved_new, "Unapproved additions: " + repr(sorted(set(added) - approved_new)))
    return changed, added


def guid_check(entries):
    seen = {}
    for name, text in entries:
        match = re.search(r"^guid: ([0-9a-f]{32})$", text, re.M)
        require(match is not None, "Missing GUID: " + name)
        require(match[1] not in seen, "GUID collision: " + name + " / " + seen.get(match[1], ""))
        seen[match[1]] = name
    return len(seen)


def preserve():
    policy = load(EVIDENCE / "allowlist.json")
    old, warnings = audit_check(policy)
    current = inventory()
    approved = set(policy["docs"]) | {".planning/phases/14d-broken-sanctum/" + n for n in policy["planning"]}
    for name, expected in policy["generatedProjects"].items():
        require(current[name]["sha256"] == expected, "Unreviewed generated project delta: " + name)
        approved.add(name)
    for name in FOCUSED + WORLD:
        path = "Assets/_Project/Editor/" + name + ".cs"
        if current[path]["sha256"] != old[path]["sha256"]:
            check_routing(name, (ROOT / path).read_bytes(), old[path]["sha256"])
        approved.add(path)
    for name, expected in policy["reviewedRuntimeHashes"].items():
        require(name in policy["runtimeEditsLater"] and current[name]["sha256"] == expected, "Unreviewed runtime edit: " + name)
        approved.add(name)
    additions = allowed_additions(policy) | {n for n in current if evidence_addition(n, policy, current)}
    changed, added = deltas(old, current, approved, additions)
    for name in added:
        if name.startswith("Assets/"):
            companion = name[:-5] if name.endswith(".meta") else name + ".meta"
            require((ROOT / companion).exists(), "Missing new asset/meta companion: " + companion)
    unique = guid_check((n, (ROOT / n).read_text()) for n in current if n.startswith("Assets/") and n.endswith(".meta"))
    return {"baselineFiles": len(old), "protectedUnchanged": len(old) - len(changed),
            "modified": {n: {"before": old[n]["sha256"], **current[n]} for n in changed},
            "added": {n: current[n] for n in added}, "deleted": [], "uniqueAssetGuids": unique,
            "scopedBytes": sum(v["bytes"] for v in current.values()),
            "baselineScopedBytes": sum(v["bytes"] for v in old.values()),
            "newFileBytes": sum(current[n]["bytes"] for n in added),
            "storageScope": "Assets/Packages/ProjectSettings/Docs/.planning/root files; Library neither hashed nor counted",
            "knownAuditWarnings": warnings}


def rejected(call):
    try:
        call()
    except ValueError:
        return
    raise ValueError("Negative contract unexpectedly accepted")


def self_tests():
    motion_cases = {
        "p.transform.position==target": False,
        "p.transform.position == target": False,
        "p.transform.position != target": False,
        "var position = p.transform.position;": False,
        "p.transform.position = target;": True,
        "p.transform.position=target;": True,
        "p.transform.position += delta;": True,
        "p.transform.position -= delta;": True,
        "p.transform.position *= scale;": True,
        "p.transform.position /= scale;": True,
        "p.transform.position = = target;": True,
        "p.Warp(target);": True,
        "body.Move (delta);": True,
        "p.SetPositionAndRotation(target, rotation);": True,
        "Place (target);": True,
    }
    for source, blocked in motion_cases.items():
        require(direct_motion(source) == blocked, "Traversal predicate: " + source)
    original = {"Assets/runtime.cs": "old", "Docs/Evidence/Phase14D/verify.py": "old"}
    reviewed = {"Docs/Evidence/Phase14D/verify.py"}
    freeze_delta(original, {**original, "Docs/Evidence/Phase14D/verify.py": "new"}, reviewed)
    rejected(lambda: freeze_delta(original, {**original, "Assets/runtime.cs": "new"}, reviewed))
    rejected(lambda: freeze_delta(original, {**original, "Assets/new.cs": "new"}, reviewed))
    rejected(lambda: freeze_delta(original, {}, reviewed))
    require(valid_label("contract-01"), "Valid label")
    for label in ("../old", "a/b", "a\\b", "a:b", "CON", "con", "lpt1", "x.", "", "a b", "x" * 81):
        require(not valid_label(label), "Unsafe label accepted: " + repr(label))
    require(not is_editor({"Name": "unity.exe", "ExecutablePath": "D:/Unity Hub/resources/unity.exe", "CommandLine": '"D:/Unity Hub/resources/unity.exe" serve'}), "Hub serve is not Editor")
    for process in ({"Name": "Unity.exe", "ExecutablePath": "D:/Editor/Unity.exe"}, {"Name": "Unity.exe", "CommandLine": "-projectPath project"}, {"Name": "Unity.exe"}):
        require(is_editor(process), "Actual/unknown Editor must block")
    text = "HOLLOW_TEST_OK\n"
    good = {"exit": 0, "sourceFingerprint": "fresh", "sourceFingerprintAfter": "fresh", "logSHA256": digest(text.encode())}
    result_check(good, text, "fresh", ["HOLLOW_TEST_OK"])
    for key, value in (("exit", 1), ("exit", None), ("sourceFingerprint", "stale"), ("sourceFingerprintAfter", "changed"), ("logSHA256", "bad")):
        rejected(lambda k=key, v=value: result_check({**good, k: v}, text, "fresh", ["HOLLOW_TEST_OK"]))
    rejected(lambda: result_check(good, text, "fresh", ["MISSING"]))
    rejected(lambda: log_check(text + "\nException: after success", ["HOLLOW_TEST_OK"]))
    rejected(lambda: log_check(text + "\nOther.cs(84,31): warning CS0618: unexpected", ["HOLLOW_TEST_OK"]))
    old = {"protected": {"sha256": "old"}}
    rejected(lambda: deltas(old, {}, set(), set()))
    rejected(lambda: deltas(old, {"protected": {"sha256": "changed"}}, set(), set()))
    rejected(lambda: deltas(old, {**old, "Assets/unknown.cs": {"sha256": "new"}}, set(), set()))
    rejected(lambda: guid_check([("a", "guid: " + "a" * 32), ("b", "guid: " + "a" * 32)]))
    schema = load(EVIDENCE / "acceptance.json")
    schema_check(schema)
    bad = copy.deepcopy(schema); bad["scenarios"][0]["status"] = "PASS"; bad["scenarios"][0].pop("proofs", None)
    rejected(lambda: schema_check(bad))
    bad = copy.deepcopy(schema); bad["scenarios"].pop()
    rejected(lambda: schema_check(bad))
    return "15 traversal predicate cases; freeze amendment runtime edit/addition/deletion negatives; label/process/exit/full-log/marker/fingerprint/deletion/edit/addition/GUID/missing-scenario/premature-PASS negatives passed"


def powershell_contract():
    # Parse and execute ONLY guard function ASTs; never invoke runner launch body.
    script = r'''
$ErrorActionPreference='Stop'
$tokens=$null; $errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseFile($args[0],[ref]$tokens,[ref]$errors)
if($errors.Count){throw ($errors | Out-String)}
foreach($name in @('Assert-Label','Test-Editor','Assert-Unused','Assert-Mode')) {
  $fn=@($ast.FindAll({param($n) $n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true))
  if($fn.Count -ne 1){throw "Missing guard $name"}; Invoke-Expression $fn[0].Extent.Text
}
Assert-Label 'contract-01'
foreach($bad in @('../old','a/b','a\b','CON','con','a:b','a b','x.','')) {
  $denied=$false;try{Assert-Label $bad}catch{$denied=$true};if(!$denied){throw "Label accepted: $bad"}
}
if(Test-Editor ([pscustomobject]@{Name='unity.exe';ExecutablePath='D:/Unity Hub/resources/unity.exe';CommandLine='unity.exe serve'})){throw 'Hub rejected'}
foreach($p in @([pscustomobject]@{Name='Unity.exe';ExecutablePath='D:/Editor/Unity.exe';CommandLine=''},[pscustomobject]@{Name='Unity.exe';ExecutablePath='';CommandLine='-projectPath x'},[pscustomobject]@{Name='Unity.exe';ExecutablePath='';CommandLine=''})) {if(!(Test-Editor $p)){throw 'Editor allowed'}}
$script:collision=''
function Test-Path {param($LiteralPath) return $LiteralPath -eq $script:collision}
Assert-Unused 'D:/fixed' 'fresh'
foreach($suffix in @('.log','-launch.json','-result.json','')) {
  $script:collision='D:/fixed/fresh'+$suffix;$denied=$false
  try{Assert-Unused 'D:/fixed' 'fresh'}catch{$denied=$true};if(!$denied){throw 'Overwrite accepted'}
}
Assert-Mode 'CombatChecks.Run' $false $false
Assert-Mode 'FourRegionChecks.RunContracts' $true $false
foreach($case in @(@('CombatChecks.Run',$true,$false),@('FourRegionChecks.RunContracts',$false,$false),@('ParryAnimationChecks.RunIntegrated',$false,$false),@('Unknown.Run',$false,$false))) {
  $denied=$false;try{Assert-Mode $case[0] $case[1] $case[2]}catch{$denied=$true};if(!$denied){throw 'Invalid mode accepted'}
}
'POWERSHELL_GUARDS_OK'
'''
    # -Command argv behavior varies in Windows PowerShell; use stdin and a literal fixed path.
    script = script.replace("$args[0]", "'" + str(EVIDENCE / "run.ps1").replace("'", "''") + "'")
    proc = subprocess.run(["powershell.exe", "-NoProfile", "-NonInteractive", "-Command", script], capture_output=True, text=True)
    require(proc.returncode == 0 and "POWERSHELL_GUARDS_OK" in proc.stdout, "PowerShell guards: " + proc.stdout + proc.stderr)
    return "PowerShell AST parse + actual guard functions/negative cases passed; no Unity process launched"


def contract(scope):
    for name in ("run.ps1", "verify.py", "acceptance.json", "allowlist.json"):
        require((EVIDENCE / name).is_file(), "Missing infrastructure: " + name)
    policy = load(EVIDENCE / "allowlist.json")
    baseline, warnings = audit_check(policy)
    runner = (EVIDENCE / "run.ps1").read_text()
    for token in ("$dir=\"$root/Docs/Evidence/Phase14D\"", "'D:/the hollow'", "6000.6.4f1/Editor/Unity.exe",
                  "[IO.FileMode]::CreateNew", "'Local\\Hollow14DRunner'", "-PassThru -Wait",
                  "$actualExit=$process.ExitCode", "'-hollow14D','-hollow15B','-hollowRun',$Label",
                  "'-hollow15BNoCapture'", "Get-CimInstance Win32_Process -ErrorAction Stop",
                  "sourceFingerprintAfter=$after", "[IO.File]::ReadAllText($log)", "run-result --label $Label"):
        require(token in runner, "Runner protection missing: " + token)
    require(runner.index("# Recheck immediately") < runner.index("Start-Process -FilePath"), "Prelaunch process ordering")
    require(not re.search(r"Stop-Process|taskkill|Remove-Item", runner, re.I), "Destructive runner operation")
    result = {"selfTests": self_tests(), "powershell": powershell_contract(), "scope": scope, "auditWarnings": warnings}
    groups = FOCUSED + WORLD if scope == "all" else FOCUSED if scope == "routing-focused" else WORLD if scope == "routing-world" else ()
    for name in groups:
        path = "Assets/_Project/Editor/" + name + ".cs"
        data = (ROOT / path).read_bytes(); expected = baseline[path]["sha256"]
        check_routing(name, data, expected)
        original = undo_routing(name, data)
        rejected(lambda: check_routing(name, original, expected))
        rejected(lambda: check_routing(name, data + b"\n// unrelated edit\n", expected))
        rejected(lambda: check_routing(name, data.replace(b'-hollow15B', b'-hollow15X'), expected))
        rejected(lambda: check_routing(name, data.replace(b'-hollow14D', b'-hollow14X'), expected))
    result["routingSites"] = list(groups)
    if groups:
        result["flagCases"] = routing_flag_cases(groups, baseline)
    result["routingProof"] = "Exact reviewed selector hunks + inverse baseline hashes: 14D first, historical 15B/no-flag expressions byte-identical. Static only; Unity compilation/regressions pending07."
    if scope in ("routing-world", "all"):
        foundation = ROOT / "Assets/_Project/Editor/WorldFoundationChecks.cs"
        require(sha(foundation) == baseline[foundation.relative_to(ROOT).as_posix()]["sha256"], "Foundation source changed")
        # Its only evidence operation creates the already-existing14A directory;
        # no File.Write/Capture call. Actual stdout/log is captured by14D runner.
        require(not re.search(r"File\.(?:Write|Append)|Capture\(", foundation.read_text()), "Unreviewed foundation evidence writer")
        for i in (1, 2):
            for suffix in (".unity", ".unity.meta"):
                path = f"Assets/_Project/World14APrototype/Region{i}{suffix}"
                require(sha(ROOT / path) == baseline[path]["sha256"], "Foundation fixture prerequisite missing/changed")
        result["foundationTrace"] = "Unmodified WorldFoundation has no capture/file-output call; existing fixtures verified; marker/log uses14D runner. Existing14A directory creation is idempotent."
        # Bind inherited capture guards to unchanged audited source. Only the
        # Parry integrated entry sets Active through its required -Parry switch.
        inherited = ("HumanoidAnimationChecks", "EnemyVisualChecks", "EnemyVarietyChecks", "LivingDungeonChecks", "AtmosphereChecks", "AtmosphereAudit", "ConnectedWorldChecks", "WeaponVisualPolishChecks", "WeaponStylesChecks")
        for name in inherited:
            path = "Assets/_Project/Editor/" + name + ".cs"
            require(sha(ROOT / path) == baseline[path]["sha256"], "Inherited capture/assertions changed: " + name)
        result["inheritedTrace"] = {
            "ParryIntegrated": "-Parry sets Active; LivingDungeonChecks.Route and AtmosphereAudit.Evidence choose ParryAnimationChecks.Evidence. Enemy binding-probes TSV uses Route; image helpers retain existing NoCapture guards.",
            "ConnectedWorld": "RunIntegrated does not call Audit (historical label-audit writer); runtime captures go through AtmosphereChecks.Capture.",
            "WeaponStylesAndPolish": "Image writers require dedicated SessionState graphics flags; reviewed RunIntegrated chain does not invoke RunWithGraphics. Fresh Editor has those flags false.",
            "CombatAndEnemyParry": "Required suite success markers/logs captured by wrapper under unique14D label; not a new historical verifier run."
        }
    return result


def routing_flag_cases(groups, baseline):
    """Evaluate reviewed selector expressions with explicit argument sets.

    The expression branches are parsed from actual bytes, not a second modeled
    routing implementation. Reconstruction/hash above protects every fallback.
    Windows PowerShell's old C# compiler lacks expression-bodied properties, so
    only convert those pure expressions to an equivalent return getter in memory.
    No source copies or Unity dependencies are written to disk.
    """
    classes = []
    for name in dict.fromkeys(("ParryAnimationChecks", *groups)):
        raw = (ROOT / ("Assets/_Project/Editor/" + name + ".cs")).read_bytes()
        # routing-world scope is task-local: evaluate its dependency with reviewed
        # 14D selector in memory if task2 has not run; do not claim task2 passed.
        if name == "ParryAnimationChecks" and name not in groups and b'-hollow14D' not in raw:
            path = "Assets/_Project/Editor/" + name + ".cs"
            require(digest(raw) == baseline[path]["sha256"], "Unreviewed dependency")
            for old, new in routing_edits(name):
                raw = raw.replace(old.encode(), new.encode(), 1)
        lines = [line.strip() for line in raw.decode().splitlines() if
                 ("static string Evidence" in line or "static string Phase15BEvidence" in line or
                  "static bool NoCapture" in line or "string evidence=" in line)]
        require(bool(lines), "No selector: " + name)
        members = []
        for line in lines:
            line = line.replace("Environment.GetCommandLineArgs()", "Flags")
            if "string evidence=" in line:
                line = "public static string Evidence {get{return " + line.split("string evidence=", 1)[1][:-1] + ";}}"
            elif "=>" in line:
                prefix, expression = line.split("=>", 1)
                line = prefix + " {get{return " + expression[:-1] + ";}}"
            elif line.startswith("static string Evidence"):
                line = "public " + line
            members.append(line)
        classes.append("public static class " + name + " {public static string[] Flags;" + "\n".join(members) + "}")
    csharp = "using System;using System.Linq;" + "\n".join(classes)
    encoded = base64.b64encode(csharp.encode()).decode()
    tests = []
    defaults = {"ParryAnimationChecks": "D:/HollowParry13A1/Evidence", "AttackParryChecks": "Docs/Evidence/Phase15B/interactive",
                "DarkUIChecks": "Docs/Evidence/Phase15A/interactive", "ThreeRegionChecks": "Docs/Evidence/Phase14C/interactive",
                "ComboCombatChecks": "Docs/Evidence/Phase12B5A"}
    cases = [(["-hollow14D", "-hollow15B", "-hollowRun", "case-01"], "Docs/Evidence/Phase14D/case-01"),
             (["-hollow14D", "-hollowRun", "case-01"], "Docs/Evidence/Phase14D/case-01"),
             (["-hollow15B", "-hollowRun", "case-01"], "Docs/Evidence/Phase15B/case-01")]
    for name in groups:
        for flags, expected in cases:
            args = "@(" + ",".join("'" + flag + "'" for flag in flags) + ")"
            tests.append(f"[{name}]::Flags={args};[ParryAnimationChecks]::Flags={args};if([{name}]::Evidence -cne '{expected}'){{throw 'Routing {name}: {expected}'}}")
        tests.append(f"[{name}]::Flags=@();[ParryAnimationChecks]::Flags=@()")
        if name == "FirstConnectionChecks":
            tests.append("if([FirstConnectionChecks]::Evidence -cnotmatch '^Docs/Evidence/Phase14B/interactive-[0-9]{8}-[0-9]{6}$'){throw 'Legacy world fallback'}")
        else:
            tests.append(f"if([{name}]::Evidence -cne '{defaults[name]}'){{throw 'Legacy {name}'}}")
    tests.extend([
        "[ParryAnimationChecks]::Flags=@('-hollow14D','-hollow15B','-hollow15BNoCapture');if(![ParryAnimationChecks]::NoCapture){throw 'Scoped NoCapture missing'}",
        "[ParryAnimationChecks]::Flags=@('-hollow15BNoCapture');if([ParryAnimationChecks]::NoCapture){throw 'Unscoped capture suppression'}",
    ])
    script = "$ErrorActionPreference='Stop';Add-Type -TypeDefinition ([Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('" + encoded + "')));" + ";".join(tests) + ";'CSHARP_ROUTING_CASES_OK'"
    proc = subprocess.run(["powershell.exe", "-NoProfile", "-NonInteractive", "-Command", script], capture_output=True, text=True)
    require(proc.returncode == 0 and "CSHARP_ROUTING_CASES_OK" in proc.stdout, "Pure C# selector cases: " + proc.stdout + proc.stderr)
    return {"compiledSelectorCases": len(groups) * 4 + 2, "status": "PASS", "scope": "Pure C# selector snippets only, not Unity compilation"}


def check_run(label):
    require(valid_label(label), "Unsafe label")
    result = load(EVIDENCE / (label + "-result.json"))
    log = EVIDENCE / (label + ".log")
    text = log.read_bytes().decode("utf-8", errors="replace")
    markers = [MARKERS[result["method"]]] if result["method"] in MARKERS else result.get("requiredMarkers", [])
    require(bool(markers), "Unknown method markers; register reviewed marker before run")
    # Raw SHA includes original newlines; do not use universal newline translation.
    if result["method"] in {"FourRegionSetup.GenerateRegions", "FourRegionSetup.GenerateBootstrap", "FourRegionSetup.RepairInactiveGateBake"}:
        require(type(result.get("exit")) is int and result["exit"] == 0, "Generator actual exit")
        require(result.get("sourceFingerprintAfter") == fingerprint(), "Generator final fingerprint changed")
        require(result.get("logSHA256") == digest(text.encode()), "Complete generator log hash mismatch")
        log_check(text, markers)
        preserve()  # New scene/nav output is intentional; original assets still fail closed.
    else:
        result_check(result, text, fingerprint(), markers)
    return {"runLabel": label, "exit": result["exit"], "requiredMarkers": markers, "status": "PROCESS_CHECK_ONLY"}


SUITES = {
    "four-region": "FourRegionChecks.Run", "lifecycle": "FourRegionChecks.RunLifecycle",
    "foundation": "WorldFoundationChecks.Run", "connection": "FirstConnectionChecks.Run",
    "three-region": "ThreeRegionChecks.Run", "dark-ui": "DarkUIChecks.Run",
    "focused": "AttackParryChecks.Run", "combat": "CombatChecks.Run",
    "enemy-parry": "EnemyParryChecks.Run", "integrated-legacy": "ParryAnimationChecks.RunIntegrated",
}
FULL_MARKERS = ["HOLLOW_14D_" + s for s in (
    "INITIALIZATION_GEOMETRY_OK", "CONTINUOUS_ROUTE_OK", "B_COMBAT_OK",
    "B_BASIC_ONLY_VICTORY_OK", "UNLOAD_GUARDS_OK", "TWO_TIMELINES_RELOAD_OK")]
FULL_MARKERS += ["HOLLOW_14D_ACTUAL_RELOAD_OK defeated=" + s for s in ("False", "True")]
FULL_MARKERS += ["HOLLOW_14D_WEAPON_CANCEL_OK " + s for s in ("RustySword", "Greatsword", "BattleAxe", "GuardianBlade")]
BUFFER_CASES = ("consume", "early-expired", "stall-expired", "pause", "stun", "death", "reset", "disable", "input-disable", "suppression", "weapon-switch")
FULL_MARKERS += ["HOLLOW_14D_BUFFER_SAFETY_OK " + s for s in BUFFER_CASES[1:]]
INTEGRATED_MARKERS = ["HOLLOW_PARRY_PRESENTATION_ASSERTIONS_OK captures=skipped"] + ["HOLLOW_" + s + "_CHECKS_OK" for s in
    ("COMBO_COMBAT", "WEAPON_STYLES", "CORE_ACCEPTANCE", "CONNECTED_WORLD_12C6", "RPG", "MEMORY", "STAGE01", "STAGE02", "STAGE03", "STAGE04", "STAGE05")]


def freeze(label):
    require(valid_label(label), "Safe freeze label")
    process_check()
    preservation = preserve()
    return {"fingerprint": fingerprint(), "files": inventory(), "preservation": preservation,
            "hashPolicy": "Snapshot before writing this report; report never hashes itself. Library excluded."}


def frozen(label):
    require(valid_label(label), "Safe acceptance label")
    report = load(EVIDENCE / (label + "-freeze-check.json"))
    require(report["status"] == "PASS" and report["mode"] == "freeze", "Passing freeze required")
    if report["data"]["fingerprint"] != fingerprint():
        report["verifierAmendment"] = verifier_amendment(label, report)
    return report


def freeze_delta(original, current, reviewed):
    require(set(original) == set(current), "Frozen source added/deleted")
    changed = {name for name in original if original[name] != current[name]}
    require(changed <= reviewed, "Frozen runtime/assets/settings/runner changed: " + repr(sorted(changed - reviewed)))
    return sorted(changed)


def verifier_amendment(label, report):
    # Explicit acceptance-02 verifier-only amendment; never rewrite the original freeze/results.
    require(label == "acceptance-02", "Source changed after freeze")
    freeze_path = EVIDENCE / (label + "-freeze-check.json")
    require(sha(freeze_path) == "1a684e89e6c73b40c5eb5eae728eff48ecf4e67087ebdcff2463691712a0e543", "Original freeze changed")
    prefix = "Docs/Evidence/Phase14D/"
    reviewed = {prefix + "verify.py", prefix + "allowlist.json"}
    original = {n: v["sha256"] for n, v in report["data"]["files"].items()
                if n.startswith(("Assets/", "Packages/", "ProjectSettings/"))
                or n in {prefix + s for s in ("verify.py", "allowlist.json", "run.ps1", "regress.ps1")}}
    current = fingerprint_files()
    changed = freeze_delta(original, current, reviewed)
    require(digest(json.dumps(original, sort_keys=True, separators=(",", ":")).encode()) == report["data"]["fingerprint"], "Frozen inventory/fingerprint mismatch")
    policy_bytes = (EVIDENCE / "allowlist.json").read_bytes()
    addition = b'    "Docs/ECHOES_OF_WISDOM_NARRATIVE.md",\n'
    require(policy_bytes.count(addition) == 1 and digest(policy_bytes.replace(addition, b"", 1)) == original[prefix + "allowlist.json"], "Only exact narrative documentation authorization permitted")
    paths = [freeze_path, EVIDENCE / (label + "-regression-check.json")]
    for suffix in SUITES:
        paths += [EVIDENCE / (label + "-" + suffix + ext) for ext in ("-launch.json", "-result.json", ".log")]
    for folder in (label + "-four-region", label + "-focused"):
        paths += sorted((EVIDENCE / folder).rglob("*.tsv"))
    hashes = {p.relative_to(ROOT).as_posix(): sha(p) for p in paths}
    require(len(hashes) == 35 and digest(json.dumps(hashes, sort_keys=True, separators=(",", ":")).encode()) == "f04fa2d0ba115ceacacd6c11167ee2e41aa227e09ec52025d891f4a26de2df17", "Original evidence changed")
    return {"reason": "Correct == false positive; retain assignment/direct-motion rejection. Authorize only optional narrative document.",
            "originalFingerprint": report["data"]["fingerprint"], "currentVerifierFingerprint": fingerprint(),
            "changes": {n: {"before": original[n], "after": current[n]} for n in changed},
            "originalEvidenceHashes": hashes, "runtimeAssetsSettingsRunners": "byte-identical to original freeze"}


def evidence_run(label, suffix, method, frozen_report):
    name = label + "-" + suffix
    result = load(EVIDENCE / (name + "-result.json"))
    launch = load(EVIDENCE / (name + "-launch.json"))
    text = (EVIDENCE / (name + ".log")).read_bytes().decode("utf-8", errors="replace")
    require(result["method"] == launch["method"] == method and result["label"] == launch["label"] == name, "Run identity")
    require(result["noCapture"] and launch["noCapture"] and launch["editorProcessCountBefore"] == 0, "Launch controls")
    require(dt.datetime.fromisoformat(result["started"]) >= dt.datetime.fromisoformat(frozen_report["finished"]), "Run predates freeze")
    markers = [MARKERS[method]]
    if suffix == "four-region": markers += FULL_MARKERS
    if suffix == "lifecycle": markers += ["HOLLOW_14D_PRELOAD_SENTINELS_OK", "HOLLOW_14D_WARDEN_PERMISSION_OK", "HOLLOW_14D_STAGE_TIMELINE_OK"]
    if suffix == "focused":
        markers += ["15B_STYLE_PASS " + s for s in ("RustySword", "Greatsword", "BattleAxe", "GuardianBlade")]
        markers += ["15B_BUFFER_PASS " + s for s in BUFFER_CASES]
        markers += ["15B_LIFECYCLE_PASS", "15B_EXTENDED_PASS buffered=4 rejected=4"]
    if suffix == "integrated-legacy":
        markers += INTEGRATED_MARKERS
        require(launch["parry"] and "-hollowParry13A1" in result["command"], "Integrated invocation")
    result_check(result, text, frozen_report["data"]["fingerprint"], markers)
    require(launch["sourceFingerprint"] == result["sourceFingerprint"], "Launch fingerprint")
    return {"runLabel": name, "method": method, "exit": result["exit"], "logPath": "Docs/Evidence/Phase14D/" + name + ".log",
            "logSHA256": result["logSHA256"], "sourceFingerprint": result["sourceFingerprint"], "requiredMarkers": markers}


def timing_check(label):
    folder = EVIDENCE / (label + "-focused")
    with (folder / "timings.tsv").open() as stream: rows = list(csv.DictReader(stream, delimiter="\t"))
    require(len(rows) == 32 and sum(r["result"] == "accepted" and "recovery" in r["case"] for r in rows) == 16, "Four-weapon recovery timing rows")
    with (folder / "timings-extended.tsv").open() as stream: rows = list(csv.DictReader(stream, delimiter="\t"))
    require(len(rows) == 8, "Extended timing rows")
    for group in ("buffered", "rejected"):
        samples = [r for r in rows if r["result"] == group]
        require(len(samples) == 4, "Four extended samples per group")
        for row in samples:
            if group == "rejected":
                require(all(row[k] == "NA" for k in ("input_state_sim_ms", "state_pose_sim_ms", "total_sim_ms")), "Rejected input no pose")
            else:
                require(0 < float(row["buffer_wait_sim_ms"]) <= 100.1 and 0 <= float(row["state_pose_sim_ms"]) < 60, "Buffer/pose limits")
                for clock in ("sim", "wall"):
                    require(abs(float(row["total_" + clock + "_ms"]) - float(row["input_state_" + clock + "_ms"]) - float(row["state_pose_" + clock + "_ms"])) < .004, "Timing arithmetic")
    return {"immediateRows": 32, "recoveryAccepted": 16, "extendedRows": 8, "bufferLimitMs": 100}


def direct_motion(source):
    return bool(re.search(r"\.\s*(?:Warp|Move)\s*\(|SetPosition|transform\s*\.\s*position\s*(?:=(?!=)|[+\-*/%&|^]=)|\bPlace\s*\(", source))


def trace_check(label):
    path = EVIDENCE / (label + "-four-region") / "continuous-traversal.tsv"
    with path.open() as stream: rows = list(csv.DictReader(stream, delimiter="\t"))
    require(len(rows) > 1000, "Nontrivial uninterrupted traversal trace")
    regions = []
    for row in rows:
        if not regions or row["region"] != regions[-1]: regions.append(row["region"])
    require(regions == ["forsaken", "drowned", "archive", "sanctum", "archive", "drowned", "forsaken"], "Actual forward/reverse crossings without jitter")
    for a, b in zip(rows, rows[1:]):
        require(int(b["frame"]) > int(a["frame"]), "Monotonic route frames")
        require(sum((float(b[k])-float(a[k]))**2 for k in ("x", "y", "z")) ** .5 < .6, "Trace teleport")
    source = (ROOT / "Assets/_Project/Editor/FourRegionChecks.World.cs").read_text()
    require(not direct_motion(source), "Fixture/direct motion in traversal source")
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path), "rows": len(rows), "crossings": regions}


def regression(label, publish=True):
    frozen_report = frozen(label)
    runs = {suffix: evidence_run(label, suffix, method, frozen_report) for suffix, method in SUITES.items()}
    timings, trace = timing_check(label), trace_check(label)
    external = []
    for name in ("Docs/Evidence/Phase14/external-baseline.json", "Docs/Evidence/Phase15A/external-assets.json"):
        if (ROOT / name).is_file(): external += load(ROOT / name)
    for item in external: require(Path(item["path"]).is_file() and sha(Path(item["path"])) == item["sha256"], "External asset changed")
    data = load(EVIDENCE / "acceptance.json"); schema_check(data)
    for scenario in data["scenarios"]:
        number = int(scenario["id"][-2:])
        selected = ["four-region", "lifecycle"] if number <= 32 else {33:["foundation"],34:["connection"],35:["three-region"],36:["dark-ui"],37:["focused"],38:["combat","enemy-parry","integrated-legacy"]}[number]
        if number in (4, 18, 31): selected += ["dark-ui", "focused"]
        if number == 27: selected += ["focused"]
        scenario.update(status="PASS", sourceFingerprint=frozen_report["data"]["fingerprint"], proofs=[runs[s] for s in selected])
    for gate in data["gates"]:
        gate["status"] = "PENDING" if gate["id"] == "D10" else "PASS"
        gate["subchecks"] = {"scenarios": [s["id"] for s in data["scenarios"] if gate["id"] in s["gates"]], "preservation": "PASS", "documents": "PENDING" if gate["id"] == "D10" else "not applicable"}
    data.update(status="AUTOMATED_RUNTIME_PASS", scope="Four-region automated runtime/regression accepted; PDF gate pending; manual acceptance pending.", aggregation="Frozen actual processes, unchanged assertion sources, full logs, timings and continuous trace validated.", freezeLabel=label, trace=trace, verifierAmendment=frozen_report.get("verifierAmendment"))
    schema_check(data)
    preservation = preserve()
    if publish: (EVIDENCE / "acceptance.json").write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    return {"runs": runs, "timings": timings, "trace": trace, "externalUnchanged": len(external), "preservation": preservation, "acceptance": data}


def docs_check():
    import pymupdf
    pdf_path = ROOT / "Game-Design-Document-The-Hollow-Below.pdf"
    with pymupdf.open(pdf_path) as pdf:
        text = "\n".join(page.get_text() for page in pdf)
        images = sum(len(page.get_images()) for page in pdf)
        pages = len(pdf)
    require(pages == 6 and images >= 1, "Six-page PDF with embedded flowchart")
    for phrase in ("empat region", "checkpoint", "manual", "Sanctum"):
        require(phrase.lower() in text.lower(), "PDF missing scope: " + phrase)
    image = pymupdf.Pixmap(str(ROOT / "Docs/GDD_FLOWCHART.png"))
    require(image.width > 100 and image.height > 100, "Decoded graphical flowchart")
    baseline = load(EVIDENCE / "baseline.json")["files"]
    require(sha(ROOT / "Game-Design-Document-Template.pdf") == baseline["Game-Design-Document-Template.pdf"]["sha256"], "Original template unchanged")
    return {"pages": pages, "embeddedImages": images, "textCharacters": len(text), "flowchartPixels": [image.width,image.height], "files": {n:sha(ROOT/n) for n in ("Game-Design-Document-The-Hollow-Below.pdf", "Docs/GDD_FLOWCHART.png", "Docs/GAME_DESIGN_DOCUMENT.md", "Docs/build_gdd.py")}}


def final_check(label):
    result = regression(label, publish=False)
    result["documents"] = docs_check()
    data = result["acceptance"]
    data["status"] = "awaiting_human_verify"
    data["scope"] = "Ten automated gates passed; art/control feel/physical DS4/Windows acceptance remains manual-pending. STOP14D."
    data["gates"][-1]["status"] = "PASS"
    data["gates"][-1]["subchecks"]["documents"] = result["documents"]
    (EVIDENCE / "acceptance.json").write_text(json.dumps(data,indent=2)+"\n",encoding="utf-8")
    result["preservation"] = preserve()
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=("contract", "preflight", "preserve", "fingerprint", "run-result", "freeze", "regression", "docs", "final"))
    parser.add_argument("--scope", default="all", choices=("infrastructure", "routing-focused", "routing-world", "all"))
    parser.add_argument("--label")
    parser.add_argument("--report", help="Unique safe label; emits <label>-check.json without overwrite")
    args = parser.parse_args()
    started = dt.datetime.now(dt.timezone.utc)
    if args.mode == "fingerprint":
        print(fingerprint()); return 0
    try:
        if args.mode == "contract":
            data = contract(args.scope)
        elif args.mode in ("preserve", "preflight"):
            data = preserve()
            if args.mode == "preflight":
                data["processes"] = process_check()
                require(Path("D:/Folder Installs Unity/6000.6.4f1/Editor/Unity.exe").is_file(), "Installed Editor missing")
        elif args.mode == "run-result":
            data = check_run(args.label)
        elif args.mode == "freeze":
            require(args.report == args.label + "-freeze", "Freeze report must be <label>-freeze")
            data = freeze(args.label)
        elif args.mode == "regression": data = regression(args.label)
        elif args.mode == "docs": data = docs_check()
        elif args.mode == "final": data = final_check(args.label)
        else:
            raise ValueError(args.mode + " is PENDING implementation in plan07/08; no acceptance marker emitted")
        status, code = "PASS", 0
    except (ValueError, KeyError, OSError, TypeError) as error:
        data, status, code = {"error": str(error)}, "FAIL", 1
    report = {"mode": args.mode, "scope": args.scope, "status": status, "exit": code,
              "started": started.isoformat(), "finished": dt.datetime.now(dt.timezone.utc).isoformat(),
              "verifierSHA256": sha(Path(__file__)), "gameplayAcceptance": "PENDING", "data": data}
    if args.report:
        require(valid_label(args.report), "Unsafe report label")
        exclusive_json(EVIDENCE / (args.report + "-check.json"), report)
    print(json.dumps(report, indent=2, ensure_ascii=False))
    return code


if __name__ == "__main__":
    sys.exit(main())
