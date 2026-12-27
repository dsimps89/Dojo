using UnityEngine;
using System;
using static UnityEngine.Mathf;

public class Dojo : MonoBehaviour {
    [Serializable] class Pet {
        public float food=85, energy=90, bond=55;
        public bool nap, glow;
        public int id=28026, sessions;
        public long saved;
        public void Tick(float seconds){
            food=Clamp(food-seconds/720,0,100);
            energy=Clamp(energy+seconds*(nap?1.2f:-1f/1080),0,100);
            bond=Clamp(bond-seconds/3600,0,100);
        }
    }
    const string Key="rio.state.1";
    Pet pet;
    Macaw bird;
    Camera cam;
    float clock=-1, joy, eat, rest, yaw=-26, pitch=13, zoom=1, look, autosave, lastAngle;
    int active, beat;
    bool graph, tracking;
    Vector2 start, previous;
    string entry;
    LineRenderer trace;
    GameObject plot;
    GUIStyle font;
    const float Beat=.94f;
    static readonly Color Mint=new Color32(98,239,199,255), Ink=new Color32(13,32,49,255);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch(){
        if(FindObjectOfType<Dojo>()==null) new GameObject("Macaw Dojo").AddComponent<Dojo>();
    }
    void Awake(){
        Application.targetFrameRate=60;
        pet=JsonUtility.FromJson<Pet>(PlayerPrefs.GetString(Key,"{}"));
        if(pet.saved==0) pet=new Pet();
        else CatchUp();
        entry=(pet.id+1).ToString();
        cam=Camera.main;
        if(!cam) cam=new GameObject("Studio").AddComponent<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color32(17,43,62,255);
        cam.orthographic=true;
        bird=new Macaw(transform);
        bird.Filter(pet.glow);
        plot=new GameObject("Phase space");
        plot.transform.localScale=Vector3.one*.39f;
        for(int i=0;i<3;i++){
            var axis=Line(new[]{Color.red,Mint,Color.yellow}[i],.018f);
            axis.positionCount=2;
            axis.SetPosition(0,Vector3.zero);
            axis.SetPosition(1,new[]{Vector3.right,Vector3.up,Vector3.forward}[i]*1.65f);
        }
        trace=Line(Color.white,.036f);
        trace.positionCount=0;
        plot.SetActive(false);
    }
    LineRenderer Line(Color c,float width){
        var line=new GameObject("Trace").AddComponent<LineRenderer>();
        line.transform.SetParent(plot.transform,false);
        line.useWorldSpace=false;
        line.sharedMaterial=new Material(Resources.Load<Shader>("Plume")){color=c};
        line.widthMultiplier=width;
        return line;
    }
    void CatchUp(){
        pet.Tick(Clamp((float)((DateTime.UtcNow.Ticks-pet.saved)/1e7),0,86400));
    }
    void Save(){
        if(pet==null)return;
        pet.saved=DateTime.UtcNow.Ticks;
        PlayerPrefs.SetString(Key,JsonUtility.ToJson(pet));
        PlayerPrefs.Save();
    }
    bool paused;
    void OnApplicationPause(bool value){
        if(value) Save();
        else if(paused && pet!=null) CatchUp();
        paused=value;
    }
    void OnApplicationQuit(){ if(!paused)Save(); }
    void Play(int id){
        if(clock>=0 || pet.nap || pet.food<4 || pet.energy<5)return;
        active=pet.id=(id+Form.Count)%Form.Count;
        entry=(active+1).ToString();
        clock=0; beat=0;
        pet.food-=2; pet.energy-=5;
        trace.positionCount=0;
        GUI.FocusControl(null);
    }
    void PetBird(){
        pet.nap=false;
        joy=1;
        pet.bond=Min(100,pet.bond+3);
    }
    void InputStep(){
        if(Input.touchCount>=2){
            tracking=false;
            var a=Input.GetTouch(0); var b=Input.GetTouch(1);
            Vector2 delta=a.position-b.position;
            zoom=Clamp(zoom+((delta-a.deltaPosition+b.deltaPosition).magnitude-delta.magnitude)/Screen.height,.8f,1.35f);
            return;
        }
        Vector2 p=Input.mousePosition;
        float y=(p.y-Screen.safeArea.y)/Screen.safeArea.height;
        if(Input.GetMouseButtonDown(0)){
            tracking=y>.235f && y<.85f;
            start=previous=p;
        }
        if(!tracking)return;
        Vector2 diff=(p-previous)/Screen.height;
        yaw+=diff.x*220;
        pitch=Clamp(pitch-diff.y*110,3,48);
        previous=p;
        look=Clamp((p.x/Screen.width-.5f)*-90,-35,35);
        if(Input.GetMouseButtonUp(0)){
            tracking=false;
            var swipe=(p-start)/Screen.height;
            if(swipe.magnitude<.027f){
                Vector3 center=cam.WorldToScreenPoint(bird.chest.TransformPoint(0,.87f,0));
                if(Vector2.Distance(center,p)<Screen.height*.19f) PetBird();
                else Play(pet.id);
            }
            else if(swipe.y>.19f && Abs(swipe.x)<.09f){
                pitch=13;
                Play(UnityEngine.Random.Range(0,Form.Count));
            }
        }
    }
    void Update(){
        float dt=Time.deltaTime;
        InputStep();
        pet.Tick(dt);
        if((autosave+=dt)>15){ Save(); autosave=0; }
        rest=MoveTowards(rest,pet.nap?1:0,dt*2);
        joy=Max(0,joy-dt*1.55f);
        eat=Max(0,eat-dt*.58f);
        look=MoveTowards(look,0,dt*12);
        if(clock>=0){
            clock+=dt;
            if(clock>=Beat*3){
                clock=-1; pet.sessions++; pet.bond=Min(100,pet.bond+1); Save();
            }
        }
        beat=clock<0?0:Min(2,(int)(clock/Beat));
        float phase=clock<0?0:clock/Beat-beat;
        float angle=bird.Pose(Form.Code(active,beat),phase,rest,Sin(PI*joy),Abs(Sin(PI*eat*4)),look);
        if(clock>=0 && dt>0){
            int n=trace.positionCount;
            trace.positionCount=n+1;
            trace.SetPosition(n,new Vector3((angle-75)/53,Clamp((angle-lastAngle)/dt/340,-1.6f,1.6f),clock/Beat-1.5f));
        }
        lastAngle=angle;
        cam.orthographicSize=Max(3.45f,2.85f/cam.aspect)*zoom;
        var q=Quaternion.Euler(pitch,yaw,0);
        cam.transform.SetPositionAndRotation(new Vector3(0,1.57f,0)+q*Vector3.back*11,q);
        plot.transform.position=cam.ViewportToWorldPoint(new Vector3(.79f,.68f,6));
    }
    void Box(Rect r,Color c){
        GUI.color=c; GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=Color.white;
    }
    void Label(Rect r,string s,int size,Color color){
        font.fontSize=size; font.normal.textColor=color;
        GUI.Label(r,s,font);
    }
    bool Button(Rect r,string s,bool bright=false){
        Box(r,bright?Mint:new Color32(36,69,87,255));
        Label(r,s,17,bright?Ink:Color.white);
        return GUI.Button(r,"",GUIStyle.none);
    }
    void OnGUI(){
        if(font==null)font=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
        Rect area=Screen.safeArea;
        float scale=Min(area.width/720,area.height/760);
        float w=area.width/scale,h=area.height/scale;
        GUI.matrix=Matrix4x4.TRS(new Vector3(area.x,Screen.height-area.yMax,0),Quaternion.identity,new Vector3(scale,scale,1));
        Box(new Rect(0,0,w,84),Ink);
        Label(new Rect(10,8,130,36),"RIO",27,Mint);
        Label(new Rect(10,42,130,28),"MACAW DOJO",13,Color.white);
        float col=(w-160)/3;
        for(int i=0;i<3;i++){
            float v=i==0?pet.food:i==1?pet.energy:pet.bond;
            float x=150+i*col;
            Label(new Rect(x,12,col-14,33),(i==0?"Food":i==1?"Energy":"Bond")+"   "+CeilToInt(v),16,Color.white);
            Box(new Rect(x,51,col-14,7),Color.gray);
            Box(new Rect(x,51,(col-14)*v/100,7),v<20?Color.yellow:Mint);
        }
        string mood=pet.nap?"Sleeping":pet.food<4?"Hungry  /  Feed Rio":pet.energy<5?"Tired  /  Tap Rest":clock>=0?"Training   "+(beat+1)+" / 3":eat>0?"Crunch!":joy>0?"Happy":"Ready   /   "+pet.sessions+" routines completed";
        Label(new Rect(0,89,w,30),mood,18,Mint);
        Label(new Rect(0,h-201,w,30),graph?"X  wing angle     Y  angular velocity     Z  routine phase":"Tap Rio to pet   /   Drag to orbit   /   Swipe up to train",15,Color.white);
        Box(new Rect(0,h-167,w,167),Ink);
        for(int i=0;i<3;i++)
            Label(new Rect(i*w/3,h-164,w/3,36),Form.Label(Form.Code(pet.id,i)),17,clock>=0 && beat==i?Mint:Color.white);
        float unit=(w-24)/6;
        float row=h-124;
        if(Button(new Rect(12,row,unit-5,50),"Previous")) Play(pet.id-1);
        var field=new GUIStyle(GUI.skin.textField){fontSize=22,alignment=TextAnchor.MiddleCenter};
        entry=GUI.TextField(new Rect(12+unit,row,unit-5,50),entry,5,field);
        bool valid=int.TryParse(entry,out int num)&&num>=1&&num<=Form.Count;
        if(Button(new Rect(12+unit*2,row,unit-5,50),valid?"Train":"1 - 46656",true)&&valid)Play(num-1);
        if(Button(new Rect(12+unit*3,row,unit-5,50),"Next"))Play(pet.id+1);
        if(Button(new Rect(12+unit*4,row,unit*2-5,50),"Random routine"))Play(UnityEngine.Random.Range(0,Form.Count));
        row=h-62;
        unit=(w-24)/5;
        if(Button(new Rect(12,row,unit-5,50),"Feed")){
            pet.food=Min(100,pet.food+20); eat=1; pet.nap=false;
        }
        if(Button(new Rect(12+unit,row,unit-5,50),"Pet"))PetBird();
        if(Button(new Rect(12+unit*2,row,unit-5,50),pet.nap?"Wake":"Rest")&&clock<0)pet.nap=!pet.nap;
        if(Button(new Rect(12+unit*3,row,unit-5,50),"Glow",pet.glow))bird.Filter(pet.glow=!pet.glow);
        if(Button(new Rect(12+unit*4,row,unit-5,50),"Phase",graph))plot.SetActive(graph=!graph);
    }
}
