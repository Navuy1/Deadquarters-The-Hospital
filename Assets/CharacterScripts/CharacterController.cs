using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEngine.VFX;

public class CharacterController : MonoBehaviour
{
    [Header("IK Legs")]

    [SerializeField] private GameObject Hip;
    [SerializeField] private GameObject InnerUpperLeg;
    [SerializeField] private GameObject InnerLowerLeg;
    [SerializeField] private GameObject InnerAnkleL;
    [SerializeField] private GameObject InnerAnkleR;
    [SerializeField] private GameObject OuterUpperLeg;
    [SerializeField] private GameObject OuterLowerLeg;
    [SerializeField] private GameObject OuterAnkleL;
    [SerializeField] private GameObject OuterAnkleR;

    [Header("Torso")]

    [SerializeField] private GameObject Pelvis;
    [SerializeField] private GameObject PivotAbdomen;
    [SerializeField] private GameObject Abdomen;
    [SerializeField] private GameObject PivotChest;
    [SerializeField] private GameObject Chest;
    [SerializeField] private GameObject NeckL;
    [SerializeField] private GameObject NeckR;
    [SerializeField] private GameObject HeadPivot;

    [Header("Feet")]

    [SerializeField] private GameObject InnerFootAnchor;
    [SerializeField] private GameObject OuterFootAnchor;
    [SerializeField] private GameObject InnerFoot;
    [SerializeField] private GameObject OuterFoot;

    [Header("IK Arms")]

    [SerializeField] private GameObject LShoulder;
    [SerializeField] private GameObject RShoulder;
    [SerializeField] private GameObject OShoulder;
    [SerializeField] private GameObject InnerUpperArm;
    [SerializeField] private GameObject InnerLowerArm;
    [SerializeField] private GameObject InnerWrist;
    [SerializeField] private GameObject OuterUpperArm;
    [SerializeField] private GameObject OuterLowerArm;
    [SerializeField] private GameObject OuterWrist;

    [Header("Sprites")]

    [SerializeField] private GameObject SpriteIUL;
    [SerializeField] private GameObject SpriteILL;
    [SerializeField] private GameObject SpriteOUL;
    [SerializeField] private GameObject SpriteOLL;
    [SerializeField] private GameObject SpriteIUA;
    [SerializeField] private GameObject SpriteILA;
    [SerializeField] private GameObject SpriteIH;
    [SerializeField] private GameObject SpriteOUA;
    [SerializeField] private GameObject SpriteOLA;
    [SerializeField] private GameObject SpriteOH;
    [SerializeField] private GameObject SpriteHead;

    [Header("Rigid Body")]

    [SerializeField] private GameObject GroundCheck;
    [SerializeField] private LayerMask GroundLayer;
    [SerializeField] private Rigidbody2D RBD;

    [Header("Audio")]
    [SerializeField] private GameObject CharacterAudioSource;
    [SerializeField] private AudioSource Footsteps;
    [SerializeField] private AudioSource Music;

    [Header("Other")]

    [SerializeField] private GameObject LookAnchor;
    [SerializeField] private GameObject Gun;
    [SerializeField] private GameObject Machete;
    [SerializeField] private SpriteRenderer SpriteMachete;
    [SerializeField] private GameObject HeldFlashlight;

    [SerializeField] private Light2D MuzzleFlash1;
    [SerializeField] private Light2D MuzzleFlash2;
    [SerializeField] private Light2D MuzzleFlash3;

    [SerializeField] private Light2D FlashlightMain1;
    [SerializeField] private Light2D FlashlightGlow1;
    [SerializeField] private Light2D FlashlightRim1;

    [SerializeField] private Light2D FlashlightMain2;
    [SerializeField] private Light2D FlashlightGlow2;
    [SerializeField] private Light2D FlashlightRim2;

    [SerializeField] private ParticleSystem MuzzleFX;
    [SerializeField] private ParticleSystem GasFX;
    [SerializeField] private ParticleSystem SmokeFX;

    [SerializeField] private ParticleSystem ParryFX;
    [SerializeField] private VisualEffect ParryBlood;

    [SerializeField] private GameObject Muzzle;

    [SerializeField] private GameObject TracerPrefab;
    [SerializeField] private GameObject BulletContainer;
    [SerializeField] private LayerMask ZombieLayer;

    [SerializeField] private GameObject EjectionPort;
    [SerializeField] private ParticleSystem CasingFX;

    [SerializeField] private AnimationCurve CamShakeX;
    [SerializeField] private AnimationCurve CamShakeY;
    [SerializeField] private AnimationCurve CamShakeRot;

    [SerializeField] private VisualEffect BloodFX;

    [SerializeField] private GameObject CustomCursor;

    [SerializeField] private Volume GlobalVolume;

    [SerializeField] private AnimationCurve SwingX;
    [SerializeField] private AnimationCurve SwingY;
    [SerializeField] private AnimationCurve SwingRot;

    [SerializeField] private SpriteRenderer BlackScreen;
    [SerializeField] private HUD HUDObject;

    private PlayerControls controls;

    public GameSettings gameSettings;
    public DataManager playerData;
    public SceneHandler sceneHandler;

    private bool changingScene;
    private float sceneChangeStarted; 

    private bool alive = true;
    private float died = 0;
    private float deathLength = 4;

    private IKSolver InnerLeg = new IKSolver(0.5f, 0.5f, false);
    private IKSolver OuterLeg = new IKSolver(0.5f, 0.5f, false);

    private IKSolver InnerArm = new IKSolver(0.4f, 0.5f, true);
    private IKSolver OuterArm = new IKSolver(0.4f, 0.5f, true);

    private SpringVec3 AbdomenSpring;
    private SpringVec3 ChestSpring;
    private SpringVec3 CamPosSpring;
    private SpringF CamRotSpring;
    private SpringF CamZoomSpring;
    private SpringVec3 RecoilPos;
    private SpringF RecoilRot;
    private SpringVec3 PelvisSpring;
    private SpringVec3 MachetePosSpring;
    private SpringF MacheteRotSpring;

