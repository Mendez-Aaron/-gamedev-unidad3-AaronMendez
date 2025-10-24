using UnityEngine;

public class TerminalController : MonoBehaviour, IInteractable
{
    public Light terminalLight;

    private bool _isActive = false;

    public void Interact()
    {
        _isActive = !_isActive;

        if (terminalLight != null)
        {
            terminalLight.color = _isActive ? Color.green : Color.red;
        }

        string estado = _isActive ? "Activo" : "Inactivo";
        Debug.Log("Estado del sistema: " + estado);
    }
}