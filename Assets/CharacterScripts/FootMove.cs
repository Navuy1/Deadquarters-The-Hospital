using System;
using UnityEngine;

public class FootMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float timeOffset;

    void Start()
    {
        
    }

    float vertFunc1(float k)
    {
        return (float)(Math.Sin(2 * Math.PI * k + Math.PI * 0.5) * 0.5);
    }
    float vertFunc2(float k)
    {
        return 0f;
    }
    float vertFunc3(float k)
    {
        return (float)(Math.Sin(4 * Math.PI * k - Math.PI * 0.5) * 0.5 + 0.5);
    }
    float vertFunc4(float k)
    {
        return (float)(Math.Sin(4 * Math.PI * k - Math.PI * 0.5) * 0.25 + 0.75);
    }

    float getX(float k)
    {
        return (float)(-3 * Math.Sin(2 * Math.PI * k + Math.PI) * 0.25-0.1);
    }

    float getY (float k)
    {
        if (k >= 0f && k <= 0.25f)
        {
            return vertFunc1(k);
        } else if (k < 0.5)
        {
            return vertFunc2(k);
        } else if (k < 0.75) { 
            return vertFunc3(k);
        } else
        {
            return vertFunc4(k);
        }
    }

    float getRot (float k)
    {
        return (float)(-3 * Math.Sin(2 * Math.PI * k + Math.PI) * 0.4)-7f;
    }

    // Update is called once per frame
    void Update()
    {
        float k = (float)((Time.time + timeOffset) % 1);
        this.transform.localPosition = new Vector2(getX(k), getY(k)*0.4f);
        this.transform.rotation = Quaternion.Euler(0, 0, getRot(k) * Mathf.Rad2Deg);
    }
}
