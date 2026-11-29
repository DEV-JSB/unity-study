using System;
using System.Collections.Generic;
using UnityEngine;

namespace SkillFeatureStudy
{
    [Serializable]
    public class UniqueModRowData
    {
        public EUniqueType UniqueType;
        public ETriggerType TriggerType;
        public List<UniqueConditionEntry> ConditionEntries;
        public List<UniqueEffectEntry> EffectEntries;
    }
}
