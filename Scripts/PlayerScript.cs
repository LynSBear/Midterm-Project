using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    //public GameObject ThePlayer;
    public float moveSpeed;
    public Rigidbody2D my_rb;
    public KeyCode leftMoveKey;
    public KeyCode rightMoveKey;
    public float x_currentSpeed;
    public Vector2 myVelocity;
    public Transform player1Transform;
    //public GameObject player1;

    private Animator animator; 


    void Start()
    {
        Debug.Log("Player is running");
        leftMoveKey = KeyCode.A;
        rightMoveKey = KeyCode.D;
        my_rb = GetComponent<Rigidbody2D>();
    
    }

    
    void Update()
    {
        //Debug.Log("UPDATE IS RUNNING");
    }

    void FixedUpdate()
    {

    if (Input.GetKey(leftMoveKey))
    {
        my_rb.AddForce(Vector2.left*moveSpeed,ForceMode2D.Impulse);
    }

    if (Input.GetKey(rightMoveKey))
 {
        my_rb.AddForce(Vector2.right*moveSpeed,ForceMode2D.Impulse);
    }


    if (moveSpeed != 0)
    { 
        animator.SetBool("isWalking", false);
    }
    else{
        animator.SetBool("isWalking", true);
    }
        }

}
