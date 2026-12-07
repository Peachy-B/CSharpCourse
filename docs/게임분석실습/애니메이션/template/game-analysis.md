<!--
  게임 분석 템플릿
  - ( ) 안의 안내 문장과 빈칸을 채우고, 다 쓰면 안내 문장은 지웁니다.
  - 그림은 images 폴더의 같은 이름 PNG를 바꿔 넣으면 그대로 보입니다.
  - 이런 주석은 미리보기에 보이지 않습니다. 다 쓴 뒤 지워도 됩니다.
  - 채운 예시: ../example-tetris/tetris-analysis.md
-->

# 게임 분석: (게임 제목)

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | |
| 출시 연도 · 개발 | |
| 장르 | |
| 분석한 판 (버전 · 플랫폼) | |
| 분석한 사람 | |
| 분석 날짜 | YYYY-MM-DD |

> **한 줄 요약:** (플레이어가 이 게임에서 반복하는 일을 한 문장으로)

---

## 1. 실제 게임 분석

### 1-1. 게임 화면

![게임 화면](images/game-screen.png)

*그림 1. (어떤 장면인지 한 줄 설명) · 출처: (직접 캡처 / 가져온 곳)*

<!-- 분석할 요소가 한 화면에 다 보이는 장면을 고릅니다. 장면이 더 필요하면 game-screen-2.png처럼 파일을 추가하고 위 줄을 복사합니다. -->

### 1-2. 화면에서 찾은 요소

<!-- 화면에 보이는 것마다 한 줄씩. '바뀌는 값'은 게임이 기억해야 하는 상태입니다. 마지막 열은 2장의 클래스 이름과 맞춥니다. 화면 밖(키 입력 등)도 적어도 됩니다. -->

| 화면 요소 | 하는 일 | 바뀌는 값 (상태) | 맡을 클래스 |
| --- | --- | --- | --- |
| | | | |
| | | | |
| | | | |

### 1-3. 관찰한 규칙

<!-- 직접 플레이하며 확인한 규칙. 코드로 옮길 수 있게 "언제 → 무엇이 → 어떻게"로 씁니다. -->

- 
- 
- 

---

## 2. 클래스 설계

### 2-1. 클래스 다이어그램

![클래스 다이어그램](images/class-diagram.svg)

*그림 2. (게임 제목) 클래스 다이어그램 · 그린 도구: (draw.io / PowerPoint / 손그림 사진 등)*

<!--
  UML 표기법
  - 상자: 위 칸 = 클래스 이름, 가운데 칸 = 필드, 아래 칸 = 메서드
  - + public, - private, # protected
  - 추상 클래스: 이름을 기울여 쓰거나 «abstract», 인터페이스: «interface»
  - 실선 + 빈 삼각형 = 상속, 점선 + 빈 삼각형 = 인터페이스 구현
  - 검은 마름모 = 포함 (전체가 부분을 만들고 가진다)
  - 실선 화살표 = 연관 (필드로 가리킨다), 점선 화살표 = 사용 · 생성
-->

