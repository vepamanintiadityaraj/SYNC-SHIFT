using UnityEngine;
using System.Collections;

public class PlayerMount : MonoBehaviour
{
    //public CarInteractable startingCar;
    public float mountLerpDuration = 0.2f;

    public Transform currentMountTransform;
    public CarInteractable currentCar;

    private bool isMounted = false;
    private bool isDead = false;

    public IEnumerator MoveToMountAndAttach(Transform mountTransform, CarInteractable car)
    {
        if (isDead) yield break;

        // smooth lerp into position
        Vector3 startPos = transform.position;
        Vector3 targetPos = mountTransform.position;

        float t = 0f;
        while(t < mountLerpDuration)
        {
            t += Time.deltaTime;
            float f = Mathf.SmoothStep(0f, 1f, t / mountLerpDuration);
            transform.position = Vector3.Lerp(startPos, targetPos, f);
            yield return null;
        }

        // snapping and parenting
        transform.position = targetPos;
        transform.SetParent(mountTransform, true);

        currentMountTransform = mountTransform;
        currentCar.Dismount(); 
        currentCar = car;
        isMounted = true;
    }

    public void Unmount()
    {
        if (!isMounted) return;

        if (currentCar != null) currentCar.Dismount();

        transform.SetParent(null, true); // unparent
        currentMountTransform = null;
        currentCar = null;
        isMounted = false;
    }

    public void Die(string reason = "fall")
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("Player died due to: " + reason);
    }
}
