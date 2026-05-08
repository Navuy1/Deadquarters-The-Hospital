using System.Collections.Generic;
using UnityEngine;

public class ItemHandler : MonoBehaviour
{
    public Dictionary<string, ItemData> items = new Dictionary<string, ItemData>();
    public string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Persistent.persistentItems[sceneName] == null || Persistent.persistentItems[sceneName].Count == 0)
        {
            print("creating new item data");
            foreach (Transform t in transform)
            {
                GroundItem i = t.GetComponent<GroundItem>();
                ItemData data = new ItemData();
                data.position = i.transform.position;
                data.ID = i.itemID;
                Persistent.persistentItems[sceneName].Add(i.itemID, data);
            }
        }
        else
        {
            print("importing item data");
            foreach (Transform t in transform)
            {
                GroundItem i = t.GetComponent<GroundItem>();
                ItemData d = Persistent.persistentItems[sceneName][i.itemID];
                if (d.exists)
                {
                    i.transform.position = d.position;
                }
                else
                {
                    Destroy(i.gameObject);
                }
            }
        }
    }

    public void ItemUsed(string itemID)
    {
        print("item removed");
        ItemData d = Persistent.persistentItems[sceneName][itemID];
        d.exists = false;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SaveToScene()
    {
        print("exporting item data");
        foreach (Transform t in transform)
        {
            GroundItem i = t.GetComponent<GroundItem>();
            Persistent.persistentItems[sceneName][i.itemID].position = i.transform.position;
        }
        print("exported " + Persistent.persistentItems[sceneName].Count + " items");
    }
}
