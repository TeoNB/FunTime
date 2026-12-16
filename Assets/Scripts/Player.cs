using UnityEngine;

public class Player : MonoBehaviour
{
    public bool isMoving { get { return (transform.position - lastFramePos).magnitude > 0; } }

    private Vector3 lastFramePos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastFramePos = transform.position;
    }

    void LateUpdate()
    {
        lastFramePos = transform.position;
    }
}
