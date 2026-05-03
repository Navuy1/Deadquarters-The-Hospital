using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneHandler", menuName = "Scriptable Objects/SceneHandler")]
public class SceneHandler : ScriptableObject
{
    public void ChangeScene(string scene)
    {
        SceneManager.LoadScene(scene, LoadSceneMode.Single);
    }
}