### 2-2. 클래스 설명

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| --- | --- | --- | --- | --- |
| `ActionState` | 열거형 | `Idle`, `Walk`, `Run`, `Aim`, `Aim_Walk`, `Crouch_Jump`, `Crouch_DashJump`, `Jump_Normal`, `Jump_Dash`, `Fall`, `Land_Crouch`, `Attack_Weak`, `Attack_Strong`, `Jump_Attack_Weak`, `Jump_Attack_Strong`, `Ultimate`, `Guard_Loop`, `Guard_Success`, `Guard_Break`, `Counter_Attack`, `Hit` | (상태 식별 상수 제공) | 5개 카테고리(Any State, Locomotion, Airborne, Offense, Defense)의 21가지 세부 액션을 문자열 오타 없이 타입 안전하게 분기하기 위해 분리했습니다. |
| `PlayerController` | 클래스 (`Entity` 상속, `IDamageable` 구현) | `CurrentState` (`ActionState`), `Hp`, `MaxHp`, `GuardGauge`, `VelocityY`, `StateTimer`, `Facing`, `AttackHitbox` | `Update()`, `ChangeState()`, `HandleLocomotion()`, `HandleAirborne()`, `HandleOffense()`, `HandleDefense()`, `TakeDamage()` | 입력 상태, 물리 연산, 전투 판정 및 21개 상태 간 우선순위 전이를 한곳에서 일관되게 제어하기 위해 전담 컨트롤러로 분리했습니다. |
| `EnemyEntity` | 클래스 (`Entity` 상속, `IDamageable` 구현) | `Hp`, `AttackCooldown`, `IsAttackingFrame` | `UpdateAI()`, `TakeDamage()` | 플레이어와 동일한 컴포넌트(`SpriteAnimator`, `SpriteColliderComponent`)를 재사용하면서 적 전용 추적·공격 AI만 독립적으로 유지하기 위해 분리했습니다. |
| `Entity` | 클래스 | `Name`, `Position` (`Vector3`), `Color`, `_components` (`List<Component>`) | `AddComponent<T>()`, `GetComponent<T>()`, `SetPosition()`, `Update()` | 게임 내 모든 오브젝트의 3D 좌표(`X, Y, Z`)와 컴포넌트 생명주기를 공통으로 관리하는 기본 컨테이너 역할을 부여하기 위해 분리했습니다. |
| `Component` | 추상 클래스 | `Owner` (`Entity`) | `Update()` | 모든 기능 모듈(애니메이션, 충돌 등)이 소유자(`Entity`)를 참조하고 매 프레임 일괄 갱신되도록 공통 규격을 강제하기 위해 분리했습니다. |
| `SpriteAnimator` | 클래스 (`Component` 상속) | `_animations` (`Dictionary<ActionState, string[][]>`), `CurrentState`, `FrameIndex`, `Timer` | `AddAnimation()`, `Play()`, `Update()`, `GetCurrentSprite()` | 상태 전이(`ActionState`)에 맞춰 다중 프레임 아스키 스프라이트를 시간(`DeltaTime`) 기반으로 자동 재생하기 위해 분리했습니다. |
| `SpriteColliderComponent` | 클래스 (`Component` 상속) | `Width`, `Height`, `Depth`, `IsTrigger` | `SyncWithSprite()`, `Intersects()` | 애니메이션 프레임마다 달라지는 아스키 스프라이트의 가로·세로 크기에 맞춰 3D AABB 충돌 영역을 실시간 동기화하기 위해 분리했습니다. |
| `IDamageable` | 인터페이스 | (없음) | `TakeDamage(float amount)` | 공격 판정 시 대상이 플레이어인지 몬스터인지 구체 타입을 몰라도 동일하게 피격 및 가드 판정을 호출할 수 있도록 분리했습니다. |
| `InputManager` | 정적 클래스 | `_curr`, `_prev`, `_lastTapTime`, `_doubleTapped` | `Update()`, `GetKeyDown()`, `GetKey()`, `GetKeyUp()`, `GetDoubleTap()` | 방향키 더블 탭(달리기), Z키 홀드(조준), X+C 동시 입력(막기/필살기) 등 복합 입력을 프레임 단위로 정확히 구분하기 위해 분리했습니다. |
| `ConsoleRenderer` | 클래스 | `_width`, `_height`, `_buffer` (`char[,]`), `_colorBuffer` (`string[,]`), `_sb` (`StringBuilder`) | `Clear()`, `DrawText()`, `DrawSprite()`, `Render()` | ANSI 이스케이프 시퀀스(`\x1b[H`)와 이중 버퍼를 활용해 콘솔 화면 깜빡임 및 한글 전각 밀림 현상을 방지하기 위해 분리했습니다. |
| `GameScene` | 추상 클래스 | (없음) | `Enter()`, `Update()`, `Render()` | `Title → Game → Result → Shop → Game`으로 순환하는 게임 루프의 각 화면을 독립된 씬 단위로 모듈화하기 위해 분리했습니다. |

---

### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| --- | --- | --- |
| `Entity` → `Component` | 포함 (Composition) | `Entity`는 내부 리스트(`_components`)에 여러 `Component`의 생명주기를 직접 소유하고 관리합니다. |
| `SpriteAnimator` → `Component` | 상속 | `Component`를 상속받아 `Entity`에 부착되며, 스프라이트 애니메이션 갱신 기능을 구현합니다. |
| `SpriteColliderComponent` → `Component` | 상속 | `Component`를 상속받아 `Entity`에 부착되며, 스프라이트 크기 기반 3D 충돌 판정 기능을 구현합니다. |
| `PlayerController` → `Entity` | 상속 | `Entity`의 3D 좌표(`Vector3`)와 컴포넌트 관리 기능을 물려받아 플레이어 전용 액션 로직을 확장합니다. |
| `PlayerController` → `IDamageable` | 구현 | 적의 공격에 피격되었을 때 `Guard_Loop` 상태 및 `GuardGauge` 잔량에 따라 `Guard_Success`, `Guard_Break`, `Hit`로 분기하는 처리를 구현합니다. |
| `PlayerController` → `ActionState` | 연관 | 현재 플레이어의 행동 상태를 `ActionState` 열거형 값으로 보유하며 상태 전이 조건을 검사합니다. |
| `PlayerController` → `InputManager` | 사용 | 매 프레임 키 눌림(`Down`), 유지(`Hold`), 뗌(`Up`), 더블 탭 여부를 조회하여 상태 전이를 결정합니다. |
| `SpriteColliderComponent` → `SpriteAnimator` | 사용 | 현재 재생 중인 스프라이트 배열(`string[]`)의 줄 수와 최대 문자열 폭을 읽어 콜라이더 크기를 갱신합니다. |
| `GameplayScene` → `GameScene` | 상속 | 추상 씬을 상속받아 실제 3D 전투, Z축 깊이 정렬 렌더링, 승패 판정 루프를 수행합니다. |

---

### 2-4. 설계 판단

- **추상 클래스로 만든 것과 이유:**
  - `Component`: 모든 컴포넌트가 `Owner` 참조 필드를 공통으로 가지고 `Entity.Update()`에서 일괄 호출되어야 하므로, 상태(필드)와 기본 동작을 함께 물려줄 수 있는 추상 클래스로 설계했습니다.
  - `GameScene`: 타이틀, 인게임, 결과, 상점 씬이 공통된 진입(`Enter`), 갱신(`Update`), 출력(`Render`) 생명주기 골격을 공유하도록 추상 클래스로 정의했습니다.
- **인터페이스로 만든 것과 이유:**
  - `IDamageable`: 플레이어(가드·반격·가드브레이크 판정 포함)와 몬스터(단순 체력 감소 및 경직)는 피격 내부 구현이 완전히 다르므로, 구현 없이 `TakeDamage()` 호출 약속만 제공하기 위해 인터페이스로 설계했습니다.
- **고민했지만 따로 만들지 않은 클래스와 이유:**
  - **21개 개별 상태 클래스 (State Pattern 객체화)**: 상태별 클래스를 21개(예: `WalkState`, `CrouchDashJumpState`, `GuardSuccessState` 등)로 모두 분리할 경우 작은 콘솔 프로젝트에서 파일과 보일러플레이트 코드가 과도하게 늘어납니다. 대신 `ActionState` 열거형과 카테고리별 전이 메서드(`HandleLocomotion`, `HandleAirborne`, `HandleOffense`, `HandleDefense`)로 구조화하여 가독성과 유지보수 효율을 높였습니다.

---

## 3. 자료구조와 알고리즘

### 3-1. 자료구조

#### ① 해시 테이블 (`Dictionary<TKey, TValue>`) — 상태별 애니메이션 프레임 및 키 입력 이력 조회

![자료구조 1](images/ds-1.svg)

*그림 3. ActionState 키를 통해 다중 프레임 아스키 스프라이트 배열을 $O(1)$로 조회하는 Dictionary 구조*

