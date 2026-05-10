using UnityEngine;

public class DeathScreen : MonoBehaviour
{
    private float awakeTime;
    private float fadeStart;
    public float fadeLength;
    public float restartDelay;
    public SceneHandler sceneHandler;
    public DataManager playerData;
    public SpriteRenderer blackScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    void Awake()
    {
        awakeTime = Time.time;
        playerData.playerHealth = playerData.playerMaxHealth;
        playerData.ammo = 0;
        fadeStart = Time.time + restartDelay - fadeLength;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > fadeStart)
        {
            blackScreen.color = Color.Lerp(new Color(0, 0, 0, 0), new Color(0, 0, 0, 1), (Time.time - fadeStart) / fadeLength);
        }

            if (Time.time - awakeTime > restartDelay)
        {
            sceneHandler.lastScene = "HospitalHall1";
            sceneHandler.currentScene = "HospitalHall1";
            Persistent.persistentZombies.Clear();
            Persistent.persistentItems.Clear();
            Persistent.globalData.Clear();

            sceneHandler.ChangeScene("HospitalHall1");
        }
    }
}
