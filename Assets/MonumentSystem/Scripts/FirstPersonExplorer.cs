using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonExplorer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float gravity = -18f;
    public float lookSensitivity = 2f;
    public Transform cameraPivot;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        if (move.sqrMagnitude > 1f) move.Normalize();

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = move * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // Hold the RIGHT mouse button to look around; the cursor stays available for UI.
        if (Input.GetMouseButton(1))
        {
            float yaw = Input.GetAxis("Mouse X") * lookSensitivity;
            float lookY = Input.GetAxis("Mouse Y") * lookSensitivity;
            transform.Rotate(0f, yaw, 0f);
            pitch = Mathf.Clamp(pitch - lookY, -80f, 80f);
            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
