using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float speed;
    public float movementTime;

    public Vector3 newPosition;

    private int mapWidth;

    public void Initialize(int mapWidth)
    {
        this.mapWidth = mapWidth;
    }

    void Start()
    {
        newPosition = transform.position;
    }

    void Update()
    {
        handleMovementInput();
    }

    void handleMovementInput()
    {
        if (Input.GetKey(KeyCode.W))
        {
            newPosition += transform.forward * speed;
        }
        if (Input.GetKey(KeyCode.S))
        {
            newPosition += transform.forward * -speed;
        }
        if (Input.GetKey(KeyCode.A))
        {
            newPosition += transform.right * -speed;
        }
        if (Input.GetKey(KeyCode.D))
        {
            newPosition += transform.right * speed;
        }

        transform.position = newPosition;
        /*
        if (newPosition.x <= 0)
        {
            newPosition.x += mapWidth + 0.1f;
            transform.position = newPosition;
        }
        else if (newPosition.x >= mapWidth)
        {
            newPosition.x -= mapWidth + 0.1f;
            transform.position = newPosition;
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, newPosition, Time.deltaTime * movementTime);
        }
        */
    }
}
