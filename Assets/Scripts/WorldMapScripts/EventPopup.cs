using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EventPopup : MonoBehaviour
{
    // variables
    public Button closeButton;
    public GameObject eventPopup;
    public GameObject currentEventWrapper;
    public EventsManager EventsManager;
    public GameObject screenEffectWrapper;

    private void Start()
    {
        closeButton.onClick.AddListener(ClosePopup);
        EventsManager = GameObject.Find("EventsManager").GetComponent<EventsManager>();
    }

    public void ClosePopup()
    {
        GlobalTimer.Instance.isPaused = false;

        GameManager.instance.currentEvent = EventsManager.nextQueuedEvent;
        EventsManager.nextQueuedEvent = null;
        EventsManager.iconNeedsClearing = true;

        // trigger the event
        GameManager.instance.currentEvent?.Trigger();

        GameManager.instance.isEventTriggered = false;

        //currentEventWrapper.SetActive(true);

        EventsManager.StartEndEventCoroutine();

        //screenEffectWrapper.SetActive(true);

        eventPopup.SetActive(false);
    }
}
