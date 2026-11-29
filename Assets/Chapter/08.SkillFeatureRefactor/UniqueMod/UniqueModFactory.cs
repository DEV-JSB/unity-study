using System;

namespace SkillFeatureStudy
{
    // 유니크 표의 줄 하나 → UniqueMod 하나를 조립한다 (static, 상태 없음).
    // 표를 들고 있는 것도, 줄을 찾는 것도 UniqueModHandler 가 한다. 여기는 "줄을 넣으면 UniqueMod 가 나온다"만 맡는다.
    // 조건·효과 종류가 새로 생기면 이 파일의 switch 에 case 하나를 추가한다.
    // case 한 줄이 "이 조각은 어떤 타입의 값을 받는다"를 정하고(ReadInt / ReadFloat),
    // 표에 적힌 ParamType 과 다르면 UniqueParam 이 예외를 던진다. 예외가 나면 UniqueMod 는 만들어지지 않는다.
    public static class UniqueModFactory
    {
        public static UniqueMod Create(Hero hero, UniqueModRowData uniqueModRow)
        {
            IUniqueCondition[] conditions = CreateConditions(uniqueModRow);
            IUniqueEffect[] effects = CreateEffects(uniqueModRow);
            return new UniqueMod(hero, uniqueModRow.TriggerType, conditions, effects, uniqueModRow.UniqueType);
        }

        // 조건이 없으면 길이 0 배열 → UniqueMod 의 foreach 가 그냥 지나간다
        private static IUniqueCondition[] CreateConditions(UniqueModRowData uniqueModRow)
        {
            IUniqueCondition[] conditions = new IUniqueCondition[uniqueModRow.ConditionEntries.Count];
            for (int i = 0; i < conditions.Length; i++)
            {
                conditions[i] = CreateCondition(uniqueModRow.ConditionEntries[i], uniqueModRow.UniqueType);
            }
            return conditions;
        }

        // uniqueType: 발동 횟수 조건이 자기 유니크 종류를 알아야 해서, 표에 적지 않고 "어느 줄에서 만드는지"를 넘긴다
        private static IUniqueCondition CreateCondition(UniqueConditionEntry conditionEntry, EUniqueType uniqueType)
        {
            switch (conditionEntry.ConditionType)
            {
                case EConditionType.LethalDamage:
                    return new LethalDamageCondition();

                case EConditionType.EveryNthBaseAttack:
                    return new EveryNthBaseAttackCondition(conditionEntry.Param.ReadInt());

                case EConditionType.UniqueActivationCountBelow:
                    return new UniqueActivationCountBelowCondition(conditionEntry.Param.ReadInt(), uniqueType);

                default:
                    throw new ArgumentOutOfRangeException(nameof(conditionEntry),
                        $"{uniqueType} 줄: 조건 {conditionEntry.ConditionType} 을 만드는 case 가 없다");
            }
        }

        private static IUniqueEffect[] CreateEffects(UniqueModRowData uniqueModRow)
        {
            IUniqueEffect[] effects = new IUniqueEffect[uniqueModRow.EffectEntries.Count];
            for (int i = 0; i < effects.Length; i++)
            {
                effects[i] = CreateEffect(uniqueModRow.EffectEntries[i], uniqueModRow.UniqueType);
            }
            return effects;
        }

        // uniqueType 은 예외 메시지에만 쓴다 (어느 줄에서 터졌는지)
        private static IUniqueEffect CreateEffect(UniqueEffectEntry effectEntry, EUniqueType uniqueType)
        {
            switch (effectEntry.EffectType)
            {
                case EEffectType.ForceCritical:
                    return new ForceCriticalEffect();

                case EEffectType.LeaveHp:
                    return new LeaveHpEffect(effectEntry.Param.ReadFloat());

                case EEffectType.AddDamageDecreaseRatio:
                    return new AddDamageDecreaseRatioEffect(effectEntry.Param.ReadFloat());

                default:
                    throw new ArgumentOutOfRangeException(nameof(effectEntry),
                        $"{uniqueType} 줄: 효과 {effectEntry.EffectType} 을 만드는 case 가 없다");
            }
        }
    }
}
