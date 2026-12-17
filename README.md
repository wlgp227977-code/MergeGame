# Drop & Merge BLOCKS!

건축자재 블록을 떨어뜨려 같은 등급끼리 합치고, 무너지기 전까지 최대한 높이 쌓아 올리는 **물리 기반 머지 드롭 퍼즐**입니다.

> 나무 → 돌 → 시멘트 → 철 → 특수 합금.
> 합칠수록 단단해지지만 그만큼 무거워집니다. 아래 블록이 버틸 수 있을까요?

<p align="center">
  <img src="MergeGame/docs/images/title-screen.png" alt="시작화면" width="32%">
  <img src="MergeGame/docs/images/gameplay.png" alt="게임 플레이 화면" width="32%">
  <img src="MergeGame/docs/images/pause-menu.png" alt="ESC 일시정지 메뉴" width="32%">
</p>

## 게임 소개

넓은 풀밭 토대 위에 건축자재를 하나씩 떨어뜨립니다. 같은 등급 블록 두 개가 맞닿으면 한 단계 위 자재로 합쳐집니다.
블록 크기는 등급과 관계없이 항상 1m이지만, 등급이 오를수록 **무게와 하중 지지력이 두 배**로 늘어납니다.

단순히 합치는 게임이 아니라, 위에 쌓인 무게를 아래 블록들이 버틸 수 있게 **하중을 관리**하는 것이 핵심입니다.
버티지 못한 블록은 금이 가다가 깨지고, 그 위의 구조물이 무너져 내립니다.

## 플레이 방법

1. 마우스로 떨어뜨릴 위치를 정하고 **클릭**(또는 **E**)해 블록을 떨어뜨립니다. (화면 오른쪽 **NEXT**에서 다음 블록 확인)
2. 같은 등급 블록 두 개가 닿으면 상위 등급 블록 하나로 **머지**됩니다. 연쇄 머지도 일어납니다.
3. 놓인 블록은 토대 중앙 쪽으로 미끄러져 옆 블록에 붙습니다.
4. 구조물이 무너지지 않게 관리하며 **최고 높이**에 도전하세요.

### 조작

| 키 | 동작 |
|---|---|
| 마우스 이동 / 왼쪽 클릭 · E | 투하 위치 지정 / 블록 떨어뜨리기 |
| ↑ / ↓ · 마우스를 화면 위/아래 가장자리에 | 카메라 위아래 이동 |
| Space | 카메라 원위치 |
| R | 재시작 |
| ESC | 일시정지 메뉴 (RESUME · RECORDS · OPTIONS · MAIN MENU · EXIT) |
| F1 | (디버그) 블록별 받은 하중 / 지지 한계 표시 |

게임 화면 오른쪽 위 **KEYS** 버튼을 누르면 이 키 목록을 게임 안에서 볼 수 있습니다 (보는 동안 게임이 멈추고, CLOSE나 ESC로 닫음).

## 게임 규칙

### 자재 등급

| 등급 | 자재 | 무게 | 하중 지지 한계 |
|---:|---|---:|---:|
| 1 | 나무 | 1 | 10 |
| 2 | 돌 | 2 | 20 |
| 3 | 시멘트 | 4 | 40 |
| 4 | 철 | 8 | 80 |
| 5 | 특수 합금 | 16 | 무제한 |

- 투하되는 블록은 **나무와 돌** 중 무작위입니다. 그 위 등급은 머지로만 만들 수 있습니다.
- 특수 합금은 최종 등급으로, 하중 때문에 깨지지 않습니다.

### 머지

- 같은 등급 두 블록이 면이나 모서리로 맞닿으면(틈 0.08m 이하) 합쳐집니다.
- 결과 블록은 **더 낮은 블록 → 토대 중앙에 더 가까운 블록 → 먼저 생긴 블록** 순으로 자리를 정합니다.

### 하중과 균열