    private float gravity = 32.0f;
    private float walkSpeed = 4.0f;

    private Vector2 aimDir;
    private bool facingLeft = false;

    private bool isWalking = false;
    private bool wasGrounded;
    private bool isGrounded;
    private float wishX = 0;
    private Vector2 velocity = Vector2.zero;
    private float speedFactor = 1;
    private float pushX = 0;
    private float walkDir;
    private float walkInfluence;
    private float camShakeTime;

    private Foot innerFootClass;
    private Foot outerFootClass;

    private float muzzleFlashLength = 0.03f;
    private float lastShot = 0f;
    private float shotCooldown = 60f / 240f;
    private bool flashlightOn = true;

    private float bloodFactor = 0;
    private float bloodTarget = 0;
    private float lastHitTaken = 0;
    private float playerStunLength = 1.0f;

    private List<Bullet> bullets = new List<Bullet>();

    private List<AudioSource> soundSources = new List<AudioSource>();

    private VolumeProfile volProfile;
    private ColorAdjustments colorAdjustments;

    private bool wishMelee = false;
    private bool melee = false;
    private bool swingingMelee = false;
    private float meleeSwingTime = 0;
    private float meleeSwingLength = 0.2f;
    private float lastMeleeSwing = 0;
    private float lastMeleeReady = 0;
    private float lastGunReady = 0;
    private bool meleeHit = false;
    private Vector3 machetePos;

    private float incomingAttackInvoked = 0;
    private float parryWindow = 0.5f;
    private float perfectParryWindow = 0.9f;
    private float incomingAttackDelay = 1.0f;
    public bool beingAttacked = false;
    private bool parrying = false;
    private ZombieMovement zombieAttacking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void PlaySound(AudioClip clip)
    {
        AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
        soundSource.clip = clip;
        soundSource.Play();
        soundSources.Add(soundSource);
    }

