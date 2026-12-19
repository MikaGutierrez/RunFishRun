using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaloonSpawn : MonoBehaviour
{
    public Transform postition;
    public GameObject baloon;
    public float time;

    private void Start()
    {
        StartCoroutine(CantCatch());
    }

    private IEnumerator CantCatch()
    {
        yield return new WaitForSeconds(time);
        Instantiate(baloon, postition.position, Quaternion.identity);
        StartCoroutine(CantCatch());
    }
}
