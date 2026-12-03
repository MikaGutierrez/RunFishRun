using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Stack : MonoBehaviour
{
    public bool HaveAFish;
    public GameObject TapButtons;
    public GameObject StuckInPlace;
    public GameObject Fish;
    public float MaxStackfloat = 1;
    public float MinStackfloat = 0;
    public float Stackfloat = 0;
    public float StackAdd = 0.5f;
    public float jumpOut = 30;
    public bool pressedRight = false;
    public Vector3 anle;
    public bool disableAfterUse = false;

    private void Awake()
    {
        TapButtons = GameObject.Find("TapButtons");
    }
    private void Start()
    {
        if (StuckInPlace == null)
        {
            StuckInPlace = gameObject;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            TapButtons.transform.GetChild(0).gameObject.SetActive(true);
            HaveAFish = true;
            Fish = collision.gameObject;
            Fish.GetComponent<CharacterMovement>().StackIn = true;
            if (Fish.GetComponent<CharacterMovement>().currentStack != null && Fish.GetComponent<CharacterMovement>().currentStack != this)
            {
                Fish.GetComponent<CharacterMovement>().currentStack.ExitFish();
            }
            Fish.GetComponent<CharacterMovement>().currentStack = this;
            Fish.transform.eulerAngles = anle;
        }

    }

    private void Update()
    {
        if (HaveAFish)
        {
            StuckUpdate();

        }
    }

    public void ExitFish()
    {
        HaveAFish = false;
        Fish = null;
        Stackfloat = MinStackfloat;
        if (disableAfterUse)
        { 
            enabled = false;
        }
    }
    public void StuckUpdate()
    {

        if (HaveAFish == true)
        {
            Fish.transform.position = StuckInPlace.transform.position;

            if (Input.GetKeyDown(KeyCode.A) || pressedRight == true && Input.GetKeyDown(KeyCode.D))
            {
                if (pressedRight == false && Input.GetKeyDown(KeyCode.A))
                {
                    Stackfloat += StackAdd;
                    //Fish.transform.Rotate(Vector3.forward, 50);
                    //RotateFish(-50);
                    pressedRight = true;
                }
                if (pressedRight == true && Input.GetKeyDown(KeyCode.D))
                {
                    Stackfloat += StackAdd;
                    //Fish.transform.Rotate(Vector3.forward, -50);
                    //RotateFish(50);
                    pressedRight = false;
                }
            }
            else
            {
                Stackfloat = Stackfloat - Time.deltaTime;
            }

            transform.position = StuckInPlace.transform.position;
            if (MaxStackfloat <= Stackfloat)
            {
                Fish.GetComponent<CharacterMovement>().currentStack = null;
                Fish.GetComponent<CharacterMovement>().StackIn = false;
                Fish.GetComponent<Rigidbody2D>().velocity = Vector2.up * jumpOut;
                ExitFish();
                TapButtons.transform.GetChild(0).gameObject.SetActive(false);
            }
            if (MinStackfloat >= Stackfloat)
            {
                Stackfloat = MinStackfloat;
            }

        }
    }

    private IEnumerator RotateFish(float force)
    {
        transform.Rotate(Vector3.forward, force);
        yield return new WaitForSeconds(1.5f);
        transform.Rotate(Vector3.forward, 0f);
    }
}
