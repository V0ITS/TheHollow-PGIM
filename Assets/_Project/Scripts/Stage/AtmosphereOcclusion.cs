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
        private float nextTick;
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
            // Decor and pillars stay visible even when they stand between the camera and an actor: popping them out
            // of existence read as a bug in playtests. Only geometry the camera has actually entered is cut away,
            // so the view never shows the inside of a mesh; the camera spring arm keeps the player in sight.
            Vector3 eye=view.transform.position;
            for(int i=0;i<candidates.Length;i++)
            {
                var r=candidates[i];if(r==null)continue;
                var b=r.bounds;b.Expand(.25f);
                // Large pieces (arches, wall runs) have loose bounds; the camera standing inside them is not inside the mesh.
                bool inside=b.size.x<6&&b.size.z<6&&b.Contains(eye);
                r.forceRenderingOff=originals[i]||inside;
            }
        }
        public void Restore(){if(originals==null)return;for(int i=0;i<candidates.Length;i++)if(candidates[i]!=null)candidates[i].forceRenderingOff=originals[i];}
        private void OnDisable()=>Restore();
        private void OnDestroy()=>Restore();
    }
}
