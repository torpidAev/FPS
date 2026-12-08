using UnityEngine;
using UnityEngine.UI;

public class VisionDiminish : MonoBehaviour
{
    public Image vignette;

    public float darkenTime = 120f;
    public float maxDarkness = 0.95f;
    public float recoverySpeed = 1.5f;
    private float darknessTimer = 0f;
    private float currentAlpha = 0f;
    void Start()
    {

    }

    void Update()
    {
        darknessTimer += Time.deltaTime;

        float targetAlpha = Mathf.Clamp01(darknessTimer / darkenTime) * maxDarkness;

        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, recoverySpeed * Time.deltaTime);

        Color color = vignette.color;
        color.a = currentAlpha;
        vignette.color = color;
    }

    public void RestoreVision()
    {
        darkenTime = 0f;
    }
}
