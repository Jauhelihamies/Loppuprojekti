using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class FlyingDevice : MonoBehaviour
{
    [Header("Liikeasetukset")]
    public float moveSpeed = 12f;
    public float flyHeightSpeed = 6f;

    [Header("Työntömoottorit (Particles)")]
    public ParticleSystem[] thrusterParticles; // Aseta tähän kaikki 3 partikkelisysteemiä
    public float idleEmissionRate = 15f;       // Teho paikallaan leijuessa
    public float maxEmissionRate = 70f;        // Teho täydessä vauhdissa

    [Header("Tuulen ääni (Audio)")]
    public AudioSource windAudioSource; // Vedä tähän AudioSource-komponentti
    [Range(0f, 1f)]
    public float maxWindVolume = 0.8f;  // Maksimi äänenvoimakkuus täydessä vauhdissa
    public float windFadeSpeed = 3f;    // Kuinka nopeasti ääni voimistuu ja vaimenee (Fade in/out)
    public float minPitch = 0.85f;      // Äänenkorkeus hitaassa vauhdissa
    public float maxPitch = 1.25f;      // Äänenkorkeus täydessä vauhdissa

    [Header("Ohjaussauvan (Steering) animaatio")]
    public Transform steeringStick;
    public float maxTiltAngle = 20f;
    public float stickSmoothSpeed = 10f;
    public bool invertPitch = false;
    public bool invertRoll = false;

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

    private Quaternion initialSteeringRotation;
    private float currentForwardInput = 0f;
    private float currentSideInput = 0f;

    void Start()
    {
        deviceRb = GetComponent<Rigidbody>();
        currentYaw = transform.eulerAngles.y;

        if (steeringStick != null)
        {
            initialSteeringRotation = steeringStick.localRotation;
        }

        // Varmistetaan, että moottorien partikkelit ovat pois päältä pelin alkaessa
        if (thrusterParticles != null)
        {
            foreach (var ps in thrusterParticles)
            {
                if (ps != null) ps.Stop();
            }
        }

        // Varmistetaan, että tuulen ääni alkaa nollasta ja pyörii taustalla silmukkana
        if (windAudioSource != null)
        {
            windAudioSource.volume = 0f;
            windAudioSource.loop = true;
            if (!windAudioSource.isPlaying) windAudioSource.Play();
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

        // Käynnistetään työntömoottorien partikkelisysteemit
        if (thrusterParticles != null)
        {
            foreach (var ps in thrusterParticles)
            {
                if (ps != null) ps.Play();
            }
        }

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
        if (thrusterParticles != null)
        {
            foreach (var ps in thrusterParticles)
            {
                if (ps != null) ps.Stop();
            }
        }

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

        currentForwardInput = 0f;
        currentSideInput = 0f;

        // Pysäytetään aluksen liike, jotta tuuli feidaa ulos
        if (deviceRb != null) deviceRb.linearVelocity = Vector3.zero;

        currentPlayer = null;
        isFlying = false;
    }

    void Update()
    {
        UpdateThrusters();
        UpdateSteeringStick();
        UpdateWindAudio();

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

        currentForwardInput = moveForward;

        float mouseTurnInput = Mouse.current != null ? Mathf.Clamp(Mouse.current.delta.ReadValue().x * 0.1f, -1f, 1f) : 0f;
        currentSideInput = Mathf.Clamp(moveRight + mouseTurnInput, -1f, 1f);

        Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 flatRight = new Vector3(transform.right.x, 0f, transform.right.z).normalized;

        Vector3 movement = (flatForward * moveForward * moveSpeed)
                         + (flatRight * moveRight * moveSpeed)
                         + (Vector3.up * verticalMove * flyHeightSpeed);

        deviceRb.linearVelocity = movement;

        // ESTÄÄ AJELEHTIMISEN: Nollataan törmäyksistä syntyvä pyörimisliike joka ruudulla
        deviceRb.angularVelocity = Vector3.zero;

        Quaternion targetRotation = Quaternion.Euler(0f, currentYaw, 0f);
        deviceRb.MoveRotation(targetRotation);

    }

    private void UpdateThrusters()
    {
        if (!isFlying || thrusterParticles == null || deviceRb == null) return;

        float speedRatio = Mathf.Clamp01(deviceRb.linearVelocity.magnitude / moveSpeed);
        float currentRate = Mathf.Lerp(idleEmissionRate, maxEmissionRate, speedRatio);

        foreach (var ps in thrusterParticles)
        {
            if (ps != null)
            {
                var emission = ps.emission;
                emission.rateOverTime = currentRate;
            }
        }
    }

    private void UpdateSteeringStick()
    {
        if (steeringStick == null) return;

        float pitchDir = invertPitch ? -1f : 1f;
        float rollDir = invertRoll ? -1f : 1f;

        float tiltX = currentForwardInput * maxTiltAngle * pitchDir;
        float tiltY = -currentSideInput * maxTiltAngle * rollDir;

        Quaternion targetTilt = initialSteeringRotation * Quaternion.Euler(tiltX, tiltY, 0f);
        steeringStick.localRotation = Quaternion.Slerp(steeringStick.localRotation, targetTilt, Time.deltaTime * stickSmoothSpeed);
    }

    private void UpdateWindAudio()
    {
        if (windAudioSource == null || deviceRb == null) return;

        float currentSpeed = deviceRb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(currentSpeed / moveSpeed);

        float targetVolume = isFlying ? (speedRatio * maxWindVolume) : 0f;
        windAudioSource.volume = Mathf.Lerp(windAudioSource.volume, targetVolume, Time.deltaTime * windFadeSpeed);
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        windAudioSource.pitch = Mathf.Lerp(windAudioSource.pitch, targetPitch, Time.deltaTime * windFadeSpeed);
    }
}