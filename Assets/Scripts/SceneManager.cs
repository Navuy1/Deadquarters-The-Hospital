using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneHandler", menuName = "Scriptable Objects/SceneHandler")]
public class SceneHandler : ScriptableObject
{
    public string lastScene = "HospitalHall1";
    public string currentScene = "HospitalHall1";
    public Dictionary<string, SceneData> scenes = new Dictionary<string, SceneData>();
    public void ChangeScene(string scene)
    {
        SceneManager.LoadScene(scene, LoadSceneMode.Single);
        
    }
}
