using System;
using UnityEngine;

namespace SkillFeatureStudy
{
    [Serializable]
    public class UniqueParam
    {
        public string Value;
        public EParamType ParamType;
        
        public int ReadInt()
        {
            if (ParamType != EParamType.IntType)
            {
                throw new InvalidOperationException("ParamType not Int");
            }

            if (!int.TryParse(Value, out int result))
            {
                throw new FormatException("Value not Int");
            }
            
            return result;
        }

        public float ReadFloat()
        {
            if (ParamType != EParamType.FloatType)
            {
                throw new InvalidOperationException("ParamType not Float");
            }
            if (!float.TryParse(Value, out float result))
            {
                throw new FormatException("Value not Float");
            }
            return result;
        }

        public string ReadString()
        {
            return Value;
        }
    }

}
