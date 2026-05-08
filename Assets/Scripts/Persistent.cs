using System.Collections.Generic;
using UnityEngine;

public class Persistent : MonoBehaviour
{
    public static Dictionary<string, Persistent> globalData = new Dictionary<string, Persistent>();
    public static Dictionary<string, Dictionary<string, ZombieData>> persistentZombies = new Dictionary<string, Dictionary<string, ZombieData>>();
    public static Dictionary<string, Dictionary<string, ItemData>> persistentItems = new Dictionary<string, Dictionary<string, ItemData>>();
    public string sceneName;
    //public Dictionary<string, ZombieData> zombies = new Dictionary<string, ZombieData>();

    void Awake()
    {
        //print(zombies.Count);
        if (globalData.ContainsKey(sceneName))
        {
            Destroy(this.gameObject);
        }
        else
        {
            globalData.Add(sceneName, this);
            persistentZombies.Add(sceneName, new Dictionary<string, ZombieData>());
            persistentItems.Add(sceneName, new Dictionary<string, ItemData>());
            DontDestroyOnLoad(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
