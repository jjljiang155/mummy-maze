using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float rotationRate;

    Rigidbody rb;

    Vector3 moveDir = Vector3.zero;

    private bool isMoving;

    [SerializeField] private GameInput gameInput;

    // Update is called once per frame
    void Update()
    {

        moveDir = gameInput.GetMovementVectorNomarlized();

        //rb.velocity = moveDir.normalized * speed;
        transform.position += moveDir * speed * Time.deltaTime;
        transform.forward = Vector3.Lerp(transform.forward, moveDir, Time.deltaTime * rotationRate);

    }



    public bool IsMoving()
    {
        return isMoving = moveDir != Vector3.zero;
    }
}
