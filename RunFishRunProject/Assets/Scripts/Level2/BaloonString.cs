using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaloonString : MonoBehaviour
{

    public GameObject fullBaloon;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.tag);
        if (collision.tag == "Player")
        {
            //Vector2 hitPoint = collision.ClosestPoint(transform.position);
            if (collision.GetComponent<CharacterMovement>().canJoint == true)
            {
                collision.GetComponent<CharacterMovement>().springJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();
                //collision.GetComponent<CharacterMovement>().springJoint.connectedAnchor = hitPoint;
                collision.GetComponent<CharacterMovement>().springJoint.enabled = true;
            }
        }
        if (collision.tag == "BaloonDestroy")
        {
            Destroy(fullBaloon);
        }
    }
}
