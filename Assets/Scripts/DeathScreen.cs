using UnityEngine;

public class DeathScreen : MonoBehaviour
{
    private float awakeTime;
    public float restartDelay;
    public SceneHandler sceneHandler;
    public DataManager playerData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    void Awake()
    {
        awakeTime = Time.time;
        playerData.playerHealth = playerData.playerMaxHealth;
        playerData.ammo = 0;
    }

    // Update is called once per frame
    void Update()
    {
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
