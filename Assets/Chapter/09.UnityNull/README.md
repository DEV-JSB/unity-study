# 09. Unity null — ?. 와 ?? 가 Destroy 된 오브젝트를 못 알아보는 이유

> 정리 노트
> - [study-notes / two-worlds](https://dev-jsb.github.io/study-notes/unity/two-worlds.html) — Unity 오브젝트는 둘이다: C# 세계와 C++ 세계, 그리고 C# 코드가 실행되기까지 (글 버전 [two-worlds.md](https://github.com/DEV-JSB/study-notes/blob/main/unity/two-worlds.md))
> - [study-notes / unity-null](https://dev-jsb.github.io/study-notes/unity/unity-null.html) — (작성 예정)

- 씬: 따로 없음. 아무 씬에 빈 GameObject 를 만들고 `UnityNullChecker` 를 붙인 뒤 Play
- 스크립트: `UnityNullQuestions.cs` — 같은 적에게 "너 null이야?"를 묻는 방법 6가지 (작업자가 채울 파일)
- 스크립트: `NullTestEnemy.cs` — 실험용 적. `TakeDamage` 안에 가 / 나 / 다 줄
- 스크립트: `UnityNullChecker.cs` — 살아 있을 때 / Destroy 바로 뒤 / 다음 프레임, 세 번 묻고 Console 에 찍는다
