
using UnityEngine;
using UnityEngine.UI;

public class VisionDiminish : MonoBehaviour
{
    public Image vignette;

    public float darkenTime = 60f;
    public float maxDarkness = 1f;

    public float recoverySpeed = 2f;

    private float darknessTimer = 0f;
    private float currentAlpha = 0f;
    private bool recovering = false;

    void Update()
    {
        if (recovering)
        {
            currentAlpha = Mathf.MoveTowards(
                currentAlpha,
                0f,
                recoverySpeed * Time.deltaTime
            );

            if (currentAlpha <= 0f)
            {
                recovering = false;
                darknessTimer = 0f;
            }
        }
        else
        {
            darknessTimer += Time.deltaTime;

            currentAlpha = Mathf.MoveTowards(
                currentAlpha,
                Mathf.Clamp01(darknessTimer / darkenTime) * maxDarkness,
                0.5f * Time.deltaTime
            );
        }

        Color color = vignette.color;
        color.a = currentAlpha;
        vignette.color = color;
    }

    public void RestoreVision()
    {
        recovering = true;
    }
}
