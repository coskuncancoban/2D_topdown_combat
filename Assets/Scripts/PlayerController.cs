using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;

    private PlayerControls playerControls;
    private Vector2 movement;
    private Rigidbody2D rb; // You can make this SerializeField if you want to assign it in the inspector but for the simplicity we will get it in Awake.
    private Animator myAnimator;
    private SpriteRenderer mySpriteRenderer;
    private Camera mainCamera;

    private void Awake()
    {
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main; // bir kez al, sonra tekrar çaðýrma
    }

    private void OnEnable()
    {
        playerControls.Enable(); 
    }


    private void Update() // Good for input handling
    {
        PlayerInput();
        AdjustPlayerFacingDirection();
    }

    private void FixedUpdate() // Good for physics handling
    {
        Move();
    }

    private void PlayerInput()
    {
        movement = playerControls.Movement.Move.ReadValue<Vector2>();
        myAnimator.SetFloat("moveX", movement.x);
        myAnimator.SetFloat("moveY", movement.y);
        // The above lines read the movement input and update the animator parameters accordingly.
        // This allows the character's animations to reflect the direction and magnitude of movement.
        // Note: Ensure that the animator has parameters named "moveX" and "moveY" for this to work correctly.
        // Also, make sure that the PlayerControls class is properly set up to handle input actions.
        // Additionally, consider normalizing the movement vector if you want consistent speed in all directions. You can do this by adding:
        // movement = movement.normalized;
        // after reading the input value.
        // 
    }

    private void Move()
    {
        Vector2 newPos = rb.position + movement * (moveSpeed * Time.fixedDeltaTime);
        // The above line calculates the new position based on current position, movement input, speed, and fixed delta time.
        // It spesifically uses Time.fixedDeltaTime to ensure consistent movement speed regardless of frame rate variations.
        rb.MovePosition(newPos);
    }

    private void AdjustPlayerFacingDirection()
    {
        Vector3 mousePos = Input.mousePosition; // Get the current mouse position in screen coordinates
        if (mainCamera == null) return;

        Vector3 playerScreenPoint = mainCamera.WorldToScreenPoint(transform.position); 
        // Convert player world position to screen position according to the main camera

        mySpriteRenderer.flipX = mousePos.x < playerScreenPoint.x;
        // Flip the sprite if the mouse is to the left of the player on the screen
    }
}
