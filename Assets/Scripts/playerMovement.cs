
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float forwardForce = 2000f;
    public float sideWaysForce = 500f;
    public Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
    }
    
    // Update is called once per frame
    //fixed update for physics stuff
    void FixedUpdate()
    {
        rb.AddForce (0,0, forwardForce * Time.deltaTime);//delta time amount of seconds since the last frame gen
        if(Input.GetKey("d"))
        {
            rb.AddForce(sideWaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange );
        }
        if(Input.GetKey("a"))
        {
            rb.AddForce(-sideWaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }


        if (rb.position.y < -1f)
        {
            FindObjectOfType<GameManager>().EndGame();
        }
    }
}