    private void Awake()
    {
        AbdomenSpring = new SpringVec3(0.5f, 0.5f, 0.7f, Vector3.zero, 8.0f);
        ChestSpring = new SpringVec3(0.75f, 0.5f, 0.6f, Vector3.zero, 6.0f);
        CamPosSpring = new SpringVec3(1.0f, 0.5f, 1.0f, LookAnchor.transform.position, 2.0f);
        CamRotSpring = new SpringF(0.5f, 0.6f, 0.8f, 0, 8.0f);
        CamZoomSpring = new SpringF(1.0f, 0.8f, 1.4f, 2, 6.0f);
        RecoilPos = new SpringVec3(0.5f, 0.6f, 0.6f, Vector3.zero, 8.0f);
        RecoilRot = new SpringF(0.25f, 0.6f, 0.8f, 0, 6.0f);
        PelvisSpring = new SpringVec3(0.75f, 0.7f, 1.4f, Vector3.zero, 12.0f);
        MachetePosSpring = new SpringVec3(1.0f, 0.5f, 1.2f, Vector3.zero, 12.0f);
        MacheteRotSpring = new SpringF(0.5f, 0.6f, 1f, 0, 12.0f);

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
    private void Start()
    {
        if (playerData.playerHealth <= 0)
            playerData.playerHealth = playerData.playerMaxHealth;

        volProfile = GlobalVolume.profile;

        if (volProfile.TryGet<ColorAdjustments>(out colorAdjustments))
        {
            colorAdjustments.colorFilter.value = Color.white;
        }

        UnityEngine.Cursor.visible = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Confined;

        innerFootClass = new Foot(InnerFoot, 0.5f, Footsteps);
        outerFootClass = new Foot(OuterFoot, 0.0f, Footsteps);

        controls.Player.Walk.started += ctx => StartWalk(ctx);
        controls.Player.Walk.canceled += ctx => EndWalk(ctx);

        controls.Player.Jump.started += ctx => Jump(ctx);

        controls.Player.Attack.started += ctx => Attack(ctx);
        controls.Player.Flashlight.started += ctx => ToggleFlashlight(ctx);

        controls.Player.ReadyMelee.started += ctx => ReadyMelee(ctx);
        controls.Player.ReadyMelee.canceled += ctx => ReadyGun(ctx);

        controls.Player.Escape.started += ctx => EscapeToMenu(ctx);

        //controls.Player.TestHurt.started += ctx => TestHurt(ctx);
    }

    private void EscapeToMenu(InputAction.CallbackContext context)
    {
        sceneHandler.ChangeScene("TitleMenu");
    }

    private void StartWalk(InputAction.CallbackContext context)
    {
        walkDir = context.ReadValue<float>();
    }
    private void EndWalk(InputAction.CallbackContext context)
    {
        walkDir = context.ReadValue<float>();
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (isGrounded && alive)
        {
            velocity.y = 12.0f;
            PelvisSpring.push(new Vector3(0, -0.5f, 0));

            if (facingLeft)
            {
                AbdomenSpring.push(new Vector3(0, 0, 15));
                ChestSpring.push(new Vector3(0, 0, 15));
            }
            else
            {
                AbdomenSpring.push(new Vector3(0, 0, -15));
                ChestSpring.push(new Vector3(0, 0, -15));
            }
        }
    }

    private void Attack(InputAction.CallbackContext context)
    {
        if (alive)
        {
            if (!melee)
            {
                if (Time.time - lastShot > shotCooldown && playerData.ammo > 0)
                {
                    lastShot = Time.time;
                    MuzzleFlash1.enabled = true;
                    MuzzleFlash2.enabled = true;
                    MuzzleFlash3.enabled = true;
                    AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
                    soundSource.clip = Resources.Load<AudioClip>("Sounds/Character/Weapons/Handgun/fire");
                    soundSource.Play();
                    soundSources.Add(soundSource);
                    MuzzleFX.Emit(10);
                    GasFX.Emit(10);

                    GameObject tracer = Instantiate(TracerPrefab);
                    tracer.transform.SetParent(BulletContainer.transform, true);
                    Vector3 fireDir = Muzzle.transform.right;
                    tracer.transform.localScale = new Vector3(0, 0, 0);
                    tracer.transform.localPosition = Muzzle.transform.position;
                    bullets.Add(new Bullet(tracer, Muzzle.transform.position, fireDir, 50.0f, ZombieLayer));

                    if (facingLeft)
                    {
                        RecoilPos.push(new Vector3(0.3f, 0.1f, 0));
                        RecoilRot.push(-15);
                        RecoilRot.setPosition(RecoilRot.getPosition() - 15);
                        AbdomenSpring.push(new Vector3(0, 0, -15));
                        ChestSpring.push(new Vector3(0, 0, -15));
                        CamPosSpring.push(new Vector3(0.2f, 0, 0));
                        CamRotSpring.push(-5);
                    }
                    else
                    {
                        RecoilPos.push(new Vector3(-0.3f, 0.1f, 0));
                        RecoilRot.push(15);
                        RecoilRot.setPosition(RecoilRot.getPosition() + 15);
                        AbdomenSpring.push(new Vector3(0, 0, 15));
                        ChestSpring.push(new Vector3(0, 0, 15));
                        CamPosSpring.push(new Vector3(-0.2f, 0, 0));
                        CamRotSpring.push(5);
                    }

                    CasingFX.Emit(1);
                    camShakeTime = 0;
                    playerData.ammo--;
                }
                else if (playerData.ammo <= 0)
                {
                    AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
                    soundSource.clip = Resources.Load<AudioClip>("Sounds/Character/Weapons/Handgun/empty");
                    soundSource.Play();
                    soundSources.Add(soundSource);
                }
            }
            else
            {
                if (!swingingMelee && Time.time - lastHitTaken > playerStunLength)
                {
                    lastMeleeSwing = Time.time;
                    meleeHit = false;
                    swingingMelee = true;
                    camShakeTime = 0;
                    speedFactor = 0.5f;

                    AudioClip[] atkSounds = Resources.LoadAll<AudioClip>("Sounds/Character/Weapons/Machete/Attack");

                    if (atkSounds.Length > 0)
                    {
                        Debug.Log("swing");
                        int randomIndex = UnityEngine.Random.Range(0, atkSounds.Length);

                        AudioClip randomSound = atkSounds[randomIndex];

                        AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
                        soundSource.clip = randomSound;
                        soundSource.Play();
                        soundSources.Add(soundSource);
                    }

                    if (facingLeft)
                    {
                        AbdomenSpring.push(new Vector3(0, 0, 15));
                        ChestSpring.push(new Vector3(0, 0, 15));
                        //pushX = 8;
                    }
                    else
                    {
                        AbdomenSpring.push(new Vector3(0, 0, -15));
                        ChestSpring.push(new Vector3(0, 0, -15));
                        //pushX = -8;
                    }
                }
            }
        }
    }
    private void ToggleFlashlight(InputAction.CallbackContext context)
    {
        AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
        soundSource.clip = Resources.Load<AudioClip>("Sounds/Character/flashlight");
        soundSource.Play();
        soundSources.Add(soundSource);
        flashlightOn = !flashlightOn;
    }

    private void ReadyMelee(InputAction.CallbackContext context)
    {
        if (alive)
        wishMelee = true;
    }

    private void ReadyGun(InputAction.CallbackContext context)
    {
        if (alive)
        wishMelee = false;
    }

    public void QueueReceiveAttack(ZombieMovement dealtFrom)
    {
        beingAttacked = true;
        incomingAttackInvoked = Time.time;
        zombieAttacking = dealtFrom;
    }

    public void ReceiveAttack(ZombieMovement dealtFrom)
    {
        beingAttacked = false;

        float zombieDistance = Math.Abs(zombieAttacking.transform.position.x - transform.position.x);

        if (zombieDistance < 2.2f && zombieAttacking.IsAlive())
        {
            colorAdjustments.colorFilter.value = Color.Lerp(colorAdjustments.colorFilter.value, Color.red, 0.5f);

            bool comingFromLeft = (dealtFrom.transform.position.x - transform.position.x) < 0;

            lastHitTaken = Time.time;
            AudioClip[] hurtSounds = Resources.LoadAll<AudioClip>("Sounds/Character/Takumi/Hurt");

            if (hurtSounds.Length > 0)
            {
                Debug.Log("hurt");
                int randomIndex = UnityEngine.Random.Range(0, hurtSounds.Length);

                AudioClip randomSound = hurtSounds[randomIndex];

                AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
                soundSource.clip = randomSound;
                soundSource.Play();
                soundSources.Add(soundSource);
            }

            /*AudioSource soundSource2 = CharacterAudioSource.AddComponent<AudioSource>();
            soundSource2.clip = Resources.Load<AudioClip>("Sounds/Character/Weapons/Machete/impact1");
            soundSource2.Play();
            soundSources.Add(soundSource2);*/

            camShakeTime = 0;
            speedFactor = 0;

            if (comingFromLeft)
            {
                AbdomenSpring.push(new Vector3(0, 0, -30));
                ChestSpring.push(new Vector3(0, 0, -15));
                CamPosSpring.push(new Vector3(0.2f, 0, 0));
                CamRotSpring.push(-7);
                pushX = 6;
            }
            else
            {
                AbdomenSpring.push(new Vector3(0, 0, 30));
                ChestSpring.push(new Vector3(0, 0, 15));
                CamPosSpring.push(new Vector3(-0.2f, 0, 0));
                CamRotSpring.push(7);
                pushX = -6;
            }

            bool dead = (playerData.playerHealth <= 0);

            playerData.playerHealth -= UnityEngine.Random.Range(10f, 20f);

            BloodFX.SetFloat("Amount", Mathf.Lerp(8, 64, bloodFactor));
            if (gameSettings.bloodEnabled)
            {
                BloodFX.SendEvent("OnPlay");
                AddBlood(UnityEngine.Random.Range(0.1f, 0.2f));
            }

            if (!dead && playerData.playerHealth <= 0)
            {
                alive = false;
                died = Time.time;
                AudioSource soundSource1 = CharacterAudioSource.AddComponent<AudioSource>();
                soundSource1.clip = Resources.Load<AudioClip>("Sounds/Character/Takumi/death");
                soundSource1.Play();
                soundSources.Add(soundSource1);
                AudioSource soundSource2 = CharacterAudioSource.AddComponent<AudioSource>();
                soundSource2.clip = Resources.Load<AudioClip>("Sounds/Character/Generic/death");
                soundSource2.Play();
                soundSources.Add(soundSource2);
            }

            /*if (bloodFactor < 1.0f && gameSettings.bloodEnabled)
            {
                bloodFactor += 0.1f;
                BloodFX.SendEvent("OnPlay");
            }
            else
            {
                bloodFactor = 0.0f;
            }*/
        }
    }

    // Update is called once per frame
    private void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if (alive)
        aimDir = (mousePos - (Vector2)LookAnchor.transform.position).normalized;
        else
        {
            aimDir = new Vector2(facingLeft ? -0.5f : 0.5f, -1).normalized;
        }
        var aimVec = new Vector2(Mouse.current.position.ReadValue().x/Screen.width - 0.5f, Mouse.current.position.ReadValue().y / Screen.height - 0.5f);
        //aimDir = aimVec.normalized;

        if (aimDir.x != 0)
        {
            float aimAngle = Mathf.Atan2(aimDir.y, aimDir.x);
            if (!melee)
            {
                OuterWrist.transform.localPosition = aimDir * 0.4f + new Vector2((aimDir.y + 0.6f) * aimDir.x / Mathf.Abs(aimDir.x) * 0.25f, 0) + (Vector2)RecoilPos.getPosition();
                OuterWrist.transform.rotation = Quaternion.Euler(0, 0, aimAngle * Mathf.Rad2Deg + RecoilRot.getPosition());
                InnerWrist.transform.localPosition = aimDir * 0.4f + new Vector2((aimDir.y + 0.6f) * aimDir.x / Mathf.Abs(aimDir.x) * 0.25f, 0) + (Vector2)RecoilPos.getPosition();
                InnerWrist.transform.rotation = Quaternion.Euler(0, 0, aimAngle * Mathf.Rad2Deg + RecoilRot.getPosition());
            } else
            {
                float macheteRot = Mathf.PI / 2.5f + Mathf.Atan2(aimDir.y, Mathf.Abs(aimDir.x)) * 0.25f;
                Vector2 machetePos = new Vector2(Mathf.Cos(macheteRot) * (facingLeft ? -1 : 1), Mathf.Sin(macheteRot));
                MacheteRotSpring.setTarget(Mathf.Atan2(machetePos.y, machetePos.x) * Mathf.Rad2Deg);
                machetePos = new Vector2(machetePos.x, machetePos.y * 0.5f);
                MachetePosSpring.setTarget(machetePos);

                if (Time.time - lastMeleeSwing < meleeSwingLength)
                {
                    meleeSwingTime = (Time.time - lastMeleeSwing) / meleeSwingLength;
                    MachetePosSpring.setPosition(new Vector2
                        (
                            (0.5f + SwingX.Evaluate(meleeSwingTime)) * (facingLeft ? -1.0f : 0.8f),
                            SwingY.Evaluate(meleeSwingTime)
                        )
                    );
                    MacheteRotSpring.setPosition(SwingRot.Evaluate(meleeSwingTime) * (facingLeft ? -1 : 1) * 120 + (facingLeft ? 180 : 0));
                }

                Dictionary<string, GameObject> wrists = new Dictionary<string, GameObject>();
                if (facingLeft)
                {
                    wrists.Add("left", OuterWrist);
                    wrists.Add("right", InnerWrist);
                    Machete.transform.SetParent(SpriteIH.transform, false);
                    SpriteMachete.sortingOrder = -2;
                    HeldFlashlight.transform.SetParent(SpriteOH.transform, false);
                } else
                {
                    wrists.Add("left", InnerWrist);
                    wrists.Add("right", OuterWrist);
                    Machete.transform.SetParent(SpriteOH.transform, false);
                    SpriteMachete.sortingOrder = 3;
                    HeldFlashlight.transform.SetParent(SpriteIH.transform, false);
                }
                wrists["right"].transform.localPosition = MachetePosSpring.getPosition();
                wrists["right"].transform.rotation = Quaternion.Euler(0, 0, MacheteRotSpring.getPosition() + (facingLeft ? -20 : 15));
                wrists["left"].transform.localPosition = aimDir * 0.4f + new Vector2((aimDir.y + 0.6f) * aimDir.x / Mathf.Abs(aimDir.x) * 0.25f, -0.25f);
                wrists["left"].transform.rotation = Quaternion.Euler(0, 0, aimAngle * Mathf.Rad2Deg);
            }
        }

        if (facingLeft)
        {
            HeadPivot.transform.position = NeckL.transform.position;
            InnerLeg.Solve(Hip.transform.position, InnerAnkleL.transform.position, InnerUpperLeg.transform, InnerLowerLeg.transform, 90.0f);
            OuterLeg.Solve(Hip.transform.position, OuterAnkleL.transform.position, OuterUpperLeg.transform, OuterLowerLeg.transform, 90.0f);

            InnerLeg.SetInvert(true);
            OuterLeg.SetInvert(true);
            InnerArm.SetInvert(false);
            OuterArm.SetInvert(false);

            SpriteIUL.GetComponent<SpriteRenderer>().flipY = true;
            SpriteILL.GetComponent<SpriteRenderer>().flipY = true;
            SpriteOUL.GetComponent<SpriteRenderer>().flipY = true;
            SpriteOLL.GetComponent<SpriteRenderer>().flipY = true;
            SpriteIUA.GetComponent<SpriteRenderer>().flipY = true;
            SpriteILA.GetComponent<SpriteRenderer>().flipY = true;
            SpriteOUA.GetComponent<SpriteRenderer>().flipY = true;
            SpriteOLA.GetComponent<SpriteRenderer>().flipY = true;
            SpriteHead.GetComponent<SpriteRenderer>().flipX = true;
            SpriteIH.GetComponent<SpriteRenderer>().flipY = true;
            SpriteOH.GetComponent<SpriteRenderer>().flipY = true;
            Gun.GetComponent<SpriteRenderer>().flipY = true;
            Pelvis.GetComponent<SpriteRenderer>().flipX = true;
            Abdomen.GetComponent<SpriteRenderer>().flipX = true;
            Chest.GetComponent<SpriteRenderer>().flipX = true;
            InnerFoot.GetComponent<SpriteRenderer>().flipX = true;
            OuterFoot.GetComponent<SpriteRenderer>().flipX = true;
            EjectionPort.transform.localPosition = new Vector3(0, -0.1f, 0);
            EjectionPort.transform.localRotation = Quaternion.Euler(0, 0, 180);

            if (melee)
            {
                Machete.transform.localScale = new Vector3(1, -1, 1);
            }

            if (aimDir.x != 0)
            {
                HeadPivot.transform.rotation = Quaternion.FromToRotation(-Vector2.right, aimDir);

                AbdomenSpring.setTarget(new Vector3(0, 0, aimDir.y) * -10f);
                ChestSpring.setTarget(new Vector3(0, 0, aimDir.y) * -15f);
            }

            InnerArm.Solve(LShoulder.transform.position, InnerWrist.transform.position, InnerUpperArm.transform, InnerLowerArm.transform, 90.0f);
            OuterArm.Solve(OShoulder.transform.position, OuterWrist.transform.position, OuterUpperArm.transform, OuterLowerArm.transform, 90.0f);

            //AbdomenSpring.setTarget(Quaternion.FromToRotation(-Vector2.right, aimDir).eulerAngles * 1f);
            //ChestSpring.setTarget(Quaternion.FromToRotation(-Vector2.right, aimDir).eulerAngles * 0.5f);

            InnerFootAnchor.transform.localPosition = Vector3.Lerp(InnerFootAnchor.transform.localPosition, new Vector3(-0.1f, -2, 0), Time.deltaTime * 30);
            OuterFootAnchor.transform.localPosition = Vector3.Lerp(OuterFootAnchor.transform.localPosition, new Vector3(0.1f, -2, 0), Time.deltaTime * 30);
        }
        else
        {
            HeadPivot.transform.position = NeckR.transform.position;
            InnerLeg.Solve(Hip.transform.position, InnerAnkleR.transform.position, InnerUpperLeg.transform, InnerLowerLeg.transform, 90.0f);
            OuterLeg.Solve(Hip.transform.position, OuterAnkleR.transform.position, OuterUpperLeg.transform, OuterLowerLeg.transform, 90.0f);

            InnerLeg.SetInvert(false);
            OuterLeg.SetInvert(false);
            InnerArm.SetInvert(true);
            OuterArm.SetInvert(true);

            SpriteIUL.GetComponent<SpriteRenderer>().flipY = false;
            SpriteILL.GetComponent<SpriteRenderer>().flipY = false;
            SpriteOUL.GetComponent<SpriteRenderer>().flipY = false;
            SpriteOLL.GetComponent<SpriteRenderer>().flipY = false;
            SpriteIUA.GetComponent<SpriteRenderer>().flipY = false;
            SpriteILA.GetComponent<SpriteRenderer>().flipY = false;
            SpriteOUA.GetComponent<SpriteRenderer>().flipY = false;
            SpriteOLA.GetComponent<SpriteRenderer>().flipY = false;
            SpriteHead.GetComponent<SpriteRenderer>().flipX = false;
            SpriteIH.GetComponent<SpriteRenderer>().flipY = false;
            SpriteOH.GetComponent<SpriteRenderer>().flipY = false;
            Gun.GetComponent<SpriteRenderer>().flipY = false;
            Pelvis.GetComponent<SpriteRenderer>().flipX = false;
            Abdomen.GetComponent<SpriteRenderer>().flipX = false;
            Chest.GetComponent<SpriteRenderer>().flipX = false;
            InnerFoot.GetComponent<SpriteRenderer>().flipX = false;
            OuterFoot.GetComponent<SpriteRenderer>().flipX = false;
            EjectionPort.transform.localPosition = new Vector3(0, 0.1f, 0);
            EjectionPort.transform.localRotation = Quaternion.Euler(0, 0, 0);

            if (melee)
            {
                Machete.transform.localScale = new Vector3(1, 1, 1);
            }


            if (aimDir.x != 0)
            {
                HeadPivot.transform.rotation = Quaternion.FromToRotation(Vector2.right, aimDir);

                AbdomenSpring.setTarget(new Vector3(0, 0, aimDir.y) * 10f);
                ChestSpring.setTarget(new Vector3(0, 0, aimDir.y) * 15f);
            }

            InnerArm.Solve(RShoulder.transform.position, InnerWrist.transform.position, InnerUpperArm.transform, InnerLowerArm.transform, 90.0f);
            OuterArm.Solve(OShoulder.transform.position, OuterWrist.transform.position, OuterUpperArm.transform, OuterLowerArm.transform, 90.0f);

            //AbdomenSpring.setTarget(Quaternion.FromToRotation(Vector2.right, aimDir).eulerAngles * 1f);
            //ChestSpring.setTarget(Quaternion.FromToRotation(Vector2.right, aimDir).eulerAngles * 0.5f);

            InnerFootAnchor.transform.localPosition = Vector3.Lerp(InnerFootAnchor.transform.localPosition, new Vector3(0.1f, -2, 0), Time.deltaTime * 30);
            OuterFootAnchor.transform.localPosition = Vector3.Lerp(OuterFootAnchor.transform.localPosition, new Vector3(-0.1f, -2, 0), Time.deltaTime * 30);
        }

        CustomCursor.transform.position = mousePos;
        CustomCursor.transform.rotation = Quaternion.FromToRotation(new Vector3(-1, 1, 0).normalized, aimDir);

        if (!melee)
        {
            Machete.transform.localScale = Vector3.zero;

            Gun.transform.localScale = Vector3.one;
            FlashlightMain1.enabled = alive;
            FlashlightGlow1.enabled = alive;
            FlashlightRim1.enabled = alive;

            FlashlightMain2.enabled = false;
            FlashlightGlow2.enabled = false;
            FlashlightRim2.enabled = false;
        } else
        {
            Gun.transform.localScale = Vector3.zero;
            FlashlightMain1.enabled = false;
            FlashlightGlow1.enabled = false;
            FlashlightRim1.enabled = false;

            FlashlightMain2.enabled = alive;
            FlashlightGlow2.enabled = alive;
            FlashlightRim2.enabled = alive;
        }

        //HeadPivot.transform.rotation = Quaternion.Euler(0, 0, headAngle * Mathf.Rad2Deg);

        pushX = Mathf.Lerp(pushX, 0, Time.deltaTime * 10);
        wishX = Mathf.Lerp(wishX, walkDir, Time.deltaTime * 10);
        speedFactor = Mathf.Lerp(speedFactor, 1, Time.deltaTime * 1);
        velocity.x = wishX * walkSpeed * speedFactor + pushX;
        //print("grounded: "+isGrounded);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0;
        } else
        {
            velocity.y -= gravity * Time.deltaTime;
        }
        RBD.linearVelocity = velocity;

