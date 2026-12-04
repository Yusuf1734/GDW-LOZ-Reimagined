using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f; //How fast the player moves
    [SerializeField] private InputActionAsset Actions; //Reference to Action map
    [Header("Attack Setting")]
    [SerializeField] private GameObject sword;
    [SerializeField] private float attackOffset = 1.0f;   // Distance in front of the player
    [SerializeField] private float attackDuration = 0.4f; // How long the sword stays visible
    [SerializeField] private float attackCooldown = 0.6f; // Time before you can attack again
    [Header("Ocarina")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip noteClip;
    [SerializeField] private GameObject OcarinaGuide;
    private readonly int[] semitones = { 0, 3, 7, 9, 12 }; // D F A B highD
    private Vector2 moveInput, lastMoveDirection; //Vector 2 set up for movement
    public Animator animator; // fetch anim
    [SerializeField] private float animSpeed = 1.0f;
    private Vector3 spriteFlip;
    private InputAction MoveAction, AttackAction, OcarinaAction;
    private Rigidbody2D rb;
    private bool isFlipped; //Boolean to see if the sprite is flipped or not    
    private float nextAttackTime = 0f;
    private bool ocarinaEquipped, lockPos, hasOcarina = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteFlip = transform.localScale;
        animator.speed = animSpeed;
        var playerActionMap = Actions.FindActionMap("Player"); //Finds the Actionmap 
        MoveAction = playerActionMap.FindAction("Move"); //Finds the move action within the Player action map
        MoveAction.Enable(); //Enamples the action
        AttackAction = playerActionMap.FindAction("Attack");
        AttackAction.Enable();
        lastMoveDirection = Vector2.down;
        OcarinaAction = playerActionMap.FindAction("Ocarina");
        OcarinaAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {

        moveInput = MoveAction.ReadValue<Vector2>();
        if (lockPos)
            moveInput = Vector2.zero;
        if (moveInput.x != 0)
        {
            moveInput.y = 0;
        }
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
        if (nextAttackTime > 0f)
        {
            nextAttackTime -= Time.deltaTime;
        }
        if (AttackAction.WasPressedThisFrame() && nextAttackTime <= 0f && !ocarinaEquipped)
        {
            Attack();
            nextAttackTime = attackCooldown;
        }
        if (hasOcarina)
        {
            foreach (var control in OcarinaAction.controls)
            {
                if (!((ButtonControl)control).wasPressedThisFrame)
                    continue;
                switch (control.name)
                {
                    case "r":
                        ocarinaEquipped = !ocarinaEquipped;
                        lockPos = ocarinaEquipped;
                        animator.SetBool("Ocarina", ocarinaEquipped);
                        OcarinaGuide.SetActive(ocarinaEquipped);
                        break;
                    case "f":
                        if (ocarinaEquipped)
                            PlayNote(0);
                        break;
                    case "g":
                        if (ocarinaEquipped)
                            PlayNote(1);
                        break;
                    case "h":
                        if (ocarinaEquipped)
                            PlayNote(2);
                        break;
                    case "j":
                        if (ocarinaEquipped)
                            PlayNote(3);
                        break;
                    case "k":
                        if (ocarinaEquipped)
                            PlayNote(4);
                        break;
                }
            }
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
        if (lastMoveDirection.y > 0f)
            animator.SetTrigger("AttackU");
        else if (lastMoveDirection.y < 0f)
            animator.SetTrigger("AttackD");
        else
            animator.SetTrigger("AttackLR");
        StartCoroutine(AttackRoutine());
    }
    private IEnumerator AttackRoutine()
    {
        Vector3 pos = transform.position + (Vector3)(lastMoveDirection * attackOffset);
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, lastMoveDirection);

        sword.transform.SetPositionAndRotation(pos, rotation);
        sword.SetActive(true);

        yield return new WaitForSeconds(attackDuration);
        sword.SetActive(false);
    }
    public void GainOcarina()
    {
        lockPos = true;
        animator.SetTrigger("GainOcarina");
        StartCoroutine(WaitLock(1f));
    }
    private IEnumerator WaitLock(float time)
    {
        yield return new WaitForSeconds(time);
        lockPos = false;
        hasOcarina = true;
    }
    private void PlayNote(int i)
    {
        audioSource.pitch = Mathf.Pow(2f, semitones[i] / 12f); // calculating semitone is 2^(semitones/12) super simple music math
        audioSource.clip = noteClip;
        audioSource.Play();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("EndGame"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); //Changes the Scene to You Win Screen by just adding the current scene by 1 index
        }
    }
}