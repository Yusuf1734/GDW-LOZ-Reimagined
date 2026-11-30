using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Movement
    [SerializeField] private float moveSpeed = 5f; //How fast the player moves

    
    [SerializeField] private InputActionAsset Actions; //Reference to Action map
    public Animator animator; // fetch anim
    private Vector2 moveInput; //Vector 2 set up for movement

    private Vector3 spriteFlip;

    private InputAction MoveAction;
    private Rigidbody2D rb;
    private bool isFlipped; //Boolean to see if the sprite is flipped or not
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteFlip = transform.localScale;

        var playerActionMap = Actions.FindActionMap("Player"); //Finds the Actionmap 
        MoveAction = playerActionMap.FindAction("Move"); //Finds the move action within the Player action map
        MoveAction.Enable(); //Enables the action
    }

    // Update is called once per frame
    void Update()
    {
        
        moveInput = MoveAction.ReadValue<Vector2>();
        if (moveInput.x != 0)
        {
            moveInput.y = 0;
        }
        //This if statement above makes it so there is only 4 directional movement

        if(moveInput.x > 0 && isFlipped || moveInput.x < 0 && !isFlipped)
        {
            isFlipped = !isFlipped;
            Flipped();
        }
        animator.SetBool("IsWalkingLR", moveInput.x != 0f);
        animator.SetBool("IsWalkingUp", moveInput.y > 0f);
        animator.SetBool("IsWalkingDown", moveInput.y < 0f);
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }
    private void Flipped()
    {
        spriteFlip.x = -spriteFlip.x;
        transform.localScale = spriteFlip;
    }
}
