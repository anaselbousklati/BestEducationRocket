using UnityEngine;

public class CollectibleMovement : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        if (transform.position.y < Camera.main.transform.position.y - 12f)
        {
            Destroy(gameObject);
        }
    }
}
