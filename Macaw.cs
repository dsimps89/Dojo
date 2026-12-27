using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public class Macaw {
    public Transform root, chest, head, tail, jaw;
    readonly Transform[] shoulders=new Transform[2], elbows=new Transform[2],
        legs=new Transform[2], ankles=new Transform[2], eyes=new Transform[2];
    readonly Dictionary<string,Material> palette=new Dictionary<string,Material>();
    readonly Shader shader=Resources.Load<Shader>("Plume");
    const string Blue="096BCC", Gold="FFB419", Dark="101D36", Ice="FFF6D8", Aqua="12B6CE";
    static Transform Joint(Transform p,string name,float x,float y,float z) {
        Transform t=new GameObject(name).transform;
        t.SetParent(p,false); t.localPosition=new Vector3(x,y,z);
        return t;
    }
    Transform Part(Transform p,string color,float x,float y,float z,float w,float h,float d,float pitch=0,float tilt=0,bool disk=false) {
        var obj=GameObject.CreatePrimitive(disk?PrimitiveType.Cylinder:PrimitiveType.Sphere);
        Object.Destroy(obj.GetComponent<Collider>());
        var t=obj.transform;
        t.SetParent(p,false); t.localPosition=new Vector3(x,y,z);
        t.localScale=new Vector3(w,h,d);
        t.localRotation=Quaternion.Euler(pitch,0,tilt);
        if(!palette.TryGetValue(color,out Material m)){
            ColorUtility.TryParseHtmlString("#"+color,out Color c);
            palette[color]=m=new Material(shader){color=c};
        }
        obj.GetComponent<Renderer>().sharedMaterial=m;
        return t;
    }
    public void Filter(bool on){
        foreach(var pair in palette)
            if(!pair.Key.StartsWith("2E") && !pair.Key.StartsWith("18"))
                pair.Value.SetFloat("_Glow",on?1:0);
    }
    public Macaw(Transform world){
        Part(world,"182E43",0,-.14f,0,5,.105f,5,0,0,true);
        Part(world,"2ED1B6",0,-.038f,0,4.75f,.01f,4.75f,0,0,true);
        Part(world,"2E5060",0,-.023f,0,4.69f,.011f,4.69f,0,0,true);
        Part(world,"182B3A",0,0,0,1.82f,.013f,1.2f);
        root=Joint(world,"Pelvis",0,.5f,0);
        chest=Joint(root,"Spine",0,0,0);
        Part(chest,Blue,0,.68f,.09f,1.25f,1.73f,1.13f,-16);
        Part(chest,Gold,0,.67f,-.17f,1.13f,1.55f,1,-12);
        Part(chest,"FFCA38",0,.86f,-.36f,.96f,1.06f,.71f);
        tail=Joint(chest,"Tail",0,.34f,.36f);
        for(int j=-3;j<=3;j++)
            Part(tail,j%2==0?Blue:Aqua,j*.105f,-.22f,1-Abs(j)*.1f,.22f,.135f,2.35f-Abs(j)*.24f,12);
        head=Joint(chest,"Neck",0,1.31f,-.29f);
        Part(head,Blue,0,.32f,0,1.18f,1.11f,1.13f);
        Part(head,"16AA91",0,.61f,-.18f,1.01f,.61f,.9f);
        Part(head,Dark,0,.015f,-.32f,.91f,.48f,.73f);
        Part(head,"243149",0,.29f,-.62f,.68f,.59f,.73f);
        Part(head,Dark,0,.135f,-.87f,.43f,.53f,.27f,-22);
        jaw=Joint(head,"Lower beak",0,.045f,-.47f);
        Part(jaw,Dark,0,0,-.16f,.52f,.29f,.46f);
        for(int i=0;i<2;i++){
            int s=i*2-1;
            Part(head,Ice,s*.35f,.32f,-.34f,.54f,.61f,.6f);
            for(int j=0;j<3;j++)
                Part(head,Dark,s*.546f,.185f+j*.054f,-.395f,.085f,.021f,.27f,-12);
            eyes[i]=Joint(head,"Eye",s*.438f,.406f,-.556f);
            Part(eyes[i],Dark,0,0,0,.247f,.26f,.22f);
            Part(eyes[i],Gold,s*.022f,0,-.032f,.22f,.229f,.21f);
            Part(eyes[i],Dark,s*.034f,0,-.067f,.168f,.19f,.17f);
            Part(eyes[i],"FFFFFF",s*.02f,.042f,-.143f,.058f,.058f,.058f);
            var a=shoulders[i]=Joint(chest,"Shoulder "+i,s*.515f,1.12f,.025f);
            Part(a,Blue,0,-.32f,0,.43f,1,.88f,-13);
            var b=elbows[i]=Joint(a,"Elbow",0,-.575f,.145f);
            for(int j=0;j<6;j++){
                Part(b,j%2==0?"1946A6":"164FAF",s*.022f,-.34f,j*.132f-.26f,.175f,.92f+j*.07f,.235f,-23);
                Part(b,j%2==0?Aqua:Blue,s*.103f,-.095f,j*.119f-.31f,.18f,.67f,.21f,-16);
            }
            var leg=legs[i]=Joint(root,"Hip "+i,s*.265f,0,0);
            Part(leg,Gold,0,-.09f,0,.38f,.45f,.42f);
            var foot=ankles[i]=Joint(leg,"Hock",0,-.23f,0);
            Part(foot,"526179",0,-.106f,0,.17f,.3f,.17f);
            for(int j=-1;j<=1;j++)
                Part(foot,"394760",j*.102f,-.195f,-.105f,.115f,.142f,.48f);
        }
    }
    public float Pose(int code,float phase,float rest,float joy,float eat,float look){
        float t=Time.time, wave=Sin(PI*phase), k=wave*wave;
        Form f=Form.Book[code/2];
        int side=code%2*2-1;
        float spin=f.yaw==360?360*SmoothStep(0,1,phase):f.yaw*k;
        root.localPosition=new Vector3(0,.5f+f.lift*k+.17f*joy,0);
        root.localRotation=Quaternion.Euler(0,side*spin,0);
        chest.localRotation=Quaternion.Euler(-f.lean*k-14*rest+2*Sin(t*3),0,side*f.roll*k);
        head.localRotation=Quaternion.Euler(-23*rest-18*eat+5*Sin(t*2),look*(1-k)+9*Sin(t*1.4f),8*Sin(t*1.7f)+joy*16);
        jaw.localRotation=Quaternion.Euler(-eat*26,0,0);
        tail.localRotation=Quaternion.Euler(-8+4*Sin(t*2)-15*k,0,0);
        float blink=Max(rest,Clamp01(1-Abs(Repeat(t,3.67f)-1)*14));
        float angle=0;
        for(int i=0;i<2;i++){
            int s=i*2-1;
            bool lead=s==side;
            eyes[i].localScale=new Vector3(1,1-.94f*blink,1);
            float spread=9+2*Sin(t*3)+joy*33+k*(lead?f.spread:f.guard);
            if(i==1) angle=spread;
            shoulders[i].localRotation=Quaternion.Euler(-5,s*k*(lead?f.sweep:12),s*spread);
            elbows[i].localRotation=Quaternion.Euler(-27,0,s*(lead?f.fold*k:0));
            legs[i].localRotation=Quaternion.Euler(lead?k*f.kick:0,0,0);
            ankles[i].localRotation=Quaternion.Euler(lead?-k*f.knee:0,0,0);
        }
        return angle;
    }
}
