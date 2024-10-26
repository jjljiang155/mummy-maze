using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ActionPosition : MonoBehaviour
{

    GameObject playerIn = null;
    [SerializeField] private float timeOn = 0f;

    bool isCount = false;
    private void Update()
    {
        if (playerIn != null)
        {
            timeOn += Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerIn != null) return;
        if ( other.GameObject().tag == "Player")
        {
            timeOn = 0f;
            playerIn = other.GameObject();
            Debug.Log("Player on position");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (playerIn == null) return;
        if(other.GameObject().tag == "Player")
        {
            playerIn = null;
            Debug.Log("Player out position");
            Debug.Log("Time on position: " + timeOn);
        }
    }

}
