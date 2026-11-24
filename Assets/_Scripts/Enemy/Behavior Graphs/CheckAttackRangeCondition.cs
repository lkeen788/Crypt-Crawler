using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckAttackRange", story: "Check [Player] with attack range [detector]", category: "Conditions", id: "87b21966c4639b4a5b72f6c89a2ae9e9")]
public partial class CheckAttackRangeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<DetectorLogic> Detector;

    public override bool IsTrue()
    {
        return Detector.Value.PlayerInAttackRange(Player.Value) != null;
    }

}
