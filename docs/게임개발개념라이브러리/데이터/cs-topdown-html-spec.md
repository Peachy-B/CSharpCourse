# CS: TOP-DOWN TACTICAL — JSON 기반 HTML UI 렌더링 명세서 (Specification)

## 1. 개요 (Overview)
본 문서는 `cs-topdown-game-data.json` 데이터 스키마를 파싱하여 웹 브라우저 상에 **전술 탑다운 슈팅 게임의 화면(HUD, 타이틀 메뉴, 무기 상점, 라운드 결과창, 게임 캔버스)**을 동적으로 생성하고 바인딩하는 HTML/DOM 렌더링 명세서입니다.

---

## 2. 화면 상태별 레이아웃 구조 (Screen States)

게임의 `gameState` 값에 따라 4개의 주요 UI 레이어(`<div>`)의 `display` 또는 `hidden` 속성을 전환합니다.

| 상태 (`gameState`) | 대상 컨테이너 ID | 주요 역할 | JSON 데이터 소스 |
| :--- | :--- | :--- | :--- |
| **`MENU`** | `#screen-menu` | 게임 타이틀, 난이도 선택, 미션 시작 | `gameConfig`, `difficultyModules` |
| **`BUY`** | `#screen-buy` | 라운드 준비 상점 (무기/방어구 구매) | `armory.weapons`, `armory.equipment`, `rounds` |
| **`PLAY`** | `#screen-hud` & `#game-canvas` | 인게임 실시간 HUD 및 SAT 물리 캔버스 | `player`, `equippedWeapon`, `rounds` |
| **`WON`** | `#screen-won` | 라운드 승리 결과, 처치 수 및 보상 정산 | `rounds[i].roundWinBonus`, `player` |

---

## 3. UI 컴포넌트별 상세 DOM 및 데이터 바인딩 명세

### 3.1. 메인 메뉴 (`#screen-menu`)
게임 최초 로드 시 표시되며, 난이도 모듈 버튼을 동적으로 생성합니다.

* **타이틀 및 서브타이틀**
  * `<h1>`: `gameConfig.title` (`"CS: TOP-DOWN TACTICAL"`)
  * `<p>`: `"SAT Collision Physics • Tactical Juice • Difficulty Modules"`
* **난이도 선택 버튼 그룹 (`#difficulty-selector`)**
  * `Object.keys(difficultyModules)` (`EASY`, `NORMAL`, `HARD`)를 순회하며 `<button>` 요소를 생성합니다.
  * 각 버튼에 `data-difficulty="{KEY}"` 속성을 부여하고, 기본 선택값은 `NORMAL` (`class="active"`)로 지정합니다.
* **조작법 안내 (`#controls-guide`)**
  * `gameConfig.controls` 객체를 매핑하여 출력합니다: `WASD: Move | Mouse: Aim & Fire | R: Reload`
* **시작 버튼 (`#btn-mission-start`)**
  * 클릭 시 선택된 난이도를 `GameManager.startMission(difficulty)`에 전달하고 상태를 `PLAY`로 전환합니다.

```html
<!-- 생성 예시 -->
<section id="screen-menu" class="overlay-panel">
  <h1 id="game-title">CS: TOP-DOWN TACTICAL</h1>
  <p class="subtitle">SAT Collision Physics • Tactical Juice • Difficulty Modules</p>
  <div id="difficulty-selector">
    <button data-difficulty="EASY">EASY</button>
    <button data-difficulty="NORMAL" class="active">NORMAL</button>
    <button data-difficulty="HARD">HARD</button>
  </div>
  <button id="btn-mission-start" class="primary-btn">MISSION START</button>
  <div id="controls-guide">WASD: Move | Mouse: Aim & Fire | R: Reload</div>
</section>
```

---

### 3.2. 인게임 HUD (`#screen-hud`)
`PLAY` 상태에서 캔버스(`#game-canvas`) 위에 `pointer-events: none`으로 오버레이되는 실시간 상태 표시줄입니다.

* **상단 좌측 (라운드 정보)**
  * `#hud-round`: `"ROUND {rounds[current].roundNumber} ({difficulty})"`
  * `#hud-enemies`: `"ENEMIES: {enemiesRemaining}"` (초기값: `rounds[current].enemiesCount`)
* **상단 우측 (보유 자금)**
  * `#hud-cash`: `"$ {player.cash}"` (초기값: `gameConfig.startingCash` -> `$ 800`)
* **하단 좌측 (생존 스탯)**
  * `#hud-vitals`: `"HP: {player.hp} | ARMOR: {player.armor}"` (초기값: `HP: 100 | ARMOR: 0`)
