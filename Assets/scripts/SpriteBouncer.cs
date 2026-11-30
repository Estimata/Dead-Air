using UnityEngine;

public class SpriteBouncer : MonoBehaviour
{
    void Update()
    {
        float bounceHeight = 0.5f;
        float bounceSpeed = 2f;
        Vector3 newPosition = transform.position;
        newPosition.y += Mathf.Sin(Time.time * bounceSpeed) * bounceHeight * Time.deltaTime;
        transform.position = newPosition;
    }
}
