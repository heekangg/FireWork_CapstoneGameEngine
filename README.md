# FireWork — Unity 파티클 불꽃놀이

Unity 6000.3.23f1 · URP · Unity 파티클 시스템으로 만든 불꽃놀이 연출 씬

## 실행 방법
1. `Assets/Scenes/Fireworks.unity`를 엽니다.
2. Play를 누르면 1초 뒤 BGM이 시작되고, 곡 구간에 맞춰 불꽃이 터집니다.
3. 마우스 우클릭을 누른 채로 WASD/QE로 이동하고 마우스로 둘러볼 수 있습니다. (Shift: 빠르게)

## 폴더 구조
```
Assets/
├─ Scenes/Fireworks.unity
├─ Scripts/
│  ├─ Controllers/FireworksController.cs   BGM 재생 위치 기준 연출 타임라인 (Phase)
│  ├─ Fireworks/FireworkAudio.cs           폭발음 · 크래클 (거리 ÷ 음속만큼 늦게 재생)
│  ├─ Fireworks/CharacterFirework.cs       캐릭터 불꽃 (그림 모양으로 터지는 불꽃)
│  ├─ Fireworks/CharacterShapeData.cs      캐릭터 이미지 → 별 배치 데이터
│  ├─ Fireworks/CameraController.cs        자유 시점 카메라
│  ├─ Managers/AudioManager.cs             3D 효과음 채널 풀
│  └─ Utilities/                           SingletonMono, CameraAspectLock(16:9 고정)
├─ Prefabs/FX/        불꽃 프리팹 6종 + 캐릭터 불꽃 5종 + 섬광 라이트
├─ Data/Characters/   캐릭터 별 배치 데이터
├─ Materials/  Textures/  Meshes/(건물 창문 불빛)
├─ Settings/FireworksVolumeProfile.asset  블룸 · 톤매핑 · 비네트
└─ Resources/Audios/
   ├─ BGMs/its-mouse-business.mp3
   └─ SFXs/                 폭발음 FireworksExp1~3, 크래클
```

## 배경 음악
- 곡: its-mouse-business.mp3 (2분 27초 · 약 165 BPM)

## 연출 의도
자세한 내용은 **[연출의도.md](연출의도.md)** 에 정리했습니다.

- 곡을 분석해 베이스가 바뀌는 지점으로 12개 구간을 나누고, 로켓이 올라가는 시간(약 2초)만큼 먼저 쏴서 터지는 순간을 구간 경계에 맞췄습니다.
- 캐릭터 불꽃은 조용한 구간(브레이크, 간주, 아웃트로)에 넣어 잘 보이게 하고, 곡의 가장 큰 순간(후렴 2 드롭)과 엔딩에 세 캐릭터를 함께 터뜨립니다.
