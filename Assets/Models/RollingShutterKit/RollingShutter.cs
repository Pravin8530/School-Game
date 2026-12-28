using UnityEngine;
[ExecuteAlways]
public class RollingShutter : MonoBehaviour {
 [Range(0,1)] public float open;
 [HideInInspector] public SkinnedMeshRenderer curtain;
 [HideInInspector] public Transform rail;
 [HideInInspector] public BoxCollider blocker;
 [HideInInspector] public int[] keys;
 float applied=-1;
 void OnEnable(){applied=-1;Apply();}
 void Update(){if(applied!=open) Apply();}
 public void SetOpen(float value){open=Mathf.Clamp01(value);Apply();}
 public void Apply(){
  if(!curtain || !rail || !blocker || keys==null || keys.Length!=30)return;
  applied=open=Mathf.Clamp01(open);
  float p=open*30f;
  for(int i=0;i<30;i++){
   float w=100f*Mathf.Clamp01(1f-Mathf.Abs(p-i-1));
   if(curtain.GetBlendShapeWeight(keys[i])!=w)curtain.SetBlendShapeWeight(keys[i],w);
  }
  rail.position=transform.TransformPoint(0,2.4f*open,0);
  blocker.enabled=open<1;
  blocker.size=new Vector3(3,Mathf.Max(.001f,2.4f*(1-open)),.06f);
  blocker.center=new Vector3(0,1.2f*(1+open),0);
 }
}
