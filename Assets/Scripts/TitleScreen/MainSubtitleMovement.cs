using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainSubtitleMovement : MonoBehaviour
{
    public List<TMP_FontAsset> fonts = new List<TMP_FontAsset>();

    private float lastJitter = 0;
    private float jitterDelay = 0;
    private TMP_Text textObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textObj = transform.GetChild(0).GetComponent<TMP_Text>();
        print(textObj.text);
    }

    // Update is called once per frame
    void Update()
    {
       if (Time.time - lastJitter > jitterDelay)
        {
            lastJitter = Time.time;
            jitterDelay = Random.Range(0.1f, 1.0f);
            textObj.rectTransform.localPosition = new Vector3(Random.Range(-10f, 10f), Random.Range(-5f, 5f), 0);
            textObj.fontSize = Random.Range(64, 96);
            textObj.font = fonts[Random.Range(0, fonts.Count)];
        }
    }
}
