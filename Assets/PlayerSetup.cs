using Unity.Netcode;
using UnityEngine;

public class PlayerSetup : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private MeshRenderer meshRenderer;

    // A synchronized variable to hold the network color
    private NetworkVariable<Color> playerColor = new NetworkVariable<Color>(
        Color.white, 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Owner
    );

    private void Awake()
    {
        playerColor.OnValueChanged += OnColorChanged;
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            // Owner Camera: Only keep the camera on if this object belongs to THIS instance
            playerCamera.gameObject.SetActive(true);
            
            // Random Color: Give the local player a random color
            playerColor.Value = new Color(Random.value, Random.value, Random.value);
        }
        else
        {
            // Turn off other players' cameras so they don't override yours
            playerCamera.gameObject.SetActive(false);
            meshRenderer.material.color = playerColor.Value;
        }
    }

    private void OnColorChanged(Color oldColor, Color newColor)
    {
        meshRenderer.material.color = newColor;
    }

    public override void OnNetworkDespawn()
    {
        playerColor.OnValueChanged -= OnColorChanged;
    }
}