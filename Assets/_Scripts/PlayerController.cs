using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Movement
    [SerializeField] private float moveSpeed = 5f; //How fast the player moves

    
    [SerializeField] private InputActionAsset Actions; //Reference to Action map

    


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
        MoveAction.Enable(); //Enamples the action
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = MoveAction.ReadValue<Vector2>();


        if(moveInput.x > 0 && isFlipped || moveInput.x < 0 && !isFlipped)
        {
            isFlipped = !isFlipped;
            Flipped();
        }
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
