using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class GameInput : MonoBehaviour
{

    private PlayerInputAction playerInputAction;
    private void Awake()
    {
        playerInputAction = new PlayerInputAction();
        playerInputAction.Player.Enable();
    }


    private Vector3 inputVect = Vector3.zero;
    public Vector3 GetMovementVectorNomarlized()
    {
        Vector2 input = playerInputAction.Player.Move.ReadValue<Vector2>();

        //inputVect.x = Input.GetAxis("Horizontal");
        //inputVect.z = Input.GetAxis("Vertical");


        inputVect = new Vector3(input.x, 0, input.y).normalized;

        return inputVect;
    }
}