- **담는 것:**
  - `SpriteAnimator`: `ActionState`(21가지 상태 열거형)를 키(Key)로, 해당 상태의 다중 프레임 아스키 아트(`string[][]`)를 값(Value)으로 저장합니다.
  - `InputManager`: 추적 대상 키(`ConsoleKey`)를 키(Key)로, 이전/현재 눌림 상태(`bool`) 및 직전 입력 시각(`float`)을 저장합니다.
- **쓰는 클래스:** `SpriteAnimator`, `InputManager`
- **고른 이유:** 선형 탐색이 필요한 `List`나 `Array`와 달리, 해시 기반의 `Dictionary`는 상태 전이가 빈번한 액션 게임에서 매 프레임 현재 상태의 스프라이트와 키 입력 이력을 상수 시간($O(1)$)에 즉시 찾아올 수 있기 때문입니다.
- **주요 연산과 시간 복잡도:**
  - 애니메이션/키 상태 조회 (`TryGetValue`, 인덱서 `[]`): 평균 $O(1)$
  - 초기화 시 애니메이션 등록 (`Add` / `[]=`): 평균 $O(1)$

```csharp
private readonly Dictionary<ActionState, string[][]> _animations = new();

public string[] GetCurrentSprite()
{
    if (_animations.TryGetValue(CurrentState, out var frames))
        return frames[_frameIndex];
    return new[] { "?" };
}
```

#### ② 2차원 고정 배열 (`char[,]`, `string[,]`) — 콘솔 더블 버퍼 프레임 저장소

![자료구조 2](images/ds-2.svg)

*그림 4. 콘솔 화면 좌표 (X, Y)에 대응하는 문자 버퍼와 ANSI 색상 버퍼의 2차원 격자 구조*

- **담는 것:** 콘솔 해상도(`Height × Width`)의 각 셀에 그려질 단일 문자(`char`)와 해당 문자의 ANSI 색상 코드(`string`)를 저장합니다.
- **쓰는 클래스:** `ConsoleRenderer`
- **고른 이유:** 가변 길이 리스트(`List<List<char>>`)는 매 프레임 동적 할당과 GC(가비지 컬렉션) 부하를 유발하지만, 고정 크기 2차원 배열은 연속된 메모리 공간을 재사용하며 화면 좌표 `(x, y)`에 $O(1)$로 직접 접근해 겹치는 오브젝트(깊이 정렬)를 덮어쓰기에 가장 적합하기 때문입니다.
- **주요 연산과 시간 복잡도:**
  - 특정 좌표 문자/색상 기록 (`_buffer[y, x] = ch`): $O(1)$
  - 프레임 초기화 (`Clear`) 및 전체 버퍼 순회 출력 (`Render`): $O(W \times H)$ (화면 너비 × 높이)

```csharp
private readonly char[,] _buffer;
private readonly string[,] _colorBuffer;

public void DrawText(int x, int y, string text, string ansiColor)
{
    if (y < 0 || y >= _height) return;
    for (int i = 0; i < text.Length; i++)
    {
        int px = x + i;
        if (px >= 0 && px < _width)
        {
            _buffer[y, px] = text[i];
            _colorBuffer[y, px] = ansiColor;
        }
    }
}
```

#### ③ 동적 배열 (`List<T>`) — 엔티티 컴포넌트 관리 및 3D Z축 깊이 정렬

![자료구조 3](images/ds-3.svg)

*그림 5. 3D 깊이(Z) 내림차순 정렬을 통해 멀리 있는 객체부터 먼저 그리는 List 렌더링 구조*

- **담는 것:** `Entity`에 부착된 `Component` 목록 및 `GameplayScene`에서 화면에 그릴 활성 엔티티(`Player`, `Enemy` 등) 목록을 담습니다.
- **쓰는 클래스:** `Entity`, `GameplayScene`
- **고른 이유:** 전투 중 적이 처치되어 제거되거나 투사체가 추가되는 등 개체 수가 유동적으로 변하므로 크기 조절이 자유로운 `List<T>`를 선택했으며, 내장 정렬(`Sort`)을 이용해 매 프레임 Z축 깊이 정렬을 손쉽게 수행할 수 있기 때문입니다.
- **주요 연산과 시간 복잡도:**
  - 컴포넌트/엔티티 추가 (`Add`): 분할 상환 $O(1)$
  - 깊이 정렬 (`Sort`): 평균 $O(N \log N)$ ($N$: 화면 내 활성 엔티티 수)

