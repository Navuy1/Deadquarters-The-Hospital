using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SceneData", menuName = "Scriptable Objects/SceneData")]
public class SceneData : ScriptableObject
{
    public string sceneName;
    public Dictionary<string, ZombieData> zombies = new Dictionary<string, ZombieData>();
    public float startPosition;
    public float playerPosition;
}
