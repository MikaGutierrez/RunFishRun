using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverCheckCollider : MonoBehaviour
{
    public GameObject SpawnSplash;

    private void Start()
    {
        SpawnSplash.SetActive(false);
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Lever"))
        {
            SpawnSplash.SetActive(true);
        }
    }
}
