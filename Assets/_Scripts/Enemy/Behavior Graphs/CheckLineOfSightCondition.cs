using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Check Line Of Sight", story: "Check [Player] with Line of Sight [detector]", category: "Conditions", id: "22435d9b076261dd9ad94568ecde794d")]
public partial class CheckLineOfSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<DetectorLogic> Detector;

    public override bool IsTrue()
    {
        return Detector.Value.PlayerInSightlines(Player.Value) != null;
    }

}
