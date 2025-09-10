using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Analytics;

public class FirebaseEventLog : MonoBehaviour
{
    public int check;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Tag :: " + other.gameObject.tag);
        if(other.gameObject.tag == "Player")
        {
            if(check == 1)
            {
                //Firebase.Analytics.FirebaseAnalytics.SetUserProperty("Percentage", "One");
                AnalyticsProgress(0.1f);
            }
            /*
            else if (check == 2)
            {
                //Firebase.Analytics.FirebaseAnalytics.SetUserProperty("Percentage", "Two");
                AnalyticsProgress(0.2f);
            }
            */
        }
    }

    public void AnalyticsProgress(float val)
    {
        // Log an event with a float.
        Debug.Log("Logging a progress event.");
        Firebase.Analytics.FirebaseAnalytics.LogEvent("custom_progress_event", "percent", val);

        //FirebaseAnalytics.LogEvent("progress", "percent", val);
    }
}
