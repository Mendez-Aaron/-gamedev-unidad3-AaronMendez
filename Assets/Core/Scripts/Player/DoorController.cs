using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable
{
    private bool _isOpen = false;

    public void Interact()
    {
        _isOpen = !_isOpen;
        Debug.Log(_isOpen ? "La puerta se ha ABIERTO." : "La puerta se ha CERRADO.");

        // Aquí podrías agregar lógica adicional, como animaciones o rotación de la puerta:
        // Ejemplo:
        // transform.Rotate(0, _isOpen ? 90f : -90f, 0);
    }
}
