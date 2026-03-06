using UnityEngine;

public class DeleteOnSpace : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Destroy(gameObject); 
            Debug.Log("Куб удален");
        }
    }
}
