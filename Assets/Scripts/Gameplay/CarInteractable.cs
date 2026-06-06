using UnityEngine;

public class CarInteractable : MonoBehaviour
{
    public Transform mountPoint;
    public bool isOccupied = false;

    public void OnPlayersSyncFail(GameObject playerA, GameObject playerB)
    {
        Debug.Log($"{name}: Players failed to sync near this car.");
    }

    public bool TryMount(out Transform mount)
    {
        mount = null;
        if (isOccupied) return false;

        
        if (mountPoint != null)
        {
            mount = mountPoint;
            isOccupied = true;
            return true;
        } 
        else
        {
            return false;
        }
    }

    public void Dismount()
    {
        isOccupied = false;
    }
}
