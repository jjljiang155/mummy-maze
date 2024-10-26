using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class GameInput : MonoBehaviour
{

    public event EventHandler OnInteractEvent;

    private PlayerInputAction playerInputAction;
    private void Awake()
    {
        playerInputAction = new PlayerInputAction();
        playerInputAction.Player.Enable();

        playerInputAction.Player.Interact.performed += Interact_performed;
    }

    private void Interact_performed(InputAction.CallbackContext context)
    {
        OnInteractEvent?.Invoke(this, EventArgs.Empty);
    }

    private Vector3 inputVect = Vector3.zero;
    public Vector3 GetMovementVectorNomarlized()
    {
        Vector2 input = playerInputAction.Player.Move.ReadValue<Vector2>();

        //inputVect.x = Input.GetAxis("Horizontal");
        //inputVect.z = Input.GetAxis("Vertical");


        inputVect = new Vector3(input.x, 0, input.y);
        inputVect.Normalize();
        return inputVect;
    }
}
