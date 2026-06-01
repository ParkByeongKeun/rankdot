# RankingDot — 미니게임 스크립트

유니티 에디터에서 **UI만 연결하면 동작**하는 두 가지 게임입니다.

## 포함 게임

1. **반응 속도 (`ReactionMiniGame`)**  
   잠시 후 신호등이 초록색으로 바뀌면 가능한 빨리 버튼을 누릅니다.  
   초록 전에 누르면 무효 처리 후 자동으로 다시 시작합니다.

2. **숫자 순서 탭 (`NumberSequenceMiniGame`)**  
   `1`부터 `maxNumber`(기본 50)까지 숫자 버튼이 격자에 무작위로 깔립니다.  
   순서대로 누르면 완료 시간(초)이 기록됩니다.

## 유니티 프로젝트에 넣는 방법

1. 새 또는 기존 **2D / 3D** 프로젝트를 엽니다.
2. 이 폴더 전체를 프로젝트의 `Assets` 아래로 복사합니다  
   (`Assets/RankingDot/...` 구조 유지).

## 공통 UI 준비

1. **GameObject → UI → Canvas** 생성 (Scaler는 Scale With Screen Size 권장).
2. 반응 게임과 숫자 게임마다 빈 오브젝트를 만들고 각각 컴포넌트를 붙입니다.

---

### 반응 속도 씬 구성

| 역할 | 추천 UI |
|------|---------|
| 신호등 | `Image` (색만 바뀜) |
| 탭 영역 | 전체 또는 원형 `Button` |
| 안내 문구 | `Text` (Legacy) |
| 결과 표시 | `Text` |

Canvas 아래 예시:

- `SignalLight` — Image, 초기 회색.
- `TapButton` — Button + 투명/반투명 Image.
- `StatusText`, `LastResultText` — Text.

빈 오브젝트에 `ReactionMiniGame` 추가 후 Inspector에서 위 요소들을 드래그로 할당합니다.

**이벤트:** `On Round Finished Ms`에 다른 스크립트 메서드를 연결하면 기록(ms)을 받을 수 있습니다.

---

### 숫자 순서 탭 씬 구성

1. **숫자 버튼 프리팹** 만들기  
   - `Button` 생성 → 자식으로 `Text` 배치 → 글자 가운데 정렬.  
   - `Assets`로 드래그해 프리팹화.

2. **그리드**  
   - 빈 `GameObject`에 `Grid Layout Group` 추가.  
   - 자식으로 쓸 `RectTransform`을 만들거나 같은 오브젝트에 붙여 `gridParent`로 사용.

3. 빈 오브젝트에 `NumberSequenceMiniGame` 추가 후:
   - `Grid Parent`: 버튼들이 생성될 부모 `Transform`.
   - `Grid Layout`: 위에서 만든 `GridLayoutGroup`(선택 시 셀 크기 자동 조절).
   - `Number Button Prefab`: 위 프리팹.
   - `Max Number`: 기본 50 (원하면 줄이기 가능).
   - `Progress Text`, `Timer Text`, `Restart Button`(선택).

**이벤트:** `On Finished Seconds`에 완료 시 총 시간(초)을 넘깁니다.

---

## 다음 단계 (나중에)

- 회원·랭킹·보상은 서버 또는 로컬 저장과 연동하면 됩니다.  
- 지금 스크립트는 **측정값만 이벤트로 내보내도록** 두었습니다.
