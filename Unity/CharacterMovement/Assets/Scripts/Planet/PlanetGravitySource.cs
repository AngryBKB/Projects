using UnityEngine;

public class PlanetGravitySource : GravitySource
{
    private Planet planet;

    private void Start()
    {
        planet = GetComponent<Planet>();
    }

    public override Vector3 GetGravity(Vector3 position)
    {
        return (planet.GetPosition() - position).normalized * gravityStrength;
    }
}