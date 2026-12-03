using UnityEngine;

namespace TheHollowBelow.Stage
{
    // One controller per scene; no physics, gameplay state, allocations or material clones in Update.
    public sealed class LivingDungeonAtmosphere : MonoBehaviour
    {
        public Light[] flickerLights;
        public Renderer[] pulseRenderers;
        private float[] intensities;
        private MaterialPropertyBlock block;
        private float nextTick;
        private void Awake()
        {
            intensities=new float[flickerLights.Length];
            for(int i=0;i<intensities.Length;i++)if(flickerLights[i]!=null)intensities[i]=flickerLights[i].intensity;
            block=new MaterialPropertyBlock();
        }
        private void Update()
        {
            if(Time.time<nextTick)return;nextTick=Time.time+.08f;
            for(int i=0;i<flickerLights.Length;i++)if(flickerLights[i]!=null)
                flickerLights[i].intensity=intensities[i]*(.96f+.04f*Mathf.Sin(Time.time*4.7f+i*1.9f));
            for(int i=0;i<pulseRenderers.Length;i++)if(pulseRenderers[i]!=null)
            {
                var r=pulseRenderers[i];r.GetPropertyBlock(block);
                block.SetColor("_EmissionColor",r.sharedMaterial.GetColor("_EmissionColor")*(.8f+.2f*Mathf.Sin(Time.time*.7f+i)));
                r.SetPropertyBlock(block);
            }
        }
        private void OnDisable()
        {
            if(intensities==null)return;
            for(int i=0;i<flickerLights.Length;i++)if(flickerLights[i]!=null)flickerLights[i].intensity=intensities[i];
            foreach(var r in pulseRenderers)if(r!=null)r.SetPropertyBlock(null);
        }
    }
}