        if (isGrounded)
        {
            walkInfluence = Mathf.Lerp(walkInfluence, wishX*speedFactor, Time.deltaTime * 15);
        } else
        {
            walkInfluence = Mathf.Lerp(walkInfluence, 0, Time.deltaTime * 15);
        }

        walkInfluence += pushX / walkSpeed * 0.05f;

        innerFootClass.Move(walkInfluence, Time.time * walkSpeed / 4);
        outerFootClass.Move(walkInfluence, Time.time * walkSpeed / 4);

        float k = (float)(Time.time % 1);
        Pelvis.transform.localPosition = new Vector2(0, 0.25f * Mathf.Abs(Mathf.Cos(2.0f * Mathf.PI * k)) - 0.12f) * Mathf.Abs(wishX) + (Vector2)PelvisSpring.getPosition();

        PivotAbdomen.transform.localRotation = Quaternion.Euler(AbdomenSpring.getPosition() + new Vector3(0, 0, -wishX * 5.0f) + new Vector3(0, 0, 5f * Mathf.Abs(Mathf.Cos(2.0f * Mathf.PI * k)) - 2.5f) * wishX);
        PivotChest.transform.localRotation = Quaternion.Euler(ChestSpring.getPosition() + new Vector3(0, 0, -wishX * 5.0f) + new Vector3(0, 0, 5f * Mathf.Abs(Mathf.Cos(2.0f * Mathf.PI * k)) - 2.5f) * wishX);

