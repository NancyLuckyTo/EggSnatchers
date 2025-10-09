using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class PlayerPlacer : NetworkBehaviour {
    [Header(" Elements ")]
    [SerializeField] private Transform[] spawnPositions;
    List<Transform> potentialSpawnPositions;

    void Start() {
        potentialSpawnPositions = new List<Transform>(spawnPositions);

        NetworkManager.OnClientConnectedCallback += ClientConnectedCallback;
    }

    public override void OnNetworkDespawn() {
        base.OnNetworkDespawn();

        NetworkManager.OnClientConnectedCallback -= ClientConnectedCallback;
    }

    private void ClientConnectedCallback(ulong clientId) {
        if (!IsServer) {
            return;
        }

        int positionIndex = Random.Range(0, potentialSpawnPositions.Count);
        Vector3 spawnPosition = potentialSpawnPositions[positionIndex].position;
        // 防止多个玩家出生在同一个位置
        potentialSpawnPositions.RemoveAt(positionIndex);

        PlacePlayerRpc(spawnPosition, clientId);
    }

    [Rpc(SendTo.Everyone)]
    private void PlacePlayerRpc(Vector3 spawnPosition, ulong clientId) {
        if (clientId != NetworkManager.Singleton.LocalClientId) {
            return;
        }

        NetworkManager.Singleton.LocalClient.PlayerObject.transform.position = spawnPosition;
    }
}
