using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(NetworkObject))]
public class PlayerFillManager : NetworkBehaviour, IGameStateListener {
    [Header(" Elements ")]
    private PlayerFill[] playerFills; // 存储所有玩家的 PlayerFill 组件引用
    private bool canUpdatePlayers;

    [Header(" Settings ")]
    [SerializeField] private float fillStep;

    void Update() {
        if (!canUpdatePlayers) {
            return;
        }

        UpdatePlayersRpc(); // 每帧都调用 RPC 是昂贵的操作，可能需要优化（如使用 NetworkVariable 或降低更新频率）
    }

    private void StartUpdatingPlayers() {
        canUpdatePlayers = true;
    }

    private void StorePlayers() {
        // 查找所有玩家：在场景中找到所有 PlayerFill 组件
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