        CamPosSpring.setTarget(LookAnchor.transform.position + new Vector3(aimVec.x * 10, 0, 0));
        CamRotSpring.setTarget(wishX);
        CamZoomSpring.setTarget(2 + Mathf.Abs(aimVec.x) * 6);
        Camera.main.orthographicSize = CamZoomSpring.getPosition();

        Camera.main.transform.position = CamPosSpring.getPosition() + new Vector3(CamShakeX.Evaluate(camShakeTime), CamShakeY.Evaluate(camShakeTime), 0) * 0.1f;
        Camera.main.transform.rotation = Quaternion.Euler(0, 0, CamRotSpring.getPosition() + CamShakeRot.Evaluate(camShakeTime));

        if (Time.time - lastShot > muzzleFlashLength)
        {
            MuzzleFlash1.enabled = false;
            MuzzleFlash2.enabled = false;
            MuzzleFlash3.enabled = false;
        }

        /*FlashlightMain.enabled = flashlightOn;
        FlashlightGlow.enabled = flashlightOn;
        FlashlightRim.enabled = flashlightOn;*/
        if (flashlightOn)
        {
            FlashlightMain1.intensity = Mathf.Lerp(FlashlightMain1.intensity, 2, Time.deltaTime * 60);
            FlashlightRim1.intensity = Mathf.Lerp(FlashlightMain1.intensity, 1, Time.deltaTime * 60);
            FlashlightGlow1.intensity = Mathf.Lerp(FlashlightMain1.intensity, 10, Time.deltaTime * 60);

            FlashlightMain2.intensity = Mathf.Lerp(FlashlightMain2.intensity, 2, Time.deltaTime * 60);
            FlashlightRim2.intensity = Mathf.Lerp(FlashlightMain2.intensity, 1, Time.deltaTime * 60);
            FlashlightGlow2.intensity = Mathf.Lerp(FlashlightMain2.intensity, 10, Time.deltaTime * 60);
        } else
        {
            FlashlightMain1.intensity = Mathf.Lerp(FlashlightMain1.intensity, 0, Time.deltaTime * 45);
            FlashlightRim1.intensity = Mathf.Lerp(FlashlightMain1.intensity, 0, Time.deltaTime * 45);
            FlashlightGlow1.intensity = Mathf.Lerp(FlashlightMain1.intensity, 0, Time.deltaTime * 45);

            FlashlightMain2.intensity = Mathf.Lerp(FlashlightMain2.intensity, 0, Time.deltaTime * 45);
            FlashlightRim2.intensity = Mathf.Lerp(FlashlightMain2.intensity, 0, Time.deltaTime * 45);
            FlashlightGlow2.intensity = Mathf.Lerp(FlashlightMain2.intensity, 0, Time.deltaTime * 45);
        }

