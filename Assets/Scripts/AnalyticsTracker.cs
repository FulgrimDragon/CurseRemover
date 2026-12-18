using UnityEngine;
using Abertay.Analytics;
using System.Collections.Generic;


public class AnalyticsTracker : MonoBehaviour
{
    public void TrackEvent(string eventName, object eventData)
    {
        Dictionary<string, object> eventDataDict = new Dictionary<string, object>();
        eventDataDict.Add(eventName, eventData);
        AnalyticsManager.SendCustomEvent(eventName, eventDataDict);
    }
}
