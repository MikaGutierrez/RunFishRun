using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BellTrigger : MonoBehaviour
{
    public  GameObject targetToDestroy;
    public Animator bellAnimator;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            bellAnimator.SetTrigger("ring");
            if (targetToDestroy != null)
            {
                Destroy(targetToDestroy);
            }
        }
    }
}
