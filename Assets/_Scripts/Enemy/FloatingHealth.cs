using UnityEngine;
using Unity.Mathematics;
using TMPro;
using System.Collections;

public class FloatingHealth : MonoBehaviour
{
    [SerializeField] private RectTransform textRectTransform;
    [SerializeField] private RectTransform imageRectTransform;
    [SerializeField] private float rotationSpeedMultiplier;
    [SerializeField] private TextMeshProUGUI hoverText;


    [SerializeField] private GameObject player;

    [SerializeField] private GameObject enemy;
    [SerializeField] private Health enemyHealth;
    
    public Material flashMat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHealth = GetComponentInParent<EnemyHealth>();
        textRectTransform = GetComponent<RectTransform>();
        hoverText = GetComponent<TextMeshProUGUI>();
        hoverText.enabled = true;

    }

    // Update is called once per frame
    void Update()
    {
        hoverText.text = enemyHealth.CurrentHealth + " / " + enemyHealth.BaseHealth;
        DisplayFloatingHealth();
    }

    void DisplayFloatingHealth()
    {
        if(player == null)
        {
            player = GameObject.FindWithTag("Player");
        }

        if(player != null)
        {
            Vector3 lookPosition = textRectTransform.position - player.transform.position;
            lookPosition.y = 0;
            quaternion lookRotation = Quaternion.LookRotation(lookPosition);

            textRectTransform.rotation = Quaternion.Slerp(textRectTransform.rotation, lookRotation, rotationSpeedMultiplier * Time.deltaTime);
            imageRectTransform.rotation = Quaternion.Slerp(imageRectTransform.rotation, lookRotation, rotationSpeedMultiplier * Time.deltaTime);
            
        }
    }

    
}

