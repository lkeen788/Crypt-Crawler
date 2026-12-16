using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class ModifierBase : ScriptableObject
{
        public virtual float OnHit(float damage)
        {
                return 0;
        }


}

