using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowMotionManager : MonoBehaviour
{
    public float slowMoFactor = 0.5f; // 0.5 for half speed
    public float normalTime = 1f;
    public float slowdownDuration = 2f; // How long slow-mo lasts

    private float originalTimeScale;
    private float originalFixedDeltaTime;
    private bool isSlowingDown;

    void Start() {
        originalTimeScale = Time.timeScale;
        originalFixedDeltaTime = Time.fixedDeltaTime;
    }

    void Update() 
    {
        
    }

    public void StartSlowMotion() {
        Time.timeScale = slowMoFactor;
        Time.fixedDeltaTime *= slowMoFactor; // Crucial for physics
        // Time.unscaledTime/DeltaTime keeps UI/Animators moving normally
        isSlowingDown = true;
        Debug.Log("Slow Motion Started");
        StartCoroutine(StopSlowMotion());
        // {Link: Optional: Adjust Audio Pitch/Mixer https://www.youtube.com/watch?v=-crzXqF13wo}
        // {Link: Optional: Adjust VFX Simulation Speed https://discussions.unity.com/t/how-to-slow-down-simulation-in-vfx-graph/806106}
    }

    private IEnumerator StopSlowMotion() {
        Debug.Log("Function Called");
        yield return new WaitForSeconds(slowdownDuration);
        Time.timeScale = originalTimeScale;
        Time.fixedDeltaTime = originalFixedDeltaTime;
        isSlowingDown = false;
    }
}