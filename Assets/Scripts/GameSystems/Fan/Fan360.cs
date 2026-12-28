using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
public sealed class Fan360 : MonoBehaviour
{
    public Camera view;
    public bool readTaps = true;
    public bool autoSwivel = true;
    public float swivelDegreesPerSecond = 45f;
    public float reach = 2f;
    public bool Powered { get; private set; }
    public int Speed { get; private set; } = 1;
    Transform head, rotor;
    readonly Transform[] keys = new Transform[4];
    readonly Vector3[] rest = new Vector3[4];
    readonly float[] travel = new float[4], hold = new float[4];
    Vector3 axis, down;
    float rpm;

    void Awake()
    {
        head = transform.Find("Swivel");
        rotor = head ? head.Find("Rotor_Y") : null;
        for (int i=0;i<4;i++)
            keys[i] = transform.Find(i==0 ? "Power" : "Speed_"+i);
        if (!rotor || System.Array.Exists(keys,k=>k==null))
        {
            Debug.LogError("Attach Fan360 to the imported Fan360 FBX root.",this);
            enabled=false;
            return;
        }
        Vector3 front = Vector3.ProjectOnPlane(rotor.position-head.position,transform.up).normalized;
        axis = rotor.InverseTransformDirection(front);
        down = transform.InverseTransformDirection(-.845f*transform.up-.535f*front)*.004f;
        for(int i=0;i<4;i++)
        {
            rest[i]=keys[i].localPosition;
            if(!keys[i].GetComponent<Collider>())
                keys[i].gameObject.AddComponent<BoxCollider>();
        }
        if (!view) view=Camera.main;
    }

    public void Press(int index)
    {
        if(index<0 || index>3 || !enabled) return;
        hold[index]=.12f;
        if(index==0) Powered=!Powered;
        else Speed=index;
    }

    public void Turn(float degrees)
    {
        head.Rotate(transform.up,degrees,Space.World);
    }

    void Tap(Vector2 point)
    {
        if(!view || !Physics.Raycast(view.ScreenPointToRay(point),out RaycastHit hit,reach)) return;
        for(int i=0;i<4;i++)
            if(hit.collider.transform==keys[i]) { Press(i); break; }
    }

    void Update()
    {
        float dt=Time.deltaTime;
        if (dt<=0) return;
        if(readTaps)
        {
#if ENABLE_INPUT_SYSTEM
            var pointer=Pointer.current;
            if(pointer!=null && pointer.press.wasPressedThisFrame) Tap(pointer.position.ReadValue());
#elif ENABLE_LEGACY_INPUT_MANAGER
            if(Input.touchCount>0)
            {
                Touch t=Input.GetTouch(0);
                if(t.phase==TouchPhase.Began) Tap(t.position);
            }
            else if(Input.GetMouseButtonDown(0)) Tap(Input.mousePosition);
#endif
        }
        for(int i=0;i<4;i++)
        {
            travel[i]=Mathf.MoveTowards(travel[i],hold[i]>0 ? 1f:0f,dt*20);
            hold[i]-=dt;
            keys[i].localPosition=rest[i]+down*travel[i];
        }
        if(Powered && autoSwivel) Turn(swivelDegreesPerSecond*dt);
        rpm=Mathf.MoveTowards(rpm,Powered ? Speed*60f:0f,dt*150f);
        rotor.Rotate(axis,rpm*6f*dt,Space.Self);
    }
}
