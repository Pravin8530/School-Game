using UnityEngine;

public class MovePrinter : MonoBehaviour
{
    [Header("Print carriage")]
    [SerializeField, Range(0f, 5f)] private float travelMillimetres = 2.2f;
    [SerializeField, Range(1f, 5f)] private float passesPerSecond = 3f;
    [SerializeField, Range(0f, 1f)] private float motorMillimetres = .32f;

    private Vector3 restPosition;
    private Vector3 sideways;
    private float startedAt;
    private float duration;
    private bool printing;

    public void StartShaking(float seconds)
    {
        if (printing || !isActiveAndEnabled || seconds <= 0f) return;

        restPosition = transform.localPosition;
        sideways = transform.parent ? transform.parent.InverseTransformVector(transform.right) : transform.right;
        startedAt = Time.time;
        duration = seconds;
        printing = true;
    }

    private void Update()
    {
        if (!printing) return;

        float elapsed = Time.time - startedAt;
        if (elapsed >= duration)
        {
            StopShaking();
            return;
        }

        transform.localPosition = restPosition + sideways * OffsetMetres(elapsed);
    }

    private float OffsetMetres(float elapsed)
    {
        float rampUp = Mathf.SmoothStep(0f, 1f, elapsed / .16f);
        float rampDown = Mathf.SmoothStep(0f, 1f, (duration - elapsed) / .24f);

        // A carriage pass, then a brief pause while the rollers advance the sheet.
        float pass = elapsed * passesPerSecond;
        float progress = Mathf.Clamp01((pass % 1f) / .82f);
        float direction = Mathf.FloorToInt(pass) % 2 == 0 ? 1f : -1f;
        float pulse = Mathf.Sin(progress * Mathf.PI);
        float carriage = direction * travelMillimetres * pulse * pulse;
        float motor = motorMillimetres * Mathf.Sin(elapsed * 2f * Mathf.PI * 11f);
        return (carriage + motor) * rampUp * rampDown * .001f;
    }

    public void StopShaking()
    {
        if (!printing) return;
        printing = false;
        transform.localPosition = restPosition;
    }

    private void OnDisable() => StopShaking();
}
