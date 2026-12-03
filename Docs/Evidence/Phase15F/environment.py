"""Record profiling context, without serial numbers or device identifiers."""
import json,pathlib,platform,runpy,subprocess
V=runpy.run_path(str(pathlib.Path(__file__).with_name('verify.py')))
command="[ordered]@{cpu=@(Get-CimInstance Win32_Processor | Select-Object Name,NumberOfCores,NumberOfLogicalProcessors); gpu=@(Get-CimInstance Win32_VideoController | Select-Object Name,DriverVersion); ramBytes=(Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory; os=(Get-CimInstance Win32_OperatingSystem).Caption} | ConvertTo-Json -Depth 4"
hardware=json.loads(subprocess.check_output(['powershell','-NoProfile','-Command',command],text=True))
data={'hardware':hardware,'python':platform.python_version(),'unity':'6000.6.4f1','execution':'Windows batchmode Editor; no -nographics; fixed simulation1/60; actual launch arguments retained per suite','comparability':'Same final source and scene/fixture; other desktop activity not controlled. Not a Windows player benchmark. Idle profiler samples before full narrative/combat loading; journey uses separate Editor process.'}
V['save']('profiling-environment.json',data)
print(json.dumps(data,indent=2))
