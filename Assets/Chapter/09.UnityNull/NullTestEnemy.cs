using UnityEngine;

// 실험용 적. 검사기(UnityNullChecker)가 Play 중에 만들고, Destroy 하고, 죽은 뒤에도 계속 부른다.
//
// TakeDamage 안의 세 줄이 대화에서 물은 가 / 나 / 다 줄이다.
//   가 줄, 나 줄 : C# 껍데기 안의 필드(_hp)만 만진다
//   다 줄       : transform 을 만진다 → C++ 본체에게 물어봐야 하는 값
public class NullTestEnemy : MonoBehaviour
{
    private int _hp = 100;
    private int _takeDamageCallCount;

    // 검사기가 "TakeDamage 가 정말 불렸나 / 체력이 바뀌었나"를 값으로 보려고 여는 창.
    // 둘 다 C# 껍데기 안의 필드라서, 본체가 지워진 뒤에도 읽힌다.
    public int Hp => _hp;
    public int TakeDamageCallCount => _takeDamageCallCount;

    public void TakeDamage(int damage)
    {
        ++_takeDamageCallCount;

        _hp -= damage;                                    // 가 줄
        Debug.Log($"[NullTestEnemy] 남은 체력 {_hp}");      // 나 줄
        transform.position += Vector3.up * 0.1f;          // 다 줄
    }
}
