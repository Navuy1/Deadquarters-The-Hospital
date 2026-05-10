using UnityEngine;

public class FadeFromBlack : MonoBehaviour
{
    private float fadeStart;
    public float fadeLength;
    public SpriteRenderer blackScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //blackScreen = GetComponent<SpriteRenderer>();
    }
    void Awake()
    {
        blackScreen.color = Color.black;
        fadeStart = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - fadeStart <= fadeLength)
        blackScreen.color = Color.Lerp(new Color (0, 0, 0, 1), new Color(0, 0, 0, 0), (Time.time - fadeStart) / fadeLength);
    }
}
