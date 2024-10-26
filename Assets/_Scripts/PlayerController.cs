using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    #region Singleton
    protected static PlayerController instance;

    public static PlayerController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<PlayerController>();
                if (instance == null)
                {
                    var obj = new GameObject();
                    instance = obj.AddComponent<PlayerController>();
                }
            }
            return instance;
        }
    }
    #endregion

    private PlayerMovement playerMovement;
    private PlayerInteraction playerInteracttion;

    public PlayerMovement _PlayerMovement => playerMovement;
    public PlayerInteraction _PlayerInteracttion => playerInteracttion;

    protected virtual void Awake()
    {
        if (!Application.isPlaying) return;
        instance = this as PlayerController;

        if(playerInteracttion ==null)
        {
            playerInteracttion = GetComponent<PlayerInteraction>();
        }
        if (playerMovement == null)
        {
            playerMovement = GetComponent<PlayerMovement>();
        }
    }

}
