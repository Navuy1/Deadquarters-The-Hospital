using UnityEngine;
using UnityEngine.Rendering.Universal;



public class SettingsStore : MonoBehaviour
{
    public GameSettings settings;
    public bool bloodEnabled;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void toggleBlood()
    {
        bloodEnabled = !bloodEnabled;
    }

    // Update is called once per frame
    void Update()
    {
        settings.bloodEnabled = bloodEnabled;
    }
}
