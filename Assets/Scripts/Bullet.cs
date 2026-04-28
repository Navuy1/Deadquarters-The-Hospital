using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Bullet
{
    private GameObject tracer;
    private Vector3 position;
    private Vector3 velocity;

    private float lifetime = 0;

    private float gravity = 9.1f;

    public Bullet(GameObject tracer,  Vector3 origin, Vector3 direction, float initialSpeed)
    {
        this.tracer = tracer;
        this.position = origin;
        this.velocity = direction * initialSpeed;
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

            RaycastHit2D hit = Physics2D.Raycast(lastPos, (position - lastPos));

            if (hit)
            {
                Debug.Log("hit");
                Debug.Log(hit.point.x + ", " + hit.point.y);
                Debug.Log(hit.transform.GetInstanceID());
                //position = hit.point;
                //lifetime = 100;
            }

            tracer.transform.position = Vector3.Lerp(lastPos, position, 0.5f);
            tracer.transform.rotation = Quaternion.FromToRotation(Vector3.right, (position - lastPos).normalized);
            tracer.transform.localScale = new Vector3((position - lastPos).magnitude, 0.1f, 1);
            lifetime += Time.deltaTime;
        }
    }
}
