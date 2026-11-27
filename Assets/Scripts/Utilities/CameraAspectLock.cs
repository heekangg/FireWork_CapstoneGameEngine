using UnityEngine;

// 화면(게임 창) 비율과 상관없이 카메라를 16:9로 고정해요. 남는 부분은 검은 띠(레터박스)가 돼요.
[RequireComponent(typeof(Camera))]
public class CameraAspectLock : MonoBehaviour
{
	[SerializeField] float _aspect = 16f / 9f;

	Camera _cam;
	int _w, _h;

	void Awake() => _cam = GetComponent<Camera>();

	void Update()
	{
		if (Screen.width == _w && Screen.height == _h) return;
		_w = Screen.width; _h = Screen.height;

		float current = (float)_w / Mathf.Max(1, _h);
		if (current > _aspect)
		{
			float wr = _aspect / current;               // 좌우 검은 띠
			_cam.rect = new Rect((1f - wr) / 2f, 0f, wr, 1f);
		}
		else
		{
			float hr = current / _aspect;               // 위아래 검은 띠
			_cam.rect = new Rect(0f, (1f - hr) / 2f, 1f, hr);
		}
	}
}
