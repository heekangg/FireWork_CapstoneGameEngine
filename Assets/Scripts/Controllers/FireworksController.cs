using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 불꽃놀이 쇼 전체를 진행하는 컨트롤러예요. (Phase = 시작 시간 + 불꽃 프리팹들)
// BGM의 실제 재생 위치를 기준으로 페이즈를 실행해서, 프레임이 끊겨도 음악과 불꽃이 어긋나지 않아요.
[RequireComponent(typeof(AudioSource))]
public class FireworksController : MonoBehaviour
{
	[Header("BGM")]
	[SerializeField] AudioClip _bgmClip;
	[SerializeField, Range(0f, 1f)] float _bgmVolume = 1f;
	[Tooltip("씬 시작 후 BGM 재생까지 기다리는 시간(초)")]
	[SerializeField] float _startDelay = 1f;
	[Tooltip("곡이 끝난 뒤 남은 불꽃이 사라질 때까지 기다리는 시간(초)")]
	[SerializeField] float _endTail = 6f;
	[Tooltip("쇼가 끝나면 플레이(빌드)를 종료")]
	[SerializeField] bool _quitOnEnd = false;
	[Tooltip("BGM이 없을 때 타이머로 진행할 쇼 길이(초)")]
	[SerializeField] float _showLengthWithoutBgm = 180f;

	[Header("연출 타임라인 (시작 시간 순으로 정렬돼요)")]
	[SerializeField] Phase[] _phases;

	[Header("디버그")]
	[Tooltip("이 시간(초)부터 곡과 연출을 시작해요. 특정 구간을 반복 확인할 때 사용")]
	[SerializeField] float _debugStartTime = 0f;
	[Tooltip("화면 왼쪽 위에 곡 진행 시간과 현재 페이즈를 표시")]
	[SerializeField] bool _showTimeLabel = false;

	const float FX_DESTROY_DELAY = 15f;

	AudioSource _bgm;
	readonly List<GameObject> _activeFx = new();
	int _nextPhase;
	int _currentPhase = -1;
	bool _isPlaying;
	bool _isEnded;

	float _clockStart = -1f;

	// 곡 길이. 곡이 없으면 _showLengthWithoutBgm을 써요.
	float ShowLength => _bgmClip != null ? _bgmClip.length : _showLengthWithoutBgm;

	// 현재 곡 재생 위치(초). timeSamples 기반이라 time보다 정밀해요. 곡이 없으면 타이머 시간.
	public float SongTime
	{
		get
		{
			if (_bgm != null && _bgm.clip != null)
				return (float)_bgm.timeSamples / _bgm.clip.frequency;
			return _clockStart >= 0f ? Time.time - _clockStart : 0f;
		}
	}

	void Awake()
	{
		_bgm = GetComponent<AudioSource>();
		_bgm.playOnAwake = false;
		_bgm.loop = false;
		_bgm.spatialBlend = 0f;

		// 같은 시간의 페이즈는 인스펙터 순서를 유지하도록 안정 정렬(OrderBy)을 써요.
		_phases = (_phases ?? Array.Empty<Phase>()).OrderBy(p => p._startTime).ToArray();
	}

	IEnumerator Start()
	{
		yield return new WaitForSeconds(_startDelay);

		float length = ShowLength;
		float startAt = Mathf.Clamp(_debugStartTime, 0f, length - 0.01f);

		// 디버그 시작 시간 이전의 페이즈는 건너뛰어요.
		_nextPhase = 0;
		while (_nextPhase < _phases.Length && _phases[_nextPhase]._startTime < startAt)
			_nextPhase++;

		if (_bgmClip != null)
		{
			_bgm.clip = _bgmClip;
			_bgm.volume = _bgmVolume;
			_bgm.timeSamples = Mathf.FloorToInt(startAt * _bgmClip.frequency);
			_bgm.Play();
		}
		else
		{
			// 곡이 없어도 연출을 확인할 수 있도록 타이머로 진행해요.
			Debug.LogWarning($"FireworksController: BGM 클립이 비어 있어서 {length:0}초 타이머로 진행해요.");
			_clockStart = Time.time - startAt;
		}

		_isPlaying = true;
	}

