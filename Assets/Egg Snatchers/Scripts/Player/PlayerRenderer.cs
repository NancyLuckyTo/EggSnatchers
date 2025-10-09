using UnityEngine;
using Unity.Netcode;

public class PlayerRenderer : NetworkBehaviour {
    [Header(" Elements ")]
    [SerializeField] private Renderer[] renderers;

    [Header(" Settings ")]
    private const string transparencyRef = "Transparency";

    void Start() {

    }

    void Update() {

    }

    public void Hide() {
        HideRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void HideRpc() {
        float alpha = IsOwner ? .2f : 0;
        UpdateTransparency(alpha);
    }

    private void UpdateTransparency(float alpha) {
        foreach (Renderer renderer in renderers) {
            renderer.material.SetFloat(transparencyRef, alpha);
        }
    }

}
