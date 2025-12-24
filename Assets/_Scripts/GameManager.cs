using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject car; // Drag your Sports Coupe here
    private Rigidbody carRb;

    void Start()
    {
        // If you forget to drag the car in, this finds it automatically
        if (car == null)
        {
            car = GameObject.FindObjectOfType<CarController>().gameObject;
        }
        carRb = car.GetComponent<Rigidbody>();
    }

    void Update()
    {
        // --- 1. RESPAWN / UNSTUCK (Press 'R') ---
        if (Input.GetKeyDown(KeyCode.R))
        {
            UnstuckCar();
        }

        // --- 2. EXIT GAME (Press 'Esc') ---
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    void UnstuckCar()
    {
        // 1. Flatten the rotation (Keep facing the same way, but upright)
        car.transform.rotation = Quaternion.Euler(0, car.transform.eulerAngles.y, 0);

        // 2. Lift the car up 2 meters (To get out of the ground/rock)
        car.transform.position += Vector3.up * 2.0f;

        // 3. Stop all momentum instantly (So you don't fly away)
        // Note: If you get an error here, change 'linearVelocity' to 'velocity'
        carRb.linearVelocity = Vector3.zero; 
        carRb.angularVelocity = Vector3.zero;
    }

    void QuitGame()
    {
        // Quit the built application
        Application.Quit();
        Debug.Log("Game Quit"); 

        // Stop playing if inside the Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}