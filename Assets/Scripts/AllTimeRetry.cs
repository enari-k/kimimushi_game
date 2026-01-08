using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AllTimeRetry : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameManager instance;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.R) && Input.GetKey(KeyCode.E)&&Input.GetKey(KeyCode.T))
        {
            Debug.Log("hatudou");
            GameManager.instance.ReturnToTitle();
        }
    }
}
