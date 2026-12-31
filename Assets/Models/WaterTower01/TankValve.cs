using UnityEngine;
using System.Collections;

public class TankValve : MonoBehaviour, IInteractables
{
    public SchoolTank tank;
    public Transform wheel;
    public int Priority => 1;
    private bool opened;

    public void Interact(InventoryNew inventory)
    {
        if (!tank || opened || tank.Climbing) return;
        opened = true;
        StartCoroutine(Turn());
    }

    IEnumerator Turn()
    {
        for (float t=0; t<.85f; t+=Time.deltaTime)
        {
            wheel.localRotation = Quaternion.AngleAxis(Mathf.SmoothStep(0,450,t/.85f), Vector3.forward);
            yield return null;
        }
        wheel.localRotation = Quaternion.AngleAxis(90, Vector3.forward);
        tank.OpenValve();
    }
}
