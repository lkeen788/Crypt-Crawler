using UnityEngine;

public class EnemyHealth : Health
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }

    public override void Damage(float amount)
    {
        base.Damage(amount);
    }

    protected override void Die()
    {
        base.Die();
    }
}
