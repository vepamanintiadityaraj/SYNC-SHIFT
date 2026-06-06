using UnityEngine;

public class CarMover : MonoBehaviour
{
    public float speed;
    public float despawnZ = -20f;

    void Update()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        if (transform.position.z <= despawnZ)
        {
            Destroy(gameObject);
        }
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
}