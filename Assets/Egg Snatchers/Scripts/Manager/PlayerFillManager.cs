using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(NetworkObject))]
public class PlayerFillManager : NetworkBehaviour, IGameStateListener {
    [Header(" Elements ")]
    private PlayerFill[] playerFills;
    private bool canUpdatePlayers;

    [Header(" Settings ")]
    [SerializeField] private float fillStep;

    void Update() {
        if (!canUpdatePlayers) {
            return;
        }

        UpdatePlayersRpc();
    }

    private void StartUpdatingPlayers() {
        canUpdatePlayers = true;
    }

    private void StorePlayers() {
        playerFills = FindObjectsByType<PlayerFill>(FindObjectsSortMode.None);
    }

    [Rpc(SendTo.Everyone)]
    private void UpdatePlayersRpc() {
        if (playerFills == null || playerFills.Length < 2) {
            StorePlayers();
        }

        foreach (PlayerFill playerFill in playerFills) {
            playerFill.UpdateFill(fillStep);
        }
    }

    public void GameStateChangedCallback(GameState gameState) {
        if (gameState != GameState.Game) {
            return;
        }

        if (!IsServer) {
            return;
        }

        StartUpdatingPlayers();
    }
}
