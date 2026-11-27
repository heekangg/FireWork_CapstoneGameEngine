using UnityEngine;

// 캐릭터 불꽃: 로켓(이 오브젝트의 파티클 시스템)이 터지는 순간, 그림의 각 칸을 별 하나로 방출해요.
// 별은 '공기 저항으로 멈추는 지점 = 그림 위치'가 되도록 움직여서, 한 점에서 그림이 펼쳐진 뒤 모양을 유지해요.
//   위치(t) = 터진 지점 + 목표 오프셋 × (1 - e^(-저항 × t))   (+ 일정 시간 뒤 천천히 처짐)
[RequireComponent(typeof(ParticleSystem))]
public class CharacterFirework : MonoBehaviour
{
	[SerializeField] CharacterShapeData _shape;
	[SerializeField] ParticleSystem _stars;     // 그림 별을 그리는 시스템 (스크립트가 방출·위치 제어)
	[SerializeField] ParticleSystem _spokes;    // 바깥으로 퍼지는 금빛 방사형 꼬리

	[Header("모양")]
	[SerializeField] float _size = 50f;         // 그림 폭(m). 가로로 긴 그림은 자동으로 조금 더 넓어져요
	[SerializeField] float _drag = 3f;          // 펼쳐지는 속도 (클수록 빨리 자리 잡음)
	[SerializeField] float _hold = 3.3f;        // 별 수명(초)
	[SerializeField, Range(0f, 1f)] float _twinkle = 0.3f;
	[SerializeField] bool _edgeBoost = true;
	[SerializeField] bool _useSpokes = true;
	[SerializeField] float _coloredBrightness = 0.6f;  // 색 있는 별은 덜 밝게 → 블룸에 하얗게 날아가지 않고 색이 살아남

	const float G = 9.81f, GRAVITY = 0.25f;

	ParticleSystem _rocket;
	readonly ParticleSystem.Particle[] _rocketBuf = new ParticleSystem.Particle[8];
	bool _hadRocket, _burst;
	Vector3 _lastRocketPos, _origin;

	Vector3[] _off;
	Color[] _base;
	float[] _phase;
	uint _seedBase;
	ParticleSystem.Particle[] _buf;

	void Awake()
	{
		_rocket = GetComponent<ParticleSystem>();
	}

	void LateUpdate()
	{
		if (!_burst) WatchRocket();
		else UpdateStars();
	}

	// 로켓이 곧 사라지면(=터지는 순간) 그 위치에서 그림을 방출
	void WatchRocket()
	{
		int n = _rocket.GetParticles(_rocketBuf);
		if (n > 0)
		{
			_hadRocket = true;
			_lastRocketPos = _rocketBuf[0].position;
			if (_rocketBuf[0].remainingLifetime <= Time.deltaTime) Burst(_lastRocketPos);
		}
		else if (_hadRocket)
		{
			Burst(_lastRocketPos);   // 프레임 사이에 이미 사라진 경우
		}
	}

	void Burst(Vector3 origin)
	{
		_burst = true;
		_origin = origin;
		if (_shape == null || _stars == null || _shape.Count == 0) return;

		int count = _shape.Count;
		float w = _size * Mathf.Sqrt(Mathf.Max(1f, _shape.aspect));
		float h = w / _shape.aspect;
		float jitter = w / Mathf.Max(1, _shape.gridW) * 0.6f;   // 격자 무늬가 보이지 않게 칸 안에서 흩뿌림

		_off = new Vector3[count];
		_base = new Color[count];
		_phase = new float[count];
		_seedBase = (uint)Random.Range(1, int.MaxValue / 2);
		_buf = new ParticleSystem.Particle[Mathf.Max(count, _stars.main.maxParticles)];

		ParticleSystem.EmitParams ep = new() { applyShapeToPosition = false, velocity = Vector3.zero, position = origin };
		for (int i = 0; i < count; i++)
		{
			Vector2 uv = _shape.uv[i];
			_off[i] = new Vector3(
				(uv.x - 0.5f) * w + (Random.value - 0.5f) * jitter,
				(0.5f - uv.y) * h + (Random.value - 0.5f) * jitter,
				(Random.value - 0.5f) * 0.8f);

			Color c = _shape.colors[i];
			if (!_shape.white[i]) { c.r *= _coloredBrightness; c.g *= _coloredBrightness; c.b *= _coloredBrightness; }
			c.a = 1f;
			_base[i] = c;
			_phase[i] = Random.value * 100f;

			ep.startColor = c;
			ep.startSize = Random.Range(0.6f, 0.75f) * (_edgeBoost && _shape.edge[i] ? 1.35f : 1f);
			ep.startLifetime = Random.Range(_hold, _hold * 1.12f);
			ep.randomSeed = _seedBase + (uint)i;   // 별 번호 → 목표 위치를 다시 찾기 위한 표시
			_stars.Emit(ep, 1);
		}

		if (_useSpokes && _spokes != null)
		{
			ParticleSystem.EmitParams sp = new() { applyShapeToPosition = false, position = origin, startColor = new Color(1f, 0.82f, 0.5f) };
			for (int i = 0; i < 90; i++)
			{
				sp.velocity = Random.onUnitSphere * Random.Range(w * 0.62f * 1.4f, w * 0.72f * 1.4f);
				sp.startSize = Random.Range(0.35f, 0.45f);
				sp.startLifetime = Random.Range(1.2f, 1.6f);
				_spokes.Emit(sp, 1);
			}
		}
	}

	void UpdateStars()
	{
		if (_off == null) return;
		int n = _stars.GetParticles(_buf);
		float k = _drag;
		float delay = 1.2f + 1.5f / k;       // 모양이 자리 잡은 뒤부터 천천히 처짐
		float sink = G * GRAVITY / k;        // 저항이 있는 낙하 속도 (m/s)
		float t = Time.time;

		for (int i = 0; i < n; i++)
		{
			ParticleSystem.Particle p = _buf[i];
			long idx = (long)p.randomSeed - _seedBase;
			if (idx < 0 || idx >= _off.Length) continue;

			float age = p.startLifetime - p.remainingLifetime;
			Vector3 pos = _origin + _off[idx] * (1f - Mathf.Exp(-k * age));
			if (age > delay) pos.y -= sink * (age - delay);
			p.position = pos;
			p.velocity = Vector3.zero;

			if (_twinkle > 0f)
			{
				Color c = _base[idx];
				c.a = 1f - _twinkle * (0.5f + 0.5f * Mathf.Sin(t * 20f + _phase[idx] * 13f));
				p.startColor = c;
			}
			_buf[i] = p;
		}
		_stars.SetParticles(_buf, n);
	}
}
