using System.Collections;
using UnityEngine;

public class ElementSlot : MonoBehaviour, IInteractables
{
    public ElementType requiredElement;
    public bool isFilled;
    public Transform GhostelementPosition;
    public float zOffset = -3f;
    public int Priority => 1;
    private bool attaching;

    public void Interact(InventoryNew inventory)
    {
        if (!inventory || !inventory.HeldObject) return;
        var cube = inventory.HeldObject.GetComponent<ElementCube>();
        if (!cube || cube.element != requiredElement || cube.onBoard) return;
        if (attaching || isFilled || !GhostelementPosition) return;

        attaching = true;
        cube.onBoard = true;
        inventory.RemoveHeldItem(cube.gameObject);
        if (PlayerStateManager.Instance)
            PlayerStateManager.Instance.SetState(PlayerStateManager.PlayerState.Normal);
        StartCoroutine(Attach(cube));
    }

    private IEnumerator Attach(ElementCube cube)
    {
        Transform tile = cube.transform;
        tile.SetParent(null, true);
        Vector3 start = tile.position;
        Quaternion rotation = tile.rotation;
        Transform slot = GhostelementPosition;
        Vector3 end = slot.TransformPoint(Vector3.right * zOffset);
        Vector3 outside = slot.right * Mathf.Sign(zOffset);

        // Align in front of the board, then press straight into the recess.
        for (float time = 0; time < 0.48f; time += Time.deltaTime)
        {
            float align = Mathf.SmoothStep(0, 1, time / 0.34f);
            float push = Mathf.SmoothStep(0, 1, (time - 0.34f) / 0.14f);
            tile.position = Vector3.Lerp(start, end + outside * 0.095f, align) - outside * (push * 0.095f);
            tile.rotation = Quaternion.Slerp(rotation, slot.rotation, align);
            yield return null;
        }

        tile.SetParent(slot, false);
        tile.SetLocalPositionAndRotation(Vector3.right * zOffset, Quaternion.identity);
        tile.localScale = Vector3.one;
        FlashEdge(tile);
        // A small rebound gives the tile a mechanical click.
        for (float time = 0; time < 0.14f; time += Time.deltaTime)
        {
            tile.position = end + outside * (0.007f * Mathf.Sin(Mathf.PI * time / 0.14f));
            yield return null;
        }
        tile.localPosition = Vector3.right * zOffset;
        cube.GetComponent<Collider>().enabled = true;
        GetComponent<Collider>().enabled = false;
        isFilled = true;
        attaching = false;

        var table = PeriodicTableCollapse.instance;
        if (table)
        {
            table.RetireSpare(requiredElement);
            table.CheckCompletion();
        }
    }

    private void FlashEdge(Transform tile)
    {
        Shader shader = Resources.Load<Shader>("SchoolFuseGlow");
        if (!shader) return;

        var edge = new GameObject("Contact flash").AddComponent<LineRenderer>();
        edge.transform.SetParent(tile, false);
        var glow = new Material(shader);
        glow.SetColor("_EmissionColor", new Color(1.2f, 2f, 1.45f, 1f));
        edge.sharedMaterial = glow;
        edge.useWorldSpace = false;
        edge.loop = true;
        edge.widthMultiplier = 0.003f;
        edge.positionCount = 4;
        float front = Mathf.Sign(zOffset) * 0.56f;
        edge.SetPositions(new[] {
            new Vector3(front, -.49f, -.49f), new Vector3(front, .49f, -.49f),
            new Vector3(front, .49f, .49f), new Vector3(front, -.49f, .49f)
        });
        Destroy(edge.gameObject, 0.16f);
        Destroy(glow, 0.17f);
    }
}
