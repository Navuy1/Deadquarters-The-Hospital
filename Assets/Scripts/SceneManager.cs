using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneHandler", menuName = "Scriptable Objects/SceneHandler")]
public class SceneHandler : ScriptableObject
{
    string lastScene = "HospitalHall1";
    string currentScene = "HospitalHall1";
    public void ChangeScene(string scene)
    {
        SceneManager.LoadScene(scene, LoadSceneMode.Single);
    }
}
