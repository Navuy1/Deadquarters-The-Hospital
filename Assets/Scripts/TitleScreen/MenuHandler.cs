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

    public Canvas mainMenuCanvas;
    public Canvas howToPlayCanvas;
    public Canvas creditsCanvas;
    public Canvas settingsCanvas;

    public void PlayButton()
    {
        lastButtonPress = Time.time;
        playButtonPressed = true;
        playerData.ammo = 0;
        playerData.playerHealth = playerData.playerMaxHealth;
        Persistent.persistentZombies.Clear();
        Persistent.persistentItems.Clear();
        Persistent.globalData.Clear();
    }
    public void SettingsButton()
    {
        lastButtonPress = Time.time;
        mainMenuCanvas.enabled = false;
        settingsCanvas.enabled = true;
    }
    public void BackFromSettings()
    {
        lastButtonPress = Time.time;
        settingsCanvas.enabled = false;
        mainMenuCanvas.enabled = true;
        
    }
    public void CreditsButton()
    {
        lastButtonPress = Time.time;
        mainMenuCanvas.enabled = false;
        creditsCanvas.enabled = true;
    }

    public void BackFromCredits()
    {
        lastButtonPress = Time.time;
        creditsCanvas.enabled = false;
        mainMenuCanvas.enabled = true;
    }
    public void HelpButton()
    {
        lastButtonPress = Time.time;
        mainMenuCanvas.enabled = false;
        howToPlayCanvas.enabled = true;
    }

    public void BackFromHelp()
    {
        lastButtonPress = Time.time;
        howToPlayCanvas.enabled = false;
        mainMenuCanvas.enabled = true;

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