```csharp
var renderList = new List<Entity> { _player };
renderList.AddRange(_enemies);
// 멀리 있는 객체(Z값이 큰 객체)가 먼저 그려지도록 내림차순 정렬
renderList.Sort((a, b) => b.Position.Z.CompareTo(a.Position.Z));
```

---

### 3-2. 알고리즘

#### ① 계층형 우선순위 상태 머신 (Hierarchical Priority FSM) — 21가지 액션 상태 전이 제어

![알고리즘 1](images/algo-1.svg)

*그림 6. Any State → Defense → Offense → Airborne → Locomotion 순으로 평가하는 상태 머신 전이 흐름*

- **문제:** 공격 중 피격, 조준(`Z` 유지) 중 필살기(`X+C`), 달리기 중 대쉬 점프(`V`), 막기 성공 후 반격 등 복합 키 입력이 동시에 발생할 때 어떤 상태를 우선 적용할지 결정해야 합니다.
- **단계:**
  1. **Any State 검사:** 피격 경직(`Hit`)이나 공격·착지 후딜레이 상태라면 경직 타이머(`_stateTimer`)만 감소시키고 다른 이동/공격 입력을 차단합니다.
  2. **Defense 검사:** `Guard_Success` 상태면 타이밍과 무관하게 `X` 또는 `C` 입력 시 즉시 `Counter_Attack`으로 전이하며, 일반 지상 상태에서는 `X+C` 홀드 및 게이지 잔량을 확인해 `Guard_Loop`를 유지합니다.
  3. **Offense (조준/필살기) 검사:** 지상에서 `Z` 키를 유지 중이면 `Aim` / `Aim_Walk`로 전환하고, 이 상태에서 `X+C`가 동시에 눌리면 `Ultimate`(필살기)로 전이합니다.
  4. **Airborne & Locomotion 검사:** 공중(`Position.Y > 0`)이면 낙하(`VelocityY < 0`) 및 공중 약·강공격을 처리하고, 지상에서는 점프 선딜레이(`Crouch_Jump` / `Crouch_DashJump`) 또는 걷기/달리기/대기를 결정합니다.
- **쓰는 곳 (`클래스 · 메서드`):** `PlayerController.Update()`, `PlayerController.ChangeState()`
- **시간 복잡도:** $O(1)$ (매 프레임 고정된 분기 조건 평가)
- **실제 게임과 다른 점:** 상용 3D 게임 엔진(Unity Animator 등)은 블렌드 트리와 애니메이션 커브 이벤트를 사용하지만, 콘솔 환경에서는 상태별 고정 지속 시간(`_stateTimer`)과 프레임 단위 조건 분기로 경량화하여 구현했습니다.

```csharp
if (isGrounded && Input.GetKey(ConsoleKey.Z))
{
    if (Input.GetKey(ConsoleKey.X) && Input.GetKey(ConsoleKey.C))
    {
        ChangeState(ActionState.Ultimate, 0.5f);
        return;
    }
    ChangeState(moving ? ActionState.Aim_Walk : ActionState.Aim);
    HandleMovement(dt, 4f);
    return;
}
```

#### ② 슬라이딩 윈도우 더블 탭 감지 알고리즘 — 달리기 및 대쉬 점프 판별

![알고리즘 2](images/algo-2.svg)

*그림 7. 연속된 두 번의 KeyDown 타임스탬프 간격($\Delta t < 0.25\text{s}$)을 비교해 달리기를 판정하는 과정*

