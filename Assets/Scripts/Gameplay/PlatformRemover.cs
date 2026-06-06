using UnityEngine;

public class PlatformRemover : MonoBehaviour
{
    public void RemovePlatform()
    {
        this.gameObject.SetActive(false);
    }
}
