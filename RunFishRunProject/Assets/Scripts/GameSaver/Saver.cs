using Newtonsoft.Json;
using System.IO;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

namespace GameSave
{
    public class Saver
    { 
        private string path;
        private string fileName;

        public Saver(string path, string fileName)
        {
            this.path = path;
            this.fileName = fileName;
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings()
            {
                TypeNameHandling = TypeNameHandling.All,
            };
        }

        public void Save<DataType>(DataType data)
        {
            var saverData = new SaverData<DataType>() { data = data };
            string json = JsonConvert.SerializeObject(saverData);
            File.WriteAllText(path + "/" + fileName, json);
        }

        public DataType Load<DataType>()
        {
            string fullPath = path + "/" + fileName;

            if (!File.Exists(fullPath))
            {
                Debug.Log("Нет Файла Сохранения");
                return default;
            }
            string json= File.ReadAllText(fullPath);
            return JsonConvert.DeserializeObject<SaverData<DataType>>(json).data;
        }

        public void DeleteSave()
        {
            string fullPath = path + "/" + fileName;

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                Debug.Log("Файл сохранения удалён");
            }
            else
            {
                Debug.Log("Файл сохранения в другом замке");
            }
        }
    }
}
