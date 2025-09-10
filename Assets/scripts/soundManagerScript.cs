using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundManagerScript : MonoBehaviour
{

    private static soundManagerScript instance = null;
    public static soundManagerScript Instance
    {
        get { return instance; }
    }
    void Awake()
    {
        PlayerPrefs.SetInt("endScene", 0);

        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);


        //if (PlayerPrefs.GetInt("endScene") == 0)
        //{
        //   // print("play sound menu");
        //    GetComponent<AudioSource>().Play();
        //}
        //else if (PlayerPrefs.GetInt("endScene") == 1)
        //{
        //   // print("pause sound menu");
        //    GetComponent<AudioSource>().Stop();
        //}

    }

    public void stopSound()
    {
        GetComponent<AudioSource>().Stop();
    }
}