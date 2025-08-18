using UnityEngine;

public class PlayerTarget : MonoBehaviour
{
    public bool target_acquired = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D (Collider2D other)
    {
        if (other.CompareTag("objects_to_push"))
        {
            target_acquired = true;
            // Debug.Log($"{gameObject.name} acquired by {other.name}");
            Debug.Log("Target Acquired");

            PlayerMovement.Instance.check_level_complete();
        }
    }
}
