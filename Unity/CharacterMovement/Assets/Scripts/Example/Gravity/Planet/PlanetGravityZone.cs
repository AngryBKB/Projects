using UnityEngine;

public class PlanetGravityZone : GravityZone
{
    private Planet planet;

    private void Start()
    {
        planet = GetComponent<Planet>();
    }

    public override Vector3 GetGravity(Vector3 position)
    {
        return GetGravityDirection(position) * strength;
    }

    public override Vector3 GetGravityDirection(Vector3 position)
    {
        return (planet.GetPosition() - position).normalized;
    }
}