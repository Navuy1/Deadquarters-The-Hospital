using UnityEngine;

[CreateAssetMenu(fileName = "DataManager", menuName = "Scriptable Objects/DataManager")]
public class DataManager : ScriptableObject
{
    public float playerHealth = 100;
    public float playerMaxHealth = 100;
    public int ammo = 0;
    public string scene = "HospitalHall1";
}
