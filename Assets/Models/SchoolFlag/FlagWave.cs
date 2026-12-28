using UnityEngine;
public class FlagWave : MonoBehaviour {
 public Renderer cloth;
 [Range(0,1)] public float amount;
 float current;
 MaterialPropertyBlock props;
 void OnEnable(){
  if(!cloth)return;
  props=new MaterialPropertyBlock();
  var bounds=cloth.localBounds;
  bounds.Expand(.0012f);
  cloth.localBounds=bounds;
  current=Mathf.Clamp01(amount);Apply();
 }
 void OnDisable(){if(cloth)cloth.ResetLocalBounds();}
 void Apply(){cloth.GetPropertyBlock(props);props.SetFloat("_Wave",current);cloth.SetPropertyBlock(props);}
 void Update(){
  float target=Mathf.Clamp01(amount);
  if(!cloth||current==target)return;
  current=Mathf.MoveTowards(current,target,Time.deltaTime*3.5f);
  Apply();
 }
 public void StartWave(){amount=1;}
 public void StopWave(){amount=0;}
 public void SetWave(bool on){amount=on?1:0;}
}
