using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DetectPlayer", story: "Update radius [Detector] and assign [Player]", category: "Action", id: "61f80cbe7b131f600ca6f218d91804ae")]
public partial class DetectPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<DetectorLogic> Detector;
    [SerializeReference] public BlackboardVariable<GameObject> Player;



    protected override Status OnUpdate()
    {
        Player.Value = Detector.Value.DetectPlayer();
        return Player.Value == null ? Status.Failure : Status.Success;
    }


}

