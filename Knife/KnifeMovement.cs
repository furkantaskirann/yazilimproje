using UnityEngine;

public class KnifeMovement : MonoBehaviour
{
    public float speed = 15f;

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}