using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SceneData", menuName = "Scriptable Objects/SceneData")]
[System.Serializable]
public class SceneData : ScriptableObject
{
    public string sceneName;
    public List<ZombieData> zombies;
    public float playerPosition;
    public SceneHandler sceneHandler;
}