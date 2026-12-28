using UnityEngine;

// Presentation for the four-drum ClassLocker. The existing puzzle owns the code.
public sealed class LockerMechanism : MonoBehaviour
{
    public Transform wheel, spindle, handle, selector;
    public Transform[] drums;
    public Renderer[] lamps, clueDigits;
    public Material[] digitMaterials;
    public Material idle, selected, unlocked;
    public Collider dialHit, leverHit;

    Vector3 home;
    int column = -1;
    float pull;
    bool opened;

    public void Initialise(int[] password)
    {
        home = selector.localPosition;
        for (int i = 0; i < clueDigits.Length; i++)
            clueDigits[i].sharedMaterial = digitMaterials[password[i % 4]];
    }

    public void Sync(LockerDial dial, int index, int[] numbers)
    {
        if (column != index)
        {
            // Preserve the last number in each column when the lever wraps around.
            if (column >= 0) pull = 1f;
            column = index;
            dial.StopDial();
            dial.currentNumber = numbers[index];
            spindle.localRotation = Quaternion.Euler(0, 0, numbers[index] * 36f);
            for (int i = 0; i < lamps.Length; i++)
                lamps[i].sharedMaterial = i == index ? selected : idle;
        }
        numbers[index] = dial.currentNumber;
        wheel.localRotation = Quaternion.AngleAxis(36f * dial.currentNumber, Vector3.up);
        drums[index].localRotation = Quaternion.AngleAxis(36f * dial.currentNumber, Vector3.right);
    }

    void LateUpdate()
    {
        if (column < 0) return;
        float dt = Time.deltaTime;
        // The imported door has a 100x unit conversion. Use actual drum positions.
        Vector3 target = home + Vector3.right * (drums[column].localPosition.x - drums[0].localPosition.x);
        selector.localPosition = Vector3.MoveTowards(selector.localPosition, target, dt * .004f);
        pull = Mathf.MoveTowards(pull, 0f, dt * 2.5f);
        handle.localRotation = Quaternion.AngleAxis(-48f * Mathf.Sin(pull * Mathf.PI), Vector3.up);
        if (opened && pull == 0 && selector.localPosition == target) enabled = false;
    }

    public void Unlock()
    {
        opened = true;
        dialHit.enabled = leverHit.enabled = false;
        foreach (var lamp in lamps) lamp.sharedMaterial = unlocked;
    }
}
