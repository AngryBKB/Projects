using UnityEngine;

public class ExampleMovingPlatform : PhysicsMover
{
    public Vector3 translationAxis = Vector3.right;
    public float translationPeriod = 10;
    public float translationSpeed = 1;
    public Vector3 rotationAxis = Vector3.up;
    public float rotSpeed = 10;
    public Vector3 oscillationAxis = Vector3.zero;
    public float oscillationPeriod = 10;
    public float oscillationSpeed = 10;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    protected override void Start()
    {
        base.Start();
        originalPosition = cachedRigidbody.position;
        originalRotation = cachedRigidbody.rotation;
    }

    public override void Simulate(float deltaTime)
    {
        var position = cachedRigidbody.position;
        var rotation = cachedRigidbody.rotation;
        
        var targetPosition = originalPosition + translationAxis.normalized * (Mathf.Sin(Time.time * translationSpeed) * translationPeriod);
        var targetRotForOscillation = Quaternion.Euler(oscillationAxis.normalized * (Mathf.Sin(Time.time * oscillationSpeed) * oscillationPeriod)) * originalRotation;
        var targetRotation = Quaternion.Euler(rotationAxis * (rotSpeed * Time.time)) * targetRotForOscillation;

        cachedRigidbody.MovePosition(targetPosition);
        cachedRigidbody.MoveRotation(targetRotation);
        
        var rotationFromCurrentToGoal = targetRotation * Quaternion.Inverse(rotation);
        
        UpdateVelocity(targetPosition - position, rotationFromCurrentToGoal.eulerAngles, deltaTime);
    }
}