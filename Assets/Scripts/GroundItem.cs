using UnityEngine;
using UnityEngine.InputSystem;

public class GroundItem : MonoBehaviour
{
    [SerializeField] SpriteRenderer InteractIcon;
    [SerializeField] GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var itemPos = transform.position;
        var mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var plrPos = Player.transform.position;

        if ((itemPos - mousePos).magnitude < 1 && (itemPos - plrPos).magnitude < 5)
        {
            InteractIcon.color = Color.Lerp(InteractIcon.color, new Color(1, 1, 1), Time.deltaTime * 10);
        } else
        {
            InteractIcon.color = Color.Lerp(InteractIcon.color, new Color(0, 0, 0), Time.deltaTime * 30);
        }
    }
}
