using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using Unity.Netcode;

public class CameraManager : NetworkBehaviour, IGameStateListener {
    [Header(" Elements ")]
    [SerializeField] private CinemachineTargetGroup targetGroup;

    private List<PlayerController> playerControllers = new List<PlayerController>();

    /// <summary>
    /// 同步更新：确保所有客户端的玩家列表保持一致
    /// </summary>
    [Rpc(SendTo.Everyone)]
    private void StorePlayersRpc() {
        PlayerController[] playerControllersArray = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        playerControllers = new List<PlayerController>(playerControllersArray);
    }

    [Rpc(SendTo.Everyone)]
    private void UpdateCameraTargetGroupRpc() {
        // 遍历所有玩家，将玩家添加到目标组中
        foreach (PlayerController playerController in playerControllers) {
            float weight = 1;
            if (playerController.OwnerClientId == NetworkManager.Singleton.LocalClientId) {
                // 本地玩家权重更高，相机更关注本地玩家
                weight = 10;
            }
            targetGroup.AddMember(playerController.transform, weight, 2);
        }
    }

    public void GameStateChangedCallback(GameState gameState) {
        if (!IsServer) {
            return;
        }

        if (gameState == GameState.Game) {
            Initialize();
        }
    }

    private void Initialize() {
        StorePlayersRpc();
        UpdateCameraTargetGroupRpc();
    }
}
