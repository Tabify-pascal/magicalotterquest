using UnityEngine;
using UnityEngine.InputSystem;

public class MapCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mapCamera;
    [SerializeField] private MapPlayerController player;

    [Header("Settings")]
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private float lookAhead = 1.5f;

    private float mapWidth;
    private float mapHeight;

    private float velocity;
    private float targetX;

    private bool initialized;
    private bool followPlayer = true;
    private bool isDragging;

    private Vector2 previousMousePosition;

    public void Initialize(float width, float height)
    {
        mapWidth = width;
        mapHeight = height;

        initialized = true;

        CenterOnPlayer();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        if (player.IsMoving)
        {
            followPlayer = true;
            isDragging = false;
        }
        else
        {
            HandleInput();
        }

        if (followPlayer)
        {
            targetX = player.transform.position.x + lookAhead;
        }

        targetX = ClampX(targetX);

        float newX = Mathf.SmoothDamp(
            mapCamera.transform.position.x,
            targetX,
            ref velocity,
            smoothTime
        );

        mapCamera.transform.position = new Vector3(
            ClampX(newX),
            mapHeight / 2f,
            mapCamera.transform.position.z
        );
    }

    private void HandleInput()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CenterOnPlayer();
            return;
        }

        if (Mouse.current == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            isDragging = true;
            followPlayer = false;

            previousMousePosition = mousePosition;
            targetX = mapCamera.transform.position.x;

            velocity = 0f;
        }

        if (!Mouse.current.rightButton.isPressed)
        {
            isDragging = false;
        }

        if (!isDragging)
            return;

        float deltaX =
            mousePosition.x - previousMousePosition.x;

        float worldUnitsPerPixel =
            (mapCamera.orthographicSize * 2f)
            / mapCamera.pixelHeight;

        targetX -= deltaX * worldUnitsPerPixel;

        previousMousePosition = mousePosition;
    }

    public void CenterOnPlayer()
    {
        followPlayer = true;
        isDragging = false;

        velocity = 0f;

        targetX = ClampX(
            player.transform.position.x + lookAhead
        );

        mapCamera.transform.position = new Vector3(
            targetX,
            mapHeight / 2f,
            mapCamera.transform.position.z
        );
    }

    private float ClampX(float x)
    {
        float halfWidth =
            mapCamera.orthographicSize * mapCamera.aspect;

        if (mapWidth <= halfWidth * 2f)
            return mapWidth / 2f;

        return Mathf.Clamp(
            x,
            halfWidth,
            mapWidth - halfWidth
        );
    }
}