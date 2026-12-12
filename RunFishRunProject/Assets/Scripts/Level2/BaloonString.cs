using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaloonString : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            //Vector2 hitPoint = collision.ClosestPoint(transform.position);
            collision.GetComponent<CharacterMovement>().springJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();
            //collision.GetComponent<CharacterMovement>().springJoint.connectedAnchor = hitPoint;
            collision.GetComponent<CharacterMovement>().springJoint.enabled = true;
        }
    }
}
