using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class ZombieHandler : MonoBehaviour
{
    public SceneData sceneData;
    public List<ZombieData> zombies = new List<ZombieData>();

    void OnEnable()
    {
        //print(sceneData.zombies.Count);
        if (sceneData.zombies == null || sceneData.zombies.Count == 0)
        {
            print("creating new zombie data");
            foreach (Transform t in transform)
            {
                ZombieMovement z = t.GetComponent<ZombieMovement>();
                ZombieData data = new ZombieData();
                data.health = z.GetHealth();
                data.position = z.transform.position;
                data.ID = z.zombieID;
                sceneData.zombies.Add(data);
            }
        }
        else
        {
            print("importing zombie data");
            foreach (Transform t in transform)
            {
                ZombieMovement z = t.GetComponent<ZombieMovement>();
                foreach (ZombieData d in sceneData.zombies)
                {
                    if (d.ID.Equals(z.zombieID))
                    {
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
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ZombieDied(string zombieID)
    {
        print("zombie died");
        foreach (ZombieData d in sceneData.zombies)
        {
            if (d.ID.Equals(zombieID))
            {
                d.health = 0;
                d.alive = false;
            }
        }
    }

    public void SaveToScene()
    {
        print("exporting zombie data");
        foreach (Transform t in transform)
        {
            ZombieMovement z = t.GetComponent<ZombieMovement>();
            foreach (ZombieData d in sceneData.zombies)
            {
                if (d.ID.Equals(z.zombieID))
                {
                    d.health = z.GetHealth();
                    d.position = z.transform.position;
                }
            }
        }
        print("exported "+sceneData.zombies.Count+" zombies");
    }
}
