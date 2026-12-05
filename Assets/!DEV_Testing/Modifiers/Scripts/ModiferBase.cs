using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public abstract class ModiferBase : ScriptableObject
{
    public virtual void OnSwing()
    {
        return;
    }

    public virtual void OnHit(GameObject hit)
    {
        return;
    }
}
