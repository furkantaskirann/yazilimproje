using UnityEngine;

public class TargetRotation : MonoBehaviour
{
    public float rotationSpeed = 50f; 
    private float currentSpeed;      
    private float changeTimer;       

    void Start()
    {
        SetRandomDirection();
    }

    void Update()
    {
        transform.Rotate(0f, 0f, currentSpeed * Time.deltaTime);
        changeTimer -= Time.deltaTime;

        if (changeTimer <= 0f)
        {
            SetRandomDirection();
        }
    }

    void SetRandomDirection()
    {
        currentSpeed = Random.value > 0.5f ? rotationSpeed : -rotationSpeed;
        changeTimer = Random.Range(2f, 3f);
    }
}