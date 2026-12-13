using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using System;
using UnityEngine.Rendering;
using Unity.VisualScripting;
using TMPro;
using NUnit.Framework.Interfaces;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private TMP_Text WinText;

    [SerializeField] private GameController GameControll;
    PlayerInput playerInput;
    SpriteRenderer sr;
    Rigidbody2D rb;
    [SerializeField] float speed;
    [SerializeField] float jumpForce;
    Vector2 movementInput;
    [SerializeField] public bool isGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WinText.text="";
        gameObject.SetActive(true);
        playerInput = GetComponent<PlayerInput>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        isGrounded = false;
        Physics2D.queriesStartInColliders = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            WinText.text="";
            gameObject.SetActive(true);
            rb.linearVelocityX=0;
            rb.linearVelocityY=0;
        }
        //movementInput=Input.GetAxis("Horizontal");
        movementInput = playerInput.actions["Move"].ReadValue<Vector2>();
        
        if (movementInput.x > 0)
        {
            sr.flipX=false;
        }
        if (movementInput.x < 0)
        {
            sr.flipX=true;
        }
        
    }
    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded==true)
        {
            isGrounded=false;
            Debug.Log("Jump");
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
        }
        
    }

    void FixedUpdate()
    {
        rb.AddForce(Vector3.right * movementInput.x * speed );

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down);
        //Debug.DrawRay(transform.position , Vector2.down, Color.red);
        //Debug.Log($"Distance: {hit.distance}");
        if (hit.collider != null && hit.distance<0.48f && rb.linearVelocityY < 0.01f)   //comprobamos si estamos toncando el suelo
        {
            isGrounded=true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Checpoint")
        {
            GameControll.MoreTime();
        }
        if (collision.gameObject.tag == "Door")
        {
            gameObject.SetActive(false);
            WinText.text="Has ganado";
        }
    }
}
