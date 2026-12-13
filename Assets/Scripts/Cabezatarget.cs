using UnityEngine;

public class Cabezatarget : MonoBehaviour
{
	[SerializeField] Color idleColor = Color.white;
	[SerializeField] Color hitColor = Color.red;
	[SerializeField] float minHitSpeed = 1.0f;   // m/s mínimos para contar como golpe
	[SerializeField] float resetTime = 0.4f;

	Renderer rend;

	void Awake()
	{
		rend = GetComponent<Renderer>();
		rend.material.color = idleColor;
	}

	void OnTriggerEnter(Collider other)
	{
		var mazo = other.GetComponentInParent<Mazo>();
		if (mazo == null) return;

		if (mazo.Speed >= minHitSpeed)
		{
			rend.material.color = hitColor;
			CancelInvoke(nameof(ResetColor));
			Invoke(nameof(ResetColor), resetTime);
		}
	}

	void ResetColor() => rend.material.color = idleColor;
}
