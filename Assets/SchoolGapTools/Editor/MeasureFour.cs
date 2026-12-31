using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
[InitializeOnLoad] static class MeasureFour{
 static MeasureFour(){EditorApplication.delayCall+=Run;}
 static void Run(){
 string f="C:/Users/Shubham/Documents/Codex/2026-12-23/new-chat/work/Gap/four";
 if(File.Exists(f))return;
 using(var w=new StreamWriter(f)){
 foreach(var n in new[]{"FIrstFloorFloor","TerrenceFirstFloor","TerrenceSecondFloor","Frontpart"}){
 var t=GameObject.Find(n).transform;w.WriteLine(n+" "+t.parent?.name+" "+t.childCount+" "+t.lossyScale);
 foreach(Transform o in t){
 var r=o.GetComponent<Renderer>();var m=o.GetComponent<MeshFilter>()?.sharedMesh;
 w.WriteLine(o.GetSiblingIndex()+" "+o.name+" "+o.gameObject.activeSelf+" "+o.childCount+" "+o.gameObject.layer+" "+string.Join(",",o.GetComponents<Component>().Select(a=>a?.GetType().Name))+" "+r?.sharedMaterial?.name+" "+(r?r.bounds.min.y+" "+r.bounds.max.y:"")+" "+(m&&m.isReadable?string.Join(" ",m.vertices.Select(v=>o.TransformPoint(v)).Select(v=>new Vector2(v.x,v.z).ToString("F3")).Distinct().Take(12)):""));
 }}
 foreach(var o in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
 if(o.bounds.center.z>90||!o.name.StartsWith("SM_wall"))continue;
 w.WriteLine("W "+o.transform.parent?.name+" "+o.bounds.center+" "+o.bounds.size+" "+o.transform.eulerAngles.y);}
 }}}
