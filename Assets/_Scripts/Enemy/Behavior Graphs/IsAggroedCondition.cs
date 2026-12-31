using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsAggroed", story: "[Agent] is Aggroed", category: "Conditions", id: "588de24ec4c2ea31c2192814ddf1d88e")]
public partial class IsAggroedCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Enemy> Agent;

    public override bool IsTrue()
    {
        return Agent.Value != null && Agent.Value.IsAggroed;
    }
    
    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
