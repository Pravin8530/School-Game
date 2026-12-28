using UnityEngine;
using System.Collections;
using System.Linq;

[DisallowMultipleComponent]
public sealed class SchoolWindowImpact : MonoBehaviour
{
    public float minimumSpeed = 2.5f;
    public float lifetime = 1.4f;
    public Material glassOverride;
    Transform[] pieces;
    BoxCollider pane;
    Material glass;
    bool broken;

    void Awake()
    {
        pieces = GetComponentsInChildren<MeshRenderer>().Where(r => r.name.StartsWith("Shard_")).Select(r => r.transform).ToArray();
        if (pieces.Length == 0) { Debug.LogError("Attach SchoolWindowImpact to the window FBX root.",this); enabled=false; return; }
        if (!glassOverride)
        {
            glass = new Material(pieces[0].GetComponent<MeshRenderer>().sharedMaterial);
            if (glass.HasProperty("_Surface"))
            {
                glass.SetFloat("_Surface",1);
                glass.SetFloat("_SrcBlend",5);
                glass.SetFloat("_DstBlend",10);
                glass.SetFloat("_ZWrite",0);
                glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                glass.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                glass.SetOverrideTag("RenderType","Transparent");
                glass.renderQueue=3000;
                glass.SetColor("_BaseColor",new Color(.55f,.78f,.79f,.32f));
            }
        }
        Bounds b = new Bounds(transform.InverseTransformPoint(pieces[0].position),Vector3.zero);
        foreach(var p in pieces)
        {
            var r=p.GetComponent<MeshRenderer>();
            r.sharedMaterial=glassOverride ? glassOverride : glass;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var box=r.localBounds;
            for(int i=0;i<8;i++)
            {
                var corner=box.center+Vector3.Scale(box.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
                b.Encapsulate(transform.InverseTransformPoint(p.TransformPoint(corner)));
            }
        }
        pane=gameObject.AddComponent<BoxCollider>();
        pane.center=b.center;
        pane.size=Vector3.Max(b.size,Vector3.one*.045f);
    }
    void OnDestroy(){if(glass) Destroy(glass);}
    void OnCollisionEnter(Collision hit)
    {
        if(enabled && !broken && hit.contactCount>0 && hit.relativeVelocity.magnitude>=minimumSpeed)
        {
            var c=hit.GetContact(0);
            Shatter(c.point,c.normal);
        }
    }
    public void Shatter(Vector3 point, Vector3 direction)
    {
        if(broken || !pane) return;
        broken=true;
        pane.enabled=false;
        StartCoroutine(Burst(point,direction.normalized));
    }
    IEnumerator Burst(Vector3 point, Vector3 direction)
    {
        var v=new Vector3[pieces.Length];
        var spin=new Vector3[pieces.Length];
        for(int i=0;i<pieces.Length;i++){
            v[i]=direction*Random.Range(1.3f,3.5f)+(pieces[i].position-point).normalized*Random.Range(.5f,1.6f)+Vector3.up*Random.Range(.25f,2f);
            spin[i]=Random.onUnitSphere*Random.Range(140f,490f);
        }
        for(float t=0;t<lifetime;t+=Time.deltaTime){
            float dt=Time.deltaTime;
            for(int i=0;i<pieces.Length;i++){
                v[i]+=Physics.gravity*dt;
                pieces[i].position+=v[i]*dt;
                pieces[i].Rotate(spin[i]*dt,Space.World);
            }
            yield return null;
        }
        foreach(var p in pieces)p.gameObject.SetActive(false);
    }
}
