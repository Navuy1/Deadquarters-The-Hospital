using System.Collections.Generic;
using UnityEngine;
public class SceneData : MonoBehaviour
{
    public string sceneName;
    public List<ZombieData> zombies = new List<ZombieData>();
    public SceneHandler sceneHandler;
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(this);
        print(zombies.Count);
    }
}