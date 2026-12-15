using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class FlyingDevice : MonoBehaviour
{
    [Header("Liikeasetukset")]
    public float moveSpeed = 12f;
    public float flyHeightSpeed = 6f;

    [Header("Ohjaussauvan (Steering) animaatio")]
    public Transform steeringStick; // Vedä Hierarchyssa näkyvä "Steering"-objekti tähän
    public float maxTiltAngle = 20f; // Kuinka monta astetta sauva kallistuu enintään
    public float stickSmoothSpeed = 10f; // Kuinka nopeasti sauva reagoi ja palautuu keskelle
    public bool invertPitch = false; // Ruksita, jos sauva kallistuu eteen/taakse väärään suuntaan
    public bool invertRoll = false;  // Ruksita, jos sauva kallistuu sivulle väärään suuntaan

    [Header("Ajoneuvokamera & Filtteri")]
    public Camera vehicleCamera;
    public Transform cameraPivot;
    public Volume cameraFilterVolume;
    public float mouseSensitivity = 0.15f;
    public float minLookAngle = -30f;
    public float maxLookAngle = 50f;

    [Header("Pelaajan kiinnitys")]
    public Transform seatPoint;
    public string controllerScriptName = "PlayerController";

    private GameObject currentPlayer;
    private Camera playerCamera;
    private Quaternion originalPlayerCamRotation;
    private MonoBehaviour playerControllerScript;
    private CharacterController playerCharController;
    private Rigidbody playerRb;
    private bool isFlying = false;
    private Rigidbody deviceRb;

    private float cameraPitch = 15f;
    private float currentYaw = 0f;

    // Ohjaussauvan alkurotaatio ja nykytila
    private Quaternion initialSteeringRotation;
    private float currentForwardInput = 0f;
    private float currentSideInput = 0f;

    void Start()
    {
        deviceRb = GetComponent<Rigidbody>();
        currentYaw = transform.eulerAngles.y;

        // Tallennetaan Steering-objektin alkuperäinen asento (esim. X: -89.98)
        if (steeringStick != null)
        {
            initialSteeringRotation = steeringStick.localRotation;
        }

        if (vehicleCamera != null) vehicleCamera.gameObject.SetActive(false);
        if (cameraFilterVolume != null) cameraFilterVolume.enabled = false;
    }

    public void StartMobile()
    {
        if (isFlying) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Pelaajaa ei löytynyt! Varmista, että pelaajalla on 'Player' Tag.");
            return;
        }

        currentPlayer = player;
        isFlying = true;
        currentYaw = transform.eulerAngles.y;

        playerCamera = player.GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            originalPlayerCamRotation = playerCamera.transform.localRotation;
            playerCamera.gameObject.SetActive(false);
        }

        if (vehicleCamera != null) vehicleCamera.gameObject.SetActive(true);
        if (cameraFilterVolume != null) cameraFilterVolume.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (!string.IsNullOrEmpty(controllerScriptName))
        {
            playerControllerScript = player.GetComponent(controllerScriptName) as MonoBehaviour;
            if (playerControllerScript != null)
                playerControllerScript.enabled = false;
        }

        if (player.TryGetComponent(out playerCharController))
            playerCharController.enabled = false;

        if (player.TryGetComponent(out playerRb))
            playerRb.isKinematic = true;

        player.transform.SetParent(seatPoint != null ? seatPoint : transform);
        player.transform.localPosition = Vector3.zero;
        player.transform.localRotation = Quaternion.identity;
    }

    public void StopMobile()
    {
        if (!isFlying || currentPlayer == null) return;

        if (vehicleCamera != null) vehicleCamera.gameObject.SetActive(false);
        if (cameraFilterVolume != null) cameraFilterVolume.enabled = false;

        currentPlayer.transform.SetParent(null);
        currentPlayer.transform.rotation = Quaternion.Euler(0f, currentYaw, 0f);

        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = originalPlayerCamRotation;
            playerCamera.gameObject.SetActive(true);
        }

        if (playerCharController != null)
            playerCharController.enabled = true;

        if (playerRb != null)
            playerRb.isKinematic = false;

        if (playerControllerScript != null)
            playerControllerScript.enabled = true;

        // Nollataan syötteet, jotta sauva palautuu keskelle
        currentForwardInput = 0f;
        currentSideInput = 0f;

        currentPlayer = null;
        isFlying = false;
    }

    void Update()
    {
        // Päivitetään ohjaussauvan asento aina (myös poistuessa, jotta se palaa keskelle)
        UpdateSteeringStick();

        if (!isFlying) return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            StopMobile();
            return;
        }

        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            currentYaw += mouseDelta.x * mouseSensitivity;

            if (cameraPivot != null)
            {
                cameraPitch -= mouseDelta.y * mouseSensitivity;
                cameraPitch = Mathf.Clamp(cameraPitch, minLookAngle, maxLookAngle);
                cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
            }
        }
    }

    void FixedUpdate()
    {
        if (!isFlying || Keyboard.current == null) return;

        float moveForward = 0f;
        float moveRight = 0f;
        float verticalMove = 0f;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveForward += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveForward -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveRight += 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveRight -= 1f;
        if (Keyboard.current.spaceKey.isPressed) verticalMove += 1f;
        if (Keyboard.current.leftCtrlKey.isPressed) verticalMove -= 1f;

        // Tallennetaan syötteet ohjaussauvan animaatiota varten
        currentForwardInput = moveForward;

        // Yhdistetään A/D-liike ja hiiren sivuttaiskääntö sauvan kallistukseen
        float mouseTurnInput = Mouse.current != null ? Mathf.Clamp(Mouse.current.delta.ReadValue().x * 0.1f, -1f, 1f) : 0f;
        currentSideInput = Mathf.Clamp(moveRight + mouseTurnInput, -1f, 1f);

        Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 flatRight = new Vector3(transform.right.x, 0f, transform.right.z).normalized;

        Vector3 movement = (flatForward * moveForward * moveSpeed)
                         + (flatRight * moveRight * moveSpeed)
                         + (Vector3.up * verticalMove * flyHeightSpeed);
        deviceRb.linearVelocity = movement;

        Quaternion targetRotation = Quaternion.Euler(0f, currentYaw, 0f);
        deviceRb.MoveRotation(targetRotation);
    }

    private void UpdateSteeringStick()
    {
        if (steeringStick == null) return;

        float pitchDir = invertPitch ? -1f : 1f;
        float rollDir = invertRoll ? -1f : 1f;

        // Lasketaan kallistuskulmat syötteiden perusteella.
        // Huom: Koska Blenderistä tuodun mallin X-rotaatio on -89.98, 
        // paikallinen Z-akseli vastaa yleensä sivuttaiskallistusta ja X-akseli eteen/taakse-kallistusta.
        float tiltX = currentForwardInput * maxTiltAngle * pitchDir;
        float tiltY = -currentSideInput * maxTiltAngle * rollDir;

        Quaternion targetTilt = initialSteeringRotation * Quaternion.Euler(tiltX, tiltY, 0f);

        // Käännetään sauvaa pehmeästi kohti tavoiteasentoa
        steeringStick.localRotation = Quaternion.Slerp(steeringStick.localRotation, targetTilt, Time.deltaTime * stickSmoothSpeed);
    }
}