        if (isGrounded && !wasGrounded)
        {
            PelvisSpring.push(new Vector3(0, -0.25f, 0));
            camShakeTime = 0;

            if (facingLeft)
            {
                AbdomenSpring.push(new Vector3(0, 0, 30));
                ChestSpring.push(new Vector3(0, 0, 15));
            }
            else
            {
                AbdomenSpring.push(new Vector3(0, 0, -30));
                ChestSpring.push(new Vector3(0, 0, -15));
            }
        }
        wasGrounded = isGrounded;

        if (camShakeTime < 1)
            camShakeTime += Time.deltaTime;

        InnerFootAnchor.transform.localRotation = Quaternion.Lerp(InnerFootAnchor.transform.localRotation, Quaternion.Euler(0, 0, isGrounded ? 0 : (facingLeft ? 45 : -45)), Time.deltaTime * 30);
        OuterFootAnchor.transform.localRotation = Quaternion.Lerp(OuterFootAnchor.transform.localRotation, Quaternion.Euler(0, 0, isGrounded ? 0 : (facingLeft ? 45 : -45)), Time.deltaTime * 30);

        for (int i = 0; i < bullets.Count; i++)
        {
            var bullet = bullets[i];
            bullet.Move();

            if (bullet.getLifetime() > 2.0f)
            {
                Destroy(bullet.getTracer());
                bullets.Remove(bullet);
                i--;
            }
        }

