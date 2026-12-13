using UnityEngine;

public class Mazo : MonoBehaviour
{
	public float Speed { get; private set; }

	[SerializeField] Transform head;   // arrastra aquí la cabeza del mazo
	Vector3 lastPos;

	void Start() => lastPos = head.position;

	void FixedUpdate()
	{
		Speed = (head.position - lastPos).magnitude / Time.fixedDeltaTime;
		lastPos = head.position;
	}
}
