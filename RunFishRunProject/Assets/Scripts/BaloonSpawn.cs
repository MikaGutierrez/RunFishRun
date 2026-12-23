using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaloonSpawn : MonoBehaviour
{
    public Transform postition;
    public GameObject[] baloons;
    public float time;

    private void Start()
    {
        StartCoroutine(CantCatch());
    }

    private IEnumerator CantCatch()
    {
        yield return new WaitForSeconds(time);

        int randomIndex = Random.Range(0, baloons.Length);

        Instantiate(baloons[randomIndex], postition.position, Quaternion.identity);

        StartCoroutine(CantCatch());
    }
}