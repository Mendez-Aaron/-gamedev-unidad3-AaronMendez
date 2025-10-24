using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float _interactionDistance = 2f;

    private Camera _mainCamera;
    private PlayerInputActions _inputActions;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _inputActions = new PlayerInputActions();

        Debug.Log("✅ PlayerInteractor Awake ejecutado correctamente");
    }


    private void OnEnable()
    {
        // 🔒 Verificamos que _inputActions no sea null
        if (_inputActions == null)
            _inputActions = new PlayerInputActions();

        _inputActions.Player.Enable();
        _inputActions.Player.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        if (_inputActions == null)
            return;

        _inputActions.Player.Interact.performed -= OnInteract;
        _inputActions.Player.Disable();
    }

    private void Update()
    {
        DetectAndShowFeedback();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        PerformRaycastInteraction();
    }

    private void PerformRaycastInteraction()
    {
        Ray ray = new Ray(_mainCamera.transform.position, _mainCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactionDistance))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }

    private void DetectAndShowFeedback()
    {
        Ray ray = new Ray(_mainCamera.transform.position, _mainCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactionDistance))
        {
            if (hit.collider != null)
            {
                Debug.Log("Interactuable a la vista: " + hit.collider.name);
                // Aquí podrías mostrar un texto tipo "[E] Interactuar" en la UI
            }
        }
    }
}
