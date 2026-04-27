using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.WSA;
public class Foot
{
    private GameObject foot;
    private float timeOffset;
    private AudioSource stepSource;

    private float lastStep = 0;
    private float soundCooldown = 0.9f;
    public Foot(GameObject foot, float timeOffset, AudioSource stepSource)
    {
        this.foot = foot;
        this.timeOffset = timeOffset;
        this.stepSource = stepSource;
    }
    float vertFunc1(float k)
    {
        return (Mathf.Sin(2.0f * Mathf.PI * k + Mathf.PI * 0.5f) * 0.5f);
    }
    float vertFunc2(float k)
    {
        return 0.0f;
    }
    float vertFunc3(float k)
    {
        return Mathf.Sin(4.0f * Mathf.PI * k - Mathf.PI * 0.5f) * 0.5f + 0.5f;
    }
    float vertFunc4(float k)
    {
        return Mathf.Sin(4.0f * Mathf.PI * k - Mathf.PI * 0.5f) * 0.25f + 0.75f;
    }

    float getX(float k)
    {
        return -3.0f * Mathf.Sin(2 * Mathf.PI * k + Mathf.PI) * 0.25f;
    }

    float getY(float k)
    {
        if (k >= 0f && k <= 0.25f)
        {
            return vertFunc1(k);
        }
        else if (k < 0.5)
        {
            return vertFunc2(k);
        }
        else if (k < 0.75)
        {
            return vertFunc3(k);
        }
        else
        {
            return vertFunc4(k);
        }
    }

    float getRot(float k)
    {
        return -3.0f * Mathf.Sin(2 * Mathf.PI * k + Mathf.PI) * 0.25f - 0.15f;
    }
    public void Move(float strength)
    {
        float k = (float)((Time.time + timeOffset) % 1);
        foot.transform.localPosition = new Vector2(getX(k) * strength, getY(k) * 0.4f * Mathf.Abs(strength));
        foot.transform.rotation = Quaternion.Euler(0, 0, getRot(k) * Mathf.Rad2Deg * strength);

        AudioClip[] stepSounds = Resources.LoadAll<AudioClip>("Sounds/Character/Footsteps");

        if (Mathf.Abs(strength) > 0.1 && k - 0.25f < 0.01 && Time.time - lastStep > soundCooldown && stepSounds.Length > 0)
        {
            lastStep = Time.time;
            Debug.Log("step");
            int randomIndex = Random.Range(0, stepSounds.Length);

            AudioClip randomSound = stepSounds[randomIndex];

            stepSource.clip = randomSound;
            stepSource.Play();
        }
    }
}
