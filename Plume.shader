Shader "Dojo/Plume" {
 Properties { _Color ("Pigment",Color)=(1,1,1,1) _Glow ("Filter",Float)=0 }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 view:TEXCOORD1; };
 v2f vert(appdata_base v){
  v2f o;
  o.pos=UnityObjectToClipPos(v.vertex);
  o.n=UnityObjectToWorldNormal(v.normal);
  o.view=WorldSpaceViewDir(v.vertex);
  return o;
 }
 fixed4 _Color;
 float _Glow;
 fixed4 frag(v2f i):SV_Target {
  float3 n=normalize(i.n);
  float rim=pow(1-saturate(dot(n,normalize(i.view))),3);
  float key=saturate(.5+.5*dot(n,normalize(float3(-.5,.8,-.6))));
  float3 rgb=_Color.rgb*(.48+.65*key)+rim*float3(.06,.13,.16);
  rgb+=_Glow*(rim*float3(.2,.95,1)+.07*(1+sin(i.pos.y*1.4))*float3(.1,.9,1));
  return fixed4(rgb,1);
 }
 ENDCG
 } }
}