	void Update()
	{
		if (!_isPlaying || _isEnded) return;

		float t = SongTime;
		while (_nextPhase < _phases.Length && _phases[_nextPhase]._startTime <= t)
		{
			PlayPhase(_nextPhase);
			_nextPhase++;
		}

		// 곡이 끝나면 AudioSource가 스스로 멈춰요. (곡이 없으면 타이머 기준)
		bool finished = _bgmClip != null ? !_bgm.isPlaying : t >= ShowLength;
		if (finished)
		{
			_isEnded = true;
			StartCoroutine(CoEndShow());
		}
	}

	void PlayPhase(int index)
	{
		Phase phase = _phases[index];
		_currentPhase = index;

		if (phase._stopPrevious)
			StopAllFireworks();

		Vector3 pos = phase._spawnPoint != null ? phase._spawnPoint.position : Vector3.zero;
		Quaternion rot = phase._spawnPoint != null ? phase._spawnPoint.rotation : Quaternion.identity;

		foreach (ParticleSystem prefab in phase._fireworks)
		{
			if (prefab == null) continue;

			// 계층 전체를 재생해요. Sub Emitter도 재생 중이어야 부모 파티클이 사라질 때 폭발이 생겨요.
			// (Sub Emitter로 등록된 시스템은 혼자서는 방출하지 않고, 부모의 이벤트로만 터져요)
			ParticleSystem fx = Instantiate(prefab, pos, rot);
			fx.Play(true);
			_activeFx.Add(fx.gameObject);
		}
	}

	// 바로 지우지 않고 방출만 멈춰서, 이미 날아가는 로켓은 끝까지 터지고 자연스럽게 사라지게 해요.
	// Sub Emitter까지 멈추면 공중의 로켓이 터지지 않으므로, 발사 계열 시스템만 멈춰요.
	void StopAllFireworks()
	{
		foreach (GameObject go in _activeFx)
		{
			if (go == null) continue;

			ParticleSystem[] systems = go.GetComponentsInChildren<ParticleSystem>();
			HashSet<ParticleSystem> subEmitters = new();
			foreach (ParticleSystem ps in systems)
			{
				ParticleSystem.SubEmittersModule subs = ps.subEmitters;
				for (int i = 0; i < subs.subEmittersCount; i++)
					subEmitters.Add(subs.GetSubEmitterSystem(i));
			}

			foreach (ParticleSystem ps in systems)
				if (!subEmitters.Contains(ps))
					ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);

			Destroy(go, FX_DESTROY_DELAY);
		}
		_activeFx.Clear();
	}

	IEnumerator CoEndShow()
	{
		StopAllFireworks();
		yield return new WaitForSeconds(_endTail);

		if (!_quitOnEnd) yield break;
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#endif
	}

	void OnGUI()
	{
		if (!_showTimeLabel) return;

		string phaseText = _currentPhase >= 0
			? $"Phase {_currentPhase + 1}/{_phases.Length}  {_phases[_currentPhase]._memo}"
			: $"Phase -/{_phases.Length}";
		string label = $"{FormatTime(SongTime)} / {FormatTime(ShowLength)}   {phaseText}";

		GUI.Label(new Rect(10, 10, 600, 24), label);
	}

	static string FormatTime(float sec)
	{
		int m = (int)(sec / 60f);
		return $"{m:00}:{sec - m * 60f:00.0}";
	}
}

[Serializable]
public class Phase
{
	[Tooltip("인스펙터에서 알아보기 위한 메모 (예: 1절 후렴)")]
	public string _memo;
	[Tooltip("곡 기준 시작 시간(초)")]
	public float _startTime;
	[Tooltip("이 페이즈가 시작될 때 이전 불꽃의 방출을 멈출지")]
	public bool _stopPrevious = true;
	[Tooltip("생성 위치. 비우면 월드 원점(프리팹 자체 위치 기준)")]
	public Transform _spawnPoint;
	public ParticleSystem[] _fireworks;
}
