using UnityEngine;
using System.Collections.Generic;

// Attach to the imported root. No read/write flag required on the source FBX.
public class ReactiveInk : MonoBehaviour
{
    [Range(0,1)] public float fill = .78f;
    public float drainSeconds = 3f;
    public bool draining;
    public void StartDrain(){draining=true;}
    public void StopDrain(){draining=false;}
    public void SetFill(float value){fill=Mathf.Clamp01(value);}
    const int N=24;
    Mesh mesh;
    Transform liquid;
    Vector3 axis,up,last;
    float half,radius,level,old=-1;
    readonly Vector3[] ring=new Vector3[2*N];
    readonly List<Vector3> verts=new List<Vector3>(480),cap=new List<Vector3>(64);
    readonly List<int> ids=new List<int>(900);
    void Awake()
    {
        foreach(var m in GetComponentsInChildren<MeshFilter>(true))
        {
            if(m.name!="InkVolume") continue;
            liquid=m.transform;
            axis=-liquid.InverseTransformPoint(liquid.parent.position);
            half=axis.magnitude*(3.21f/3.52f);
            radius=axis.magnitude*(2.19f/3.52f);
            axis.Normalize();
            Vector3 x=Vector3.Cross(axis,Mathf.Abs(axis.x)<.8f?Vector3.right:Vector3.up).normalized;
            Vector3 y=Vector3.Cross(axis,x);
            for(int j=0;j<N;j++){
                float a=j*2*Mathf.PI/N;
                Vector3 p=radius*(x*Mathf.Cos(a)+y*Mathf.Sin(a));
                ring[j]=p-half*axis;ring[j+N]=p+half*axis;
            }
            mesh=new Mesh{name="Ink surface"};mesh.MarkDynamic();m.sharedMesh=mesh;
            return;
        }
        Debug.LogError("InkVolume missing",this);enabled=false;
    }
    void OnDestroy(){if(mesh)Destroy(mesh);}
    void Edge(Vector3 a,Vector3 b)
    {
        float x=Vector3.Dot(a,up)-level,y=Vector3.Dot(b,up)-level;
        if(x<=0)verts.Add(a);
        if((x<=0)!=(y<=0)){
            Vector3 p=a+(b-a)*(x/(x-y));verts.Add(p);cap.Add(p);
        }
    }
    void Fan(int start)
    {
        for(int i=start+2;i<verts.Count;i++){ids.Add(start);ids.Add(i-1);ids.Add(i);}
    }
    [Range(0,.4f)] public float slosh = .18f;
    Vector3 previousPosition, velocity, wobble, spring;
    void OnEnable()
    {
        previousPosition = transform.position;
        velocity = wobble = spring = Vector3.zero;
    }
    void LateUpdate()
    {
        if(draining){
            fill=Mathf.MoveTowards(fill,0,Time.deltaTime/Mathf.Max(.01f,drainSeconds));
            if(fill<=0)draining=false;
        }
        float dt = Mathf.Min(.04f, Time.deltaTime);
        if (dt > .00001f)
        {
            Vector3 speed = Vector3.ClampMagnitude((transform.position - previousPosition) / dt, 4);
            previousPosition = transform.position;
            Vector3 change = Vector3.ProjectOnPlane(speed - velocity, Vector3.up);
            velocity = speed;
            spring += change * (slosh * 6f) - wobble * (145f * dt);
            spring *= Mathf.Exp(-6f * dt);
            wobble = Vector3.ClampMagnitude(wobble + spring * dt, .32f);
        }
        up=liquid.InverseTransformDirection((Vector3.up + wobble).normalized);
        if(fill==old && (up-last).sqrMagnitude<.000001f)return;
        old=fill;last=up;
        mesh.Clear();if(fill<=0)return;
        verts.Clear();ids.Clear();cap.Clear();
        float a=Mathf.Abs(Vector3.Dot(axis,up)),b=Mathf.Sqrt(Mathf.Max(0,1-a*a));
        level=(2*fill-1)*(half*a+radius*b+half*.009f)*(1-2.2f*a*b*fill*(1-fill));
        for(int i=0;i<N;i++){
            int k=verts.Count,j=(i+1)%N;
            Edge(ring[i],ring[j]);Edge(ring[j],ring[j+N]);
            Edge(ring[j+N],ring[i+N]);Edge(ring[i+N],ring[i]);Fan(k);
        }
        int start=verts.Count;
        for(int i=N-1;i>=0;i--)Edge(ring[i],ring[(i+N-1)%N]);
        Fan(start);start=verts.Count;
        for(int i=0;i<N;i++)Edge(ring[i+N],ring[(i+1)%N+N]);
        Fan(start);
        if(cap.Count>=3){
            Vector3 center=Vector3.zero;
            foreach(Vector3 p in cap)center+=p;
            center/=cap.Count;
            Vector3 x=(cap[0]-center).normalized,y=Vector3.Cross(up,x);
            start=verts.Count;
            // Insertion sort by angle, dropping duplicate intersections.
            foreach(Vector3 p in cap){
                Vector3 v=p-center;
                float angle=Mathf.Atan2(Vector3.Dot(v,y),Vector3.Dot(v,x));
                int k=start;
                for(;k<verts.Count;k++){
                    Vector3 q=verts[k]-center;
                    if(Mathf.Atan2(Vector3.Dot(q,y),Vector3.Dot(q,x))>=angle)break;
                }
                if(k==verts.Count || (verts[k]-p).sqrMagnitude>1e-14f)verts.Insert(k,p);
            }
            Fan(start);
        }
        mesh.SetVertices(verts);mesh.SetTriangles(ids,0);mesh.RecalculateNormals();
    }
}


