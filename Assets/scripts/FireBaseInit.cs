using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Analytics;
using Firebase.Auth;
using System.Diagnostics;

public class FireBaseInit : MonoBehaviour
{
    private void Awake()
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(continuationAction: task =>
        {
            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            UnityEngine.Debug.Log("Firebase initialized successfully!");

            // Log a test event
            FirebaseAnalytics.LogEvent("unity_start_event");
            UnityEngine.Debug.Log("Logged custom event: unity_start_event");
        });
    }




}
