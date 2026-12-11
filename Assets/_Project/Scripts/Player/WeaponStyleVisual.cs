using TheHollowBelow.Combat;
using UnityEngine;

namespace TheHollowBelow.Player
{
    // Authored placeholder shapes, no colliders. Runs after presentation fallback selection.
    [DefaultExecutionOrder(100)]
    public sealed class WeaponStyleVisual : MonoBehaviour
    {
        private PlayerCombat combat;
        private Transform[] anchors;
        private Transform[] blades, guards, axes;
        private Vector3[] scales;
        private Vector3[] positions;
        private void Awake()
        {
            combat=GetComponent<PlayerCombat>();
            var q=GetComponent<QuaterniusPresentation>();
            anchors=new[]{transform.Find("VisualRoot/Body/RightArm/WeaponAnchor"),q!=null?q.sword:null};
            blades=new Transform[2];guards=new Transform[2];axes=new Transform[2];scales=new Vector3[2];positions=new Vector3[2];
            for(int i=0;i<2;i++)if(anchors[i]!=null)
            {blades[i]=anchors[i].Find("Blade"); guards[i]=anchors[i].Find("Guard");axes[i]=anchors[i].Find("AxeHead");if(blades[i]!=null){scales[i]=blades[i].localScale;positions[i]=blades[i].localPosition;}}
        }
        private void LateUpdate()
        {
            if(combat==null)return;
            for(int i=0;i<2;i++)if(blades[i]!=null)
            {
                bool axe=combat.Style==WeaponStyle.BattleAxe;
                blades[i].localScale=Vector3.Scale(scales[i],combat.StyleDefinition!=null?combat.StyleDefinition.bladeScale:Vector3.one);
                // Keep the blade base attached to the guard when extending its local-Z length.
                blades[i].localPosition=positions[i]+Vector3.forward*(blades[i].localScale.z-scales[i].z)*.5f;
                if(guards[i]!=null)guards[i].gameObject.SetActive(!axe);
                if(axes[i]!=null)axes[i].gameObject.SetActive(axe);
            }
        }
        private void OnDisable()
        {
            if(blades==null)return;
            for(int i=0;i<2;i++)if(blades[i]!=null){blades[i].localScale=scales[i];blades[i].localPosition=positions[i];if(guards[i]!=null)guards[i].gameObject.SetActive(true);if(axes[i]!=null)axes[i].gameObject.SetActive(false);}
        }
    }
}
