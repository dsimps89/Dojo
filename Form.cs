using UnityEngine;

// Each pose is a target in local joint space. Positive lead is local +X.
public struct Form {
    public string name;
    public float spread, fold, sweep, guard, kick, knee, lean, yaw, lift, roll;
    Form(string label,float a,float b,float c,float d,float e,float f,float g,float h,float i,float j) {
        name=label; spread=a; fold=b; sweep=c; guard=d; kick=e; knee=f; lean=g; yaw=h; lift=i; roll=j;
    }
    public static readonly Form[] Book = {
        new Form("High guard",128,32,30,75,0,0,8,18,0,4),
        new Form("Low guard",36,-25,42,50,0,0,21,14,0,8),
        new Form("Wing jab",85,4,68,32,0,0,12,29,0,6),
        new Form("Cross",95,-7,80,22,0,0,18,48,0,9),
        new Form("Hook",89,46,52,65,0,0,7,65,0,12),
        new Form("Rising arc",147,18,33,24,0,0,-12,28,0,5),
        new Form("Down sweep",47,-21,56,105,0,0,25,-35,0,14),
        new Form("Fan block",113,-25,-15,80,0,0,-6,-32,0,8),
        new Form("Parry",68,28,12,48,0,0,9,-48,0,-12),
        new Form("Front kick",75,8,-18,95,86,14,-12,10,0,-8),
        new Form("Side kick",94,-9,-24,110,72,18,-9,58,0,-18),
        new Form("Knee lift",54,20,34,74,110,84,6,20,0,-6),
        new Form("Hop kick",132,-15,12,126,96,24,-15,25,.48f,-10),
        new Form("Slip",25,6,-12,32,0,0,18,-25,0,23),
        new Form("Crane stance",121,-18,-5,112,72,65,-5,-14,0,-7),
        new Form("Half turn",98,5,-20,63,35,32,5,160,.21f,8),
        new Form("Wheel",110,-18,15,100,55,38,12,360,.42f,13),
        new Form("Sky bow",145,-30,-8,138,0,0,35,12,.16f,4)
    };
    public const int Count=36*36*36;
    public static int Code(int id,int beat) => (id / (beat==0?1296:beat==1?36:1))%36;
    public static string Label(int code) => ((code&1)==0?"L ":"R ")+Book[code/2].name;
}
