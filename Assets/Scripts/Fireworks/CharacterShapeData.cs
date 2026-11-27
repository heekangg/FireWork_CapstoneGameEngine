using UnityEngine;

// 캐릭터 이미지를 분석해서 만든 불꽃 별 배치 데이터
// uv는 그림 왼쪽 위 기준 (0~1), 색은 불꽃 색으로 변환된 값이에요.
public class CharacterShapeData : ScriptableObject
{
	public string displayName;
	public float aspect = 1f;       // 가로 / 세로
	public int gridW, gridH;
	public Vector2[] uv;
	public Color[] colors;
	public bool[] edge;             // 윤곽(선이나 바깥과 맞닿은 칸) — 조금 크게 그려서 형태를 또렷하게
	public bool[] white;            // 흰색(은빛) 별 — 색 있는 별보다 밝게

	public int Count => uv != null ? uv.Length : 0;
}
