using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInteraction : MonoBehaviour
{
    public event EventHandler<OnSelectedCounterChangedEventArg> OnSelectedCounterChanged;

    public class OnSelectedCounterChangedEventArg: EventArgs
    {
        public ClearCounter selectedCounter;
    }


    [SerializeField] private GameInput gameInput;

    Vector3 moveDir = Vector3.zero;
    private Vector3 lastInteract;

    [SerializeField] private float interactDistance = 2f;

    [SerializeField] private ClearCounter clearCounter = null;
    [SerializeField] private ClearCounter selectedCounter = null;

    [SerializeField] private LayerMask counterLayerMask;

    private void Start()
    {
        gameInput.OnInteractEvent += GameInput_OnInteractEvent;
    }

    private void GameInput_OnInteractEvent(object sender, EventArgs e)
    {
        if (selectedCounter != null)
        {
            selectedCounter.Interact();
        }

    }

    private void Update()
    {

    }

    private void FixedUpdate()
    {
        HandleInteractive();
    }

    

    public void HandleInteractive()
    {
        moveDir = gameInput.GetMovementVectorNomarlized();
        if (moveDir != Vector3.zero)
        {
            lastInteract = moveDir;
        }


        if (Physics.Raycast(transform.position, lastInteract, out RaycastHit raycastHit, interactDistance, counterLayerMask))
        {
            if (raycastHit.transform.TryGetComponent<ClearCounter>(out clearCounter))
            {
                if (clearCounter != selectedCounter)
                {
                    SetSelectedCounter(clearCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }

    public void SetSelectedCounter(ClearCounter _clearCounter)
    {
        this.selectedCounter = _clearCounter;

        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArg
        {
            selectedCounter = _clearCounter
        });
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * interactDistance);

    }
#endif
}