        float damagePercent = (playerData.playerMaxHealth - playerData.playerHealth) / playerData.playerMaxHealth;
        //bloodFactor = Mathf.Lerp(bloodFactor, damagePercent, Time.deltaTime); // COMMENTED FOR TESTING!!!
        bloodFactor = Mathf.Lerp(bloodFactor, bloodTarget, Time.deltaTime * 2);
        bloodTarget = Mathf.Lerp(bloodTarget, 0, Time.deltaTime * 0.01f);

        Pelvis.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        Abdomen.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        Chest.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteHead.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteIH.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteOH.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteILA.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteIUA.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteOLA.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteOUA.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteILL.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteIUL.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteOLL.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        SpriteOUL.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        InnerFoot.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        OuterFoot.GetComponent<SpriteRenderer>().material.SetFloat("_BloodFactor", bloodFactor);
        /*var properties = Abdomen.GetComponent<SpriteRenderer>().material.GetPropertyNames(MaterialPropertyType.Float);
        for (int i = 0; i < properties.Length; i++)
        {
            print(properties[i]);
        }*/

        //print(Abdomen.GetComponent<SpriteRenderer>().material.GetFloat("_BloodFactor"));

        if (Time.time - lastShot < 2.0f)
        {
            //if (!SmokeFX.isPlaying) SmokeFX.Play();
            SmokeFX.Emit(1);
        } else
        {
            //SmokeFX.Stop();
        }

        Camera.main.GetComponent<AudioReverbFilter>().reverbPreset = AudioReverbPreset.Hallway;
        AudioLowPassFilter lpf = Camera.main.GetComponent<AudioLowPassFilter>();
        lpf.cutoffFrequency = 22000;

        if (!alive)
        {
            walkDir = 0;
            PelvisSpring.setTarget(new Vector3((facingLeft ? -0.5f : 0.5f), -0.5f, 0));
            InnerWrist.transform.localPosition = new Vector3(0, -0.8f, 0);
            OuterWrist.transform.localPosition = new Vector3(0, -0.8f, 0);
            InnerWrist.transform.localRotation = Quaternion.Euler(0, 0, (facingLeft ? -90 : 90));
            OuterWrist.transform.localRotation = Quaternion.Euler(0, 0, (facingLeft ? -90 : 90));
            Camera.main.GetComponent<AudioReverbFilter>().reverbPreset = AudioReverbPreset.Drugged;
            //Machete.transform.localScale = Vector3.zero;
            //Gun.transform.localScale = Vector3.zero;
            if (Time.time - died > deathLength)
            {
                sceneHandler.ChangeScene("Death");
            } else
            {
                BlackScreen.color = Color.Lerp(BlackScreen.color, Color.black, (Time.time - died - deathLength / 2) / deathLength * 2);
                Music.volume = Mathf.Lerp(Music.volume, 0, (Time.time - died) / deathLength);
                lpf.cutoffFrequency = Mathf.Lerp(lpf.cutoffFrequency, 0, (Time.time - died) / deathLength);
            }
        }

        if (changingScene)
        {
            BlackScreen.color = Color.Lerp(BlackScreen.color, Color.black, (Time.time - sceneChangeStarted - 1 / 2) / 1 * 2);
            Music.volume = Mathf.Lerp(Music.volume, 0, (Time.time - sceneChangeStarted) / 1);
            lpf.cutoffFrequency = Mathf.Lerp(lpf.cutoffFrequency, 0, (Time.time - died) / 1);
        }

