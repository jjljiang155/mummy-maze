using System.Collections;
using System.Collections.Generic;
using Unity.Content;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private GameInput gameInput;

    [SerializeField] private float speed;
    [SerializeField] private float rotationRate;


    Vector3 moveDir = Vector3.zero;

    private bool isMoving;
    [SerializeField] private bool canMove = false;

    [SerializeField] private float playerRadius = 1.5f;
    [SerializeField] private float playerHeight = 2f;

    // Update is called once per frame

    private void Awake()
    {

    }

    void Update()
    {
        HandleMovement();
    }

    private float moveDistance;
    private Vector3 moveDirX, moveDirZ;

    private void HandleMovement()
    {
        moveDir = gameInput.GetMovementVectorNomarlized();

        transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotationRate);

        moveDistance = speed * Time.deltaTime;

        canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerRadius, playerRadius, moveDir, moveDistance);

        if (!canMove)   //check move to direction input
        {
            //if cant move to direction input
            //check to follow X axis
            moveDirX = new Vector3(moveDir.x, 0, 0);
            canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerRadius, playerRadius, moveDirX, moveDistance);

            if (canMove) //if can move follow X axis -> move only X
            {
                moveDir = moveDirX;
            }
            else //check to follow Z axis
            {
                moveDirZ = new Vector3(0, 0, moveDir.z);
                canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerRadius, playerRadius, moveDirZ, moveDistance);

                if (canMove) //if can move follow Z axis -> move only Z
                {
                    moveDir = moveDirZ;
                }
                else
                {

                }
            }
        }

        if (canMove)
        {
            transform.position += moveDir * moveDistance;
        }


        isMoving = moveDir != Vector3.zero;

        
    }

    public bool IsMoving()
    {
        return isMoving;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 0, 1, 0.5f);
        Gizmos.DrawSphere(transform.position, playerRadius);

    }
#endif
}
