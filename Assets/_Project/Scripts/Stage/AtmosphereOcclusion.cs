using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using UnityEngine;

namespace TheHollowBelow.Stage
{
    // Visual-only cutaway: authored decorative/architectural renderers, never actors or colliders.
    public sealed class AtmosphereOcclusion : MonoBehaviour
    {
        public Renderer[] candidates;
        private bool[] originals;
        private Camera view;
        private Transform player;
        private Health[] actors;
        private float nextTick,nextActors;
        private void Awake()
        {
            originals=new bool[candidates.Length];
            for(int i=0;i<candidates.Length;i++)if(candidates[i]!=null)originals[i]=candidates[i].forceRenderingOff;
            view=Camera.main;var p=FindAnyObjectByType<PlayerCombat>();if(p!=null)player=p.transform;
        }
        private void LateUpdate()
        {
            if(Time.timeScale<=0||Time.time<nextTick)return;nextTick=Time.time+.1f;
            // Additive regions can awaken before the shared bootstrap camera is enabled.
            if(view==null)view=Camera.main;
            if(player==null){var p=FindAnyObjectByType<PlayerCombat>();if(p!=null)player=p.transform;}
            if(view==null||player==null){Restore();return;}
            if(actors==null||Time.time>=nextActors){actors=FindObjectsByType<Health>();nextActors=Time.time+.5f;}
            for(int i=0;i<candidates.Length;i++)
            {
                var r=candidates[i];if(r==null)continue;
                bool hide=false;
                if((r.bounds.center-player.position).sqrMagnitude<400)
                    foreach(var actor in actors)
                    {
                         if(actor==null||actor.IsDead||!actor.gameObject.activeInHierarchy||(actor.transform.position-player.position).sqrMagnitude>144)continue;
                         var screen=view.WorldToViewportPoint(actor.transform.position+Vector3.up*.9f);
                         if(screen.z<=0||screen.x<-.05f||screen.x>1.05f||screen.y<-.05f||screen.y>1.05f)continue;
                         if(Blocks(r.bounds,actor.transform.position+Vector3.up*.9f)){hide=true;break;}
                    }
                r.forceRenderingOff=originals[i]||hide;
            }
        }
        private bool Blocks(Bounds bounds,Vector3 target)
        {
            Vector3 delta=target-view.transform.position;float distance=delta.magnitude;
            // Expand the visibility channel slightly to protect shoulders and attack windups.
            bounds.Expand(.35f);
            return bounds.IntersectRay(new Ray(view.transform.position,delta.normalized),out float hit)&&hit<distance-.4f;
        }
        public void Restore(){if(originals==null)return;for(int i=0;i<candidates.Length;i++)if(candidates[i]!=null)candidates[i].forceRenderingOff=originals[i];}
        private void OnDisable()=>Restore();
        private void OnDestroy()=>Restore();
    }
}
