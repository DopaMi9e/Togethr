using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class makeVisible : MonoBehaviour
{
    public GameObject slabs;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D col)
    {
        slabs.SetActive(true);
    }
}
