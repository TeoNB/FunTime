using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
	[SerializeField] Cabezatarget[] cabezas;
	[SerializeField] TMP_Text timeText;

	[SerializeField] float gameDuration = 60f;
	[SerializeField] float startInterval = 1.5f;   // tiempo entre apariciones
	[SerializeField] float minInterval = 0.5f;
	[SerializeField] float startUpTime = 1.5f;     // tiempo que se queda arriba
	[SerializeField] float minUpTime = 0.6f;

	void Start()
	{
		foreach (var c in cabezas)
			c.Missed += OnMissed;

		StartCoroutine(GameLoop());
	}

	void OnDestroy()
	{
		foreach (var c in cabezas)
			if (c != null) c.Missed -= OnMissed;
	}

	IEnumerator GameLoop()
	{
		float elapsed = 0f;
		UpdateUI(gameDuration);

		while (elapsed < gameDuration)
		{
			float progress = elapsed / gameDuration;
			float interval = Mathf.Lerp(startInterval, minInterval, progress);
			float upTime = Mathf.Lerp(startUpTime, minUpTime, progress);

			PopRandomHole(upTime);

			float wait = interval;
			while (wait > 0f && elapsed < gameDuration)
			{
				wait -= Time.deltaTime;
				elapsed += Time.deltaTime;
				UpdateUI(gameDuration - elapsed);
				yield return null;
			}
		}

		timeText.text = "¡FIN!";
	}

	void PopRandomHole(float upTime)
	{
		var free = System.Array.FindAll(cabezas, c => c.IsFree);
		if (free.Length == 0) return;
		free[Random.Range(0, free.Length)].Pop(upTime);
	}

	void OnMissed(Cabezatarget c) { /* aquí podrías restar vidas o puntos */ }

	void UpdateUI(float timeLeft)
	{
		timeText.text = $"{Mathf.CeilToInt(Mathf.Max(0f, timeLeft))}s";
	}
}
