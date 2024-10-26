using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObject_SO kitchenObject_SO;

    [SerializeField] private ClearCounter clearCounter;

    public KitchenObject_SO GetKitchenObjectSO()
    {
        return kitchenObject_SO;   
    }

    public GameObject InitKitchenObject(Transform initPos)
    {
        return Instantiate(kitchenObject_SO.KitchenObject_Prefab.gameObject, initPos);
    }

    public void SetClearCounter(ClearCounter _clearCounter)
    {
        this.clearCounter = _clearCounter;
        transform.parent = _clearCounter.GetKitchenObjectFollowTransform();
        transform.localPosition = Vector3.zero;
    }

    public ClearCounter GetClearCounter()
    {
        return this.clearCounter;
    }
}
