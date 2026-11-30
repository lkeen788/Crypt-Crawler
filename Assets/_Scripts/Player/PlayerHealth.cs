using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerAttackController))]
public class PlayerHealth : Health
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerAttackController playerAttCon;

    private SceneTransitioner sceneTransitioner;

    public event Action<float,float> OnPlayerHealthChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        // playerStats = GetComponent<PlayerStats>();
        // playerController = GetComponent<PlayerController>();
        // playerAttCon = GetComponent<PlayerAttackController>();
        baseHealth = playerStats.MaxHealth;

        OnPlayerHealthChanged?.Invoke(currentHealth, playerStats.MaxHealth);

        if(SceneManager.GetActiveScene().name != "Dev Testing")
        {
            sceneTransitioner = FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>();

        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if(currentHealth < baseHealth)
        {
            OnPlayerHealthChanged?.Invoke(currentHealth, playerStats.MaxHealth);
            currentHealth += baseHealth * healthRegenRate * Time.deltaTime;
            //Debug.Log("Health now at: " + currentHealth);

            //keep health form going above max and below 0f
            currentHealth = Mathf.Clamp(currentHealth, 0f, baseHealth);
        }
    }


    private void OnEnable()
    {
            playerStats.OnHealthChanged += UpdateHealth;
            Debug.Log("PLayer Health - subscribed to update Health");
    }

    private void OnDisable()
    {
            playerStats.OnHealthChanged -= UpdateHealth;
            Debug.Log("PLayer Health - un-subscribed to update Health");
    }

    private void UpdateHealth(float current, float max)
    {

        baseHealth = max;
        Debug.Log("PLayer Health - base health = " + max);
        currentHealth = current;
        Debug.Log("PLayer Health - current health = " + current);
        OnPlayerHealthChanged?.Invoke(currentHealth, baseHealth);
        Debug.Log("PLayer Health - Invoke On player health changed");

    }

    public override void Damage(float amount)
    {

        if (gameObject.CompareTag("Player"))
            {
                if(!playerAttCon.isBlocking)
                {
                    currentHealth = Mathf.Clamp(currentHealth - amount, 0, playerStats.MaxHealth);
                    OnPlayerHealthChanged?.Invoke(currentHealth, playerStats.MaxHealth);
                }
            }
    }

    protected override void Die()
    {
        base.Die();
        sceneTransitioner.StartTransition("BaseCamp");
    }
}
