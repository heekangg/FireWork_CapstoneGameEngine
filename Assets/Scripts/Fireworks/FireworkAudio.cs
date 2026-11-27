using System.Collections.Generic;
using UnityEngine;

// 로켓 파티클 시스템에 붙어서 폭발음과 후속음(크래클)을 내요.
// 파티클의 수명이 끝나는 순간(= Sub Emitter Death로 터지는 순간)을 폭발로 판단하고,
// 카메라와의 거리 / 음속만큼 늦게 재생해서 빛이 먼저 보이고 소리가 나중에 들리게 해요.
[RequireComponent(typeof(ParticleSystem))]
public class FireworkAudio : MonoBehaviour
{
	[Header("폭발음")]
	[SerializeField] string[] _burstClips = { "FireworksExp1", "FireworksExp2", "FireworksExp3" };
	[SerializeField, Range(0f, 1f)] float _burstVolume = 1f;

	[Header("후속음 (크래클)")]
	[SerializeField] string _afterClip = "";
	[SerializeField] float _afterDelay = 1.25f;
	[SerializeField, Range(0f, 1f)] float _afterVolume = 0.6f;

	[Header("공통")]
	[SerializeField] float _pitchMin = 0.85f;
	[SerializeField] float _pitchMax = 1.15f;
	[SerializeField] bool _delayBySoundSpeed = true;

	const float SOUND_SPEED = 343f;
	const int MAX_TRACKED = 512;

	ParticleSystem _ps;
	ParticleSystem.Particle[] _buffer;
	readonly HashSet<uint> _bursted = new();

	void Awake()
	{
		_ps = GetComponent<ParticleSystem>();
		_buffer = new ParticleSystem.Particle[_ps.main.maxParticles];
	}

	void LateUpdate()
	{
		int count = _ps.GetParticles(_buffer);
		float dt = Time.deltaTime;

		for (int i = 0; i < count; i++)
		{
			ParticleSystem.Particle p = _buffer[i];
			// 다음 프레임 안에 수명이 끝나는 파티클 = 곧 터질 로켓
			if (p.remainingLifetime > dt || !_bursted.Add(p.randomSeed)) continue;

			if (_burstClips.Length > 0)
				Play(_burstClips[Random.Range(0, _burstClips.Length)], p.position, _burstVolume, 0f);
			if (!string.IsNullOrEmpty(_afterClip))
				Play(_afterClip, p.position, _afterVolume, _afterDelay);
		}

		if (_bursted.Count > MAX_TRACKED) _bursted.Clear();
	}

	void Play(string clip, Vector3 pos, float volume, float extraDelay)
	{
		if (volume <= 0f) return;

		float delay = extraDelay;
		if (_delayBySoundSpeed && Camera.main != null)
			delay += Vector3.Distance(Camera.main.transform.position, pos) / SOUND_SPEED;

		AudioManager.Singleton.PlaySFX3D(clip, pos, delay, Random.Range(_pitchMin, _pitchMax), volume);
	}
}
