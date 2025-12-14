using TMPro;
using UnityEngine;
using UnityEngine.UI; // Required for UI Text

public class FPSCounter : MonoBehaviour
{
    [Range(.5f, 1f)] public float updateInterval = 0.5f; 
    public TextMeshProUGUI fpsText;

    private float accum = 0; // FPS accumulated over the interval
    private int frames = 0; // Frames drawn over the interval
    private float timeleft; // Left time for current interval

    void Start()
    {
        if (fpsText == null)
        {
            Debug.LogError("FPS Text reference is not set. Please assign a UI Text element.");
            enabled = false; 
            return;
        }

        timeleft = updateInterval;
    }

    void Update()
    {
        timeleft -= Time.deltaTime;
        accum += Time.timeScale / Time.deltaTime;
        ++frames;

        // Interval ended - update GUI text and start new interval
        if (timeleft <= 0.0f)
        {
            // Display two fractional digits (f2 format)
            float fps = accum / frames;
            string format = $"{Mathf.RoundToInt(fps)} FPS";
            fpsText.text = format;

            timeleft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }
    }
}