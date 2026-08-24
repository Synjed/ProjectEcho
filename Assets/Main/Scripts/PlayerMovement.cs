using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float gravity = -20f;
    // public float jumpHeight = 1.2f;

    [Header("Footsteps")]
    public SoundWaveEmitter soundWave;

    public float stepDistance = 1.5f;

    private float distanceTravelled;

    private Vector3 previousPosition;

    [Header("Look")]
    public Transform cameraTransform;

    public float mouseSensitivity = 150f;

    public float minLook = -80f;
    public float maxLook = 80f;

    public bool movementMakesSound = true;
    public float footstepInterval = 0.5f;

    private CharacterController controller;

    private float verticalVelocity;

    private float cameraPitch;

    void Start()
    {
        controller =
            GetComponent<CharacterController>();

        previousPosition =
            transform.position;

        Cursor.lockState =
            CursorLockMode.Locked;

        Cursor.visible =
            false;
    }

    void Update()
    {
        Look();

        Move();

        HandleFootsteps();
    }

    void Look()
    {
        float mouseX =
            Input.GetAxis("Mouse X")
            * mouseSensitivity
            * Time.deltaTime;

        float mouseY =
            Input.GetAxis("Mouse Y")
            * mouseSensitivity
            * Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);

        cameraPitch -= mouseY;

        cameraPitch =
            Mathf.Clamp(
                cameraPitch,
                minLook,
                maxLook
            );

        cameraTransform.localRotation =
            Quaternion.Euler(
                cameraPitch,
                0,
                0
            );
    }

    void Move()
    {
        float horizontal =
            Input.GetAxis("Horizontal");

        float vertical =
            Input.GetAxis("Vertical");

        Vector3 move =
            transform.right * horizontal
            + transform.forward * vertical;

        controller.Move(
            move
            * moveSpeed
            * Time.deltaTime
        );

        if (
            controller.isGrounded
            && verticalVelocity < 0
        )
        {
            verticalVelocity = -2f;
        }

        ///if (
         //   Input.GetButtonDown("Jump")
         //   && controller.isGrounded
       // )
       // {
          //  verticalVelocity =
           //     Mathf.Sqrt(
           //         jumpHeight
          //          * -2f
         //           * gravity
         //       );
        ///}

        verticalVelocity +=
            gravity
            * Time.deltaTime;

        controller.Move(
            Vector3.up
            * verticalVelocity
            * Time.deltaTime
        );
    }

    void HandleFootsteps()
    {
        if (!controller.isGrounded)
        {
            previousPosition =
                transform.position;

            return;
        }

        float moved =
            Vector3.Distance(
                transform.position,
                previousPosition
            );

        distanceTravelled += moved;

        previousPosition =
            transform.position;

        bool isMoving =
            moved > 0.001f;

        if (
            isMoving
            &&
            distanceTravelled
            >= stepDistance
        )
        {
            distanceTravelled = 0;

            if (soundWave != null)
            {
                soundWave.EmitWave(
                    transform
                );
            }
        }
    }


}
