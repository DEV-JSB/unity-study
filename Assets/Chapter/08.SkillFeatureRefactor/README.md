# 08. SkillFeatureRefactor — 유니크 if 분기를 Observer 구독으로 리팩토링

> 정리 노트
> - [study-notes / unique-mod-observer](https://dev-jsb.github.io/study-notes/unity/unique-mod-observer.html) — 유니크가 늘 때마다 if가 쌓인다, Observer 구독으로 옮기기 (글 버전 [unique-mod-observer.md](https://github.com/DEV-JSB/study-notes/blob/main/unity/unique-mod-observer.md))
> - [study-notes / damage-mediator](https://dev-jsb.github.io/study-notes/unity/damage-mediator.html) — 피해는 어디로 들어오나, 중재자와 HealthController로 나누기 (글 버전 [damage-mediator.md](https://github.com/DEV-JSB/study-notes/blob/main/unity/damage-mediator.md))
> - [study-notes / unique-mod-eca](https://dev-jsb.github.io/study-notes/unity/unique-mod-eca.html) — 유니크 하나 = 표의 줄 하나, 사건 · 조건 · 효과(ECA)로 쪼개고 SO 표에서 조립하기 (글 버전 [unique-mod-eca.md](https://github.com/DEV-JSB/study-notes/blob/main/unity/unique-mod-eca.md))

- 씬: `08.SkillFeatureRefactor.unity` — `UniqueBehaviourChecker`가 붙어 있다. Play 하거나 컴포넌트 메뉴 "유니크 동작 검사 실행"
- 스크립트: `Hero.cs`, `Gear.cs`, `Stage.cs`, `Battle.cs`, `DamageCalculator.cs`, `Observer.cs`
- 스크립트: `UniqueMod/` — 유니크 모드 부모와 세 유니크, 사건 상자, `UniqueModHandler`
