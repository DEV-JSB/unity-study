using System;
using System.Collections;
using System.Text;
using UnityEngine;

// 같은 적(enemy)에게 UnityNullQuestions 의 질문 6개를 세 번 묻고, 답을 Console 에 찍는다.
// 사용법: 아무 씬에 빈 GameObject 를 만들고 이 컴포넌트를 붙인 뒤 Play.
//   Destroy 는 Play 중에만 쓸 수 있어서, 컴포넌트 메뉴로 돌리는 버튼은 없다.
//
// Console 에는 묶음 로그가 3개 나온다. 로그를 클릭하면 질문별 답이 아래 칸에 나온다.
//   1. 살아 있음
//   2. Destroy(enemy.gameObject) 바로 뒤 (같은 프레임)
//   3. 다음 프레임
// 중간중간 "[NullTestEnemy] 남은 체력 ..." 로그는 TakeDamage 의 나 줄이 찍은 것이다.
//
// 이 검사기는 맞다 / 틀리다를 채점하지 않는다. 관찰만 한다.
// 단, 본체가 지워진 적을 건드린 줄에는 빨간 "죽은 적을 만짐"을 붙인다.
// "본체가 지워졌나"의 기준으로는 검사기 스스로 Unity 가 고친 == 를 쓴다 (본체를 확인하는 유일한 질문이라서).
public class UnityNullChecker : MonoBehaviour
{
    private const string DeadTouchWord = "<color=#FF6B6B>죽은 적을 만짐</color>";
    private const string NotFilledWord = "<color=#9A9A9A>아직 안 채움</color>";
    private const int DamageAmount = 10;

    private IEnumerator Start()
    {
        NullTestEnemy boss = CreateEnemy("Boss");
        NullTestEnemy enemy = CreateEnemy("Enemy");

        AskAllQuestions("1. 살아 있음", enemy, boss);

        Destroy(enemy.gameObject);
        AskAllQuestions("2. Destroy 바로 뒤 (같은 프레임)", enemy, boss);

        yield return null;
        AskAllQuestions("3. 다음 프레임", enemy, boss);
    }

    private static NullTestEnemy CreateEnemy(string objectName)
    {
        var enemyObject = new GameObject(objectName);
        return enemyObject.AddComponent<NullTestEnemy>();
    }

    private void AskAllQuestions(string stageTitle, NullTestEnemy enemy, NullTestEnemy boss)
    {
        bool isNativeGone = enemy == null;
        bool isShellGone = ReferenceEquals(enemy, null);

        var answerBuilder = new StringBuilder();
        answerBuilder.AppendLine($"프레임 {Time.frameCount}");
        answerBuilder.AppendLine($"    C# 껍데기 : {(isShellGone ? "없음" : "있음")}");
        answerBuilder.AppendLine($"    C++ 본체  : {(isNativeGone ? "지워짐" : "있음")}");
        answerBuilder.AppendLine();

        AppendIsNullAnswer(answerBuilder, "1. enemy == null",
            () => UnityNullQuestions.IsNullByEquals(enemy));
        AppendIsNullAnswer(answerBuilder, "2. enemy is null",
            () => UnityNullQuestions.IsNullByIsPattern(enemy));
        AppendHitAnswer(answerBuilder, "3. enemy?.TakeDamage",
            () => UnityNullQuestions.HitByNullConditional(enemy), enemy, isNativeGone);
        AppendHitAnswer(answerBuilder, "4. if (enemy != null) TakeDamage",
            () => UnityNullQuestions.HitByNotEqualsCheck(enemy), enemy, isNativeGone);
        AppendPickAnswer(answerBuilder, "5. enemy ?? boss",
            () => UnityNullQuestions.PickByCoalescing(enemy, boss), enemy, boss, isNativeGone);
        AppendPickAnswer(answerBuilder, "6. enemy != null ? enemy : boss",
            () => UnityNullQuestions.PickByNotEqualsCheck(enemy, boss), enemy, boss, isNativeGone);

        Debug.Log($"[{stageTitle}] 본체 {(isNativeGone ? "지워짐" : "있음")} (클릭하면 질문별 답)\n" + answerBuilder);
    }

