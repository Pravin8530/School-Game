using System.Collections;
using UnityEngine;

public class Book : MonoBehaviour
{
    public BookShelf bookShelf;
    public string bookColor;
    public bool IsOnShelf { get; private set; }
    public bool Moving { get; private set; }

    public bool Take(Transform hand)
    {
        var inventory = hand.GetComponentInParent<InventoryNew>();
        if (IsOnShelf || Moving || !inventory || System.Array.IndexOf(inventory.slots, null) < 0)
            return false;

        GetComponent<Collider>().isTrigger = false;
        return true;
    }

    public void Shelve(Transform slot, bool animate, bool selected = false)
    {
        StopAllCoroutines();
        IsOnShelf = true;
        Moving = animate;

        var pickup = GetComponent<Pickable>();
        pickup.isPickedup = false;
        var body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        var hitbox = GetComponent<Collider>();
        hitbox.isTrigger = true;
        hitbox.enabled = !selected;
        transform.SetParent(bookShelf.transform, true);

        if (animate) StartCoroutine(SlideTo(slot, selected));
        else transform.SetPositionAndRotation(slot.position, slot.rotation);
    }

    private IEnumerator SlideTo(Transform slot, bool selected)
    {
        Vector3 end = slot.position;
        if (selected) end += slot.forward * .14f;
        Vector3 start = transform.position;
        Quaternion rotation = transform.rotation;
        for (float time = 0; time < 0.32f; time += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0, 1, time / 0.32f);
            transform.position = Vector3.Lerp(start, end, t);
            transform.rotation = Quaternion.Slerp(rotation, slot.rotation, t);
            yield return null;
        }
        transform.SetPositionAndRotation(end, slot.rotation);
        Moving = false;
    }
}

