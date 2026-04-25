using UnityEngine;

public class SpringF
{
    private float position;
    private float velocity;
    private float mass;
    private float stiffness;
    private float damping;
    private float target;
    private float speed;
    private float lastUpdateTime;

    public SpringF(float mass, float stiffness, float damping, float initial, float speed)
    {
        this.position = initial;
        this.velocity = 0;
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

        float force = -stiffness * (position - target);
        float acceleration = force / mass;
        velocity += acceleration * deltaTime;
        velocity *= Mathf.Exp(-damping * deltaTime);
        position += velocity * deltaTime;
        lastUpdateTime = currentTime;
    }

    public void push(float velocity)
    {
        this.velocity += velocity;
    }

    public float getPosition()
    {
        _update();
        return position;
    }

    public void setPosition(float position)
    {
        _update();
        this.position = position;
    }

    public float getVelocity()
    {
        _update();
        return velocity;
    }

    public void setVelocity(float velocity)
    {
        _update();
        this.velocity = velocity;
    }

    public float getTarget()
    {
        _update();
        return target;
    }

    public void setTarget(float target)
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
