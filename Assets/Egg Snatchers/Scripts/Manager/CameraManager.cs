using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using Unity.Netcode;

public class CameraManager : MonoBehaviour {
    [Header(" Elements ")]
    [SerializeField] private CinemachineTargetGroup targetGroup;
    private bool configured; // 标志位，表示相机配置是否已完成

    private List<PlayerController> playerControllers = new List<PlayerController>();

    void Start() {

    }

    void Update() {
        // configured 为 true 时直接返回，避免重复配置
        if (configured) {
            return;
        }

        if (playerControllers.Count < 2) {
            StorePlayers();
            return;
        }

        UpdateCameraTargetGroup();
    }

    private void StorePlayers() {
        PlayerController[] playerControllersArray = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);

        if (playerControllersArray.Length < 2) {
            return;
        }

        playerControllers = new List<PlayerController>(playerControllersArray);
    }

    private void UpdateCameraTargetGroup() {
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
