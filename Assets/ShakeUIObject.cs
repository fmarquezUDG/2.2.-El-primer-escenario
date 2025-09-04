using UnityEngine;

public class ShakeUIObject : MonoBehaviour
{
    public float shakeDuration = 0.5f;
    public float shakeMagnitude = 20f; 
    public float shakeRotation = 10f;  

    private Vector3 originalPos;
    private Quaternion originalRot;
    private float elapsed = 0f;
    private bool shaking = false;

    void Start()
    {
        originalPos = transform.localPosition;
        originalRot = transform.localRotation;
    }

    public void Shake()
    {
        if (!shaking)
        {
            elapsed = 0f;
            shaking = true;
        }
    }

    void Update()
    {
        if (shaking)
        {
            if (elapsed < shakeDuration)
            {
                float percentComplete = elapsed / shakeDuration;
                float damper = 1.0f - Mathf.Clamp(4.0f * percentComplete - 3.0f, 0.0f, 1.0f);

                // Movimiento aleatorio
                float x = Random.Range(-1f, 1f) * shakeMagnitude * damper;
                float y = Random.Range(-1f, 1f) * shakeMagnitude * damper;
                float zRot = Random.Range(-1f, 1f) * shakeRotation * damper;

                transform.localPosition = originalPos + new Vector3(x, y, 0);
                transform.localRotation = Quaternion.Euler(0, 0, zRot);

                elapsed += Time.deltaTime;
            }
            else
            {
                shaking = false;
                transform.localPosition = originalPos;
                transform.localRotation = originalRot;
            }
        }
    }
}