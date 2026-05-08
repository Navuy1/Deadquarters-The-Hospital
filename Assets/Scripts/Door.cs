using UnityEditor.Search.Providers;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class Door : MonoBehaviour
{
    //public SceneHandler SceneHandler;
    public SpriteRenderer InteractIcon;
    public CharacterController PlayerController;
    public DoorHandler DoorHandler;
    public string Destination;

    private bool CanEnter = false;

    private PlayerControls controls;

    private void Awake()
    {
        controls = new PlayerControls();
    }
    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DoorHandler = transform.parent.GetComponent<DoorHandler>();
        Destination = transform.name;
        controls.Player.Interact.started += ctx => Interact(ctx);
    }

    void Interact(InputAction.CallbackContext ctx)
    {
        print("enter new room");
        if (CanEnter)
        {
            DoorHandler.Enter(Destination);
        }
    }

    // Update is called once per frame
    void Update()
    {
        var itemPos = transform.position;
        var mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var plrPos = PlayerController.transform.position;

        CanEnter = Mathf.Abs(itemPos.x - plrPos.x) < 1.5f;

        if (CanEnter)
        {
            InteractIcon.color = Color.Lerp(InteractIcon.color, new Color(1, 1, 1), Time.deltaTime * 10);
        }
        else
        {
            InteractIcon.color = Color.Lerp(InteractIcon.color, new Color(0, 0, 0), Time.deltaTime * 30);
        }
    }
}
