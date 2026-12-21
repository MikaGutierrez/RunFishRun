using GameSave;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static DataToSave;
using static UnityEditor.Progress;

public class CharacterMovement : Animation
{
    [Header("CollectblesCount")]
    public static int CollectblesCount = 0;

    [Header("Fish Color")]
    public SpriteRenderer HeadRenderer;
    public SpriteRenderer BodyRenderer;
    public SpriteRenderer TailRenderer;
    public Color ColorRaw;
    public Color ColorMedium;
    public Color ColorWellDone;
    public static Color ColorNow;
    public Color ColorInvisible;

    [Header("Stamina")]
    public float stamina = 200;
    public float staminaMin = 0;
    public float staminaMax = 200;
    public float staminaSpeed;
    public bool staminaWork = true;

    [Header("Movement")]
    public bool stopMovement = false;
    private bool IsGameStopped;
    public float speed;
    private float moveInput;

    [Header("Jump")]
    public float jumpForce;
    public float jumpTimeCounter;
    public float jumpTime;
    public bool isJumping;
    public bool inPlasticBalls;
    public float jumpForceInPlasticBalls;

    [Header("Rotation")]
    public float rotateSpeed;

    [Header("GroundCheck")]
    private bool isGrounded;
    public Transform groundCheck;
    public float checkRadius;
    public LayerMask whatIsGround;


    public GameObject Player;

    [Header("GameObjects")]
    public GameObject SplashEffect;
    public GameObject SplashBifEffect;
    public GameObject FishWallEffect;
    public GameObject RespawnCarPlace;
    public GameObject StopPanel;
    public GameObject GameOverPanel;
    public GameObject Ghost;
    public GameObject TapUI;
    public GameObject EffectDeath;
    public GameObject EffectGradient;
    private float GumForce = 1;

    [Header("RidgidBody2D")]
    private Rigidbody2D rb;
    [Header("Joint")]
    public SpringJoint2D springJoint;
    public bool canJoint;

    [Header("Coroutine")]
    public bool YeldWork = false;
    private bool GameOverBool = false;
    private bool SendedGhsot = false;

    [Header("Stack")]
    public bool StackIn = false;
    public Stack currentStack;


    [Header("Sonds")]
    private bool FirstTimeOnGround;
    private bool FirstTimeOnPuddle;


    private Saver saver;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Puddle")
        {
            FirstTimeOnPuddle = true;
            stamina = stamina + Time.deltaTime * staminaSpeed * 6;
        }
        else
        {
            FirstTimeOnPuddle = false;
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "BaloonDoorFish")
        {
            springJoint.enabled = false;
            StartCoroutine(CantCatch());
        }
        if (collision.tag == "Puddle")
        {
            Instantiate(SplashEffect, new Vector3(transform.position.x, transform.position.y, -1f), Quaternion.Euler(-84.15f, 0f, 21.729f));
        }
        if (collision.tag == "StartFishParicle")
        {
            PlaySounds(audioClips[Random.Range(5, 7)], p1: 0.8f, p2: 0.8f);
            Instantiate(SplashBifEffect, new Vector3(transform.position.x, transform.position.y, -1f), Quaternion.Euler(-84.15f, 0f, 21.729f));
        }

        if (collision.tag == "Car" && YeldWork == false) 
        {
            StartCoroutine(CrashWithCar());
        }
        if (collision.tag == "Leg")
        {
            PlaySounds(audioClips[Random.Range(0, 5)], volume: 0.5f, p1: 0.8f, p2: 1.1f);
            StartCoroutine(GetALeg());
        }
        if (collision.tag == "Morgenstern")
        {
            //PlaySounds(audioClips[Random.Range(0, 5)], volume: 0.5f, p1: 0.8f, p2: 1.1f);

            YeldWork = true;
            rb.velocity = Vector2.up * 15 + Vector2.right * 30;
        }
        if (collision.tag == "Gum")
        {
            GumForce = 0.45f;
        }
        if (collision.tag == "PlasticBall")
        {
            inPlasticBalls = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Gum")
        {
            GumForce = 1f;
        }
        if (collision.tag == "PlasticBall")
        {
            inPlasticBalls = false;
        }

    }
    private void Awake()
    {
        saver = new Saver(Application.persistentDataPath, "player.json");
    }
    void Start()
    {
        SaveData data = saver.Load<SaveData>();
        if (data != null)
        { 
            Debug.Log("есть");
            transform.position = new Vector3(data.xPosition, data.yPosition, 0);
        }
        else
        { Debug.Log("нет"); }
        TapUI.transform.GetChild(0).gameObject.SetActive(false);
        //Crabs = GameObject.FindGameObjectsWithTag("CrabTP");
        StopPanel.SetActive(false);
        GameOverPanel.SetActive(false);
        Time.timeScale = 1f;
        IsGameStopped = false;
        rb = GetComponent<Rigidbody2D>();
        canJoint = true;
        //Char_Animator = gameObject.GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        //Seagulls = GameObject.FindGameObjectsWithTag("SeagullTP");
        if (!stopMovement)
        {
            if (isGrounded == false && YeldWork == false && StackIn == false)
            {
                moveInput = Input.GetAxis("Horizontal");
                rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
                if (moveInput > 0)
                {
                    transform.Rotate(Vector3.forward, -rotateSpeed);
                }
                else if (moveInput < 0)
                {
                    transform.Rotate(Vector3.forward, rotateSpeed);
                }
            }

        }
    }

