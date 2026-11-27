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

## 불꽃 구성 (모두 파티클 시스템 + Sub Emitter)
| 프리팹 | 구조 | 특징 |
|---|---|---|
| Peony (모란) | 로켓 → (Death) 섬광 + 구형 불티 | 공기 저항으로 퍼졌다가 멈추듯 느려짐 |
| PeonySalvo (모란 연발) | Peony 연발 | 후렴용 다색 연발 |
| Willow (버드나무) | 로켓 → 느리고 긴 꼬리 불티 | 금빛 꼬리가 늘어지며 떨어짐 |
| Ring (고리) | 로켓 → 원 테두리 + 흰 심 | 로켓의 랜덤 3D 회전을 물려받아 매번 다른 각도 |
| Crackle (크래클) | 로켓 → 불티 → (Death) 작은 섬광 | 2단 Sub Emitter로 '타닥' 반짝임 |
| Finale (피날레) | Peony + Willow + Crackle 동시 | 절정 |
| CH_C1~C4, CH_Trio (캐릭터) | 로켓 → 섬광 + 그림 별 + 방사형 꼬리 | 이미지를 별 3천여 개로 바꿔 그림 모양으로 펼침 |

- 로켓 색을 Sub Emitter가 물려받아(Inherit Color) 한 발마다 다른 색으로 터집니다.
- 섬광 파티클의 Lights 모듈로 터지는 순간 지면과 건물 실루엣이 비춰집니다.
- 캐릭터 불꽃: 별마다 "공기 저항으로 멈추는 지점 = 그림 위치"가 되도록 움직여서, 한 점에서 그림이 펼쳐진 뒤 모양을 유지합니다. 흰 부분은 은빛, 색 있는 부분은 선명한 색 불티가 되고, 검은 선과 눈은 빈 공간으로 남아 윤곽이 드러납니다.
- 소리는 카메라와의 거리 ÷ 음속(343m/s)만큼 늦게 들려, 실제 불꽃놀이처럼 빛이 먼저 보입니다.

## 배경 음악
- 곡: its-mouse-business.mp3 (2분 27초 · 약 165 BPM)
- 출처 / 라이선스: _(작성)_

## 연출 의도
곡을 분석해 베이스와 음량이 바뀌는 지점으로 구간을 나누고, 로켓이 올라가는 시간(약 2초)만큼 먼저 쏴서 **터지는 순간이 구간 경계에 맞도록** 배치했습니다.

| 터지는 시각 | 구간 | 연출 | 의도 |
|---|---|---|---|
| 0s | 인트로 | 뒤편 차가운 색 모란 | 조용히 시작해 시선을 하늘로 |
| 12s | A | 금빛 버드나무 + 모란 | 비트에 맞춰 잔잔하게 |
| 22s | A′ | 고리 → 28.5s 캐릭터(곰) | 형태 있는 불꽃으로 전환, 첫 캐릭터 등장 |
| 34s | 빌드업 | 좌우 고리 + 크래클 | 화면을 넓게 쓰며 긴장감 |
| 48s | 브레이크 | 다른 불꽃을 멈추고 캐릭터(고양이)만 | 베이스가 빠지는 정적에 캐릭터를 단독으로 |
| 53s | 후렴 1 | 모란 연발 + 크래클 | 첫 절정 |
| 71s | 간주 | 버드나무 → 74.5s 캐릭터(셋이 함께) | 조용한 구간에 캐릭터가 잘 보이도록 |
| 83s | 2절 | 좌우 모란 → 94.5s 캐릭터(토끼) | 다시 쌓아 올림 |
| 106s | 빌드업 2 | 고리 + 크래클 | 후렴 2 준비 |
| 113s | 후렴 2 (가장 큼) | 세 캐릭터 동시 → 버드나무 · 모란 연발 → 123s 피날레 | 곡의 가장 큰 순간에 캐릭터 셋을 함께 |
| 131s | 아웃트로 | 버드나무 → 136.5s 캐릭터(곰) | 여운 |
| 142s | 엔딩 | 세 캐릭터 인사 | 마무리 |

## 참고
- Hands on Practice repository의 Fireworks scene (Phase 타임라인 구조)
- 폭발음 `FireworksExp1~3.wav`는 Hands on Practice 저장소의 음원을 사용했습니다.
- 캐릭터 이미지의 저작권은 원작자에게 있습니다.
