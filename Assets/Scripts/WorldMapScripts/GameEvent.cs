using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEvent
{
    // variables
    public string Name { get; set; }
    public string Description { get; set; } 
    public float ProbabilityWeight { get; set; }
    public float Duration { get; set; }
    public Sprite Icon { get; set; }
    public Action Event { get; set; }
    public Action EndEvent { get; set; }

    public List<int> allowedMonths;

    public GameEvent(string name, string description, float probabilityWeight, float duration, Sprite icon, Action @event, Action endEvent, List<int> allowedMonths)
    {
        Name = name;
        Description = description;
        ProbabilityWeight = probabilityWeight;
        Duration = duration;
        Icon = icon;
        Event = @event;
        EndEvent = endEvent;
        this.allowedMonths = allowedMonths;
    }

    public bool IsValidForMonth(int currentMonth)
    {
        return allowedMonths.Contains(currentMonth);
    }

    public void Trigger()
    {
        Event?.Invoke();
    }
}
