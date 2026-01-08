using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleCampusBreak : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject break1;

    public GameObject break2;

    public GameObject break3;

    public GameObject break4;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.progress.demonGauge >= 32)
        {
            break4.SetActive(true);
            break1.SetActive(false);
            break2.SetActive(false);
            break3.SetActive(false);
        }
        else if (GameManager.instance.progress.demonGauge >= 24)
        {
            break3.SetActive(true);
            break1.SetActive(false);
            break2.SetActive(false);
            break4.SetActive(false);
        }
        else if (GameManager.instance.progress.demonGauge >= 16)
        {
            break2.SetActive(true);
            break1.SetActive(false);
            break3.SetActive(false);
            break4.SetActive(false);
        }
        else if (GameManager.instance.progress.demonGauge >= 8)
        {
            break1.SetActive(true);
            break2.SetActive(false);
            break3.SetActive(false);
            break4.SetActive(false);
        }
    }
}
