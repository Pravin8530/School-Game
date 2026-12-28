
using UnityEngine;
using System.Collections;

public class LightFlicker : MonoBehaviour
{
    [SerializeField] private Light targetLight;

    [SerializeField] private float minIntensity = 0.1f;
    [SerializeField] private float maxIntensity = 2f;

    [SerializeField] private float minDelay = 0.05f;
    [SerializeField] private float maxDelay = 0.3f;

    private float originalIntensity;

    private void Start()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        originalIntensity = targetLight.intensity;

        StartCoroutine(Flicker());
    }

    IEnumerator Flicker()
    {
        while (true)
        {
            targetLight.intensity =
                Random.Range(minIntensity, maxIntensity);

            yield return new WaitForSeconds(
                Random.Range(minDelay, maxDelay)
            );
        }
    }
}
