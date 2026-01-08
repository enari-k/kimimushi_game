using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class campusbreak : MonoBehaviour
{
    public GameObject break1;

    public GameObject break2;

    public GameObject break3;

    public GameObject break4;


    // Start is called before the first frame update
    void Start()
    {
        if (GameManager.instance.progress.demonGauge >= 32)
        {
            break4.SetActive(true);
        }
        else if (GameManager.instance.progress.demonGauge >= 24)
        {
            break3.SetActive(true);
        }
        else if (GameManager.instance.progress.demonGauge >= 16)
        {
            break2.SetActive(true);
        }
        else if (GameManager.instance.progress.demonGauge >= 8)
        {
            break1.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
