"""Bounded minimize/restore experiment on only the QA-owned player window.

Tests foreground/background suspension, not proof of historical hitch attribution.
Uses existing immutable Development Build; writes no player settings or assets.
"""
import ctypes,datetime,json,pathlib,runpy,threading,time
from ctypes import wintypes
R=pathlib.Path(__file__).resolve().parents[3];E=R/'Docs/Evidence/Phase19'
V=runpy.run_path(str(E/'run.py'));save=V['save']
def run(label,hold):
    V['V']['V']['V']['process_check']();runner=runpy.run_path(str(R/'Docs/Evidence/Phase16/run.py'));original=runner['subprocess'];events=[];workers=[]
    user=ctypes.WinDLL('user32',use_last_error=True)
    callback=ctypes.WINFUNCTYPE(wintypes.BOOL,wintypes.HWND,wintypes.LPARAM)
    user.EnumWindows.argtypes=[callback,wintypes.LPARAM];user.EnumWindows.restype=wintypes.BOOL
    user.GetWindowThreadProcessId.argtypes=[wintypes.HWND,ctypes.POINTER(wintypes.DWORD)]
    user.IsWindowVisible.argtypes=[wintypes.HWND];user.IsWindowVisible.restype=wintypes.BOOL
    user.IsIconic.argtypes=[wintypes.HWND];user.IsIconic.restype=wintypes.BOOL
    user.ShowWindow.argtypes=[wintypes.HWND,ctypes.c_int];user.ShowWindow.restype=wintypes.BOOL
    user.SetForegroundWindow.argtypes=[wintypes.HWND];user.SetForegroundWindow.restype=wintypes.BOOL
    user.GetForegroundWindow.restype=wintypes.HWND
    def event(name,started,**kw):events.append(dict(event=name,secondsSincePopen=time.perf_counter()-started,utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),**kw))
    def control(p,started):
        try:
            # Ready/preload plus10s warmup normally complete well before this point.
            # Trace timestamps, not this assumption, determine measured overlap.
            time.sleep(24)
            if p.poll() is not None:event('playerExitedBeforeIntervention',started);return
            windows=[]
            @callback
            def visit(hwnd,param):
                pid=wintypes.DWORD();user.GetWindowThreadProcessId(hwnd,ctypes.byref(pid))
                if pid.value==p.pid and user.IsWindowVisible(hwnd):windows.append(hwnd)
                return True
            user.EnumWindows(visit,0)
            if len(windows)!=1:event('ambiguousOwnedWindow',started,count=len(windows));return
            hwnd=windows[0];event('beforeMinimize',started,hwnd=int(hwnd),foreground=user.GetForegroundWindow()==hwnd,pid=p.pid)
            user.ShowWindow(hwnd,6);event('minimized',started,isIconic=bool(user.IsIconic(hwnd)),requestedHoldSeconds=hold)
            time.sleep(hold)
            user.ShowWindow(hwnd,9);foreground=bool(user.SetForegroundWindow(hwnd));event('restored',started,isIconic=bool(user.IsIconic(hwnd)),foregroundRequestSucceeded=foreground,foreground=user.GetForegroundWindow()==hwnd)
        except Exception as ex:event('controllerError',started,error=repr(ex))
    class ProcessProxy:
        def __getattr__(self,name):return getattr(original,name)
        def Popen(self,*args,**kwargs):
            p=original.Popen(*args,**kwargs);started=time.perf_counter();worker=threading.Thread(target=control,args=(p,started),daemon=True);workers.append(worker);worker.start();return p
    runner['smoke'].__globals__.update(E=E,V=dict(V['V']['V']['V'],save=save),subprocess=ProcessProxy())
    try:runner['smoke'](label,['-force-d3d11','-force-device-index','0'],240)
    finally:
        for w in workers:w.join(timeout=35)
        save(label+'-focus-events.json',{'method':'Win32 EnumWindows restricted to newly launched PID, ShowWindow minimize/restore; foreground request logged','requestedHoldSeconds':hold,'events':events,'limitation':'Minimize changes focus and occlusion together; no causal attribution to historical spontaneous stall; no user/other process window manipulated.'})
    assert len(events)==3 and all(x['event']!='controllerError' for x in events),events
    perf=runpy.run_path(str(R/'Docs/Evidence/Phase17/verify.py'));perf['performance'].__globals__.update(E=E,save=save);perf['performance'](label)
if __name__=='__main__':
    run('focus-01',2)
    run('focus-02',5)
