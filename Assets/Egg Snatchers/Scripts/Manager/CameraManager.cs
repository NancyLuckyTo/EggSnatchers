using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using Unity.Netcode;

public class CameraManager : NetworkBehaviour {
    [Header(" Elements ")]
    [SerializeField] private CinemachineTargetGroup targetGroup;
    private bool configured; // 标志位，表示相机配置是否已完成

    private List<PlayerController> playerControllers = new List<PlayerController>();

    private void Start() {
        NetworkManager.OnServerStarted += ServerStartedCallback;
    }

    /// <summary>
    /// 服务器启动回调：管理客户端连接事件；
    /// 仅在服务器启动时执行：客户端不会触发此回调；
    /// </summary>
    private void ServerStartedCallback() {
        if (!IsServer) {
            return;
        }
        NetworkManager.OnClientConnectedCallback += ClientConnectedCallback;
    }


    public override void OnNetworkDespawn() {
        base.OnNetworkDespawn();

        if (!IsServer) {
            return;
        }

        NetworkManager.OnClientConnectedCallback -= ClientConnectedCallback;
        NetworkManager.OnServerStarted -= ServerStartedCallback;
    }

    /// <summary>
    /// 客户端连接回调：管理客户端连接事件；
    /// 触发时机：每当有新客户端连接时调用；
    /// 如果玩家数量 < 2，继续等待；
    /// 如果玩家数量 >= 2，开始配置相机；
    /// </summary>
    private void ClientConnectedCallback(ulong clientId) {
        int playerCount = NetworkManager.Singleton.ConnectedClients.Count;

        if (playerCount < 2) {
            return;
        }

        StorePlayersRpc();
        UpdateCameraTargetGroupRpc();
    }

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
        configured = true;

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
}
