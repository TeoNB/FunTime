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

	public bool IsUp { get; private set; }
	//public event Action<Hole> Hit;
	//public event Action<Hole> Missed;

	Vector3 hiddenPos, upPos;
	Coroutine routine;

	void Awake()
	{
		hiddenPos = bear.localPosition;
		upPos = transform.InverseTransformPoint(upPoint.position);
		bear.gameObject.SetActive(false);
	}

	public void Pop(float upTime)
	{
		if (IsUp) return;
		routine = StartCoroutine(PopRoutine(upTime));
	}

	IEnumerator PopRoutine(float upTime)
	{
		IsUp = true;
		bear.gameObject.SetActive(true);
		if (audioSource && popSound) audioSource.PlayOneShot(popSound);

		yield return MoveBear(hiddenPos, upPos, riseTime);
		yield return new WaitForSeconds(upTime);

		// Si llega aquí, no lo golpearon a tiempo
		IsUp = false;
		//Missed?.Invoke(this);
		yield return MoveBear(upPos, hiddenPos, riseTime);
		bear.gameObject.SetActive(false);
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
		if (mazo == null || mazo.Speed < minHitSpeed) return;

		IsUp = false;
		if (routine != null) StopCoroutine(routine);
		if (audioSource && hitSound) audioSource.PlayOneShot(hitSound);
		//Hit?.Invoke(this);
		routine = StartCoroutine(HitRoutine());
	}

	IEnumerator HitRoutine()
	{
		yield return MoveBear(bear.localPosition, hiddenPos, riseTime * 0.5f);
		bear.gameObject.SetActive(false);
	}
}
