using UnityEngine;

namespace DuneArena.Camera
{
    /// <summary>
    /// RTS-style camera controller with pan, zoom, and rotation.
    /// </summary>
    public class RTSCameraController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private float panBorderThickness = 10f;
        [SerializeField] private bool useEdgePanning = true;
        [SerializeField] private bool useKeyboardPanning = true;

        [Header("Zoom")]
        [SerializeField] private float zoomSpeed = 20f;
        [SerializeField] private float minZoomHeight = 10f;
        [SerializeField] private float maxZoomHeight = 80f;

        [Header("Rotation")]
        [SerializeField] private float rotationSpeed = 100f;

        [Header("Boundaries")]
        [SerializeField] private bool useBoundaries = true;
        [SerializeField] private float minX = -50f;
        [SerializeField] private float maxX = 50f;
        [SerializeField] private float minZ = -50f;
        [SerializeField] private float maxZ = 50f;

        private Vector3 moveDirection;

        private void Update()
        {
            HandleMovementInput();
            HandleZoomInput();
            HandleRotationInput();
            ApplyBoundaries();
        }

        private void HandleMovementInput()
        {
            moveDirection = Vector3.zero;

            if (useKeyboardPanning)
            {
                HandleKeyboardPanning();
            }

            if (useEdgePanning)
            {
                HandleEdgePanning();
            }

            Vector3 move = CalculateMoveVector();
            transform.position += move * panSpeed * Time.deltaTime;
        }

        private void HandleKeyboardPanning()
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                moveDirection += Vector3.forward;
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                moveDirection += Vector3.back;
            }
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                moveDirection += Vector3.left;
            }
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                moveDirection += Vector3.right;
            }
        }

        private void HandleEdgePanning()
        {
            Vector3 mousePosition = Input.mousePosition;

            if (mousePosition.y >= Screen.height - panBorderThickness)
            {
                moveDirection += Vector3.forward;
            }
            if (mousePosition.y <= panBorderThickness)
            {
                moveDirection += Vector3.back;
            }
            if (mousePosition.x >= Screen.width - panBorderThickness)
            {
                moveDirection += Vector3.right;
            }
            if (mousePosition.x <= panBorderThickness)
            {
                moveDirection += Vector3.left;
            }
        }

        private Vector3 CalculateMoveVector()
        {
            Vector3 forward = transform.forward;
            forward.y = 0;
            forward.Normalize();

            Vector3 right = transform.right;
            right.y = 0;
            right.Normalize();

            return (forward * moveDirection.z + right * moveDirection.x).normalized;
        }

        private void HandleZoomInput()
        {
            float scrollInput = Input.GetAxis("Mouse ScrollWheel");

            if (Mathf.Abs(scrollInput) < 0.01f)
            {
                return;
            }

            Vector3 position = transform.position;
            position.y -= scrollInput * zoomSpeed;
            position.y = Mathf.Clamp(position.y, minZoomHeight, maxZoomHeight);
            transform.position = position;
        }

        private void HandleRotationInput()
        {
            if (Input.GetKey(KeyCode.Q))
            {
                transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime, Space.World);
            }
            if (Input.GetKey(KeyCode.E))
            {
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
            }
        }

        private void ApplyBoundaries()
        {
            if (!useBoundaries)
            {
                return;
            }

            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, minX, maxX);
            position.z = Mathf.Clamp(position.z, minZ, maxZ);
            transform.position = position;
        }
    }
}
