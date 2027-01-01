using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Smooth Look At Target",
    story: "[Self] smoothly looks at [Target] at [TurnSpeed]",
    category: "Action/Transform",
    id: "custom_smooth_look_at_target_01")]
public partial class SmoothLookAtTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> TurnSpeed = new BlackboardVariable<float>(360f);

    protected override Status OnStart()
    {
        if (Self.Value == null || Target.Value == null)
            return Status.Failure;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value == null || Target.Value == null)
            return Status.Failure;

        Transform agentTransform = Self.Value.transform;
        Vector3 direction = Target.Value.transform.position - agentTransform.position;
        direction.y = 0f; // Keep rotation horizontal

        // If already on top of the target, finish immediately
        if (direction.sqrMagnitude < 0.001f)
            return Status.Success;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        agentTransform.rotation = Quaternion.RotateTowards(
            agentTransform.rotation,
            targetRotation,
            TurnSpeed.Value * Time.deltaTime
        );

        // Check if we are facing within 2 degrees of the target
        if (Quaternion.Angle(agentTransform.rotation, targetRotation) <= 2f)
        {
            agentTransform.rotation = targetRotation;
            return Status.Success;
        }

        return Status.Running;
    }
}
