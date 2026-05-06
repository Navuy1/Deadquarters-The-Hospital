using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public string ButtonFunction;
    private Button button;
    private AudioSource soundHandler;
    private float lastPress = -2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();
        soundHandler = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //((IPointerEnterHandler)button).OnPointerEnter(eventData);
        soundHandler.clip = Resources.Load<AudioClip>("Sounds/UI/buttonhover");
        soundHandler.Play();
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        //((IPointerExitHandler)button).OnPointerEnter(eventData);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (Time.time - lastPress > 2f)
        {
            lastPress = Time.time;
            soundHandler.clip = Resources.Load<AudioClip>("Sounds/UI/buttonpress");
            soundHandler.Play();
            if (ButtonFunction.Equals("play"))
                transform.parent.GetComponent<MenuHandler>().PlayButton();
        }
    }
}
