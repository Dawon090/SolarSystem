# SolarSystemScene 작업 내용

## 씬

- 씬 경로: `Assets/Scenes/SolarSystemScene.unity`
- 씬에 `Solar System Simulation` 오브젝트와 `SolarSystemSimulation` 컴포넌트를 연결했습니다.
- Play 모드 진입 시 천체와 카메라, 조명, 궤도선을 생성합니다.

## 시뮬레이션 구성

- 태양을 중심으로 수성, 금성, 지구가 공전합니다.
- 달은 지구를 중심으로 공전하며 지구의 공전 움직임도 함께 따라갑니다.
- 천체별 색상과 크기를 지정하고, 궤도선과 이름표를 표시합니다.
- 태양의 발광 표현과 태양광, 보조 방향광을 추가했습니다.
- 행성과 태양은 자전 애니메이션을 합니다.

## 속도 설정

`SolarSystemSimulation` 컴포넌트의 `timeScale` 값으로 전체 애니메이션 속도를 조절할 수 있습니다. `animate`를 끄면 공전과 자전이 멈춥니다.

## 실행 확인

- Unity Editor에서 `SolarSystemScene`을 Play 모드로 실행했습니다.
- 게임 화면에 태양, 수성, 금성, 지구, 달과 궤도가 표시되는 것을 확인했습니다.
- 확인 시점에 Unity Console 오류 및 경고는 없었습니다.
- 실행 화면 캡처: `Assets/Screenshots/screenshot-20261223-221240.png`

## 주요 파일

- `Assets/Scenes/SolarSystemScene.unity`
- `Assets/Scripts/SolarSystemSimulation.cs`
- `Assets/Screenshots/screenshot-20261223-221240.png`

![SolarSystemScene 실행 화면](Assets/Screenshots/screenshot-20261223-221240.png)
