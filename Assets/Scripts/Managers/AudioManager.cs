using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 효과음 재생 담당. AudioSource 채널 여러 개를 돌려 쓰면서 3D 위치에서 재생해요.
// 클립은 Resources/Audios/SFXs/ 에서 이름으로 불러오고, 한 번 불러온 클립은 캐시해요.
public class AudioManager : SingletonMono<AudioManager>
{
	const int MAX_COUNT_SFX = 32;
	const string SFX_PATH = "Audios/SFXs/";

	List<AudioSource> _sfxAudioSources;
	readonly Dictionary<string, AudioClip> _clipCache = new();

	protected override void Awake()
	{
		base.Awake();
		ReadyAudio();
	}

	void ReadyAudio()
	{
		_sfxAudioSources = new List<AudioSource>(MAX_COUNT_SFX);
		for (int i = 0; i < MAX_COUNT_SFX; i++)
		{
			GameObject go = new GameObject("SfxChannel");
			go.transform.SetParent(transform, false);

			AudioSource source = go.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.loop = false;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = 1f;
			source.maxDistance = 400f;
			_sfxAudioSources.Add(source);
		}
	}

	AudioClip LoadClip(string clipName)
	{
		string key = SFX_PATH + clipName;
		if (_clipCache.TryGetValue(key, out AudioClip cached))
			return cached;

		AudioClip clip = Resources.Load<AudioClip>(key);
		if (clip == null)
		{
			Debug.LogWarning($"AudioManager: clip not found at Resources/{key}");
			return null;
		}

		_clipCache[key] = clip;
		return clip;
	}

	AudioSource GetReadySfxSource()
	{
		foreach (AudioSource source in _sfxAudioSources)
			if (!source.isPlaying) return source;
		return null;
	}

	public void PlaySFX3D(string clipName, Vector3 position, float delay = 0f, float pitch = 1f, float volume = 1f)
	{
		AudioClip clip = LoadClip(clipName);
		if (clip == null) return;
		StartCoroutine(CoPlaySFX(clip, delay, position, pitch, volume));
	}

	IEnumerator CoPlaySFX(AudioClip clip, float delay, Vector3 position, float pitch, float volume)
	{
		if (delay > 0f) yield return new WaitForSeconds(delay);

		AudioSource source = GetReadySfxSource();
		if (source == null) yield break; // 채널이 모두 사용 중이면 이번 소리는 생략

		source.clip = clip;
		source.volume = volume;
		source.pitch = pitch;
		source.spatialBlend = 1f;
		source.transform.position = position;
		source.Play();
	}
}
