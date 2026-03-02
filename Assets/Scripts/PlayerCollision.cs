
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Start is called before the first frame update


    // Update is called once per frame
    public playerMovement movement;
    
    void OnCollisionEnter(Collision collisionInfo)
    {
        Debug.Log(collisionInfo.collider.tag);
        if(collisionInfo.collider.tag == "obstacle")
        {
            movement.enabled = false;
            FindAnyObjectByType<GameManager>().EndGame();

        }
    }
}
