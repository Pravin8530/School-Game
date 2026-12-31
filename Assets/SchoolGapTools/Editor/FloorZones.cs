using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.ProBuilder;
using System.IO;
using System.Linq;
using System.Collections.Generic;
[InitializeOnLoad] static class FloorZones{
 const string path="C:/Users/Shubham/Documents/Codex/2026-12-23/new-chat/work/Gap/";
 class Region{
 public string name; public float a,b,c,d;
 public Region(string n,float x,float X,float z,float Z){name=n;a=x;b=X;c=z;d=Z;}
 public bool Has(float x,float z)=>x>a&&x<b&&z>c&&z<d;
 }
 static FloorZones(){EditorApplication.delayCall+=Build;}
 static void Build(){
 var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(sc.name!="Design"||EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(path+"zonesdone"))return;
 var groups=new List<GameObject>();var disabled=new List<GameObject>();var render=new List<Renderer>();var cols=new List<Collider>();
 string log="";int tests=0;
 try{
 if(!EditorSceneManager.SaveScene(sc,"Assets/ZoneSafety01.unity",true))throw new System.Exception("backup");
 File.Copy("Assets/ZoneSafety01.unity",path+"BeforeZones.unity",true);AssetDatabase.DeleteAsset("Assets/ZoneSafety01.unity");
 foreach(string n in new[]{"FIrstFloorFloor","TerrenceFirstFloor","TerrenceSecondFloor","Frontpart"}){
 var t=GameObject.Find(n).transform;var old=t.Cast<Transform>().ToArray();
 int expected=n=="FIrstFloorFloor"?10:n=="TerrenceFirstFloor"?11:n=="Frontpart"?1:16;
 if(old.Length!=expected||old.Any(o=>o.childCount!=0||!o.GetComponent<ProBuilderMesh>()))throw new System.Exception("Layout changed "+n);
 var group=new GameObject("Room modules");groups.Add(group);group.transform.SetParent(t,false);
 
 int count=0;var used=new HashSet<int>();
 void Zone(string label,int[] ids,float yaw,params Region[] rooms){
 var rot=Quaternion.Euler(0,yaw,0);var inv=Quaternion.Inverse(rot);
 var rects=new List<Region>();var source=old[ids[0]];var sr=source.GetComponent<Renderer>();var y=sr.bounds.center.y;var height=sr.bounds.size.y;
 foreach(int id in ids){
 var o=old[id];var m=o.GetComponent<MeshFilter>().sharedMesh;
 var v=m.vertices.Select(p=>inv*o.TransformPoint(p)).ToArray();
 var r=new Region("",v.Min(p=>p.x),v.Max(p=>p.x),v.Min(p=>p.z),v.Max(p=>p.z));
 if(v.Any(p=>Mathf.Min(Mathf.Abs(p.x-r.a),Mathf.Abs(p.x-r.b))>.003f||Mathf.Min(Mathf.Abs(p.z-r.c),Mathf.Abs(p.z-r.d))>.003f)||!used.Add(id))throw new System.Exception("Not rectangular "+n+id);
 rects.Add(r);}
 var parent=new GameObject(label).transform;parent.SetParent(group.transform,false);
 parent.SetPositionAndRotation(rot*new Vector3(rects.Min(r=>r.a),y-height/2,rects.Min(r=>r.c)),rot);
 var all=rects.Concat(rooms);
 float[] Axis(IEnumerable<float> values){
 var l=new List<float>();foreach(float a in values.OrderBy(v=>v)){
 if(l.Count==0||a-l.Last()>.026f)l.Add(a);}
 return l.ToArray();}
 var xs=Axis(all.SelectMany(r=>new[]{r.a,r.b}));var zs=Axis(all.SelectMany(r=>new[]{r.c,r.d}));
 int W=xs.Length-1,H=zs.Length-1;var cells=new string[W,H];
 for(int j=0;j<H;j++)for(int i=0;i<W;i++){
 float x=(xs[i]+xs[i+1])/2,z=(zs[j]+zs[j+1])/2;
 if(rects.Any(r=>r.Has(x,z)))cells[i,j]=rooms.FirstOrDefault(r=>r.Has(x,z))?.name??"Perimeter";}
 var pieces=new List<Region>();
 for(int j=0;j<H;j++)for(int i=0;i<W;i++){
 string key=cells[i,j];if(key==null)continue;
 int end=i+1,last=j+1;
 while(end<W&&cells[end,j]==key)end++;
 while(last<H&&Enumerable.Range(i,end-i).All(k=>cells[k,last]==key))last++;
 for(int u=i;u<end;u++)for(int v=j;v<last;v++)cells[u,v]=null;
 var sub=parent.Find(key);if(!sub){sub=new GameObject(key).transform;sub.SetParent(parent,false);sub.position=rot*new Vector3(xs[i],y-height/2,zs[j]);}
 float dx=xs[end]-xs[i],dz=zs[last]-zs[j];
 int nx=Mathf.CeilToInt(dx/6.35f),nz=Mathf.CeilToInt(dz/6.35f);
 for(int u=0;u<nx;u++)for(int v=0;v<nz;v++){
 float x=xs[i]+dx*u/nx,z=zs[j]+dz*v/nz;
 var size=new Vector3(dx/nx,height,dz/nz);
 var pb=ShapeGenerator.GenerateCube(PivotLocation.Center,size);var obj=pb.gameObject;
 obj.name=key+" "+(sub.childCount+1).ToString("00");obj.transform.SetParent(sub,false);
 obj.transform.position=rot*new Vector3(x+size.x/2,y,z+size.z/2);obj.layer=source.gameObject.layer;obj.tag=source.tag;
 GameObjectUtility.SetStaticEditorFlags(obj,GameObjectUtility.GetStaticEditorFlags(source.gameObject));
 obj.GetComponent<MeshRenderer>().sharedMaterial=sr.sharedMaterial;pb.ToMesh();pb.Refresh();obj.AddComponent<BoxCollider>().size=size;
 pieces.Add(new Region(key,x,x+size.x,z,z+size.z));count++;
 }}
 foreach(var r in rects)for(float x=r.a+.04f;x<r.b-.025f;x+=.19f)for(float z=r.c+.04f;z<r.d-.025f;z+=.19f){
 if(!pieces.Any(p=>x>=p.a-.001f&&x<=p.b+.001f&&z>=p.c-.001f&&z<=p.d+.001f))throw new System.Exception("Coverage "+label+" "+x+" "+z);
 tests++;}
 }
 Region R(string k,float a,float b,float c,float d)=>new Region(k,a,b,c,d);
 if(n=="FIrstFloorFloor"){
 Zone("Courtyard",new[]{0,1,2},0,R("Cabin",-85,-79,71.389f,77),R("Gate approach",-98.34f,-76.659f,71.389f,84.832f),R("Printer",-85.412f,-79.1f,53.82f,60.24f),R("West classroom",-85.412f,-76.66f,42.136f,51.55f),R("Tower yard",-120.028f,-98.34f,31.227f,55.73f));
 Zone("Classroom wing",new[]{4,5,6,7},0,R("Classroom A",-73.68f,-64.27f,42.136f,51.65f),R("Classroom B",-64.27f,-54.86f,42.136f,51.65f),R("Library",-76.674f,-57.17f,18.484f,30.31f),R("Washroom",-50.5f,-42.46f,25.02f,40.45f),R("Stair lobby",-54.86f,-47.19f,42.136f,53.962f));
 Zone("Angled classrooms",new[]{3},28.61004f,R("Classroom A",-142.73f,-133.1f,-2.6f,4.5f),R("Classroom B",-139.4f,-132.5f,5.4f,14.86f),R("Reading room",-131.2f,-121.45f,-6.8f,6.25f),R("Classroom C",-131.2f,-121.45f,8,14.86f));
 Zone("Gate room",new[]{8},0,R("Room",-83.7f,-77.3f,61.8f,68.18f));
 Zone("Computer lab platform",new[]{9},26.3025f,R("Computer lab",-118,-111.7f,-13.85f,0));
 }else if(n=="Frontpart"){
 Zone("Front entrance",new[]{0},26.3025f,R("Computer lab",-118,-106,-13.85f,0),R("Stair base",-106,-99.525f,-13.85f,0));
 }else{
 bool upper=n=="TerrenceSecondFloor";
 Zone("Gate terrace",new[]{0},0,R("Gate bay",-84.55f,-77.25f,61.8f,68.2f));
 Zone("West wing",new[]{upper?2:1},27);
 Zone("Computer wing",new[]{upper?5:2},27);
 if(upper){
 Zone("Rear rooms",new[]{3,4},292.7451f);
 Zone("Science wing",new[]{15},317.26f,R("Science lab",-16.5f,-1.11f,51.377f,69.8f),R("Lab approach",-16.5f,-1.11f,69.8f,72.9f),R("Lab store A",-16.5f,-10,72.9f,79.24f),R("Lab store B",-7.7f,-1.11f,72.9f,79.24f));
 Zone("Upper rooms",Enumerable.Range(6,9).ToArray(),0,R("West room",-92.31f,-85.75f,28.6f,41),R("Classroom A",-83.75f,-74.31f,31.6f,41.05f),R("Classroom B",-77,-67.6f,17.2f,26.65f),R("Classroom C",-65.18f,-55.75f,19.7f,29.15f),R("Study room",-82.39f,-75.94f,46.44f,55.89f),R("Second stairs",-55,-47.14f,49,53.76f));
 }else Zone("Classroom ceilings",Enumerable.Range(3,8).ToArray(),0,R("Printer",-85.412f,-79.1f,53.82f,60.298f),R("West classroom",-85.412f,-75.31f,42.1f,51.65f),R("Classroom A",-73.68f,-64.27f,42.136f,51.65f),R("Classroom B",-64.27f,-54.86f,42.136f,51.65f),R("Library",-76.819f,-57.17f,18.327f,30.31f),R("Washroom",-50.5f,-42.46f,25.02f,39.92f),R("Stair lobby",-54.86f,-47.14f,42.136f,53.759f));
 }
 foreach(int i in used){
 var o=old[i];if(o.GetComponents<Component>().Any(c=>c.GetType().Name=="NavMeshSurface")){
 var r=o.GetComponent<Renderer>();render.Add(r);r.enabled=false;
 foreach(var col in o.GetComponents<Collider>()){if(col.enabled){cols.Add(col);col.enabled=false;}}}
 else{disabled.Add(o.gameObject);o.gameObject.SetActive(false);}}
 log+=n+" "+count+" pieces "+used.Count+" sources\n";
 }
 Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(sc);if(!EditorSceneManager.SaveScene(sc))throw new System.Exception("save");
 File.WriteAllText(path+"zonesdone",log+tests+" samples");
 }catch(System.Exception ex){foreach(var r in render)r.enabled=true;foreach(var c in cols)c.enabled=true;foreach(var o in disabled)o.SetActive(true);foreach(var o in groups)Object.DestroyImmediate(o);File.WriteAllText(path+"zonesdone",ex.ToString());}
 }}

