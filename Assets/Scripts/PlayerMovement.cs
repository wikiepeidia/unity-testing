using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // You can change this speed directly in the Unity Inspector!
    public float speedMPH = 10f; 

    void Update()
    {
        // Convert miles per hour to meters per second (1 mph = 0.44704 m/s)
        float speedMPS = speedMPH * 0.44704f;

        // Get standard keyboard inputs (WASD or Arrow Keys)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Calculate the direction
        Vector3 move = new Vector3(x, 0, z);

        // Apply movement using the converted speed and frame-rate independent time (Time.deltaTime)
        transform.Translate(move * speedMPS * Time.deltaTime);
    }
}