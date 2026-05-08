using UnityEngine;
using UnityEngine.InputSystem;

public class GroundItem : MonoBehaviour
{
    [SerializeField] SpriteRenderer InteractIcon;
    [SerializeField] CharacterController PlayerController;
    [SerializeField] string item;
    [SerializeField] int amount = 10;
    [SerializeField] private HUD HUDObject;

    private PlayerControls controls;
    public DataManager playerData;
    public string itemID;
    public ItemHandler itemHandler;

    private bool canInteract = false;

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
        controls.Player.Interact.started += ctx => Interact(ctx);
    }

    void Interact(InputAction.CallbackContext ctx) {
        print("interacted");
        if (canInteract)
        {
            if (item.Equals("ammo"))
            {
                playerData.ammo += amount;
                PlayerController.PlaySound(Resources.Load<AudioClip>("Sounds/Items/ammobox"));
                HUDObject.SetNotifierText($"+ {amount} handgun rounds", 1);
            } else if (item.Equals("medkit"))
            {
                playerData.playerHealth = Mathf.Min(playerData.playerHealth + amount, playerData.playerMaxHealth);
                PlayerController.PlaySound(Resources.Load<AudioClip>("Sounds/Items/generic"));
                HUDObject.SetNotifierText($"<color=#0f0>+ {amount} health", 1);
            }
            Destroy(gameObject);
            itemHandler.ItemUsed(itemID);
        }
    }

    // Update is called once per frame
    void Update()
    {
        var itemPos = transform.position;
        var mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var plrPos = PlayerController.transform.position;

        canInteract = (itemPos - mousePos).magnitude < 1 && (itemPos - plrPos).magnitude < 3;

        if (canInteract)
        {
            InteractIcon.color = Color.Lerp(InteractIcon.color, new Color(1, 1, 1), Time.deltaTime * 10);
        } else
        {
            InteractIcon.color = Color.Lerp(InteractIcon.color, new Color(0, 0, 0), Time.deltaTime * 30);
        }
    }
}
