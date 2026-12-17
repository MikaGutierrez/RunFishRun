using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : Animation
{
    public Rigidbody2D rb;
    public float TrampolineForce;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null)
        {
            collision.gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.up * TrampolineForce;
            PlaySounds(audioClips[0], p1: 1f, p2: 1.4f);
        }
    }
}
