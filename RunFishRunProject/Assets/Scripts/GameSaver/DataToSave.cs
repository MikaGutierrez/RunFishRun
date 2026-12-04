using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataToSave : MonoBehaviour
{
    [System.Serializable]
    public class SaveData
    {
        public float xPosition;
        public float yPosition;
        public List<string> collected;
    }
}
