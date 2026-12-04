using GameSave;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static DataToSave;

public class Collectables : MonoBehaviour
{
    public GameObject Self;
    public GameObject SoundCollectable;
    public string addName;
    public string fullName;
    private bool IsDestroyed;
    public bool collected;
    private Saver saver;


    private void Awake()
    {
        saver = new Saver(Application.persistentDataPath, "player.json");
    }
    void Start()
    {
        fullName = SceneManager.GetActiveScene().name + "_" + addName;

        SaveData data = saver.Load<SaveData>();
        if (data != null)
        {
            if (data.collected != null)
            {
                foreach (string collectable in data.collected)
                {
                    if (collectable == fullName)
                    {
                        collected = true;
                    }
                }
            }
        }
        else
        { Debug.Log("нет"); }

        if (collected == false)
        {
            Debug.Log("грустно собери меня");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            CharacterMovement.CollectblesCount += 1;
            StartCoroutine(Destroy());
        }
    }
    // Start is called before the first frame update


    private IEnumerator Destroy()
    {
        if (collected == false)
        {
            Debug.Log("0");
            SaveData data = saver.Load<SaveData>();
            
            if (data == null)
            {
                data = new SaveData();
            }


            if (data != null)
            {
                Debug.Log("1");
                if (data.collected == null)
                {
                    Debug.Log("2");
                    data.collected = new List<string>();
                }
                data.collected.Add(fullName);
            }
            saver.Save(data);
        }



        if (IsDestroyed == false)
        {
            IsDestroyed = true;
            Instantiate(SoundCollectable, new Vector3(transform.position.x, transform.position.y, 0f), Quaternion.Euler(0f, 0f, 0f));
        }
        yield return new WaitForSeconds(0.005f);
        Destroy(Self);
    }
}
