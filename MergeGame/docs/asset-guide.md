# 에셋 가이드

그림 에셋을 만들고 게임에 넣는 방법: 파일 위치와 이름, 원본 규격, 임포트 설정, 자재 데이터·프리팹 연결, 교체 절차.
어떤 풍으로 그릴지(테마·색·외곽선·배경판·하지 않을 것)는 [아트 스타일 가이드](art-style-guide.md)를 따른다.

## 파일 위치와 이름

| 위치 | 내용 | 이름 규칙 |
|---|---|---|
| `ArtSource/` | 직접 그린 원본 SVG. 게임은 읽지 않는다. | 영문 kebab-case, `<자재>-block.svg` |
| `Assets/Art/` | 게임에 쓰는 PNG와 임포트 설정(`.meta`) | 지금 이름을 유지한다(아래 표) |
| `Assets/Data/` | 자재 데이터(`MaterialData`)와 자재 표(`MaterialTable`) | 자재 영문 이름 |
| `Assets/Prefabs/` | 공용 블록 `Piece.prefab`, 토대 `Foundation.prefab` | |

자재 블록 에셋 대응표:

| 등급 | 자재 | 원본 SVG | 게임 PNG | 자재 데이터 |
|---|---|---|---|---|
| 1 | 나무 | `wooden-block.svg` | `wooden block.png` | `Wood.asset` |
| 2 | 돌 | `stone-block.svg` | `stone block.png` | `Stone.asset` |
| 3 | 시멘트 | `cement-block.svg` | `cement block.png` | `Cement.asset` |
| 4 | 철 | `iron-block.svg` | `iron block.png` | `Iron.asset` |
| 5 | 특수 합금 | `alloy-block.svg` | `Special metal block.png` | `Alloy.asset` |

토대 이미지는 `Assets/Art/Platform.png`(원본 SVG 없음)다.

### 직접 그리지 않는 이미지

`Circle.png`, `Square.png`, `Block.png`, `Crack1~3.png`는 셋업 메뉴(`MergeGame/Setup Scene & Prefabs`)가 코드로 그린다. 손으로 바꾸면 셋업을 다시 실행할 때 덮어써진다. 모양을 바꾸려면 `Assets/Editor/MergeGameSetup.cs`의 그리는 코드를 고친다.

## 블록 원본 SVG 규격

- `viewBox="0 0 256 256"`, 배경 투명.
- 블록 면은 `x=16 y=16 width=224 height=224 rx=6`. 다섯 자재가 같은 여백을 가져야 게임에서 같은 크기로 보인다.
- 외곽선은 블록 면 가장자리를 따라 두께 5(블록 폭의 약 2%), 색은 아트 스타일 가이드 팔레트의 자재별 외곽선 색.
- 색은 아트 스타일 가이드 팔레트 표에 있는 HEX만 쓴다. 새 색이 필요하면 표에 먼저 추가한다.
- 맨 위 주석에 자재 이름과 쓴 팔레트 색을 적는다.

## PNG 변환

- SVG를 **1024×1024, 투명 배경** PNG로 바꾼다. 블러·블렌드 같은 SVG 필터를 썼다면 브라우저로 렌더링해야 결과가 같다.
- 바꾼 뒤 확인: 네 모서리 알파 0, 블록 면 알파 255.
- 블록 면 밖으로 번지는 빛(특수 합금의 가장자리 빛 등)은 알파 200 미만으로 둔다. 임포트할 때 알파 200 이상만 블록 영역으로 잘라 내기 때문에, 진한 빛이 밖으로 나가면 블록이 작아 보인다.

## 임포트 설정

`MergeGameSetup.ImportArt`가 정한다. 인스펙터에서 손으로 바꾸지 않는다.

| 항목 | 값 |
|---|---|
| 텍스처 종류 | Sprite, Multiple(잘라 낸 영역 1개) |
| 필터·랩 | Bilinear, Clamp, 밉맵 없음 |
| 최대 크기 | 블록 512, 토대 1024 |
| 압축 | Compressed |
| 메시 | Full Rect (Sliced로 늘려 그리기 위해) |
| 스프라이트 영역 | 알파 200 이상인 부분만 잘라 냄 |
| Pixels Per Unit | 잘라 낸 폭 (잘라 낸 폭 = 1유닛) |
| 테두리(border) | 1px |
| 피벗 | 블록: 가운데 (0.5, 0.5). 토대: 윗면 선 (0.5, 1 − `GameConfig.PlatformSurface`) |

- 다시 임포트해도 스프라이트 ID를 유지하므로 자재 데이터·프리팹의 참조가 끊기지 않는다.
- 게임에서는 블록 이미지를 Sliced로 1m × 1m에 꽉 차게 늘려 원래 색 그대로 그린다(`PieceTiers.ApplyLook`).

## 자재 데이터와 프리팹

- 블록 이미지는 자재 데이터의 `sprite`에 연결한다. 모든 자재가 공용 `Piece.prefab`을 쓰고, 자재 데이터의 `prefab`이 비어 있지 않을 때만 그 전용 프리팹을 쓴다.
- `sprite`가 비어 있으면 `Block.png`를 자재 데이터의 `color`로 칠해 그린다. `color`는 블록이 부서질 때 파편 색으로도 쓴다.
- 자재 데이터의 이름·무게·하중·색·이미지 파일 이름은 `MergeGameSetup.cs`의 `Materials` 표가 정한다. 셋업을 다시 실행하면 이 표 값으로 덮어쓴다.
- 프리팹과 씬은 셋업이 만든다. 프리팹·씬 파일을 텍스트로 고치지 않는다.

## 이미지 교체 절차

1. `ArtSource/`의 SVG를 고친다.
2. PNG로 바꿔 `Assets/Art/`의 **같은 경로에 덮어쓴다**. 파일 이름이 같으면 GUID가 유지되어 자재 데이터 연결이 그대로다.
3. 다시 임포트한다.
   - 이미지만 바꿀 때: 에디터에서 `ImportArt`만 그 파일에 다시 실행한다. 셋업 메뉴 전체는 씬과 프리팹을 새로 만들기 때문에 쓰지 않는다.
   - 자재 데이터·프리팹 구성까지 바뀔 때: 셋업 메뉴를 실행한다.
4. `.meta`는 Unity가 갱신한 그대로 커밋한다. 직접 고치지 않는다.
5. 확인: 콘솔 에러 0개, Play 모드에서 등급별 블록을 놓고 화면으로 크기·색 확인.

## 새 자재 추가

1. 아트 스타일 가이드 팔레트에 자재 색과 외곽선 색을 추가한다.
2. 위 규격으로 SVG를 그리고 PNG로 바꿔 `Assets/Art/`에 넣는다.
3. `MergeGameSetup.cs`의 `Materials` 표에 한 줄 추가하고 셋업 메뉴를 실행한다.
