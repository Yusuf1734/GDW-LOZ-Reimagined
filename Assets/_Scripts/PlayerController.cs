using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Movement
    [SerializeField] private float moveSpeed = 5f; //How fast the player moves
    [SerializeField] private InputActionAsset Actions; //Reference to Action map
    [Header("Attack Setting")]
    [SerializeField] private GameObject swordPrefab;
    [SerializeField] private float attackOffset = 1.0f;   // Distance in front of the player
    [SerializeField] private float attackDuration = 0.2f; // How long the sword stays visible
    [SerializeField] private float attackCooldown = 0.3f; // Time before you can attack again
    private Vector2 moveInput, lastMoveDirection; //Vector 2 set up for movement
    public Animator animator; // fetch anim
    private Vector2 moveInput; //Vector 2 set up for movement

    private Vector3 spriteFlip;
    private InputAction MoveAction, AttackAction;
    private Rigidbody2D rb;
    private bool isFlipped; //Boolean to see if the sprite is flipped or not    
    private float nextAttackTime = 0f;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteFlip = transform.localScale;

        var playerActionMap = Actions.FindActionMap("Player"); //Finds the Actionmap 
        MoveAction = playerActionMap.FindAction("Move"); //Finds the move action within the Player action map
        MoveAction.Enable(); //Enamples the action
        AttackAction = playerActionMap.FindAction("Attack");
        AttackAction.Enable();
        MoveAction.Enable(); //Enables the action
    }

    // Update is called once per frame
    void Update()
    {

        if (moveInput != Vector2.zero)
        {
            // Snap to 4 directions (Up, Down, Left, Right) for classic Zelda feel
            if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            {
                lastMoveDirection = new Vector2(Mathf.Sign(moveInput.x), 0);
            }
            else
            {
                lastMoveDirection = new Vector2(0, Mathf.Sign(moveInput.y));
            }
        }
        if(moveInput.x > 0 && isFlipped || moveInput.x < 0 && !isFlipped)
        {
            isFlipped = !isFlipped;
            Flipped();
        }
        if (AttackAction.WasPressedThisFrame() && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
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
    private void Attack()
    {
        if (swordPrefab == null) return;

        // 1. Calculate spawn position in front of the player
        Vector3 spawnPos = transform.position + (Vector3)(lastMoveDirection * attackOffset);

        // 2. Calculate rotation based on facing direction (assumes default sprite points UP)
        float angle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion spawnRot = Quaternion.Euler(0, 0, angle);

        // 3. Spawn the sword as a child of the player (so it moves with you)
        GameObject tempSword = Instantiate(swordPrefab, spawnPos, spawnRot, transform);

        // 4. Destroy it after the attack duration finishes
        Destroy(tempSword, attackDuration);
    }
}
