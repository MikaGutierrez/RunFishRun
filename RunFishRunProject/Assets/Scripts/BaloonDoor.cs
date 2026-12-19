using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaloonDoor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            //Vector2 hitPoint = collision.ClosestPoint(transform.position);
            if (collision.GetComponent<CharacterMovement>().canJoint == true)
            {
                collision.GetComponent<CharacterMovement>().springJoint.enabled = false;
            }
        }
    }
}
