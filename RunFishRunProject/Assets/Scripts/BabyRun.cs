using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BabyRun : Animation
{
    private Rigidbody2D rb;
    public GameObject Splash;
    public float speed;
    public float Acceleration;
    public GameObject EffectDeath;
    private void Awake()
    {
        EffectDeath = GameObject.Find("GradientAppear").transform.GetChild(0).gameObject;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "StopTheBaby")
        {
            StartCoroutine(StopBaby());
        }
        if (collision.tag == "Player")
        {
            collision.gameObject.GetComponent<CharacterMovement>().stopMovement = true;
            collision.gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.up * 10 + Vector2.right * 1.5f;
            //collision.gameObject.GetComponent<Rigidbody2D>().AddTorque(60);
            StartCoroutine(StopBaby2());
        }
    }
        void Start()
    {
        PlaySounds(audioClips[0]);
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        speed += Time.deltaTime * Acceleration;
        rb.velocity = new Vector2(-speed, rb.velocity.y);
    }
    private IEnumerator StopBaby()
    {
        PlaySounds(audioClips[1]);
        Instantiate(Splash, new Vector3(transform.position.x, transform.position.y, -1f), Quaternion.Euler(-84.15f, 0f, 21.729f));
        ChangeAnimationState(animationNames[1]);
        speed = 0f;
        Acceleration = 0;
        yield return new WaitForSeconds(1f);
        PlaySounds(audioClips[2]);
        ChangeAnimationState(animationNames[2]);

    }
    private IEnumerator StopBaby2()
    {
        ChangeAnimationState(animationNames[1]);
        speed = 0f;
        Acceleration = 0;
        yield return new WaitForSeconds(1f);
        ChangeAnimationState(animationNames[2]);
        StartCoroutine(EndBaby());
    }

    private IEnumerator EndBaby()
    {
        EffectDeath.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("DeadByBaby");
    }
}
