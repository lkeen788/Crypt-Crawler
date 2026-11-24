using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Attack Player", story: "[Self] [Attacks] the [Player]", category: "Action", id: "0a9d9b5efea535f5d4524d6e9902e4ff")]
public partial class AttackPlayer : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EnemyController> Attacks;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Attacks.Value.PerformAttack();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

