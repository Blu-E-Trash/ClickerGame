# 피버 모드 확정 정의서

`spec-original.md`를 바탕으로 정한 규칙이다. 기획 값은 교안 31장의 답을 따랐다.

## 규칙

| 항목 | 확정 내용 |
| --- | --- |
| 게이지를 채우는 것 | 손으로 누른 클릭(`ClickType.Manual`)만. 오리의 공격은 채우지 않는다. |
| 채우는 양 | 1클릭에 1칸. 30번 누르면 가득 찬다(3%, 6% … 정수 나눗셈). |
| 시작 | 30번째 클릭에서 피버가 시작된다. 이 클릭의 대미지는 평소대로다. |
| 대미지 | 피버 중 손 클릭과 오리 공격 모두 2배. 골드도 2배로 오른다(골드 = 대미지). |
| 피버 중 클릭 | 게이지를 더 채우지 않는다. |
| 지속 | 10초. 게이지는 남은 시간에 맞춰 줄어든다. |
| 피버 중 표시 | 게이지 그림을 `FeverGaugeFill_Fever`로 바꾸고 글자는 `MAX!`, `Banner`를 켠다. |
| 끝 | 게이지가 0%로 비고 배너가 꺼진다. 다음 클릭부터 다시 모은다. |
| 저장 | 하지 않는다. 씬을 다시 열면 0%부터다. |

## 구조

| 파일 | 역할 |
| --- | --- |
| `Ingame/Fever/FeverSpec`, `FeverSpecSO` | 기획 값(30번, 10초, 2배). 에셋은 `Assets/11.ScriptableObjects/FeverSpec.asset` |
| `Ingame/Fever/Fever`, `IReadOnlyFever` | 규칙 엔티티. 시간은 `Tick(seconds)`로 받아 EditMode로 테스트한다 |
| `Ingame/Fever/FeverManager` | 싱글톤. `Update`에서 `Tick(Time.deltaTime)`, 바뀌면 `OnFeverChanged` |
| `Ingame/Capybara/Capybara.Hit` | 배수를 충전보다 먼저 읽어 곱하고, 손 클릭만 `TryCharge` |
| `UI/Fever/UI_FeverGauge` | 이벤트가 올 때만 Fill, Percent, Banner를 맞춘다 |

## 이번에 넣지 않는 것

- 피버 진행 저장, 피버 시작 연출·효과음, 백그라운드 동안의 시간 흐름 보정
