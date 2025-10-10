using UnityEngine;
using Unity.Netcode;
using System;

[RequireComponent(typeof(NetworkObject))]
public class PlayerFillManager : NetworkBehaviour, IGameStateListener {
    [Header(" Elements ")]
    private PlayerFill[] playerFills; // 存储所有玩家的 PlayerFill 组件引用
    private bool canUpdatePlayers;

    [Header(" Settings ")]
    [SerializeField] private float fillStep;

    [Header(" Actions ")]
    public static Action<ulong> onPlayerEmpty;

    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();
        EggManager.onEggSpawned += EggSpawnedCallback;
    }

    public override void OnNetworkDespawn() {
        base.OnNetworkDespawn();
        EggManager.onEggSpawned -= EggSpawnedCallback;
    }

    private void EggSpawnedCallback() {
        if (!IsServer) {
            return;
        }

        StartUpdatingPlayers();
    }

    void Update() {
        if (!canUpdatePlayers) {
            return;
        }

        UpdatePlayersRpc(fillStep); // 每帧都调用 RPC 是昂贵的操作，可能需要优化（如使用 NetworkVariable 或降低更新频率）
    }

    private void StartUpdatingPlayers() {
        canUpdatePlayers = true;
    }

    private void StorePlayers() {
        // 查找所有玩家：在场景中找到所有 PlayerFill 组件
        playerFills = FindObjectsByType<PlayerFill>(FindObjectsSortMode.None);
    }

    [Rpc(SendTo.Everyone)]
    private void UpdatePlayersRpc(float fillStep) {
        if (playerFills == null || playerFills.Length < 2) {
            StorePlayers();
        }

        foreach (PlayerFill playerFill in playerFills) {
            if (playerFill.UpdateFill(fillStep)) {
                PlayerIsEmpty(playerFill);
            }
        }
    }

    private void PlayerIsEmpty(PlayerFill playerFill) {
        canUpdatePlayers = false;

        if (!IsServer) {
            return;
        }

        onPlayerEmpty?.Invoke(playerFill.GetComponent<NetworkObject>().OwnerClientId);
    }

    public void GameStateChangedCallback(GameState gameState) {
        if (gameState != GameState.Game) {
            canUpdatePlayers = false;
            playerFills = null;
        }
    }
}
