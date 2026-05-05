using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Bullet
{
    private GameObject tracer;
    private Vector3 position;
    private Vector3 velocity;
    private LayerMask layerMask;

    private float lifetime = 0;

    private float gravity = 9.1f;

    public Bullet(GameObject tracer,  Vector3 origin, Vector3 direction, float initialSpeed, LayerMask layerMask)
    {
        this.tracer = tracer;
        this.position = origin;
        this.velocity = direction * initialSpeed;
        this.layerMask = layerMask;
    }

    public float getLifetime()
    {
        return lifetime;
    }
    public GameObject getTracer()
    {
        return tracer;
    }

    public void Move()
    {
        if (this.tracer != null)
        {
            var lastPos = position;
            position += velocity * Time.deltaTime;
            velocity -= new Vector3(0, gravity * Time.deltaTime, 0);

            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(layerMask);

            RaycastHit2D hit = Physics2D.Raycast(lastPos, (position - lastPos), (position - lastPos).magnitude, layerMask);

            if (hit)
            {
                Debug.Log("hit");
                Debug.Log(hit.point.x + ", " + hit.point.y);
                ZombieMovement zombie;
                Debug.Log(hit.collider.gameObject.TryGetComponent<ZombieMovement>(out zombie));
                if (zombie != null)
                {
                    zombie.ReceiveAttack(lastPos, hit.point, velocity, false);
                }
                position = hit.point;
                lifetime = 100;
            }

            tracer.transform.position = Vector3.Lerp(lastPos, position, 0.5f);
            tracer.transform.rotation = Quaternion.FromToRotation(Vector3.right, (position - lastPos).normalized);
            tracer.transform.localScale = new Vector3((position - lastPos).magnitude, 0.1f, 1);
            lifetime += Time.deltaTime;
        }
    }
}
