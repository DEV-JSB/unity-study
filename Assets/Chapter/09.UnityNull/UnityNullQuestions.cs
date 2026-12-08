// 같은 적에게 여러 방법으로 "너 null이야?"를 묻는다. 검사기(UnityNullChecker)가 부른다.
public static class UnityNullQuestions
{
    // 1. == 로 묻기
    public static bool IsNullByEquals(NullTestEnemy enemy)
    {
        return enemy == null;
    }

    // 2. is null 로 묻기
    public static bool IsNullByIsPattern(NullTestEnemy enemy)
    {
        return enemy is null;
    }

    // 3. ?. 로 TakeDamage 부르기
    public static void HitByNullConditional(NullTestEnemy enemy)
    {
        enemy?.TakeDamage(10);
    }

    // 4. != 로 확인하고 TakeDamage 부르기
    public static void HitByNotEqualsCheck(NullTestEnemy enemy)
    {
        if (enemy != null)
        {
            enemy.TakeDamage(10);
        }
    }

    // 5. ?? 로 고르기
    public static NullTestEnemy PickByCoalescing(NullTestEnemy enemy, NullTestEnemy boss)
    {
        return enemy ?? boss;
    }

    // 6. != 로 고르기
    public static NullTestEnemy PickByNotEqualsCheck(NullTestEnemy enemy, NullTestEnemy boss)
    {
        if (enemy != null)
        {
            return enemy;
        }

        return boss;
    }
}