- **문제:** 방향키를 한 번 누르면 걷기(`Walk`), 짧은 시간 안에 두 번 연속 누르면 달리기(`Run`)로 구분하고, 달리기 중 점프 시 대쉬 점프(`Crouch_DashJump` → `Jump_Dash`)로 연결해야 합니다.
- **단계:**
  1. 매 프레임 키의 이전 상태(`_prev`)와 현재 상태(`_curr`)를 비교해 키가 막 눌린 순간(`GetKeyDown`)을 포착합니다.
  2. 현재 누적 게임 시간(`Time.TotalTime`)에서 해당 키의 마지막 입력 시각(`_lastTapTime[key]`)을 뺀 경과 시간($\Delta t$)을 계산합니다.
  3. $\Delta t < 0.25\text{초}$ 이면 더블 탭 플래그(`_doubleTapped[key] = true`)를 활성화하고, 현재 시각을 `_lastTapTime[key]`에 갱신합니다.
- **쓰는 곳 (`클래스 · 메서드`):** `InputManager.Update()`, `PlayerController.HandleLocomotion()`
- **시간 복잡도:** $O(K)$ ($K$: 추적 중인 키 개수, 상수 $11$개이므로 실질적 $O(1)$)
- **실제 게임과 다른 점:** 키보드 하드웨어의 OS 반복 입력(Key Repeat)이 발생하지 않도록 `GetKeyDown`(눌림 에지 트리거) 시점에만 타임스탬프를 비교합니다.

```csharp
if (GetKeyDown(key))
{
    float now = Time.TotalTime;
    if (now - _lastTapTime.GetValueOrDefault(key, -1f) < 0.25f)
        _doubleTapped[key] = true;
    _lastTapTime[key] = now;
}
```

#### ③ 스프라이트 동적 동기화 3D AABB 충돌 검사 — 아스키 크기 연동 타격/피격 판정

![알고리즘 3](images/algo-3.svg)

*그림 8. 현재 스프라이트의 가로·세로 크기에 맞춰 갱신된 3D 경계 상자(AABB) 간 겹침 판정*

- **문제:** 캐릭터가 대기(`Idle`)할 때와 필살기/강공격을 시전할 때 아스키 스프라이트의 크기가 달라지므로, 고정된 충돌 박스 대신 스프라이트 크기에 맞춘 3차원(X, Y, Z) 충돌 판정이 필요합니다.
- **단계:**
  1. `SpriteColliderComponent.SyncWithSprite()`가 현재 재생 중인 `string[]` 스프라이트의 줄 수(`Height`)와 전각 문자 폭을 반영한 최대 문자열 길이(`Width`)를 계산해 콜라이더 크기를 갱신합니다.
  2. 공격 판정 시 공격자 히트박스 $A$와 피격자 콜라이더 $B$의 중심 좌표 차이를 계산합니다.
  3. X축(좌우), Y축(점프 높이), Z축(깊이) 세 축 모두에서 중심 간 거리의 2배가 두 박스의 너비/높이/깊이 합보다 작은지 검사하여 모두 참이면 충돌로 판정합니다.
- **쓰는 곳 (`클래스 · 메서드`):** `SpriteColliderComponent.SyncWithSprite()`, `SpriteColliderComponent.Intersects()`
- **시간 복잡도:**
  - 콜라이더 크기 동기화: $O(R \times C)$ ($R$: 스프라이트 행 수, $C$: 열 수, 매우 작은 상수 크기)
  - 두 객체 간 AABB 교차 검사: $O(1)$
- **실제 게임과 다른 점:** 회전 행렬이 적용되는 OBB(Oriented Bounding Box) 대신 축에 정렬된 3D AABB와 고정 깊이(`Depth`)를 사용하여 콘솔 환경에서도 빠르고 직관적인 타격 판정을 구현했습니다.

```csharp
public bool Intersects(SpriteColliderComponent other)
{
    var a = Owner.Position;
    var b = other.Owner.Position;

    bool xOverlap = Math.Abs(a.X - b.X) * 2 < (Width + other.Width);
    bool yOverlap = Math.Abs(a.Y - b.Y) * 2 < (Height + other.Height);
    bool zOverlap = Math.Abs(a.Z - b.Z) * 2 < (Depth + other.Depth);

    return xOverlap && yOverlap && zOverlap;
}
```

#### ④ ANSI 이스케이프 이중 버퍼링 & 화가 알고리즘 (Painter's Algorithm) — 화면 밀림 없는 3D 투영

