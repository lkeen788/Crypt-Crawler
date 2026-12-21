using System.ComponentModel.Design;
using UnityEngine;

public class EnemyState
{
    protected Enemy enemy;
    protected Color debugColor;
    protected EnemyStateMachine enemyStateMachine;

    protected virtual void ValidateEnemyDebugColors()
    {
        if (!EnemyDebugConfig.ShowDebugColors)
        {
            // Skip the check entirely if the menu toggle is off
            return;
        }
    
        if (debugColor == default(Color))
        {
            throw new System.Exception(
                $"{GetType().Name} did not assign a debugColor in initialization"
            );
        }
    }

    protected virtual void SetDebugColors()
    {
        if (EnemyDebugConfig.ShowDebugColors)
        {
            enemy.DebugMeshRenderer.material.color = this.debugColor;
        }
    }

    public EnemyState(Enemy enemy, EnemyStateMachine enemyStateMachine, Color debugColor)
    {
        this.enemy = enemy;
        this.enemyStateMachine = enemyStateMachine;
        this.debugColor = debugColor;

        #if UNITY_EDITOR
            ValidateEnemyDebugColors();
        #endif
    }

    public virtual void EnterState(){
        #if UNITY_EDITOR
            SetDebugColors();
        #endif
    }
    public virtual void ExitState(){}
    public virtual void FrameUpdate(){}
    public virtual void PhysicsUpdate(){}
    public virtual void AnimationTriggerEvent(Enemy.AnimationTriggerType triggerType){} 
}