* **하단 우측 (무기 및 탄약 상태)**
  * `#hud-weapon-name`: `player.equippedWeapon.name` (초기값: `"USP-S"`)
  * `#hud-ammo`: `"{currentAmmo} / {maxAmmo}"` (초기값: `"12 / 12"`)
  * `#hud-reload-alert`: `isReloading === true`일 때만 표시 (`"RELOADING... [R]"`)

---

### 3.3. 전술 무기고 상점 (`#screen-buy`)
라운드 시작 전 준비 단계(`BUY`)에서 JSON의 `armory` 배열을 순회해 카드를 동적으로 렌더링합니다.

* **헤더 영역**
  * 타이틀: `"BUY MENU (TACTICAL ARMORY)"`
  * 잔액 표시 (`#buy-cash-display`): `"ROUND {roundNumber} PREPARATION CASH: $ {player.cash}"`
* **방어구 슬롯 (`#armory-equipment-list`)**
  * `armory.equipment` 배열의 각 항목(`kevlar_vest`)을 카드로 생성합니다.
  * 표시 정보: `name` (`Kevlar Vest`), `armorValue` (`+100 ARMOR`), `price` (`$650`).
  * **비활성화 조건**: `player.cash < item.price` 또는 `player.armor >= item.armorValue`일 경우 버튼에 `disabled` 속성 추가.
* **무기 카탈로그 (`#armory-weapon-list`)**
  * `armory.weapons` 배열을 순회하여 카드를 생성합니다.
  * 표시 정보: `name`, `category`, `damage`, `magazineSize`, `price`.
  * **상태 표시**:
    * 현재 장착 중인 무기(`player.equippedWeapon.id === weapon.id`): `"EQUIPPED"` 배지 표시 및 구매 버튼 비활성화.
    * 잔액 부족(`player.cash < weapon.price`): 카드에 `.insufficient-funds` 클래스 적용 및 버튼 비활성화.
* **출격 버튼 (`#btn-deploy`)**
  * 텍스트: `"DEPLOY TO ROUND"`
  * 클릭 시 `gameState`를 `PLAY`로 변경하고 라운드를 개시합니다.

```html
<!-- 무기 카드 동적 생성 템플릿 예시 -->
<div class="armory-card" data-weapon-id="ak_47">
  <div class="card-header">
    <span class="weapon-name">AK-47</span>
    <span class="weapon-category">RIFLE</span>
  </div>
  <div class="weapon-stats">DMG: 48 | MAG: 30</div>
  <button class="btn-buy" data-price="2700">$ 2,700</button>
</div>
```

---

### 3.4. 라운드 승리 정산창 (`#screen-won`)
적 전멸(`enemiesRemaining === 0`) 시 `WON` 상태로 전환되며 표시됩니다.

* **헤더**: `"ROUND WON"`
* **정산 내역 리스트**
  * 처치 수 (`#won-eliminations`): `"Eliminations: {player.eliminations}"`
  * 라운드 보너스 (`#won-bonus`): `"Round Bonus: +${rounds[current].roundWinBonus}"`
  * 최종 잔액 (`#won-balance`): `"Total Balance: ${player.cash}"`
* **다음 단계 버튼 (`#btn-proceed-armory`)**
  * 텍스트: `"PROCEED TO ARMORY"`
  * 클릭 시 다음 라운드 인덱스로 이동하고 `BUY` 화면을 렌더링합니다.

---

## 4. 이벤트 및 동적 렌더링 규칙 (Rendering Rules)

1. **단방향 데이터 흐름 (State -> DOM)**
   * 게임 로직(피격, 발사, 재장전, 구매)은 오직 데이터 모델(`Player`, `Weapon`, `GameManager`)의 상태만 변경합니다.
   * 상태 변경 직후 `UIManager.sync(gameState)` 메서드를 호출하여 해당 화면의 텍스트와 버튼 활성화 여부만 갱신합니다.
2. **숫자 포맷팅**
   * 화폐 단위는 항상 `$ ` 접두사를 붙이며, 천 단위 콤마 또는 정수형으로 표기합니다 (예: `$ 800`).
3. **긴급 상태 시각 피드백 (CSS 클래스 토글)**
   * `player.hp <= 25`: `#hud-vitals`에 `.text-danger` 클래스 추가 (붉은색 강조).
   * `weapon.currentAmmo <= 3`: `#hud-ammo`에 `.ammo-low` 클래스 추가.
   * `weapon.isReloading === true`: `#hud-reload-alert`의 `hidden` 속성 제거 및 깜빡임 애니메이션 적용.