![알고리즘 4](images/algo-4.svg)

*그림 9. Z축 깊이 정렬 후 2D 버퍼에 기록하고 \x1b[H 커서 복귀로 일괄 출력하는 렌더링 파이프라인*

- **문제:** `Console.Clear()`를 매 프레임 호출하면 콘솔 화면이 심하게 깜빡이고 스크롤이 밀리며, 3D 공간의 앞뒤(`Z`) 원근감을 2D 터미널에 표현해야 합니다.
- **단계:**
  1. 모든 활성 엔티티를 `Z` 좌표 내림차순으로 정렬(화가 알고리즘)하여 화면 안쪽(멀리 있는 객체)부터 앞쪽(가까운 객체) 순서로 버퍼에 덮어씁니다.
  2. 3D 좌표 `(X, Y, Z)`를 2D 콘솔 화면 좌표 $(X_{screen} = X,\; Y_{screen} = Y_{base} - Z - Y - Height)$로 변환해 바닥 그림자와 스프라이트를 `_buffer`에 기록합니다.
  3. `StringBuilder`로 ANSI 커서 홈 복귀 시퀀스(`\x1b[H`)와 전체 화면 문자열을 하나로 조립한 뒤 `Console.Write()`를 프레임당 단 1회 호출합니다.
- **쓰는 곳 (`클래스 · 메서드`):** `GameplayScene.Render()`, `ConsoleRenderer.Render()`
- **시간 복잡도:** $O(N \log N + W \times H)$ ($N$: 엔티티 수, $W \times H$: 콘솔 버퍼 해상도)
- **실제 게임과 다른 점:** 픽셀 단위 깊이 버퍼(Z-Buffer)를 사용하는 GPU 파이프라인 대신, 오브젝트 단위로 정렬 후 덮어쓰는 화가 알고리즘(Painter's Algorithm)을 적용해 문자 기반 콘솔에 최적화했습니다.

---

### 3-3. 한눈에 정리

| 이름 | 구분 | 쓰는 곳 | 시간 복잡도 | 한 줄 이유 |
| --- | --- | --- | --- | --- |
| `Dictionary<TKey, TValue>` | 자료구조 | `SpriteAnimator`, `InputManager` | 평균 $O(1)$ | 21개 액션 상태별 스프라이트와 키 입력 이력을 즉시 조회하기 위해 사용 |
| 2차원 고정 배열 (`char[,]`) | 자료구조 | `ConsoleRenderer` | 접근 $O(1)$ / 출력 $O(WH)$ | GC 부하 없이 콘솔 화면 좌표 `(x, y)`에 직접 문자를 덮어쓰기 위해 사용 |
| `List<T>` | 자료구조 | `Entity`, `GameplayScene` | 추가 $O(1)$ / 정렬 $O(N \log N)$ | 유동적인 엔티티·컴포넌트 관리 및 Z축 깊이 정렬을 수행하기 위해 사용 |
| 계층형 우선순위 FSM | 알고리즘 | `PlayerController` | $O(1)$ | 피격·방어·조준·공중·이동 순으로 우선순위를 평가해 복합 키 충돌을 방지 |
| 슬라이딩 윈도우 더블 탭 | 알고리즘 | `InputManager` | $O(1)$ | $0.25\text{초}$ 이내 연속 방향키 입력을 판별해 달리기 및 대쉬 점프로 연결 |
| 스프라이트 동기화 3D AABB | 알고리즘 | `SpriteColliderComponent` | $O(1)$ | 애니메이션마다 변하는 아스키 아트 크기에 맞춰 3차원 충돌 박스를 실시간 판정 |
| ANSI 더블 버퍼 & 화가 알고리즘 | 알고리즘 | `ConsoleRenderer`, `GameplayScene` | $O(N \log N + WH)$ | Z축 깊이 정렬 후 `\x1b[H` 일괄 출력으로 3D 원근감 표현과 화면 밀림 방지 |


## 4. 참고 자료

- 그림 1: (캡처한 곳 / 이미지 출처)
- (참고한 글 · 영상 · 문서)
