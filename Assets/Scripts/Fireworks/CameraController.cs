using UnityEngine;
using UnityEngine.InputSystem;

// 씬 뷰처럼 마우스 우클릭을 누른 채로 WASD/QE 이동, 마우스로 회전해요. (Input System)
public class CameraController : MonoBehaviour
{
	[SerializeField] float _moveSpeed = 7f;
	[SerializeField] float _fastMoveMultiplier = 3f;
	[Tooltip("마우스 이동 1픽셀당 회전 각도")]
	[SerializeField] float _rotationSpeed = 0.15f;

	float _yaw;
	float _pitch;

	void Start()
	{
		Vector3 euler = transform.eulerAngles;
		_yaw = euler.y;
		_pitch = euler.x > 180f ? euler.x - 360f : euler.x;
	}

	void Update()
	{
		Mouse mouse = Mouse.current;
		Keyboard kb = Keyboard.current;
		if (mouse == null || kb == null || !mouse.rightButton.isPressed)
			return;

		Vector3 move = Vector3.zero;
		if (kb.wKey.isPressed) move += transform.forward;
		if (kb.sKey.isPressed) move -= transform.forward;
		if (kb.dKey.isPressed) move += transform.right;
		if (kb.aKey.isPressed) move -= transform.right;
		if (kb.eKey.isPressed) move += Vector3.up;
		if (kb.qKey.isPressed) move += Vector3.down;

		float speed = _moveSpeed;
		if (kb.shiftKey.isPressed) speed *= _fastMoveMultiplier;

		if (move != Vector3.zero)
			transform.position += move.normalized * speed * Time.unscaledDeltaTime;

		Vector2 delta = mouse.delta.ReadValue();
		_yaw += delta.x * _rotationSpeed;
		_pitch = Mathf.Clamp(_pitch - delta.y * _rotationSpeed, -89f, 89f);

		transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
	}
}
