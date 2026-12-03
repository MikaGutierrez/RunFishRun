using UnityEngine;
using GameSave;

public class SaveDelete : MonoBehaviour
{
    private Saver saver;

    void Start()
    {
        saver = new Saver(Application.persistentDataPath, "player.json");
    }

    public void ClearSave()
    {
        saver.DeleteSave();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            saver.DeleteSave();
        }
    }
}