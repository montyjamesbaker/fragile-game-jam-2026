using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Unity.Cinemachine;
public class CharacterScript : MonoBehaviour
{
    //behold my wall of serialized fields
    [SerializeField] GameplayManager gameplayManager;
    [SerializeField] private Vector2 moveDirection;
    [SerializeField] private Vector2 lookDirection;
    [SerializeField, Range(0.05f,5)] private float lookCameraOffset;
    [SerializeField] private GameObject cameraTarget;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float maxSpeed;
    [SerializeField] public float accelerationMult;
    [SerializeField] private float passiveStopSpeedMult;
    [SerializeField] private float jumpForce;
    [SerializeField] private List<Collider2D> ground;
    [SerializeField] private float breakVelocity;
    [SerializeField] private bool invincible;
    [SerializeField] private float jumpInvincibilityDuration;
    [SerializeField] private List<Sprite> sprites;
    [SerializeField] private GameObject playerSpriteObject;
    private SpriteRenderer playerSpriteRenderer;
    [SerializeField] public bool alive;
    [SerializeField] public bool usingItem;
    [SerializeField] public CinemachineCamera cameraRef;
    [SerializeField] private InteractScript interactScript;
    //[SerializeField] private float flipDelay;
    //[SerializeField] private float flipDuration;
    private bool doSpriteChanges;
    //private bool flipping;
    //private bool flipped;
    public ItemScript heldItem;
    private Vector2 move;
    private Vector2 look;
    private bool jumping;
    private void Awake()
    {
        playerSpriteRenderer = playerSpriteObject.GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        jumping = false;
        alive = true;
        doSpriteChanges = true;
        //flipping = false;
        //flipped = true;
    }
    private void FixedUpdate()
    {
        if (!alive)
        {
            cameraTarget.transform.localPosition = Vector2.zero; // force focus camera on player
            gameplayManager.OnPlayerDeath();
            playerSpriteRenderer.sprite = sprites[4]; // dead sprite
        }
        else
        {
            cameraTarget.transform.localPosition = Vector2.zero + look * lookCameraOffset; // allow camera offset
            float currentVelocity = rb.linearVelocityX;
            float force = 0;
            if (move.x > 0) // If trying to move to the right
            {
                force = Mathf.Lerp(maxSpeed, 0, currentVelocity / maxSpeed);
            }
            else if (move.x < 0) // If trying to move to the left
            {
                force = Mathf.Lerp(-maxSpeed, 0, currentVelocity / -maxSpeed);
            }
            else
            {
                // If no move direction is given, by default attempt to stop moving horizontally
                // At very slow speeds, stop trying and let the rigidbodies drag take care of it.
                // This could likely be done in a more elegant way by altering this function and calling it recursively, however I do not currently have the time to do so.
                if (currentVelocity < -0.05f)
                {
                    force = Mathf.Lerp(maxSpeed * passiveStopSpeedMult, 0, currentVelocity / maxSpeed);
                }
                else if (currentVelocity > 0.05f)
                {
                    force = Mathf.Lerp(-maxSpeed * passiveStopSpeedMult, 0, currentVelocity / -maxSpeed);
                }
                else if (currentVelocity != 0) // If the player is *barely* moving, just stop them. its just slightly irritating otherwise.
                {
                    rb.linearVelocity = new Vector2(0, rb.linearVelocityY);
                }
            }
            force *= accelerationMult;
            rb.AddForce(new Vector2(force, 0));
            if (doSpriteChanges) // welcome to quick n nasty sprite management central
            {
                if (Mathf.Abs(rb.linearVelocityY) >= breakVelocity)
                {
                    if (!usingItem)
                    {
                        playerSpriteRenderer.sprite = sprites[3]; // doomed sprite
                    }
                    else
                    {
                        playerSpriteRenderer.sprite = sprites[6]; // locked in sprite
                    }
                }
                else if (Mathf.Abs(rb.linearVelocityY) >= breakVelocity / 2 && !usingItem)
                {
                    playerSpriteRenderer.sprite = sprites[2]; // startled sprite
                }
                else if (invincible || jumping)
                {
                    playerSpriteRenderer.sprite = sprites[1]; // happy sprite
                }
                else if (usingItem)
                {
                    playerSpriteRenderer.sprite = sprites[5]; // using item sprite
                }
                else
                {
                    playerSpriteRenderer.sprite = sprites[0]; // default sprite
                }
            }
        }
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (ground.Count > 0 && alive && !jumping && context.started) //context.started - only true when respective button is FIRST pressed (not held or released)
        {
            StartCoroutine(JumpCooldown(jumpInvincibilityDuration));
            rb.AddForceY(jumpForce);
        }
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        look = context.ReadValue<Vector2>();
    }
    public void OnRespawn(InputAction.CallbackContext context)
    {
        gameplayManager.ReloadScene();
    }
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            interactScript.Interact(); // this is atrocious but im doing it anyway
        }
    }
    public void OnUse(InputAction.CallbackContext context)
    {
        if (heldItem != null && context.started)
        {
            heldItem.UseItem(gameObject);
        }
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.ReadValue<Vector2>();
    }
    private System.Collections.IEnumerator JumpCooldown(float duration)
    {
        jumping = true;
        yield return new WaitForSeconds(duration);
        jumping = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ground.Count == 0 && Mathf.Abs(rb.linearVelocityY) >= breakVelocity && !invincible)
        {
            // Could be interesting to return at a later date, and use more complicated maths than just magnitude >= velocity, such as by comparing angles of impact similarly to how in 3D cross products are used
            alive = false;
            // Send message to GameplayManager to reset game
        }
        ground.Add(collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        ground.Remove(collision);
    }
    /*
    // Attempted coroutine involving rotating the player upright when idle for a specified duration. Time spent on it exceeded allocatted amount.
    private System.Collections.IEnumerator FlipSpriteUpright()
    {
        flipping = true;
        float time = 0;
        bool cancelled = false;
        while (time < flipDelay)
        {
            yield return null;
            time += Time.deltaTime;
            if (!alive || rb.linearVelocity.magnitude > 0.1f)
            {
                cancelled = true;
                flipping = false;
                break;
            }
        }
        if (!cancelled)
        {
            Transform spriteTransform = playerSpriteObject.GetComponent<Transform>();
            Quaternion initialRotation = spriteTransform.rotation;
            Rigidbody2D spriteRigidbody = playerSpriteObject.GetComponent<Rigidbody2D>();
            float perc = 0f;
            playerSpriteRenderer.sprite = sprites[6];
            doSpriteChanges = false;
            time = 0f; // reusing time instead of creating a new variable, as it is no longer being used, and the name is sensible
            while (!cancelled)
            {
                time += Time.deltaTime/flipDuration;
                perc = Easings.EaseInOutQuad(time);
                spriteTransform.rotation = new Quaternion(0, 0, Mathf.Lerp(initialRotation.z, 0, perc), 0);
                if (rb.linearVelocity.magnitude >= 0.3f)
                {
                    cancelled = true;
                    doSpriteChanges = true;
                }
                yield return null;
            }
        }
    }
    */
}