        colorAdjustments.colorFilter.value = Color.Lerp(colorAdjustments.colorFilter.value, Color.white, Time.deltaTime * 15);
        colorAdjustments.postExposure.value = Mathf.Lerp(colorAdjustments.postExposure.value, 0, Time.deltaTime * 5);
    }

    private void MacheteParry(bool perfect)
    {
        beingAttacked = false;
        parrying = false;
         
        bool parryLeft = (zombieAttacking.transform.position.x - transform.position.x) < 0;
        Vector2 mousePos = Mouse.current.position.ReadValue();

        if ((parryLeft && mousePos.x > Screen.width / 2) || (!parryLeft && mousePos.x < Screen.width / 2))
        {
            Mouse.current.WarpCursorPosition(new Vector2(Screen.width - mousePos.x, mousePos.y));
            facingLeft = !facingLeft;
        }

        MachetePosSpring.push(new Vector3(0, -1, 0));
        MacheteRotSpring.push((facingLeft ? 45 : -45));

        ParryFX.Emit(16);

        ParryBlood.SetFloat("Amount", UnityEngine.Random.Range(2, 8));
        if (gameSettings.bloodEnabled)
            ParryBlood.SendEvent("OnPlay");

        if (facingLeft)
        {
            AbdomenSpring.push(new Vector3(0, 0, -15));
            ChestSpring.push(new Vector3(0, 0, -15));
            CamPosSpring.push(new Vector3(0.2f, 0, 0));
            CamRotSpring.push(-5);
            pushX = 6;
        }
        else
        {
            AbdomenSpring.push(new Vector3(0, 0, 15));
            ChestSpring.push(new Vector3(0, 0, 15));
            CamPosSpring.push(new Vector3(-0.2f, 0, 0));
            CamRotSpring.push(5);
            pushX = -6;
        }

        camShakeTime = 0;
        AudioSource soundSource2 = CharacterAudioSource.AddComponent<AudioSource>();
        String soundPath = "Sounds/Character/Weapons/Machete/parry";
        if (perfect)
        {
            soundPath = "Sounds/Character/Weapons/Machete/perfectparry";
            colorAdjustments.postExposure.value = 3;
            HUDObject.SetNotifierText("<color=#ff0>perfect parry!", 0);
        }
        soundSource2.clip = Resources.Load<AudioClip>(soundPath);
        soundSource2.Play();
        soundSources.Add(soundSource2);

        zombieAttacking.AttackResponse(perfect ? 5.0f : 0.01f);
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(GroundCheck.transform.position, 0.2f, GroundLayer);
        isWalking = velocity.x > 0;
        if (alive)
        facingLeft = aimDir.x < 0;

        CustomCursor.GetComponent<SpriteRenderer>().color = Color.white;

        if (beingAttacked)
        {
            if (Time.time - incomingAttackInvoked > perfectParryWindow)
            {
                CustomCursor.GetComponent<SpriteRenderer>().color = Color.red;
            }
            else if (Time.time - incomingAttackInvoked > parryWindow)
            {
                CustomCursor.GetComponent<SpriteRenderer>().color = Color.green;
            }
        }

        for (int i = 0; i < soundSources.Count; i++)
            {
                var source = soundSources[i];
                if (!source.isPlaying)
                {
                    soundSources.Remove(source);
                    Destroy(source);
                    i--;
                }
            }

        if (Time.time - lastMeleeSwing < 0.5f) swingingMelee = true;
        else swingingMelee = false;

        if (!wishMelee && !swingingMelee && Time.time - lastMeleeReady > 0.5f && melee) {
            melee = false;
            lastGunReady = Time.time;
            AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
            soundSource.clip = Resources.Load<AudioClip>("Sounds/Character/Weapons/Handgun/equip");
            soundSource.Play();
            soundSources.Add(soundSource);
        }
        if (wishMelee && Time.time - lastGunReady > 0.25f && !melee) {
            melee = true;
            lastMeleeReady = Time.time;
            AudioSource soundSource1 = CharacterAudioSource.AddComponent<AudioSource>();
            soundSource1.clip = Resources.Load<AudioClip>("Sounds/Character/Weapons/Machete/equip");
            soundSource1.Play();
            soundSources.Add(soundSource1);

            float zombieDistance = 10;
            if (zombieAttacking != null)
            {
                zombieDistance = Math.Abs(zombieAttacking.transform.position.x - transform.position.x);
            }
            bool parry = (beingAttacked && Time.time - incomingAttackInvoked > parryWindow && zombieDistance < 2.5f);
            if (parry)
            {
                parrying = true;
                MacheteParry(Time.time - incomingAttackInvoked > perfectParryWindow);
                //lastMeleeReady -= 0.25f;
            }

            MachetePosSpring.setPosition(OuterWrist.transform.localPosition);
            MacheteRotSpring.setPosition(OuterWrist.transform.rotation.eulerAngles.z);
        }

        if (beingAttacked && Time.time - incomingAttackInvoked > incomingAttackDelay)
        {
            /*if (parrying)
            {
                //MacheteParry();
            }
            else
            {*/
                if (!changingScene)
                ReceiveAttack(zombieAttacking);
            //}
        }

        if (swingingMelee && !meleeHit)
        {
            Vector3 bladeTip = SpriteMachete.transform.position + SpriteMachete.transform.up * (facingLeft ? -1.2f : 1.2f);
            Vector3 bladeBase = Machete.transform.position;

            List<ZombieMovement> zombiesHit = new List<ZombieMovement>();

            for (float i = 0; i < 1; i += 0.1f) {
                Vector3 rayOrigin = Vector3.Lerp(bladeBase, bladeTip, i);

                RaycastHit2D hit = Physics2D.Raycast(rayOrigin, SpriteMachete.transform.right, 0.0f, ZombieLayer);

                if (hit)
                {
                    meleeHit = true;
                    ZombieMovement zombie;
                    hit.collider.gameObject.TryGetComponent<ZombieMovement>(out zombie);
                    if (zombie != null && !zombiesHit.Contains(zombie))
                    {
                        zombie.ReceiveAttack(machetePos, hit.point, Vector3.zero, true);
                        AudioSource soundSource1 = CharacterAudioSource.AddComponent<AudioSource>();
                        soundSource1.clip = Resources.Load<AudioClip>("Sounds/Character/Weapons/Machete/impact1");
                        soundSource1.Play();
                        soundSources.Add(soundSource1);
                        //zombiesHit.Add(zombie);
                        //print("hit zombie " + zombiesHit.Count);
                    }
                    break;
                }
            }
        }
    }

    public void AddBlood(float amount)
    {
        bloodTarget = Mathf.Clamp(bloodTarget + amount, 0, 1.25f);
        bloodFactor += amount / 4;
    }

    public void ChangeScene()
    {
        changingScene = true;
        sceneChangeStarted = Time.time;
    }

    public void SetCameraPosition(Vector3 cameraPosition)
    {
        CamPosSpring.setPosition(cameraPosition);
    }
}