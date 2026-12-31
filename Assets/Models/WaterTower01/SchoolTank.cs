using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class SchoolTank : MonoBehaviour
{
    public Transform surface;
    public Transform[] gauges;
    public GameObject entryBarrier;
    public UnityEvent onEscaped = new UnityEvent();
    public bool Empty { get; private set; }
    public bool Climbing { get; private set; }
    public bool Escaped { get; private set; }
    private int openCount;
    private float level = 1;
    private Coroutine draining;

    public void OpenValve()
    {
        openCount++;
        if (draining == null) draining = StartCoroutine(Drain());
    }

    IEnumerator Drain()
    {
        while (level > 1f - (float)openCount / gauges.Length)
        {
            float target = Mathf.Max(0, 1f - (float)openCount / gauges.Length);
            level = Mathf.MoveTowards(level, target, Time.deltaTime / 9f);
            surface.localPosition = Vector3.up * (8f + 4.06f * level);
            foreach (var gauge in gauges) gauge.localScale = new Vector3(1, level, 1);
            yield return null;
        }
        draining = null;
        if (level > 0) yield break;
        Empty = true;
        surface.gameObject.SetActive(false);
        foreach (var gauge in gauges) gauge.gameObject.SetActive(false);
        entryBarrier.SetActive(false);
    }

    public void Climb(InventoryNew player, TankLadder ladder)
    {
        if (!player || Climbing || (ladder.requiresEmpty && !Empty)) return;
        var controller = player.GetComponent<CharacterController>();
        if (!controller || !controller.enabled) return;
        var feet = controller.bounds.center - Vector3.up * controller.bounds.extents.y;
        var low = transform.TransformPoint(ladder.bottom);
        var high = transform.TransformPoint(ladder.top);
        bool up = Vector3.Distance(feet,low) < Vector3.Distance(feet,high);
        if (Vector3.Distance(feet,up ? low : high) > 2.6f) return;
        StartCoroutine(Travel(controller, ladder, feet, up));
    }

    IEnumerator Travel(CharacterController controller, TankLadder ladder, Vector3 feet, bool up)
    {
        Climbing = true;
        var player = controller.transform;
        var movement = player.GetComponent<StarterAssets.FirstPersonController>();
        bool moving = movement && movement.enabled;
        Vector3 offset = player.position - feet;
        Vector3 lip = ladder.bottom;
        lip.y = ladder.top.y + .13f;
        Vector3[] path = {ladder.bottom, lip, ladder.top};
        if (!up) System.Array.Reverse(path);
        if (moving) movement.enabled = false;
        controller.enabled = false;
        try
        {
            foreach (var step in path)
            {
                Vector3 start = player.position;
                Vector3 end = transform.TransformPoint(step) + offset + Vector3.up * .035f;
                float duration = Mathf.Max(.18f, Vector3.Distance(start,end) / 3.8f);
                for (float t=0; t<duration; t+=Time.deltaTime)
                {
                    float f=t/duration;
                    player.position=Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,f));
                    yield return null;
                }
                player.position=end;
            }
        }
        finally
        {
            controller.enabled = true;
            if (moving) movement.enabled = true;
            Climbing = false;
        }
        if (ladder.exit && !up && !Escaped)
        {
            Escaped = true;
            onEscaped.Invoke();
        }
    }
}
