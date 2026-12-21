# KED Progression

Unity 6000.3 · UPM `com.ked.progression` · 0.1.0

[최초 동기화 기준](https://github.com/123456789qwaszx/ked-presentation-runtime/tree/6d081bd3daf716bbb37543cdcd3c502359cd6b95/Assets/Ked.Progression)를 기준으로 공개 API, 어셈블리 이름과 Unity GUID를 유지한다. 이 패키지의 원본은 이 저장소의 `Assets/Ked.Progression`다. `ked-presentation-runtime`에서 로컬 패키지로 열어 수정한 파일도 이 저장소에 커밋한다.

## 설치

개발할 때는 저장소 루트를 Unity로 연다. 소스는 `Assets/Ked.Progression/Runtime`에 있고, 예제는 패키지 바깥의 `Assets/Samples/Progression`에 있다. 이 프로젝트에 같은 패키지를 다시 설치하면 어셈블리와 GUID가 중복된다.

다른 프로젝트에서는 Package Manager에서 다음 중 하나를 선택한다.

- **Install package from disk** 메뉴에서 이 저장소의 `Assets/Ked.Progression/package.json`을 선택한다.
- **Install package from git URL** 메뉴에 아래 주소를 입력한다.

```text
https://github.com/123456789qwaszx/ked-progression-runtime.git?path=/Assets/Ked.Progression#main
```

배포용 프로젝트에서는 `#` 뒤에 이 패키지 저장소의 40자리 커밋 SHA를 넣어 버전을 고정한다.
기존 Git 참조에 `?path=/Packages/com.ked.progression`가 있다면 새 커밋으로 업데이트할 때 `?path=/Assets/Ked.Progression`로 함께 변경한다.

## 사용

- `Ked.Progression`은 챕터 정의, 조건과 스탯, 진행 상태 및 장면 전환 규칙을 제공한다.
- `Ked.Progression.Save`는 슬롯, 이어하기, 진행 기록과 분기 저장을 담당한다. 이 패키지는 `com.unity.nuget.newtonsoft-json` 3.2.1을 의존성으로 선언한다.
- 사용하는 프로젝트의 asmdef에 필요한 어셈블리 이름을 추가한다. `ISceneRunner`의 구현과 연출 상태를 저장할 방식은 호스트에서 결정한다.
- 자동 간선은 한 에피소드의 유일한 간선이어야 하며 조건과 스탯 변경을 가질 수 없다. 장면을 넘어갈 수 있고, 새 장면의 진입점 규칙은 그대로 적용된다.

## 검증

개발 프로젝트에서는 Unity Test Runner로 `Tests/Editor`의 EditMode 테스트를 실행한다. `Tests/Runtime`의 어셈블리 확인 테스트는 PlayMode에서 실행한다. 다른 프로젝트에 Git으로 설치한 후 테스트를 실행하려면 Unity Test Framework를 설치하고 프로젝트 `Packages/manifest.json`의 `testables` 배열에 `com.ked.progression` 항목을 추가한다.
