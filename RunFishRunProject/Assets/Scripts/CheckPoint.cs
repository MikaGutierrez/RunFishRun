using GameSave;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using static DataToSave;

public class CheckPoint : MonoBehaviour
{
    private Saver saver;

    private void Awake()
    {
        saver = new Saver(Application.persistentDataPath, "player.json");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {

            SaveData data = saver.Load<SaveData>();
            data.xPosition = transform.position.x;
            data.yPosition = transform.position.y;
            saver.Save(data);
        }
    }
}
