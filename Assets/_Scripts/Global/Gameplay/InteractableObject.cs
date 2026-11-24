using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable
{
    public bool hasBeenInteracted;
    public SphereCollider sphereCollider;
    public bool playerIsNear;

    [SerializeField] protected PlayerController playerController;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        hasBeenInteracted = false;
        playerIsNear = false;

    }

    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerController = other.GetComponent<PlayerController>();
            playerController.currentInteractable = this;
            playerIsNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerController.currentInteractable = null;
            playerIsNear = false;
        }
    }

    public virtual void Interact()
    {
        hasBeenInteracted = true;
    }
}
