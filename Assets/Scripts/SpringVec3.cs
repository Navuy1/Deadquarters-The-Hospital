using UnityEngine;

public class SpringVec3
{
    private Vector3 position;
    private Vector3 velocity;
    private float mass;
    private float stiffness;
    private float damping;
    private Vector3 target;
    private float speed;
    private float lastUpdateTime;

    public SpringVec3(float mass, float stiffness, float damping, Vector3 initial, float speed)
    {
        this.position = initial;
        this.velocity = Vector3.zero;
        this.mass = (mass != 0) ? mass : 1;
        this.stiffness = (stiffness != 0) ? stiffness : 1;
        this.damping = (damping != 0) ? damping : 1;
        this.target = initial;
        this.speed = speed;
        this.lastUpdateTime = Time.time;
    }

    public void _update()
    {
        float currentTime = Time.time;
        float deltaTime = (currentTime - lastUpdateTime) * speed;

        Vector3 force = -stiffness * (position - target);
        Vector3 acceleration = force / mass;
        velocity += acceleration * deltaTime;
        velocity *= Mathf.Exp(-damping * deltaTime);
        position += velocity * deltaTime;
        lastUpdateTime = currentTime;
    }

    public void push(Vector3 velocity)
    {
        this.velocity += velocity;
    }

    public Vector3 getPosition()
    {
        _update();
        return position;
    }

    public void setPosition(Vector3 position)
    {
        _update();
        this.position = position;
    }

    public Vector3 getVelocity()
    {
        _update();
        return velocity;
    }

    public void setVelocity(Vector3 velocity)
    {
        _update();
        this.velocity = velocity;
    }

    public Vector3 getTarget()
    {
        _update();
        return target;
    }

    public void setTarget(Vector3 target)
    {
        _update();
        this.target = target;
    }

    public float getTime()
    {
        _update();
        return lastUpdateTime;
    }
}
