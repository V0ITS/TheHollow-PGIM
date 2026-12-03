Shader "Audit/Preview"
{
    Properties { _Color("Color", Color)=(1,1,1,1) _MainTex("Texture",2D)="white"{} }
    SubShader { Tags { "RenderType"="Opaque" } Pass { Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 normal:TEXCOORD1; };
        sampler2D _MainTex; float4 _Color;
        v2f vert(appdata_base v) {v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;o.normal=UnityObjectToWorldNormal(v.normal);return o;}
        fixed4 frag(v2f i):SV_Target {float light=.4+.6*abs(dot(normalize(i.normal),normalize(float3(.4,.8,-.6))));return fixed4(tex2D(_MainTex,i.uv).rgb*_Color.rgb*light,1);}
        ENDCG
    } }
}
