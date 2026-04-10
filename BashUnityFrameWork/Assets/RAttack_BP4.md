본 프로젝트 **[Kinetic Karma]**의 물리 법칙과 RPG 규칙을 하나로 묶는 **[최종 확정 시스템 명세서]**를 작성합니다. 이 문서는 단순한 기능의 나열이 아니라, '물리적 인과관계'가 어떻게 '게임의 문법'으로 변환되는지를 정의하는 마스터 가이드입니다.

---

# [Kinetic Karma] 통합 시스템 확정 명세서

## 1. 턴 라이프사이클 (The Physics-Turn Pipeline)
본 게임의 턴은 시간이 아닌 **'에너지의 소멸'**을 기준으로 순환합니다. 

### 1.1. 유한 상태 머신(FSM) 단계
1.  **초기화 단계 (Upkeep Phase):** 
    *   턴 시작 유닛의 AP 회복 및 `StatusEffect` 정산 (독, 재생 등).
    *   지형지물(장판)에 의한 영향 선제 적용.
2.  **의사결정 단계 (Planning Phase):** 
    *   플레이어 조작(조준, 스킬 선택) 단계.
    *   $WIS$(정신)와 $DEX$(민첩) 수치에 따른 **실시간 궤적 프리뷰** 노이즈 생성.
3.  **물리 실행 단계 (Simulation Phase):** 
    *   `AddImpulse` 실행. 유닛의 $CoM$(무게중심)과 힘의 벡터를 계산하여 실제 물리 이동 발생.
4.  **에너지 정착 단계 (Settling Phase):** 
    *   **핵심:** 필드 내 모든 `Rigidbody`의 $v < 0.05$일 때까지 턴 종료 유예.
    *   물리적 연쇄 충돌이 완전히 끝날 때까지 관찰 모드 유지.
5.  **결과 정산 단계 (Resolution Phase):** 
    *   최종 정지 위치에서의 환경 반응(낙사 판정, 타일 파손, 화학 태그 폭발) 처리.
    *   사망/추락 유닛을 턴 오더에서 제거 후 다음 순서로 이양.

---

## 2. 행동 경제학: AP(Action Point) 시스템
모든 물리적 행위는 수치화된 비용을 지불합니다. 

### 2.1. 가변 비용 공식
*   **기본 이동 (Flick):** 가하는 힘($F$)의 크기에 비례하여 AP 소모.
    *   $AP_{cost} = \alpha \cdot F + \text{BaseCost}$ (단, $\alpha$는 유닛의 무게 $m$에 반비례).
*   **스킬 사용:** 각 스킬 템플릿에 정의된 고정 AP 소모.
*   **정밀 제동 (Active Brake):** 이동 중 멈추기 위해 $DEX$ 수치를 소모하여 AP를 실시간 차감.

### 2.2. 자원 전략
*   **Overdrive:** 현재 AP보다 더 큰 힘을 사용 가능하나, 초과분만큼 다음 턴 AP가 마이너스 처리되거나 유닛 내구도(HP)가 손상됨.
*   **Conservation:** AP를 남기고 턴을 마칠 경우, $DEX$ 수치에 보너스를 받아 다음 충돌 시 넉백 저항력을 얻음.

---

## 3. UX 및 정보 시각화 (The Sensory Layer)
이머시브 심의 복잡한 물리 계산을 플레이어에게 직관적으로 전달하는 장치입니다.

### 3.1. 동역학적 궤적 가이드 (Kinetic Guide)
*   **예상 경로:** 점선으로 표시되나, $WIS$(정신) 수치가 낮으면 점선이 흔들리거나 두꺼워져 불확실성을 표현.
*   **충격 예상 지점:** 충돌 시 예상되는 상대 속도($v_{rel}$)를 색상(청색: Contact, 적색: Strike)으로 미리 알림.

### 3.2. 상황별 라디얼 메뉴 (Contextual UI)
*   유닛 간 거리가 가깝고 상대 속도가 낮은 `Contact Mode` 발생 시, 유닛 주변에 원형 메뉴 활성화.
*   [소매넣기, 루팅, 구조, 세뇌] 등 물리적 결착 상태에서만 가능한 특수 명령 가시화.

---

## 4. 수직 트리 구조 전장 (Vertical Descent System)
전장은 단층이 아닌, 하향식 트리 구조의 거대 탑입니다.

### 4.1. 추락: 실패가 아닌 전이
*   **Void Detection:** 타일 밖으로 추락 시 `VerticalLevelDirector`가 유닛 데이터를 하위 맵 노드로 전송.
*   **Impact Landing:** 하위 층 도착 시 $m \cdot \Delta h$(질량$\times$높이)에 비례한 충격을 입고 `Downed(빈사)` 상태로 전환.

### 4.2. 하층 생태계 (The Underground)
*   추락한 유닛은 해당 층에 상주하는 NPC나 플레이어의 '물리적 자원'으로 간주됨.
*   **도축(Butchery):** 사망한 유닛의 부품을 뜯어내어 자신의 소켓에 부착 (질량/스탯 보정).
*   **협상/세뇌:** 빈사 상태의 유닛을 구조하거나 정신을 오염시켜 아군으로 편입.

---

## 5. 상태 효과 및 버프/디버프 파이프라인
상태 이상은 물리 파라미터를 변조하는 **'레이어 방식'**으로 정산됩니다.

| 우선순위 | 레이어 이름 | 처리 내용 | 예시 |
| :--- | :--- | :--- | :--- |
| **P0** | **Identity** | 유닛 고유 특성 및 패시브 | '기계' 태그 (전기 데미지 취약) |
| **P1** | **Additive** | 고정 수치 가감 | '과적' (Mass +20kg) |
| **P2** | **Multiplicative** | 비율 수치 가변 | '아드레날린' (STR x1.5) |
| **P3** | **Override** | 수치 강제 고정 | '빙결' (Friction = 0) |
| **P4** | **Decay** | 시간에 따른 감쇄 적용 | '흥분' (매 턴 STR 증가폭 감소) |

---

## 6. 개발 AI를 위한 아키텍처 통합 지시

> ### [Systemic Specification: Final Architecture Integration]
>
> **1. Unified Turn & Physics Logic**
> - `TurnStateManager`는 `Settling Phase`를 핵심 루프로 가져야 합니다. 모든 유닛의 `Rigidbody.IsSleeping()` 혹은 `velocity.magnitude < threshold`를 체크하여 시뮬레이션을 정산하십시오.
>
> **2. AP-Driven Impulse Control**
> - 플레이어의 드래그 입력값을 유닛의 `CurrentAP`와 대조하여 실행 가능 여부를 판단하고, 소모량을 시각화하는 `APGaugeUI`를 연동하십시오.
>
> **3. Multi-Floor Transition (The Fall)**
> - 유닛의 Y축 좌표가 일정 수준 이하로 떨어지면 `LevelNodeTree`를 참조하여 다음 스테이지로 유닛 오브젝트를 이동(DontDestroyOnLoad 활용)시키고, 착지 데미지 이벤트를 발생시키십시오.
>
> **4. Status Effect Pipeline**
> - 유닛의 최종 물리값($m, STR, DEX$)을 반환하기 전, `StatusManager`에 등록된 P0~P4 우선순위 효과들을 순차적으로 적용하는 **Pipe-and-Filter 패턴**을 구현하십시오.