- 위에 쌓인 블록의 무게는 아래로 전달되고, 여러 블록이 함께 받치면 하중을 나눠 집니다.
- 받는 하중이 지지 한계를 넘으면 균열이 생기고 **3초 뒤 파괴**됩니다 (1초마다 균열이 커짐).
- 그 전에 하중이 정상으로 돌아오면 균열은 완전히 회복됩니다.

### 게임 오버

- 토대 밖으로 떨어진 블록의 **무게 합이 50 이상**이 되면 게임 오버입니다. (HUD의 FALLEN 판에서 확인)

### 높이 기록

- **CURRENT HEIGHT**: 토대 윗면부터 가장 높은 블록까지의 높이 (무너지며 떨어지는 블록은 제외)
- **BEST HEIGHT**: 저장된 전체 최고 기록
- 탑 옆 흰 점선은 **이번 판**의 최고 높이를 표시합니다.
- **RECORDS** 메뉴에서 최고 높이 갱신 기록과 달성 일시를 볼 수 있습니다.

## 실행하기

### 빌드된 게임

Unity에서 Windows용으로 빌드한 뒤 `MergeGame.exe`를 실행합니다. (빌드 결과물 `Build/`는 저장소에 포함하지 않습니다.)

### Unity에서 열기

- **Unity 6.3 LTS (6000.3.26f1)**, URP 2D
- Unity Hub에서 `MergeGame/` 폴더(Unity 프로젝트)를 열고 `Assets/Scenes/Title` 씬에서 Play
  - `Title` (빌드 0번): 시작화면
  - `MergeGame`: 게임 플레이 화면

## 프로젝트 구조

```
MergeGame/         Unity 프로젝트
  Assets/
    Scripts/       게임 코드
    Data/          자재 등급 데이터 (MaterialTable ScriptableObject)
    Scenes/        Title, MergeGame
    Audio/         BGM, SFX
  ArtSource/       블록·UI 원본 SVG
  docs/            기획·가이드 문서
```

### 주요 스크립트

| 스크립트 | 역할 |
|---|---|
| `GameManager` | 한 판의 흐름과 시스템 연결 |
| `Dropper` / `PieceSpawner` | 블록 투하, NEXT 미리보기, 블록 생성·정리 |
| `MergeRules` / `MergeResolver` | 맞닿음 판정, 결과 위치 결정, 연쇄 머지 |
| `WeightSystem` | 하중 전달과 분배, 초과 판정 |
| `CrackSystem` / `Debris` | 균열 단계, 파괴, 파편 효과 |
| `StructureSystem` | 낙하 → 하중 → 균열 → 연쇄 머지 처리 순서 관리 |
| `CenterPull` | 놓인 블록을 중앙 쪽으로 미끄러뜨려 옆 블록에 붙이기 |
| `HeightSystem` / `HeightRecords` / `BestHeightLine` | 높이 측정, 기록 저장, 최고 높이 점선 |
| `GameOverWatcher` | 떨어진 무게 합으로 게임 오버 판정 |
| `CameraFollow` / `SkyBackground` | 카메라 이동, 높이에 따른 하늘 배경 |
| `Hud`, `TitleScreen`, `PauseMenu`, `OptionsMenu`, `RecordsMenu`, `KeysMenu` | UI |
| `BgmPlayer` / `Sfx` / `VolumeSettings` | 배경음악, 효과음, 볼륨 저장 |

## 문서

- [기획서](MergeGame/docs/game-design.md)
- [아트 스타일 가이드](MergeGame/docs/art-style-guide.md) · [에셋 가이드](MergeGame/docs/asset-guide.md)
- [사운드 스타일 가이드](MergeGame/docs/sound-style-guide.md)
- [플레이테스트 노트](MergeGame/docs/playtest-notes.md)

## 개발 환경

- Unity 6.3 LTS (6000.3.26f1), Universal Render Pipeline (2D)
- Input System
- 개인 과제 프로젝트
