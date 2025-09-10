using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerPosition : MonoBehaviour
{
    private gameMaster gm;
    public GameObject shadow;
    // Start is called before the first frame update
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GM").GetComponent<gameMaster>();
        transform.position = gm.lastCheckPointPos;
        shadow.transform.position = new Vector3(gm.lastCheckPointPos.x, shadow.transform.position.y, shadow.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
