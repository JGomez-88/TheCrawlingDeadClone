using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class EventsManager : MonoBehaviour
{
    public static EventsManager instance;

    // variables
    [Header("Parameters")]
    public float eventCooldown = 300f;
    public GameObject eventLine; // this is the parent line that events will be queued onto, make sure it's out of sight first
    public Image eventImage;

    public Sprite coldIcon;
    public Sprite heatIcon;
    public Sprite floodIcon;

    public GameObject eventPopup;
    public TextMeshProUGUI eventTextMesh;
    public TextMeshProUGUI eventTitleTextMesh;

    public VideoClip coldEvent;
    public VideoClip heatEvent;
    public VideoClip floodEvent;

    public RenderTexture coldTexture;
    public RenderTexture heatTexture;
    public RenderTexture floodTexture;

    public GameObject screenEffectWrapper;
    public VideoPlayer player;
    public RawImage videoViewer;

    public bool iconNeedsClearing = false;

    public VariantManager variantManager;

    public GameEvent nextQueuedEvent;

    private bool hasEnteredWinter = false;

    [SerializeField] private float nextEventTime;
    private List<GameEvent> events = new List<GameEvent>(); // the event list
    private GameEvent currEvent;

    [SerializeField] private float lastEventTriggerTime = 0f;

    private Dictionary<Variant, (float aphidEff, float beetleEff, float caterpillarEff)> originalEfficiencies = new();
    private float debuffValue = 1f;
    private float eventStartTime;

    public float fadeDuration = 1f;

    public string severity = "None";
    public string eventType = "None";

    private void Start()
    {
        InitializeEvents();
        // start out with no current event
        eventImage.sprite = null;
        eventImage.enabled = false;
        instance = this;

        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();
        nextEventTime = eventCooldown;
    }

    private void Update()
    {
        // there has to be at least one variant active
        if (GlobalTimer.Instance.timeElapsed >= nextEventTime && variantManager.variants.Count > 0 && GameManager.instance.currentMonth < 10)
        {
            QueueRandomEvent();
            nextEventTime = GlobalTimer.Instance.timeElapsed + eventCooldown;
        }

        // ONCE MONTH HITS 10 WE ARE IN WINTER, ADD PERMANENT COLD DEBUFF
        if (GameManager.instance.currentMonth >= 10 && hasEnteredWinter == false)
        {
            hasEnteredWinter = true;

            // If a Cold Spell hasn't already been queued or triggered, queue it manually
            GameEvent coldSpell = events.FirstOrDefault(e => e.Name == "Cold Spell");

            // Only queue it if it's not already the next event
            if (coldSpell != null && nextQueuedEvent == null)
            {
                nextQueuedEvent = coldSpell;
                Debug.Log("Queued guaranteed winter cold spell");
            }
        }

        if (eventLine.transform.localPosition.x >= 100)
        {
            // if there IS an event that is queued
            if (nextQueuedEvent != null && !iconNeedsClearing)
            {
                eventImage.sprite = nextQueuedEvent.Icon;
                eventImage.enabled = true;
            }
            else if (iconNeedsClearing)
            {
                eventImage.sprite = null;
                eventImage.enabled = false;
                iconNeedsClearing = false;
            }
        }

        if (Mathf.Abs(eventLine.transform.localPosition.x - (-25)) <= 1 && nextQueuedEvent != null && eventImage.sprite != null)
        {
            /*
            Debug.Log("Checking event trigger condition...");
            Debug.Log("Current time: " + GlobalTimer.Instance.timeElapsed);
            Debug.Log("Last event trigger time: " + lastEventTriggerTime);
            Debug.Log("Cooldown required: " + eventTriggerCooldown);
            Debug.Log("Time since last trigger: " + (GlobalTimer.Instance.timeElapsed - lastEventTriggerTime));
            */

            //if (GlobalTimer.Instance.timeElapsed >= lastEventTriggerTime + eventCooldown)
            //{
            TriggerEvent();
            //}
        }
        

    }

    // adds events to event list
    void InitializeEvents()
    {
        events.Add(new GameEvent(
            "Cold Spell",
            "A sudden and fierce cold spell descends upon the region, plummeting temperatures and bringing blizzard-like conditions. The biting chill can quickly kill the wasps and send their prey into hiding.  Although it doesn't last long, prepare to brace against the elements or risk succumbing to the icy grip of nature's wrath.\nEfficiency ratings for all wasps have temporarily decreased.",
            1.5f,
            7f,
            coldIcon,
            () =>
            {
                ColdEffect(false);
            },
            () =>
            {
                ColdEffect(true);
            },
            new List<int> {7, 8, 9}
        ));

        events.Add(new GameEvent(
            "Heat Wave",
            "An unexpected heat wave sweeps through, raising temperatures to dangerous highs. The intense heat stifles the air and dries out the landscape, putting wasp colonies at risk. Though brief, the extreme conditions may overwhelm the wasps, jeopardizing their survival as the heat shows no mercy.\nEfficiency ratings for all wasps have temporarily decreased.",
            1.5f,
            7f,
            heatIcon,
            () =>
            {
                HeatEffect(false);
            },
            () =>
            {
                HeatEffect(true);
            },
            new List<int> {1, 2, 3, 4, 5, 6}
        ));

        events.Add(new GameEvent(
            "Flooding",
            "Heavy rains surge through the region, causing rivers to swell and flood the surrounding terrain. Low-lying areas are submerged, threatening the wasps and submerging vital food sources. The relentless water washes away shelter and disrupts the fragile ecosystem. If not properly managed, rising waters could devastate the current wasp population, sweeping away progress.\nWasp death rate has increased temporarily. Efficiency ratings have slightly decreased temporarily.",
            1.0f,
            10f,
            floodIcon,
            () =>
            {
                FloodEffect(false);
            },
            () =>
            {
                FloodEffect(true);
            },
            new List<int> {4, 5, 6, 7, 8}
        ));
    }

    // Applies a debuff to all efficiency ratings. value is not required for events. severity is not required for non-events.
    // Other uses are not in effect yet.
    // Saves original ratings in originalEfficiencies[]
    public void EfficiencyDebuff(float value, string severity, string type)
    {
        // Save current efficiencies if not already saved
        foreach (Variant v in variantManager.variants)
        {
            if (type == "cold")
            {
                if (v.traits["Cold2"] == true)
                {
                    if (severity == "Mild") value = 0.1f;
                    if (severity == "Moderate") value = 0.2f;
                    if (severity == "Extreme") value = 0.3f;
                }
                else if (v.traits["Cold1"] == true)
                {
                    if (severity == "Mild") value = 0.2f;
                    if (severity == "Moderate") value = 0.4f;
                    if (severity == "Extreme") value = 0.6f;
                }
                else
                {
                    if (severity == "Mild") value = 0.3f;
                    if (severity == "Moderate") value = 0.6f;
                    if (severity == "Extreme") value = 0.9f;
                }
            }
            else if (type == "heat")
            {
                if (v.traits["Heat2"] == true)
                {
                    if (severity == "Mild") value = 0.1f;
                    if (severity == "Moderate") value = 0.2f;
                    if (severity == "Extreme") value = 0.3f;
                }
                else if (v.traits["Heat1"] == true)
                {
                    if (severity == "Mild") value = 0.15f;
                    if (severity == "Moderate") value = 0.3f;
                    if (severity == "Extreme") value = 0.45f;
                }
                else
                {
                    if (severity == "Mild") value = 0.22f;
                    if (severity == "Moderate") value = 0.44f;
                    if (severity == "Extreme") value = 0.66f;
                }
            }
            else if (type == "flood")
            {
                if (v.traits["HydroWings"] == true)
                {
                    if (severity == "Mild") value = 0.05f;
                    if (severity == "Moderate") value = 0.1f;
                    if (severity == "Extreme") value = 0.15f;
                }
                else
                {
                    if (severity == "Mild") value = 0.1f;
                    if (severity == "Moderate") value = 0.2f;
                    if (severity == "Extreme") value = 0.3f;
                }
            }

            if (!originalEfficiencies.ContainsKey(v))
            {
                originalEfficiencies[v] = (v.aphidEff, v.beetleEff, v.caterpillarEff);
            }

            // Apply debuff
            v.aphidEff = Mathf.Max(originalEfficiencies[v].aphidEff * (1 - value), 0);
            v.beetleEff = Mathf.Max(originalEfficiencies[v].beetleEff * (1 - value), 0);
            v.caterpillarEff = Mathf.Max(originalEfficiencies[v].caterpillarEff * (1 - value), 0);
        }

        Debug.Log("Debuffed by: " + (1 - value));
    }

    void EfficiencyBuff()
    {
        // Reset efficiency mults to their saved original values
        foreach (Variant v in variantManager.variants)
        {
            if (originalEfficiencies.ContainsKey(v))
            {
                var original = originalEfficiencies[v];

                v.aphidEff = original.aphidEff;
                v.beetleEff = original.beetleEff;
                v.caterpillarEff = original.caterpillarEff;
            }
        }

        Debug.Log("Buffed by: " + (1 + debuffValue));

        // Clear the temporary storage after the reset
        originalEfficiencies.Clear();
    }


    public string ColdEffect(bool reset)
    {
        if (reset)
        {
            EfficiencyBuff();
            Debug.Log("Reset cold spell");
            player.Stop();
            screenEffectWrapper.SetActive(false);
            eventType = "None";
            return "None";
        }

        severity = "Mild"; // Default to mild
        eventType = "cold";
        videoViewer.color = new Color(1, 1, 1, 0.4f);

        if (GameManager.instance.currentMonth >= 7 && GameManager.instance.currentMonth <= 8)
        {
            severity = "Mild";
            EfficiencyDebuff(0.3f, severity, eventType);
            Debug.Log("Mild cold spell");
            videoViewer.color *= new Color(1, 1, 1, 0.4f);
        }
        else if (GameManager.instance.currentMonth > 8 && GameManager.instance.currentMonth < 10)
        {
            float randomValue = Random.Range(0f, 1f);
            if (randomValue <= 0.7f)
            {
                severity = "Moderate";
                EfficiencyDebuff(0.6f, severity, eventType);
                Debug.Log("Moderate cold spell");
                
                videoViewer.color *= new Color(1, 1, 1, 0.7f);
            }
            else
            {
                severity = "Extreme";
                EfficiencyDebuff(0.9f, severity, eventType);
                Debug.Log("Extreme cold spell");
                videoViewer.color *= new Color(1, 1, 1, 0.9f);
            }
        }
        else if (GameManager.instance.currentMonth >= 10)
        {
            severity = "Moderate";
            EfficiencyDebuff(0.6f, severity, eventType);
            Debug.Log("Moderate final cold spell");
            videoViewer.color *= new Color(1, 1, 1, 0.7f);
        }
        
        player.isLooping = true;
        player.clip = coldEvent;
        player.targetTexture = coldTexture;
        videoViewer.texture = coldTexture;
        return severity;
    }

    public string HeatEffect(bool reset)
    {
        if (reset)
        {
            EfficiencyBuff();
            Debug.Log("Reset heat wave");
            player.Stop();
            screenEffectWrapper.SetActive(false);
            eventType = "None";
            return "None";
        }

        severity = "Mild";
        eventType = "heat";
        videoViewer.color = new Color(1, 1, 1, 0.4f);

        if (GameManager.instance.currentMonth >= 0 && GameManager.instance.currentMonth <= 4)
        {
            severity = "Mild";
            EfficiencyDebuff(0.3f, severity, eventType);
            Debug.Log("Mild heat wave");
            videoViewer.color *= new Color(1, 1, 1, 0.4f);
        }
        else if (GameManager.instance.currentMonth >= 4 && GameManager.instance.currentMonth <= 7)
        {
            severity = "Extreme";
            EfficiencyDebuff(0.9f, severity, eventType);
            Debug.Log("Extreme heat wave");
            videoViewer.color *= new Color(1, 1, 1, 0.9f);
        }
        else if (GameManager.instance.currentMonth >= 7 && GameManager.instance.currentMonth <= 8)
        {
            severity = "Moderate";
            EfficiencyDebuff(0.6f, severity, eventType);
            Debug.Log("Moderate heat wave");
            videoViewer.color *= new Color(1, 1, 1, 0.7f);
        }

        player.isLooping = true;
        player.clip = heatEvent;
        player.targetTexture = heatTexture;
        videoViewer.texture = heatTexture;
        return severity;
    }

    public string FloodEffect(bool reset)
    {
        if (reset)
        {
            EfficiencyBuff();
            Debug.Log("Reset flooding");
            player.Stop();
            screenEffectWrapper.SetActive(false);
            eventType = "None";
            return "None";
        }

        severity = "Mild";
        eventType = "flood";
        videoViewer.color = new Color(1, 1, 1, 0.4f);

        if (GameManager.instance.currentMonth >= 0 && GameManager.instance.currentMonth < 3)
        {
            severity = "Mild";
            EfficiencyDebuff(0.1f, severity, eventType);
            GameManager.instance.floodingSeverity = 1f;
            Debug.Log("Mild flooding");
            videoViewer.color *= new Color(1, 1, 1, 0.4f);
        }
        else if (GameManager.instance.currentMonth < 6)
        {
            severity = "Moderate";
            EfficiencyDebuff(0.2f, severity, eventType);
            GameManager.instance.floodingSeverity = 2f;
            Debug.Log("Moderate flooding");
            videoViewer.color *= new Color(1, 1, 1, 0.7f);
        }
        else
        {
            severity = "Extreme";
            EfficiencyDebuff(0.3f, severity, eventType);
            GameManager.instance.floodingSeverity = 3f;
            Debug.Log("Major flooding");
            videoViewer.color *= new Color(1, 1, 1, 0.9f);
        }

        player.isLooping = true;
        player.clip = floodEvent;
        player.targetTexture = floodTexture;
        videoViewer.texture = floodTexture;
        return severity;
    }


    // Updates the event pop-up text to include severity
    private void UpdateEventPopupSeverity(string severity)
    {
        eventTitleTextMesh.text = $"{nextQueuedEvent.Name} ({severity})";
    }


    public void QueueRandomEvent()
    {
        if (nextQueuedEvent != null) return;

        List<GameEvent> validEvents = events.Where(e => e.IsValidForMonth(GameManager.instance.currentMonth)).ToList();

        if (validEvents.Count > 0)
        {
            nextQueuedEvent = WeightedRandomSelection(validEvents);
            iconNeedsClearing = false;
            Debug.Log("Random event queued: " + nextQueuedEvent.Name + " at time: " + GlobalTimer.Instance.timeElapsed);
        }
    }


    public void TriggerEvent()
    {
        if (GameManager.instance.isEventTriggered) return; //|| GlobalTimer.Instance.timeElapsed - lastEventTriggerTime < eventCooldown) return;

        switch (nextQueuedEvent.Name)
        {
            case "Cold Spell":
                severity = ColdEffect(false);
                break;
            case "Heat Wave":
                severity = HeatEffect(false);
                break;
            case "Flooding":
                severity = FloodEffect(false);
                break;
        }

        eventPopup.SetActive(true);
        eventTextMesh.text = nextQueuedEvent.Description;

        // Display severity in the title
        eventTitleTextMesh.text = nextQueuedEvent.Name + $" ({severity})";

        GlobalTimer.Instance.isPaused = true;
        GameManager.instance.isEventTriggered = true;

        screenEffectWrapper.SetActive(true);
        player.Play();

        lastEventTriggerTime = GlobalTimer.Instance.timeElapsed;
    }

    // wrapper to get around weird bug
    public void StartEndEventCoroutine()
    {
        StartCoroutine(EndEventAfterDuration(GameManager.instance.currentEvent.Duration, GameManager.instance.currentEvent));
    }

    private IEnumerator EndEventAfterDuration(float duration, GameEvent gameEvent)
    {
        float startTime = GlobalTimer.Instance.timeElapsed;
        float endTime = startTime + duration;

        while (GlobalTimer.Instance.timeElapsed < endTime)
        {
            yield return null;
        }

        if (GameManager.instance.currentMonth < 10 || GameManager.instance.currentDay < 14)// Do not end final cold spell
        {
            // Stop event effect
            gameEvent.EndEvent?.Invoke();

            // Reset current event
            GameManager.instance.currentEvent = null;

            // Ensure floodingSeverity returns to 0
            GameManager.instance.floodingSeverity = 0f;
        }
    }

    public void endEvent()
    {
        if (GameManager.instance.currentEvent != null)
        {
            // Stop event effect
            GameManager.instance.currentEvent.EndEvent?.Invoke();

            // Reset current event
            GameManager.instance.currentEvent = null;

            // Ensure floodingSeverity returns to 0
            GameManager.instance.floodingSeverity = 0f;
        }

        // Reset events

        events.Clear();

        // Restart Events system

        InitializeEvents();
        // start out with no current event
        eventImage.sprite = null;
        eventImage.enabled = false;

        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();
        nextEventTime = eventCooldown;

    }

    // looks at all events and their weights and picks one based off of the combined weights
    private GameEvent WeightedRandomSelection(List<GameEvent> validEvents)
    {
        float totalWeight = validEvents.Sum(e => e.ProbabilityWeight);
        float randomPoint = Random.Range(0, totalWeight);
        float cumulativeWeight = 0f;

        foreach (var gameEvent in validEvents)
        {
            cumulativeWeight += gameEvent.ProbabilityWeight;
            if (randomPoint <= cumulativeWeight)
                return gameEvent;
        }
        return null;
    }
}
