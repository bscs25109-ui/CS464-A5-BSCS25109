
//using UnityEngine;

//public class CameraFollow : MonoBehaviour
//{
//    [SerializeField] Transform player;

//    [SerializeField] Vector3 offset = new Vector3(0f, 8f, -8f);

//    [SerializeField] float smoothSpeed = 5f;

//    void LateUpdate()
//    {
//        if (player == null)
//        {
//            return;
//        }

//        Vector3 targetPosition = player.position + offset;

//        transform.position = Vector3.Lerp(
//            transform.position,
//            targetPosition,
//            smoothSpeed * Time.deltaTime
//        );

//        transform.LookAt(player.position + Vector3.up * 1.2f);
//    }
//}


using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform player;

    [SerializeField] float distance = 7f;
    [SerializeField] float height = 2.5f;
    [SerializeField] float mouseSensitivity = 3f;
    [SerializeField] float minAngle = -20f;
    [SerializeField] float maxAngle = 60f;

    float rotationX = 15f;
    float rotationY;

    void Start()
    {
        if (player != null)
        {
            rotationY = player.eulerAngles.y;
        }

        UnlockMouse();
    }

    void Update()
    {
        // Press 1 to unlock mouse
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UnlockMouse();
        }

        // Press 2 to enable camera control
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            LockMouse();
        }

        // Rotate camera only when mouse is locked
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            rotationY += Input.GetAxis("Mouse X") * mouseSensitivity;
            rotationX -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            rotationX = Mathf.Clamp(rotationX, minAngle, maxAngle);
        }
    }

    void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0f);

        Vector3 target = player.position + Vector3.up * height;

        Vector3 position = target - rotation * Vector3.forward * distance;

        transform.position = position;
        transform.rotation = rotation;
    }

    void LockMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDisable()
    {
        UnlockMouse();
    }
}
