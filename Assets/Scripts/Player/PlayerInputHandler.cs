using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    public int playerId = 0;         // 0 or 1
    public KeyCode interactKey = KeyCode.A;  // assign A/L or similar
    public SyncManager syncManager;

    // small debounce so repeated keydowns don't spam
    private float lastPress = -1f;
    public float debounce = 0.08f;

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            if (Time.time - lastPress < debounce) return;
            lastPress = Time.time;

            if (syncManager != null)
            {
                syncManager.RegisterPress(playerId);
            }
        }
    }
}
