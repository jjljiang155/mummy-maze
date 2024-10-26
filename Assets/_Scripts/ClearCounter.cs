using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : MonoBehaviour
{

    [SerializeField] private KitchenObject kitchenObjectPrefab;
    [SerializeField] private Transform counterTopPoint;

    [SerializeField] private List<KitchenObject> kitchenObjectsList;
    [SerializeField] private string KO_name = "";

    private KitchenObject kitchenObjectSpawn = null;

    bool initDone = false;

    private void Start()
    {
        GetKitchenObjectByName(KO_name);
    }

    bool test = true;
    [SerializeField] private ClearCounter secondClearCounter;
    public void Update()
    {
        if (test && Input.GetKey(KeyCode.T))
        {
            kitchenObjectPrefab.SetClearCounter(secondClearCounter);
            Debug.Log(kitchenObjectSpawn.GetClearCounter());
        }
    }

    private void GetKitchenObjectByName(string name)
    {
        if (name == "" || kitchenObjectPrefab != null)
        {
            Debug.Log("Nothing!");
            return;
        }
        foreach (var KO_Obj in kitchenObjectsList)
        {
            if (name == KO_Obj.GetKitchenObjectSO().KitchenObject_Name)
            {
                kitchenObjectPrefab = KO_Obj;
                Debug.LogError("");
                return;
            }
        }
        Debug.Log("Nothing");
    }

    public void Interact()
    {
        if (initDone)
        {
            if (kitchenObjectSpawn != null)
            {
                kitchenObjectSpawn.gameObject.SetActive(false);
                initDone = false;
            }
        }
        else
        {
            if (kitchenObjectSpawn == null)
            {
                kitchenObjectSpawn = kitchenObjectPrefab.InitKitchenObject(counterTopPoint).GetComponent<KitchenObject>();
                kitchenObjectSpawn.SetClearCounter(this);
            }

            kitchenObjectSpawn.gameObject.SetActive(true);
            initDone = true;
        }
    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }
}


