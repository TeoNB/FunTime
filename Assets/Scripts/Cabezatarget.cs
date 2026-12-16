using System;
using System.Collections;
using UnityEngine;

public class Cabezatarget : MonoBehaviour
{
	[SerializeField] Transform bear;
	[SerializeField] Transform upPoint;
	[SerializeField] float riseTime = 0.15f;
	[SerializeField] float minHitSpeed = 1.0f;
	[SerializeField] AudioSource audioSource;
	[SerializeField] AudioClip popSound, hitSound;

	[SerializeField] Color idleColor = Color.white;
	[SerializeField] Color hitColor = Color.red;
	Renderer rend;
	public bool IsUp { get; private set; }
	public bool IsFree => !busy;
	public event Action<Cabezatarget> Hit;
	public event Action<Cabezatarget> Missed;

	Vector3 hiddenPos, upPos;
	Coroutine routine;
	bool busy;

	void Awake()
	{
		hiddenPos = bear.localPosition;
		upPos = upPoint.localPosition;

		rend = GetComponent<Renderer>();
		rend.material.color = idleColor;
	}

	public void Pop(float upTime)
	{
		if (busy) return;
		routine = StartCoroutine(PopRoutine(upTime));
	}

	IEnumerator PopRoutine(float upTime)
	{
		busy = true;
		IsUp = true;
		if (audioSource && popSound) audioSource.PlayOneShot(popSound);

		yield return MoveBear(hiddenPos, upPos, riseTime);
		yield return new WaitForSeconds(upTime);

		// No lo golpearon a tiempo
		IsUp = false;
		Missed?.Invoke(this);
		yield return MoveBear(upPos, hiddenPos, riseTime);
		busy = false;
	}

	IEnumerator MoveBear(Vector3 from, Vector3 to, float time)
	{
		for (float t = 0; t < 1f; t += Time.deltaTime / time)
		{
			bear.localPosition = Vector3.Lerp(from, to, t);
			yield return null;
		}
		bear.localPosition = to;
	}

	void OnTriggerEnter(Collider other)
	{
		if (!IsUp) return;

		var mazo = other.GetComponentInParent<Mazo>();
		if (mazo == null || mazo.Speed < minHitSpeed) 
		{ rend.material.color = hitColor; return; }
		;

		IsUp = false;
		if (routine != null) StopCoroutine(routine);
		if (audioSource && hitSound) audioSource.PlayOneShot(hitSound);
		Hit?.Invoke(this);
		routine = StartCoroutine(HitRoutine());
	}

	IEnumerator HitRoutine()
	{
		Debug.Log("¡Golpeaste la cabeza!");
		yield return MoveBear(bear.localPosition, hiddenPos, riseTime * 0.5f);
		busy = false;
	}
}
