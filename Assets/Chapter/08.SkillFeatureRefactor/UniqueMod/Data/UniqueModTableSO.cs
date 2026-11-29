using System.Collections.Generic;
using UnityEngine;

namespace SkillFeatureStudy
{
    [CreateAssetMenu(menuName = "SkillFeatureStudy/Unique Table")]
    public class UniqueModTableSO : ScriptableObject
    {
        public List<UniqueModRowData> Rows;
    }

}
