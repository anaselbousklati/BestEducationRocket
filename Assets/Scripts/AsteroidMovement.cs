using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    public float speed = 3f;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        if (transform.position.y < Camera.main.transform.position.y - 12f)
        {
            Destroy(gameObject);
        }
    }
}
