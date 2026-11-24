using UnityEngine;
using UnityEngine.UIElements;
using Unity.Mathematics;
using TMPro;

public class InteractableText : MonoBehaviour
{
    // Text
    private RectTransform rectTransform;
    [SerializeField] private TextMeshProUGUI hoverText;
    //[SerializeField] private LootableObject lootableObject;
    [SerializeField] private InteractableObject interactableObject;
    

    [SerializeField] private GameObject player;

    [SerializeField] private float rotationSpeedMultiplier;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactableObject = GetComponentInParent<InteractableObject>();
        rectTransform = GetComponent<RectTransform>();
        hoverText = GetComponent<TextMeshProUGUI>();
        hoverText.enabled = false;

        hoverText.text = "Press E or Y to interact";

        


    }

    // Update is called once per frame
    void Update()
    {
        if(player == null)
        {
            player = GameObject.FindWithTag("Player");
        }

        if(player != null)
        {
            Vector3 lookPosition = rectTransform.position - player.transform.position;
            lookPosition.y = 0;
            quaternion lookRotation = Quaternion.LookRotation(lookPosition);

            rectTransform.rotation = Quaternion.Slerp(rectTransform.rotation, lookRotation, rotationSpeedMultiplier * Time.deltaTime);

            if(interactableObject.hasBeenInteracted)
            {
                hoverText.enabled = false;
            }
            else
            {
                hoverText.enabled = interactableObject.playerIsNear; 
            }
        }
        
        
    }
}
