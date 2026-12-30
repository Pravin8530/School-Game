using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Camera))]
public class CameraShake : MonoBehaviour
{
    [Header("Gate opening")]
    [Min(.01f)] public float duration = .72f;
    [Range(0, .06f)] public float strength = .019f;
    [Range(2, 30)] public float frequency = 13f;

    private Camera view;
    private float startedAt;
    private bool playing;
    private bool offsetApplied;
    private Vector3 originalPosition;

    private void OnEnable()
    {
        view = GetComponent<Camera>();
        RenderPipelineManager.beginCameraRendering += BeforeRender;
        RenderPipelineManager.endCameraRendering += AfterRender;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= BeforeRender;
        RenderPipelineManager.endCameraRendering -= AfterRender;
        RestorePosition();
        playing = false;
    }

    public void PlayGateShake()
    {
        startedAt = Time.time;
        playing = true;
    }

    private void BeforeRender(ScriptableRenderContext context, Camera camera)
    {
        if (camera != view || !playing || offsetApplied) return;

        float elapsed = Time.time - startedAt;
        if (elapsed >= duration)
        {
            playing = false;
            return;
        }

        float fade = 1f - Mathf.SmoothStep(0f, 1f, elapsed / duration);
        float phase = elapsed * frequency * 2f * Mathf.PI;
        float horizontal = .45f * Mathf.Sin(phase * .73f);
        float vertical = .7f * Mathf.Cos(phase) + .3f * Mathf.Cos(phase * 1.61f);
        Vector3 offset = transform.right * horizontal + transform.up * vertical;

        originalPosition = transform.position;
        transform.position += offset * (strength * fade);
        offsetApplied = true;
    }

    private void AfterRender(ScriptableRenderContext context, Camera camera)
    {
        if (camera == view) RestorePosition();
    }

    private void RestorePosition()
    {
        if (!offsetApplied) return;
        transform.position = originalPosition;
        offsetApplied = false;
    }
}
