# KED Progression

Unity 6000.3 · UPM `com.ked.progression` · 0.1.0

[정본 소스](https://github.com/123456789qwaszx/ked-presentation-runtime/tree/6d081bd3daf716bbb37543cdcd3c502359cd6b95/Assets/Ked.Progression)를 기준으로 공개 API, 어셈블리 이름과 Unity GUID를 유지한다. 수정은 정본에 먼저 반영하고 패키지에서 동일한 소스를 검증한다.

## 설치

이 저장소를 Unity로 열면 `Packages/com.ked.progression`을 내장 패키지로 인식한다.
다른 프로젝트에서는 Package Manager의 **Install package from disk**로 이 폴더의 `package.json`을 선택하거나 아래 주소를 **Install package from git URL**에 넣는다.

```text
https://github.com/123456789qwaszx/ked-progression-runtime.git?path=/Packages/com.ked.progression#sync/presentation-6d081bd
```

배포용 프로젝트에서는 `#` 뒤에 이 패키지 저장소의 40자리 커밋 SHA를 넣어 버전을 고정한다.
기존 `Assets/Ked.Progression`의 런타임 소스와 패키지를 동시에 넣으면 같은 어셈블리와 GUID가 중복된다. 교체 전 프로젝트를 백업하고 샘플과 사용자 파일은 유지한다.

## 사용

- `Ked.Progression`은 챕터 정의, 조건과 스탯, 진행 상태 및 장면 전환 규칙을 제공한다.
- `Ked.Progression.Save`는 슬롯, 이어하기, 진행 기록과 분기 저장을 담당한다. 이 패키지는 `com.unity.nuget.newtonsoft-json` 3.2.1을 의존성으로 선언한다.
- 사용하는 프로젝트의 asmdef에 필요한 어셈블리 이름을 추가한다. `ISceneRunner`의 구현과 연출 상태를 저장할 방식은 호스트에서 결정한다.
- 자동 간선은 한 에피소드의 유일한 간선이어야 하며 조건과 스탯 변경을 가질 수 없다. 장면을 넘어갈 수 있고, 새 장면의 진입점 규칙은 그대로 적용된다.

## 검증

Unity Test Framework가 있는 프로젝트에서 Test Runner의 EditMode 테스트를 실행한다. Git 또는 tarball로 설치했다면 프로젝트 `Packages/manifest.json`의 `testables` 배열에 `com.ked.progression`을 추가한다.
