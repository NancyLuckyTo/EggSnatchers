using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;

public class PlayerPlacer : NetworkBehaviour, IGameStateListener {
    [Header(" Elements ")]
    [SerializeField] private Transform[] spawnPositions;
    List<Transform> potentialSpawnPositions;

    public void GameStateChangedCallback(GameState gameState) {
        if (gameState != GameState.Game) {
            return;
        }

        if (!IsServer) {
            return;
        }

        potentialSpawnPositions = new List<Transform>(spawnPositions);

        foreach (KeyValuePair<ulong, NetworkClient> kvp in NetworkManager.Singleton.ConnectedClients) {
            PlacePlayer(kvp.Key);
        }
    }

    private void PlacePlayer(ulong clientId) {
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
