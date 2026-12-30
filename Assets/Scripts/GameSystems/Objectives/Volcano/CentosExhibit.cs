using System.Collections;
using UnityEngine;

public sealed class CentosExhibit : MonoBehaviour, IInteractables
{
    public int Priority => 1;
    public ItemData centos;
    public Transform crater, bottle, lid;
    public Transform[] mints;
    public ParticleSystem spray;
    public Light flash;

    [Header("Only the group leader assigns a prize")]
    public CentosExhibit[] choices;
    public ElementCube prize;
    public Transform landing;

    ElementCube hidden;
    Transform destination;
    bool spent;
    static CentosExhibit pouring;

    void Awake()
    {
        if (!prize || choices.Length == 0 || prize.onBoard) return;
        var winner = choices[Random.Range(0, choices.Length)];
        winner.hidden = prize;
        winner.destination = landing;
        prize.gameObject.SetActive(false);
        prize.transform.position = winner.crater.position - Vector3.up * .13f;
    }

    public void Interact(InventoryNew inventory)
    {
        if (inventory && inventory.HeldItem == centos)
            TryPour(inventory.HeldObject);
    }

    void OnTriggerEnter(Collider other)
    {
        var item = other.GetComponentInParent<WorldItem>();
        if (item && item.itemData == centos && other.attachedRigidbody && !other.attachedRigidbody.isKinematic)
            TryPour(item.gameObject);
    }

    void TryPour(GameObject item)
    {
        if (spent || pouring || !item) return;
        spent = true;
        pouring = this;
        StartCoroutine(Pour(item));
    }

    IEnumerator Pour(GameObject item)
    {
        var skin = item.transform.Find("Centos bottle");
        if (skin) skin.gameObject.SetActive(false);
        var up = Vector3.up;
        Vector3 start = item.transform.position;
        Quaternion from = item.transform.rotation;
        Vector3 origin = crater.position;
        Vector3 above = origin + up * .26f + transform.right * .08f;
        Quaternion tilt = transform.rotation * Quaternion.Euler(0, 0, 146);
        bottle.gameObject.SetActive(true);
        lid.gameObject.SetActive(true);
        for (float t = 0; t < 1; t += Time.deltaTime / .42f)
        {
            float u = Mathf.SmoothStep(0, 1, t);
            bottle.SetPositionAndRotation(Vector3.Lerp(start, above, u), Quaternion.Slerp(from, tilt, u));
            if (t > .4f) lid.gameObject.SetActive(false);
            yield return null;
        }
        bottle.SetPositionAndRotation(above, tilt);
        for (float time = 0; time < .87f; time += Time.deltaTime)
        {
            for (int i = 0; i < mints.Length; i++)
            {
                float t = (time - i * .09f) / .32f;
                Transform sweet = mints[i];
                sweet.gameObject.SetActive(t >= 0 && t < 1);
                if (t < 0 || t >= 1) continue;
                Vector3 mouth = above + bottle.up * .068f;
                sweet.position = Vector3.Lerp(mouth, origin - up * .04f, t * t)
                               + transform.right * (.014f * Mathf.Sin(i * 7f + t * 3f));
                sweet.rotation = Quaternion.Euler(360 * t, 80 * i, 250 * t);
            }
            yield return null;
        }
        foreach (var mint in mints) mint.gameObject.SetActive(false);
        bottle.gameObject.SetActive(false);
        if (skin) skin.gameObject.SetActive(true);
        pouring = null;
        spray.Play(true);
        if (hidden && !hidden.gameObject.activeSelf && !hidden.onBoard) StartCoroutine(Launch());
        flash.enabled = true;
        for (float t = 0; t < 1; t += Time.deltaTime / 1.3f)
        {
            flash.intensity = (1 - t) * (2f + .4f * Mathf.Sin(39 * t));
            yield return null;
        }
        flash.enabled = false;
    }

    IEnumerator Launch()
    {
        yield return new WaitForSeconds(.24f);
        var body = hidden.GetComponent<Rigidbody>();
        var hit = hidden.GetComponent<Collider>();
        body.isKinematic = true;
        hit.enabled = false;
        var tile = hidden.transform;
        Vector3 start = crater.position;
        Vector3 end = destination.position;
        tile.position = start;
        hidden.gameObject.SetActive(true);
        for (float t = 0; t < 1; t += Time.deltaTime / 1.15f)
        {
            tile.position = Vector3.Lerp(start, end, t) + Vector3.up * (.65f * Mathf.Sin(t * Mathf.PI));
            tile.rotation = destination.rotation * Quaternion.Euler(360 * t, 0, 360 * t);
            yield return null;
        }
        tile.SetPositionAndRotation(end, destination.rotation);
        hit.enabled = true;
    }
}

