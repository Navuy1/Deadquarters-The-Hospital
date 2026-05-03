using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RandomTips : MonoBehaviour
{
    public TextMesh textMesh;

    public List<string> tips = new List<string>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tips.Add("Conserve your ammo and use your\r\nmachete. You will only ever have half enough\r\nbullets to gun every zombie down.");
        tips.Add("Don't focus too much on getting\r\na perfect parry. It is better to parry an attack\r\nearly than to be punched in the face.");
        tips.Add("Try not to let zombies attack in\r\ngroups, as they will overwhelm you. Alert a single\r\nzombie at a time using your handgun.");
        tips.Add("A zombie at full health takes 10 handgun\r\nshots to kill, and half as many machete slashes.");
        tips.Add("Slashing a stunned zombie with your machete\r\nafter performing a perfect parry will deal 50 damage.");
        tips.Add("You can stun a zombie and run past it, but it\r\nis safer to kill every zombie before moving forward.");

        int randomIndex = UnityEngine.Random.Range(0, tips.Count);
        textMesh.text = "TIP: "+tips[randomIndex].ToUpper();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