    void Update()
    {

        //Звуки
        if (isGrounded == true && FirstTimeOnGround == false)
        {
            YeldWork = false;
            FirstTimeOnGround = true;
            if (FirstTimeOnPuddle == false)
            {
                PlaySounds(audioClips[Random.Range(0, 5)],volume:0.5f, p1: 0.8f, p2: 1.1f);
            }
            else
            {
                PlaySounds(audioClips[Random.Range(5, 7)], p1: 0.8f, p2: 1.1f);
            }
        }

        if (isGrounded == false && FirstTimeOnGround == true)
        {
            FirstTimeOnGround = false;
        }

        //StuckUpdate();


        if (staminaWork == true && staminaMin < stamina && YeldWork == false)
        { 
            stamina = stamina - Time.deltaTime * staminaSpeed * 2;
        }
        if (staminaMax < stamina)
        {
            stamina = staminaMax;
        }
        if (staminaMin > stamina)
        {
            StartCoroutine(EndSun());
        }
        if (YeldWork == false)
        {
            HeadRenderer.color = ColorNow;
            BodyRenderer.color = ColorNow;
            TailRenderer.color = ColorNow;
        }
        if (stamina >= 100)
        {
            ColorNow = ColorRaw * ((stamina - 100) * 0.01f) + ColorMedium * (1 - (stamina - 100) * 0.01f);
        }
        else
        {
            ColorNow = ColorWellDone * ((stamina - 100) * -0.01f) + ColorMedium * (1 - (stamina - 100) * -0.01f);
        }



        if (Input.GetKeyDown("escape") && GameOverBool == false)
        {
            if (IsGameStopped == false)
            {
                StopPanel.SetActive(true);
                IsGameStopped = true;
                Time.timeScale = 0f;
            }
            else if (IsGameStopped == true)
            {
                StopPanel.SetActive(false);
                Time.timeScale = 1f;
                IsGameStopped = false;
            }
        }
        Jumping();
    }

    public void Jumping()
    { 
        //Seagulls = GameObject.FindGameObjectsWithTag("SeagullTP");
        if (!stopMovement)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

            if (Input.GetKeyUp(KeyCode.Space) && YeldWork == false && StackIn == false)
            {
                isJumping = false;
            }

            if ((isGrounded == true || springJoint.enabled == true ) && Input.GetKeyDown(KeyCode.Space) && StackIn == false && YeldWork == false && GameOverBool == false)
            {
                isJumping = true;
                jumpTimeCounter = jumpTime;
                if (inPlasticBalls == true)
                {
                    rb.velocity = Vector2.up * jumpForceInPlasticBalls;
                }
                else
                {
                    rb.velocity = Vector2.up * jumpForce;
                }

            }

            if (Input.GetKey(KeyCode.Space) && isJumping == true && YeldWork == false && StackIn == false && GameOverBool == false)
            {
                if (springJoint.enabled == true)
                {
                    StartCoroutine(CantCatch());
                }
                springJoint.enabled = false;
                if (jumpTimeCounter > 0)
                {
                    rb.velocity = Vector2.up * jumpForce * 1.2f;
                    jumpTimeCounter -= Time.deltaTime;
                }
                else isJumping = false;
            }
        }
    }
    //Врезался в машину
    private IEnumerator CrashWithCar()
    {
        YeldWork = true;
        Instantiate(FishWallEffect, new Vector3(transform.position.x+1, transform.position.y+0.7f, 0f), Quaternion.Euler(0f, 0f, 0f));
        yield return new WaitForSeconds(0.01f);
        HeadRenderer.color = ColorInvisible;
        BodyRenderer.color = ColorInvisible;
        TailRenderer.color = ColorInvisible;
        yield return new WaitForSeconds(0.2f);
        PlaySounds(audioClips[7]);
        yield return new WaitForSeconds(0.5f);
        PlaySounds(audioClips[8]);
        yield return new WaitForSeconds(2.4f);
        transform.eulerAngles = new Vector3(0, 0, -141.25f);
        yield return new WaitForSeconds(0.0001f);
        rb.velocity = Vector2.right * 20 + Vector2.up * -10;
        transform.position = RespawnCarPlace.transform.position;
        HeadRenderer.color = ColorNow;
        BodyRenderer.color = ColorNow;
        TailRenderer.color = ColorNow;
        yield return new WaitForSeconds(1f);
        YeldWork = false;
    }
    private IEnumerator GetALeg()
    {
        YeldWork = true;
        rb.velocity = Vector2.up * 49 + Vector2.right * 20;
        yield return new WaitForSeconds(1.5f);
        YeldWork = false;
        //StackIn(gameObject);
    }
    public void GameOver()
    {
        if (SendedGhsot == false)
        {
            SendedGhsot = true;
            Instantiate(Ghost, new Vector3(transform.position.x + 0.5f, transform.position.y - 0.5f, 0f), Quaternion.Euler(0f, 0f, 0f));
        }
        YeldWork = true;
        GameOverBool = true;
        GameOverPanel.SetActive(true);
    }
    //Конпки Меню
    public void ExitClick()
    {
        Time.timeScale = 1f;
        StartCoroutine(GoStart());
    }
    public void AgainClick()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void PlayClick()
    {
        StopPanel.SetActive(false);
        Time.timeScale = 1f;
        IsGameStopped = false;
    }


    private IEnumerator EndSun()
    {
        EffectDeath.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("DeadBySun");
    }
    /*
    private IEnumerator EndBaby()
    {
        EffectDeath.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("DeadByBaby");
    }
    */
    private IEnumerator GoStart()
    {
        EffectGradient.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("MainMenu");
    }
    private IEnumerator CantCatch()
    {
        canJoint = false;
        yield return new WaitForSeconds(0.01f);
        canJoint = true;
    }
}
