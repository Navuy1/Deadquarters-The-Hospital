using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public class MenuHandler : MonoBehaviour
{
    public SceneHandler sceneHandler;
    public GameSettings settings;
    public DataManager playerData;
    public SpriteRenderer BlackScreen;
    public AudioSource Music;
    public FullScreenPassRendererFeature FSPRF;
    public float fadeLength = 1.0f;

    private bool playButtonPressed = false;
    private bool gameLoaded = false;
    private float lastButtonPress = 0;

    public void PlayButton()
    {
        lastButtonPress = Time.time;
        playButtonPressed = true;
        playerData.ammo = 0;
        playerData.playerHealth = playerData.playerMaxHealth;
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
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - lastButtonPress > fadeLength && playButtonPressed && !gameLoaded)
        {
            sceneHandler.lastScene = "HospitalHall1";
            sceneHandler.currentScene = "HospitalHall1";
            sceneHandler.ChangeScene("HospitalHall1");
            gameLoaded = true;
        }
        else if (playButtonPressed)
        {
            BlackScreen.color = Color.Lerp(new Color(0, 0, 0, 0), Color.black, (Time.time - lastButtonPress) / fadeLength);
            Music.volume = 1f - ((Time.time - lastButtonPress) / fadeLength);
        }
    }
}
