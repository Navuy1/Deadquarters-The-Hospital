using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public DataManager playerData;
    [SerializeField] private RectTransform HealthBar;
    [SerializeField] private RectTransform DamageBar;
    [SerializeField] private TMP_Text AmmoDisplay;
    [SerializeField] private TMP_Text Notifier;

    private float lastNotification = 0;
    private float notificationLength = 2;
    private bool notificationEnded = true;
    private float notificationFadeTime = 0;
    private float notificationFadeLength = 15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetNotifierText(string text, float length)
    {
        Notifier.text = text;
        Notifier.color = Color.white;
        lastNotification = Time.time;
        notificationLength = length;
        notificationEnded = false;
    }

    // Update is called once per frame
    void Update()
    {
        AmmoDisplay.text = $"<size=48>{playerData.ammo}</size> ROUNDS\r\nHANDGUN";
        HealthBar.sizeDelta = new Vector2(playerData.playerHealth / playerData.playerMaxHealth * 500, 10);
        DamageBar.sizeDelta = Vector2.Lerp(DamageBar.sizeDelta, HealthBar.sizeDelta, Time.deltaTime * 10);
        if (Time.time - lastNotification > notificationLength)
        {
            if (!notificationEnded)
            {
                notificationEnded = true;
                notificationFadeTime = Time.time;
            }

            Notifier.color = Color.Lerp(Notifier.color, new Color(1, 1, 1, 0), ((Time.time - notificationFadeTime) / notificationFadeLength));
        }
    }
}
