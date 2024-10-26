using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedCounterVisual : MonoBehaviour
{
    [SerializeField] private ClearCounter clearCounter;

    [SerializeField] private GameObject defaultCounterObj, selectedCounterObj;

    private void Awake()
    {
        SetOnInteract(false);
        if(clearCounter == null)
        {
            clearCounter = this.GetComponent<ClearCounter>();
        }
    }

    private void Start()
    {
        PlayerController.Instance._PlayerInteracttion.OnSelectedCounterChanged += Player_OnSelectedCounterChanged;
    }

    private void Player_OnSelectedCounterChanged(object sender, PlayerInteraction.OnSelectedCounterChangedEventArg e)
    {
        if (clearCounter == e.selectedCounter)
        {
            SetOnInteract(true);
        }
        else
        {
            SetOnInteract(false);
        }
    }

    private void SetOnInteract(bool onInteract)
    {
        defaultCounterObj.SetActive(!onInteract);
        selectedCounterObj.SetActive(onInteract);
    }
}
