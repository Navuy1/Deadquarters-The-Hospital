using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class ZombieHandler : MonoBehaviour
{
    public Persistent currentData;
    public Dictionary<string, ZombieData> zombies = new Dictionary<string, ZombieData>();
    public string sceneName;

    void Start()
    {
        //print(sceneData.zombies.Count);
        if (Persistent.persistentZombies[sceneName] == null || Persistent.persistentZombies[sceneName].Count == 0)
        {
            print("creating new zombie data");
            foreach (Transform t in transform)
            {
                ZombieMovement z = t.GetComponent<ZombieMovement>();
                ZombieData data = new ZombieData();
                data.health = z.GetHealth();
                data.position = z.transform.position;
                data.ID = z.zombieID;
                Persistent.persistentZombies[sceneName].Add(z.zombieID, data);
            }
        }
        else
        {
            print("importing zombie data");
            foreach (Transform t in transform)
            {
                ZombieMovement z = t.GetComponent<ZombieMovement>();
                ZombieData d = Persistent.persistentZombies[sceneName][z.zombieID];
                if (d.alive)
                {
                    z.transform.position = d.position;
                    z.SetHealth(d.health);
                }
                else
                {
                    Destroy(z.gameObject);
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ZombieDied(string zombieID)
    {
        print("zombie died");
        ZombieData d = Persistent.persistentZombies[sceneName][zombieID];
        d.health = 0;
        d.alive = false;
    }

    public void SaveToScene()
    {
        print("exporting zombie data");
        foreach (Transform t in transform)
        {
            ZombieMovement z = t.GetComponent<ZombieMovement>();
            Persistent.persistentZombies[sceneName][z.zombieID].health = z.GetHealth();
            Persistent.persistentZombies[sceneName][z.zombieID].position = z.transform.position;
        }
        print("exported "+Persistent.persistentZombies[sceneName].Count+" zombies");
    }
}
