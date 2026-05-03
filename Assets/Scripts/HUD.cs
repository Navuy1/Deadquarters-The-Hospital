using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public DataManager playerData;
    [SerializeField] private RectTransform HealthBar;
    [SerializeField] private RectTransform DamageBar;
    [SerializeField] private TMP_Text AmmoDisplay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        AmmoDisplay.text = $"<size=48>{playerData.ammo}</size> ROUNDS\r\nHANDGUN";
        HealthBar.sizeDelta = new Vector2(playerData.playerHealth / playerData.playerMaxHealth * 500, 10);
        DamageBar.sizeDelta = Vector2.Lerp(DamageBar.sizeDelta, HealthBar.sizeDelta, Time.deltaTime * 10);
    }
}
