using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Smooth Look At Position",
    story: "[Self] smoothly looks at [TargetPosition] at [TurnSpeed]",
    category: "Action/Transform",
    id: "custom_smooth_look_at_position")]
public partial class SmoothLookAtPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;
    [SerializeReference] public BlackboardVariable<float> TurnSpeed = new BlackboardVariable<float>(360f);

    protected override Status OnStart()
    {
        if (Self.Value == null)
            return Status.Failure;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Transform agentTransform = Self.Value.transform;
        Vector3 direction = TargetPosition.Value - agentTransform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return Status.Success;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        agentTransform.rotation = Quaternion.RotateTowards(
            agentTransform.rotation,
            targetRotation,
            TurnSpeed.Value * Time.deltaTime
        );

        if (Quaternion.Angle(agentTransform.rotation, targetRotation) <= 2f)
        {
            agentTransform.rotation = targetRotation;
            return Status.Success;
        }

        return Status.Running;
    }
}
