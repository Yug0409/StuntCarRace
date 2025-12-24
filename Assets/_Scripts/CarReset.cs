using UnityEngine;

public class CarReset : MonoBehaviour
{
    // How long to wait before resetting (in seconds)
    public float waitTime = 3.0f;
    private float timer = 0.0f;

    private Rigidbody carRb;

    void Start()
    {
        carRb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 0.5f means "tilted 45 degrees or more". 
        // If transform.up.y is less than 0.5, the car is on its side or roof.
        if (transform.up.y < 0.5f) 
        {
            timer += Time.deltaTime; // Start counting
        }
        else
        {
            timer = 0; // Reset timer if we land on wheels
        }

        // If we have been upside down for 3 seconds...
        if (timer > waitTime)
        {
            FlipCarUpright();
            timer = 0;
        }
    }

    void FlipCarUpright()
    {
        // 1. Reset Rotation: Keep facing the same direction (Y), but set X and Z to flat (0)
        transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);

        // 2. Lift it up: Move the car 2 meters up so it doesn't get stuck in the floor
        transform.position = new Vector3(transform.position.x, transform.position.y + 2.0f, transform.position.z);

        // 3. Kill Physics: Stop the car from flying or spinning instantly
        carRb.linearVelocity = Vector3.zero;
        carRb.angularVelocity = Vector3.zero;
    }
}