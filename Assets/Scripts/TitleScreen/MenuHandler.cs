using UnityEngine;

public class MenuHandler : MonoBehaviour
{
    public SceneHandler sceneHandler;
    public void PlayButton()
    {
        sceneHandler.ChangeScene("MainGame");
    }
    public void SettingsButton()
    {

    }
    public void CreditsButton()
    {

    }
    public void HelpButton()
    {

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
