using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spikesVisible : MonoBehaviour
{
    public GameObject spikes1;
    public GameObject spikes2;
    public GameObject player;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(player.transform.position.x >= spikes1.transform.position.x + 1)
        {
            spikes1.SetActive(true);
            spikes2.SetActive(true);
        } else
        {
            spikes1.SetActive(false);
            spikes2.SetActive(false);
        }
    }
}
