using UnityEngine;
using Random = UnityEngine.Random;

public class PipeLever : Clickable
{
    [HideInInspector] public float Integrity { get; private set; }

    private enum RotationDirections
    {
        x,
        y,
        z
    }
    [SerializeField] private RotationDirections rotationDirection;
    [SerializeField] private Transform leverPivot;
    [SerializeField] private ParticleSystem smokeParticles;
    private float rotationSpeed;
    private Vector3 startRotation;
    private Vector3 endRotation;

    private bool isRotating;
    private bool isBlown;

    private void Awake()
    {
        smokeParticles.Stop();
        Integrity = 1;
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }

    public void SetRotations(float leverRotationAmount)
    {
        float randomAngle = Random.Range(0f, 360f);
        startRotation = leverPivot.localEulerAngles;
        if(rotationDirection == RotationDirections.x)
        {
            startRotation.x = randomAngle;
            endRotation = startRotation + new Vector3(leverRotationAmount, 0, 0);
        }
        else if (rotationDirection == RotationDirections.y)
        {
            startRotation.y = randomAngle;
            endRotation = startRotation + new Vector3(0, leverRotationAmount, 0);
        }
        else if (rotationDirection == RotationDirections.z)
        {
            startRotation.z = randomAngle;
            endRotation = startRotation + new Vector3(0, 0, leverRotationAmount);
        }

        leverPivot.localEulerAngles = endRotation;

        isRotating = false;
    }

    public void RotateLever()
    {
        if(isRotating)
        {
            if(Integrity >= 1)
            {
                Integrity = 1;
                smokeParticles.Stop();
                isRotating = false;
            }
            else
            {
                Integrity += rotationSpeed * Time.deltaTime;
                leverPivot.localEulerAngles = Vector3.Lerp(startRotation, endRotation, Integrity);
            }
        }
    }

    public void DegradeIntegrity(float leverDegredation)
    {
        /*if(!isRotating && !isBlown)
        {
            if(Integrity <= 0)
            {
                leverPivot.localEulerAngles = startRotation;
                Integrity = 0;
                smokeParticles.Play();
                isBlown = true;
            }
            else Integrity -= leverDegredation * Time.deltaTime;
        }*/
    }

    public void BurstPipe()
    {
        Integrity = 0;
        leverPivot.localEulerAngles = startRotation;
        isBlown = true;
        isRotating = false;
        smokeParticles.Play();
    }

    public override void Click()
    {
        if (!isClickable)
            return;

        if (Integrity <= 0 && !isRotating)
        {
            isRotating = true;
            isBlown = false;
        }
    }
}
