using UnityEngine;

public class BallCapacity : MonoBehaviour
{
    [SerializeField] float sizeStart = 6f;

    public float sizeCurrent { get; private set; }

    void Awake()
    {
        transform.localScale = Vector3.one * sizeStart;
        
        sizeCurrent = sizeStart;
    }

    public void ChangeSize(float size)
    {
        sizeCurrent = size;
        transform.localScale = Vector3.one * size;
    }
    
}
