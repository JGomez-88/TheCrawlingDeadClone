using UnityEngine;

public class GlobalTimer : MonoBehaviour
{
    // singleton
    public static GlobalTimer Instance { get; private set; }

    public float timeElapsed { get; private set; }
    public bool isPaused = false;

    public float mult = 1f;

    private VariantManager variantManager;

    private void Awake()
    {
        // ensure only one instance exists and make sure it persists across scenes
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        isPaused = true; // start off paused
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();
    }

    private void Update()
    {
        if (!isPaused)
        {
            // NOTE: Default timer slowed by a factor of 0.2****
            timeElapsed += Time.deltaTime * mult * 0.2f; // increments timer based on Unity time
        }
    }

    // reset the timer
    public void ResetTimer()
    {
        timeElapsed = 0f;
    }

    // pause/unpause the timer
    public void SetPause(bool pause)
    {
        isPaused = pause;
    }

    public bool ToggleTime()
    {
        if (GameManager.instance.needsToReleaseVariant || (GameManager.instance.isStatsDashboardOpen) || variantManager.variants.Count <= 0) return false;
        
        isPaused = !isPaused;
        return true;
    }
}