    // 1, 2번: true / false 하나를 돌려받는 질문
    private static void AppendIsNullAnswer(StringBuilder answerBuilder, string questionTitle, Func<bool> askQuestion)
    {
        try
        {
            bool answer = askQuestion();
            answerBuilder.AppendLine($"{questionTitle}\n    → {answer}");
        }
        catch (NotImplementedException)
        {
            answerBuilder.AppendLine($"{questionTitle}\n    → {NotFilledWord}");
        }
        catch (Exception questionException)
        {
            answerBuilder.AppendLine($"{questionTitle}\n    → 예외 {questionException.GetType().Name}: {questionException.Message}");
        }
    }

    // 3, 4번: TakeDamage 를 부르는 질문. 호출 횟수와 체력이 바뀌었는지로 "정말 불렸나"를 본다.
    // Hp, TakeDamageCallCount 는 C# 껍데기 안의 필드라서 본체가 지워져도 읽힌다.
    private static void AppendHitAnswer(StringBuilder answerBuilder, string questionTitle, Action hitEnemy,
        NullTestEnemy enemy, bool isNativeGone)
    {
        int callCountBefore = enemy.TakeDamageCallCount;
        int hpBefore = enemy.Hp;
        string exceptionText = null;
        bool isNotFilled = false;

        try
        {
            hitEnemy();
        }
        catch (NotImplementedException)
        {
            isNotFilled = true;
        }
        catch (Exception hitException)
        {
            exceptionText = $"{hitException.GetType().Name}: {hitException.Message}";
        }

        if (isNotFilled)
        {
            answerBuilder.AppendLine($"{questionTitle}\n    → {NotFilledWord}");
            return;
        }

        bool isCalled = enemy.TakeDamageCallCount > callCountBefore;
        string calledText = isCalled
            ? $"TakeDamage 불림 (체력 {hpBefore} → {enemy.Hp})"
            : "TakeDamage 안 불림";
        if (isCalled && isNativeGone)
        {
            calledText += "  " + DeadTouchWord;
        }

        answerBuilder.AppendLine($"{questionTitle}\n    → {calledText}");
        if (exceptionText != null)
        {
            answerBuilder.AppendLine($"    → 예외 {exceptionText}");
        }
    }

    // 5, 6번: enemy 와 boss 중 하나를 고르는 질문
    private static void AppendPickAnswer(StringBuilder answerBuilder, string questionTitle,
        Func<NullTestEnemy> pickEnemy, NullTestEnemy enemy, NullTestEnemy boss, bool isNativeGone)
    {
        NullTestEnemy pickedEnemy;
        try
        {
            pickedEnemy = pickEnemy();
        }
        catch (NotImplementedException)
        {
            answerBuilder.AppendLine($"{questionTitle}\n    → {NotFilledWord}");
            return;
        }
        catch (Exception pickException)
        {
            answerBuilder.AppendLine($"{questionTitle}\n    → 예외 {pickException.GetType().Name}: {pickException.Message}");
            return;
        }

        // 무엇을 골랐는지는 Unity 의 == 를 거치지 않고 "같은 껍데기인가"로 본다
        string pickedText;
        if (ReferenceEquals(pickedEnemy, null))
        {
            pickedText = "null";
        }
        else if (ReferenceEquals(pickedEnemy, enemy))
        {
            pickedText = "enemy";
            if (isNativeGone)
            {
                pickedText += "  " + DeadTouchWord + " (본체 없는 껍데기를 골랐다)";
            }
        }
        else if (ReferenceEquals(pickedEnemy, boss))
        {
            pickedText = "boss";
        }
        else
        {
            pickedText = "enemy 도 boss 도 아닌 것";
        }

        answerBuilder.AppendLine($"{questionTitle}\n    → {pickedText}");
    }
}
