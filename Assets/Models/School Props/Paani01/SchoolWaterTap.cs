using System.Collections;
using UnityEngine;

public class SchoolWaterTap : MonoBehaviour, IInteractables
{
    public GameObject water;
    public Transform handle;
    public int Priority => 1;

    public void Interact(InventoryNew inventory)
    {
        bool open = !water.activeSelf;
        water.SetActive(open);
        if (!handle) return;

        StopAllCoroutines();
        StartCoroutine(Turn(open));
    }

    private IEnumerator Turn(bool open)
    {
        Quaternion from = handle.localRotation;
        Quaternion to = Quaternion.Euler(0, open ? 90 : 0, 0);
        const float duration = .24f;
        for (float time = 0; time < duration; time += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0, 1, time / duration);
            handle.localRotation = Quaternion.Slerp(from, to, t);
            yield return null;
        }
        handle.localRotation = to;
    }

    private void OnEnable()
    {
        if (handle && water)
            handle.localRotation = Quaternion.Euler(0, water.activeSelf ? 90 : 0, 0);
    }
}
