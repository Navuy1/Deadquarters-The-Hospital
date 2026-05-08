using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

public class ZombieMovement : MonoBehaviour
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

    [Header("Player")]
    [SerializeField] private CharacterController PlayerController;

    [Header("Other")]

    [SerializeField] private VisualEffect BloodFX;
    [SerializeField] private VisualEffect AltBloodFX;
    [SerializeField] private VisualEffect MistFX;
    [SerializeField] private SpriteRenderer NeckMeat;
    [SerializeField] private HUD HUDObject;
    [SerializeField] private ZombieHandler ZombieGroup;

    public GameSettings gameSettings;
    public string zombieID;

    private IKSolver InnerLeg = new IKSolver(0.5f, 0.5f, false);
    private IKSolver OuterLeg = new IKSolver(0.5f, 0.5f, false);

    private IKSolver InnerArm = new IKSolver(0.4f, 0.5f, true);
    private IKSolver OuterArm = new IKSolver(0.4f, 0.5f, true);

    private Foot innerFootClass;
    private Foot outerFootClass;

    private SpringVec3 AbdomenSpring;
    private SpringVec3 ChestSpring;
    private SpringVec3 HeadSpring;
    private SpringVec3 PelvisSpring;
    private SpringVec3 IHSpring;
    private SpringVec3 OHSpring;

    private float gravity = 32.0f;
    private float walkSpeed = 2.5f;

    private bool isWalking = false;
    private bool wasGrounded;
    private bool isGrounded;
    private float wishX = 0;
    private Vector2 velocity = Vector2.zero;
    private float speedFactor = 1;
    private float pushX = 0;
    private float walkDir;
    private float walkInfluence;

    private bool facingLeft = false;

    private float lastAttack = 0;
    private bool attacking = false;
    private float stunTime = 0;

    private float bloodFactor = 0;
    private float dissolve = 0;

    private float health = 100;
    private float maxHealth = 100;
    private bool alive = true;
    private float died = 0;
    private float deathLength = 2;
    private bool headExploded = false;

    private bool aggro = false;
    private float aggroDist = 8;

    private List<AudioSource> soundSources = new List<AudioSource>();

    private float lastGrowl = 0;
    private float growlDelay = 3;

    private List<ShadowCaster2D> shadowCaster2Ds = new List<ShadowCaster2D>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AbdomenSpring = new SpringVec3(0.75f, 0.4f, 0.4f, Vector3.zero, 6.0f);
        ChestSpring = new SpringVec3(0.75f, 0.4f, 0.4f, Vector3.zero, 5.0f);
        PelvisSpring = new SpringVec3(0.75f, 0.7f, 1.4f, Vector3.zero, 12.0f);
        HeadSpring = new SpringVec3(0.75f, 0.5f, 0.5f, Vector3.zero, 5.0f);
        IHSpring = new SpringVec3(0.5f, 0.5f, 1.1f, Vector3.zero, 7.0f);
        OHSpring = new SpringVec3(0.75f, 0.5f, 1.2f, Vector3.zero, 8.0f);

        innerFootClass = new Foot(InnerFoot, 0.5f, Footsteps);
        outerFootClass = new Foot(OuterFoot, 0.0f, Footsteps);

        shadowCaster2Ds.Add(InnerFoot.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(OuterFoot.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteIUA.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteILA.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteOUA.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteOLA.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteIH.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteOH.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteHead.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(Abdomen.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(Chest.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(Pelvis.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteIUL.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteILL.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteOUL.GetComponent<ShadowCaster2D>());
        shadowCaster2Ds.Add(SpriteOLL.GetComponent<ShadowCaster2D>());
        ZombieUpdate();
    }

    void PlayGrowl(String growlType)
    {
        lastGrowl = Time.time;
        growlDelay = UnityEngine.Random.Range(2.0f, 6.0f);

        AudioClip[] growls = Resources.LoadAll<AudioClip>("Sounds/Character/Zombie/"+growlType);

        if (growls.Length > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, growls.Length);

            AudioClip randomSound = growls[randomIndex];

            AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
            soundSource.clip = randomSound;
            soundSource.spatialBlend = 0.5f;
            soundSource.Play();
            soundSources.Add(soundSource);
        }
    }

    // Update is called once per frame
    private void Update()
    {

        Vector3 playerPos = PlayerController.transform.position;
        if (alive && aggro)
        facingLeft = (playerPos.x - transform.position.x) < 0;

        float playerDist = Mathf.Abs(PlayerController.transform.position.x - transform.position.x);
        if (playerDist < aggroDist)
        {
            aggro = true;
        }

        if (!alive || playerDist > 20) {
            for (int i = 0; i < shadowCaster2Ds.Count; i++)
            {
                shadowCaster2Ds[i].enabled = false;
            }
        }
        else
        {
            for (int i = 0; i < shadowCaster2Ds.Count; i++)
            {
                shadowCaster2Ds[i].enabled = true;
            }
        }

        if (aggro) ZombieUpdate();
    }

    void ZombieUpdate()
    {

        bool stunned = Time.time < stunTime;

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
            Pelvis.GetComponent<SpriteRenderer>().flipX = true;
            Abdomen.GetComponent<SpriteRenderer>().flipX = true;
            Chest.GetComponent<SpriteRenderer>().flipX = true;
            InnerFoot.GetComponent<SpriteRenderer>().flipX = true;
            OuterFoot.GetComponent<SpriteRenderer>().flipX = true;

            InnerArm.Solve(LShoulder.transform.position, InnerWrist.transform.position, InnerUpperArm.transform, InnerLowerArm.transform, 90.0f);
            OuterArm.Solve(OShoulder.transform.position, OuterWrist.transform.position, OuterUpperArm.transform, OuterLowerArm.transform, 90.0f);

            InnerFootAnchor.transform.localPosition = Vector3.Lerp(InnerFootAnchor.transform.localPosition, new Vector3(-0.1f, -2, 0), Time.deltaTime * 30);
            OuterFootAnchor.transform.localPosition = Vector3.Lerp(OuterFootAnchor.transform.localPosition, new Vector3(0.1f, -2, 0), Time.deltaTime * 30);

            InnerWrist.transform.localRotation = Quaternion.Euler(0, 0, 180);
            OuterWrist.transform.localRotation = Quaternion.Euler(0, 0, 180);
        }
        else
        {
            HeadPivot.transform.position = NeckR.transform.position;
            HeadPivot.transform.localRotation = Quaternion.Euler(HeadSpring.getPosition());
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
            Pelvis.GetComponent<SpriteRenderer>().flipX = false;
            Abdomen.GetComponent<SpriteRenderer>().flipX = false;
            Chest.GetComponent<SpriteRenderer>().flipX = false;
            InnerFoot.GetComponent<SpriteRenderer>().flipX = false;
            OuterFoot.GetComponent<SpriteRenderer>().flipX = false;

            InnerArm.Solve(RShoulder.transform.position, InnerWrist.transform.position, InnerUpperArm.transform, InnerLowerArm.transform, 90.0f);
            OuterArm.Solve(OShoulder.transform.position, OuterWrist.transform.position, OuterUpperArm.transform, OuterLowerArm.transform, 90.0f);

            InnerFootAnchor.transform.localPosition = Vector3.Lerp(InnerFootAnchor.transform.localPosition, new Vector3(0.1f, -2, 0), Time.deltaTime * 30);
            OuterFootAnchor.transform.localPosition = Vector3.Lerp(OuterFootAnchor.transform.localPosition, new Vector3(-0.1f, -2, 0), Time.deltaTime * 30);

            InnerWrist.transform.localRotation = Quaternion.Euler(0, 0, 0);
            OuterWrist.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }

        pushX = Mathf.Lerp(pushX, 0, Time.deltaTime * 10);
        wishX = Mathf.Lerp(wishX, walkDir, Time.deltaTime * 10);
        if (!alive || !aggro)
        {
            wishX = 0;
        }
        speedFactor = Mathf.Lerp(speedFactor, 1, Time.deltaTime * 1);
        velocity.x = wishX * walkSpeed * speedFactor + pushX;
        //print("grounded: "+isGrounded);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0;
        }
        else
        {
            velocity.y -= gravity * Time.deltaTime;
        }
        RBD.linearVelocity = velocity;

        if (isGrounded)
        {
            walkInfluence = Mathf.Lerp(walkInfluence, wishX * speedFactor, Time.deltaTime * 15);
        }
        else
        {
            walkInfluence = Mathf.Lerp(walkInfluence, 0, Time.deltaTime * 15);
        }

        walkInfluence += pushX / walkSpeed * 0.05f;

        innerFootClass.Move(walkInfluence, Time.time * walkSpeed / 4);
        outerFootClass.Move(walkInfluence, Time.time * walkSpeed / 4);

        float k = (float)((Time.time * walkSpeed / 4) % 1);
        Pelvis.transform.localPosition = new Vector2(0, 0.25f * Mathf.Abs(Mathf.Cos(2.0f * Mathf.PI * k)) - 0.12f) * Mathf.Abs(wishX) * walkSpeed / 4 + (Vector2)PelvisSpring.getPosition();

        PivotAbdomen.transform.localRotation = Quaternion.Euler(AbdomenSpring.getPosition() + new Vector3(0, 0, 5f * Mathf.Abs(Mathf.Cos(2.0f * Mathf.PI * k)) - 2.5f) * wishX);
        PivotChest.transform.localRotation = Quaternion.Euler(ChestSpring.getPosition() + new Vector3(0, 0, 5f * Mathf.Abs(Mathf.Cos(2.0f * Mathf.PI * k)) - 2.5f) * wishX);
        InnerWrist.transform.localPosition = new Vector3(IHSpring.getPosition().x * (facingLeft ? -1 : 1), IHSpring.getPosition().y, 0);
        OuterWrist.transform.localPosition = new Vector3(OHSpring.getPosition().x * (facingLeft ? -1 : 1), OHSpring.getPosition().y, 0);

        float playerDist = Mathf.Abs(PlayerController.transform.position.x - transform.position.x);

        if (playerDist > 1.5f && !stunned)
        {
            walkDir = (facingLeft) ? -1 : 1;
        } else
        {
            walkDir = 0;
        }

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
        NeckMeat.material.SetFloat("_BloodFactor", bloodFactor);

        Pelvis.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        Abdomen.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        Chest.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteHead.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteIH.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteOH.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteILA.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteIUA.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteOLA.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteOUA.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteILL.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteIUL.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteOLL.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        SpriteOUL.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        InnerFoot.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        OuterFoot.GetComponent<SpriteRenderer>().material.SetFloat("_Dissolve", dissolve);
        NeckMeat.material.SetFloat("_Dissolve", dissolve);

        if (Time.time - lastAttack > 2 && !stunned && playerDist < 2.5f && !PlayerController.beingAttacked && alive)
        {
            Attack();
        }

        if (Time.time - lastAttack > 0.9f && attacking)
        {
            attacking = false;
            AbdomenSpring.push(new Vector3(0, 0, facingLeft ? 30 : -30));
            ChestSpring.push(new Vector3(0, 0, facingLeft ? 30 : -30));
            IHSpring.push(new Vector3(0.5f, -1f, 0));
            OHSpring.push(new Vector3(0.5f, -1f, 0));
            pushX = (facingLeft ? -6 : 6);
            PlayGrowl("Attack");
        }

        if (attacking)
        {
            AbdomenSpring.setTarget(Vector3.Lerp(AbdomenSpring.getTarget(), new Vector3(0, 0, facingLeft ? -15 : 15), Time.deltaTime * 2));
            ChestSpring.setTarget(Vector3.Lerp(ChestSpring.getTarget(), new Vector3(0, 0, facingLeft ? -15 : 15), Time.deltaTime * 2));
            IHSpring.setTarget(Vector3.Lerp(IHSpring.getTarget(), new Vector3(0.5f, 0.3f, 0), Time.deltaTime * 2));
            OHSpring.setTarget(Vector3.Lerp(OHSpring.getTarget(), new Vector3(0.5f, 0.3f, 0), Time.deltaTime * 2));
        }
        else if (!stunned)
        {
            AbdomenSpring.setTarget(Vector3.zero);
            ChestSpring.setTarget(Vector3.zero);
            IHSpring.setTarget(new Vector3(0.6f, -0.1f, 0));
            OHSpring.setTarget(new Vector3(0.6f, 0.1f, 0));
        } else
        {
            AbdomenSpring.setTarget(new Vector3(0, 0, facingLeft ? 30 : -30));
            ChestSpring.setTarget(new Vector3(0, 0, facingLeft ? 15 : -15));
            IHSpring.setTarget(new Vector3(0.5f, -0.6f, 0));
            OHSpring.setTarget(new Vector3(0.5f, -0.5f, 0));
        }

        if (Time.time - lastGrowl > growlDelay)
        {
            PlayGrowl("Growl");
        }

        if (!alive)
        {
            PelvisSpring.setTarget(new Vector3((facingLeft ? -0.5f : 0.5f), -0.5f, 0));
            IHSpring.setTarget(new Vector3(0.0f, -1f, 0));
            OHSpring.setTarget(new Vector3(0.0f, -1f, 0));
            InnerWrist.transform.localRotation = Quaternion.Euler(0, 0, (facingLeft ? -90 : 90));
            OuterWrist.transform.localRotation = Quaternion.Euler(0, 0, (facingLeft ? -90 : 90));
            RBD.excludeLayers = ~GroundLayer;

            if (Time.time - died < deathLength)
            {
                dissolve = Mathf.Lerp(0, 1, (Time.time - died) / deathLength);
            } else
            {
                Destroy(gameObject);
            }
        } else
        {
            PelvisSpring.setTarget(new Vector3(0, 0, 0));
        }

        if (headExploded)
        {
            SpriteHead.transform.localScale = Vector3.zero;
            NeckMeat.transform.localScale = Vector3.one;
        }
        else
        {
            SpriteHead.transform.localScale = Vector3.one;
            NeckMeat.transform.localScale = Vector3.zero;
        }

            AbdomenSpring.push(new Vector3(0, 0, -wishX * 45.0f * k * Time.deltaTime));
        ChestSpring.push(new Vector3(0, 0, -wishX * 45.0f * k * Time.deltaTime));
    }

    void Attack()
    {
        lastAttack = Time.time;
        attacking = true;

        PlayerController.QueueReceiveAttack(this);
    }

    public void AttackResponse(float stunLength)
    {
        stunTime = Time.time + stunLength;
        attacking = false;

        if (stunLength > 0)
        {
            float abSpeed = AbdomenSpring.getVelocity().magnitude;
            float chestSpeed = ChestSpring.getVelocity().magnitude;
            AbdomenSpring.push(new Vector3(0, 0, facingLeft ? -abSpeed * 1.5f : abSpeed * 1.5f));
            ChestSpring.push(new Vector3(0, 0, facingLeft ? -chestSpeed * 1.2f: chestSpeed * 1.2f));
            IHSpring.push(new Vector3(-1f, 1f, 0));
            OHSpring.push(new Vector3(-1f, 1f, 0));
            pushX = (facingLeft ? 6 : -6);
        }
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(GroundCheck.transform.position, 0.2f, GroundLayer);
        isWalking = velocity.x > 0;
    }

    public void ReceiveAttack(Vector3 dealtFrom, Vector3 hitPos, Vector3 velocity, bool machete)
    {
        aggro = true;
        bool comingFromLeft = (dealtFrom.x - transform.position.x) < 0;

        bool headshot = !machete && hitPos.y >= HeadPivot.transform.position.y;
        //if (headshot) print("headshot");

        if (comingFromLeft)
        {
            AbdomenSpring.push(new Vector3(0, 0, -30));
            ChestSpring.push(new Vector3(0, 0, -15));
            HeadSpring.push(new Vector3(0, 0, -30));
            pushX = 2;
        }
        else
        {
            AbdomenSpring.push(new Vector3(0, 0, 30));
            ChestSpring.push(new Vector3(0, 0, 15));
            HeadSpring.push(new Vector3(0, 0, 30));
            pushX = -2;
        }

        PlayGrowl("Hurt");

        speedFactor = 0.5f;

        BloodFX.transform.position = hitPos;
        MistFX.transform.position = hitPos;
        AltBloodFX.transform.position = transform.position;

        bloodFactor = Math.Max(0, (maxHealth - health) / maxHealth);

        BloodFX.SetVector3("VelocityBias", velocity.normalized * 3);
        MistFX.SetVector3("VelocityBias", velocity.normalized * 3);

        bool splatterPlayer = Math.Abs(transform.position.x - PlayerController.transform.position.x) < 3;

        if (gameSettings.bloodEnabled)
        {
            if (machete)
            {
                AltBloodFX.SetFloat("Amount", Mathf.Lerp(4, 32, bloodFactor));
                AltBloodFX.SendEvent("OnPlay");
            }
            else
            {
                BloodFX.SetFloat("Amount", UnityEngine.Random.Range(2, 8));
                BloodFX.SendEvent("OnPlay");
                MistFX.SetFloat("Amount", UnityEngine.Random.Range(16, 32));
                MistFX.SendEvent("OnPlay");
            }

            if (splatterPlayer)
            {
                PlayerController.AddBlood(UnityEngine.Random.Range(0f, 0.1f));
            }
        }

        if (health <= 0)
        {
            return;
        }

        health -= machete ? 20 : 10;
        if (Time.time < stunTime)
        {
            stunTime = Time.time;
            if (machete)
            {
                health -= 30;
                AltBloodFX.SetFloat("Amount", Mathf.Lerp(8, 64, bloodFactor));
                if (gameSettings.bloodEnabled)
                AltBloodFX.SendEvent("OnPlay");
                AudioSource soundSource = CharacterAudioSource.AddComponent<AudioSource>();
                soundSource.clip = Resources.Load<AudioClip>("Sounds/Character/crit");
                soundSource.Play();
                soundSources.Add(soundSource);
                headshot = true;
            }
        }

        //if (!attacking && !machete)
            //lastAttack = Time.time - 0.5f;

        if (health <= 0)
        {
            alive = false;
            attacking = false;
            died = Time.time;
            ZombieGroup.ZombieDied(zombieID);
            AudioSource soundSource1 = CharacterAudioSource.AddComponent<AudioSource>();
            soundSource1.clip = Resources.Load<AudioClip>("Sounds/Character/burn");
            soundSource1.Play();
            soundSources.Add(soundSource1);
            AudioSource soundSource2 = CharacterAudioSource.AddComponent<AudioSource>();
            soundSource2.clip = Resources.Load<AudioClip>("Sounds/Character/Generic/death");
            soundSource2.Play();
            soundSources.Add(soundSource2);

            if (gameSettings.bloodEnabled && (headshot))//UnityEngine.Random.Range(0f, 1f) > 0f)
            {
                headExploded = true;
                BloodFX.transform.position = NeckMeat.transform.position;
                BloodFX.SetFloat("Amount", 128);
                BloodFX.SetVector3("VelocityBias", Vector3.up);
                BloodFX.SendEvent("OnPlay");
                AudioSource soundSource3 = CharacterAudioSource.AddComponent<AudioSource>();
                soundSource3.clip = Resources.Load<AudioClip>("Sounds/Character/Zombie/headpop");
                soundSource3.Play();
                soundSources.Add(soundSource3);
                HUDObject.SetNotifierText("<color=#f00>headshot!", 1);
            }

            if (splatterPlayer)
            {
                PlayerController.AddBlood(UnityEngine.Random.Range(0.33f, 0.67f));
            }
        }
    }

    public bool IsAlive()
    {
        return alive;
    }

    public float GetHealth()
    {
        return health;
    }

    public void SetHealth(float health)
    {
        this.health = health;
    }
}
