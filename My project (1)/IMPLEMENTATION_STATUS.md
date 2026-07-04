# 대장장이 이야기 1차 재구현 상태

## 구현 방향

이번 구현은 3D 무기 제작이나 전투 시스템이 아니라, 2D 설계도 기반의 검 제작 사이클을 작게 검증하기 위한 첫 버전이다.

핵심 목표는 다음 한 사이클이 실제로 이어지는 것이다.

의뢰 수락 -> 설계도 그리기 -> 재료 선택 -> 가열 -> 망치질 -> 연마 -> 도색 -> 서명 -> 검 완성 -> 납품 -> 평가 -> 검 기록 저장

## 현재 구현된 것

- 실행 시 `BlacksmithStoryBootstrapper`가 런타임 오브젝트를 자동 생성한다.
- `BlacksmithCycleUI`가 임시 중앙 패널 UI를 표시한다.
- `CommissionManager`가 기본 의뢰 3개를 제공한다.
- `CraftingCycleManager`가 제작 단계를 순서대로 진행한다.
- 2D 설계도는 중앙 패널에서 점을 찍고 선으로 연결하는 방식이다.
- 재료 선택, 가열, 망치질, 연마, 도색, 서명 단계를 간단한 수치 입력으로 처리한다.
- `SwordStatCalculator`가 검 스탯과 평가 문장을 계산한다.
- `SwordRecordManager`가 완성된 검 기록을 JSON DTO로 저장한다.
- `SwordStoryGenerator`가 완성된 검 데이터를 바탕으로 템플릿 이야기 하나를 생성한다.
- 생성된 이야기는 검을 무기가 아니라 작품으로 취급하며, 저장 DTO에 함께 기록된다.
- 기존 저장 기록에 이야기가 없으면 로드 시 저장된 스탯과 설계도 좌표를 바탕으로 자동 보강한다.

## 저장

검 기록은 Unity의 `Application.persistentDataPath` 아래 `sword-records.json`에 저장된다.

저장 DTO:

- `SwordRecordDto`
- `SwordRecordListDto`
- `BlueprintPointDto`

저장되는 이야기 필드:

- `generatedStoryText`
- `storyTemplateIndex`
- `bladeShape`
- `balanceType`
- `craftQuality`
- `ownerType`
- `placeName`
- `eventName`
- `endingType`
- `grade`
- `totalScore`

## 코드 구조

- `Assets/Scripts/Bootstrap`
  - 런타임 자동 생성
- `Assets/Scripts/Data`
  - 제작 단계, 의뢰, 재료, 검 스탯, 완성 검 데이터
- `Assets/Scripts/DTO`
  - 저장 전용 데이터
- `Assets/Scripts/Calculators`
  - 검 스탯, 평가, 템플릿 이야기 생성
- `Assets/Scripts/Managers`
  - 의뢰, 제작 진행, 기록 저장
- `Assets/Scripts/UI`
  - 임시 중앙 패널 UI

## 의도적으로 구현하지 않은 것

- 전투 시스템
- 3D 검 메시 생성
- 2D 외곽선 돌출
- 복잡한 물리 시뮬레이션
- 복잡한 금속공학 시뮬레이션
- 대량 리소스 제작
- 최종 UI 디자인
- 명검, 기술서, 유행 시스템

## 이야기 생성

현재 검 데이터에서 직접 채우는 값:

- 검 이름
- 재료 이름
- 총점
- 등급
- 설계도 점 개수 기반 날 형태
- 스탯 기반 균형과 제작 품질

현재 검 데이터에 없는 값은 규칙 기반 임의 선택으로 채운다.

- 소유자 유형
- 장소
- 사건
- 결말

## 테스트 상태

코드 파일 작성과 정적 검토를 완료했다.

Unity 배치 모드에서 스크립트 컴파일을 통과했다.

Unity Editor에서 플레이 모드로 신규 이야기 저장까지 수동 검증하는 것은 아직 하지 않았다.

## 다음 작은 구현 후보

1. 저장된 검 기록을 UI에서 다시 읽어 목록으로 표시한다.
2. 저장된 이야기 기록을 UI에서 다시 읽어 보여준다.
3. 설계도 점 데이터를 더 명확한 칼날/손잡이 구분 데이터로 분리한다.
4. 의뢰 조건을 ScriptableObject로 옮겨 Inspector 편집성을 높인다.
