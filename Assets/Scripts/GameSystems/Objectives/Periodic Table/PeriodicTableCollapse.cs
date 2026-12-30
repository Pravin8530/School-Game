using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeriodicTableCollapse : MonoBehaviour
{
    public static PeriodicTableCollapse instance;
    public Transform tableGroup;
    public float initialDelay = .4f;
    public float perCubeDelay = .03f;
    public bool randomizeOrder = true;
    public float scatterForce = 1.5f;
    public float torqueAmount = 3f;
    public ElementSlot[] allSlots;
    public GameObject reward;
    public ElementCube[] pickups;

    public void RetireSpare(ElementType element)
    {
        if (pickups == null) return;
        foreach (var tile in pickups)
            if (tile && !tile.onBoard && tile.element == element)
            {
                var inventory = tile.GetComponentInParent<InventoryNew>();
                if (inventory) inventory.RemoveHeldItem(tile.gameObject);
                tile.gameObject.SetActive(false);
                if (inventory) tile.transform.SetParent(null, true);
            }
    }
    bool started;

    void Awake()
    {
        instance = this;
        if (reward) reward.SetActive(false);
    }

    public void CheckCompletion()
    {
        if (started || allSlots == null || allSlots.Length == 0) return;
        foreach (var slot in allSlots)
            if (!slot || !slot.isFilled) return;
        TriggerCollapse();
    }

    public void TriggerCollapse()
    {
        if (started) return;
        started = true;
        StartCoroutine(CollapseRoutine());
    }

    IEnumerator CollapseRoutine()
    {
        yield return new WaitForSeconds(initialDelay);
        var pieces = new HashSet<Rigidbody>(tableGroup.GetComponentsInChildren<Rigidbody>());
        foreach (var slot in allSlots)
        {
            pieces.UnionWith(slot.GetComponentsInChildren<Rigidbody>());
            foreach (var renderer in slot.GetComponentsInChildren<Renderer>())
                if (!renderer.GetComponentInParent<ElementCube>()) renderer.enabled = false;
        }

        var tiles = new List<Rigidbody>(pieces);
        if (randomizeOrder)
            for (int i = tiles.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (tiles[i], tiles[j]) = (tiles[j], tiles[i]);
            }

        var delay = new WaitForSeconds(perCubeDelay);
        foreach (var body in tiles)
        {
            // Release placed tiles from their scaled socket before applying physics.
            body.transform.SetParent(tableGroup, true);
            body.isKinematic = false;
            body.useGravity = true;
            Vector3 push = new Vector3(-Random.Range(.35f, 1f), .25f, Random.Range(-.6f, .6f));
            body.AddForce(tableGroup.TransformDirection(push) * scatterForce, ForceMode.Impulse);
            body.AddTorque(Random.insideUnitSphere * torqueAmount, ForceMode.Impulse);
            yield return delay;
        }
        if (reward) reward.SetActive(true);
        yield return new WaitForSeconds(3f);
        foreach (var body in tiles)
        {
            if (!body) continue;
            body.GetComponent<Collider>().enabled = false;
            body.isKinematic = true;
        }
    }
}


