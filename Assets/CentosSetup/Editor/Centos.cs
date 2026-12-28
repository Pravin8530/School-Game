using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;
using System.IO;
using Object=UnityEngine.Object;
[InitializeOnLoad]
static class Centos{
 const string b="C:/Users/Shubham/Documents/Codex/2026-12-23/new-chat/outputs/UnityBackups/Centos/";
 static Centos(){EditorApplication.delayCall+=Run;}
 static void Run(){
 if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.delayCall+=Run;return;}
 var sc=SceneManager.GetActiveScene();if(sc.name!="Design")return;
 var all=sc.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>(true)).ToArray();
using(var log=new StreamWriter(b+"survey2")){
 foreach(var v in all.Select(t=>t.GetComponent<Volcano>()).Where(x=>x&&x.gameObject.activeInHierarchy)){
 var t=v.transform.parent.parent;var obj=v.elementComponent;
 log.WriteLine(t.name+" "+t.parent+" "+t.position+" "+t.eulerAngles+" "+t.lossyScale+" "+t.GetComponent<Renderer>().bounds+" reward "+obj.transform.position+" "+obj.transform.parent+" "+obj.activeSelf+" "+obj.GetInstanceID()+" "+string.Join(",",obj.GetComponents<Component>().Where(c=>c).Select(c=>c.GetType().Name)));
 foreach(var x in new[]{-1.05f,-.8f,0,.8f,1.05f,1.8f,-1.8f})foreach(var z in new[]{0,.5f,-.5f}){
 var a=t.position+new Vector3(x,1,z);
 log.WriteLine(x+" "+z+" "+string.Join(" ",Physics.RaycastAll(a,Vector3.down,2.6f,~0,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance).Select(h=>h.collider.name+"@"+h.point.y.ToString("F2"))));}
 }
 foreach(var t in all.Where(x=>x.name=="mentos"))log.WriteLine(t.position+" "+t.GetComponent<WorldItem>().itemData+" "+t.GetComponent<Rigidbody>().isKinematic+" "+t.eulerAngles+" "+t.GetComponent<CapsuleCollider>().direction);
 }} }
