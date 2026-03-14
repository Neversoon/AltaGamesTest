using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField] float speed = 8f;

    Vector3 direction;

    public void Init(Vector3 direction)
    {
        this.direction = direction.normalized;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
}