using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;

public class GameManager1 : MonoBehaviour
{
    private static GameManager1 instance; // Typical name for a singleton.
    public static GameManager1 Instance // Safer as a property.
    {
        get { return instance; }
        private set { }
    }
    // Inside class we'll use private variable, outside we'll use property.

    public int score;
    public Vector3 objectPosition;


    // Save/Load
    private BinaryFormatter bf;
    private string savePath;
    // Extension not necessary : specifies that it is data. 
    // Could just call it saveData, for ex.


    [Serializable]
    private class SaveData
    {
        public int score;
        public float[] position;
    }


    private void Awake()
    {
        bf = new();
        savePath = Application.persistentDataPath + "/save.dat";

        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            Load();
            instance = this;
        }
        else if (instance != this) // could just be else, but this is extra insurance.
        {
            Destroy(gameObject); // make sure to destroy whole game object, not just the component.
        }
    }

    public void Save()
    {
        FileStream file = File.Create(savePath);
        SaveData saveData = new SaveData();

        saveData.score = score;
        saveData.position = new float[3] { objectPosition.x, objectPosition.y, objectPosition.z };
        bf.Serialize(file, saveData);
        file.Close();
    }

    public void Load()
    {
        if (File.Exists(savePath))
        {
            FileStream file = File.OpenRead(savePath);
            SaveData saveData = (SaveData)bf.Deserialize(file);
            // issue here : "end of stream encountered before ârsing was completed"
            file.Close();
            score = saveData.score;
            objectPosition = new Vector3(saveData.position[0], saveData.position[1], saveData.position[2]);
        }
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    // must correct save and load from pushed repo.
}