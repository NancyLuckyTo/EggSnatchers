using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine.SceneManagement;

// 游戏状态枚举
public enum GameState { Waiting, Game, Win, Lose }

public class GameManager : NetworkBehaviour {
    public static GameManager instance;
    public GameState gameState;

    [Header(" Elements ")]
    [SerializeField] private NetworkObject playerPrefab;

    [Header(" Settings ")]
    private int playerSpawnedCount;

    private void Awake() {
        gameState = GameState.Waiting;

        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }

        PlayerController.onSpawned += PlayerSpawnedCallback;
    }

    private void PlayerSpawnedCallback() {
        if (!IsServer) {
            return;
        }

        playerSpawnedCount++;

        if (playerSpawnedCount >= 2) {
            Invoke("StartGameRpc", Time.deltaTime * 3);
        }
    }

    private void Start() {
        PlayerFillManager.onPlayerEmpty += PlayerEmptyCallback;
    }

    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();

        if (!IsServer) {
            return;
        }

        Invoke("Initialize", Time.deltaTime * 3);
    }

    private void Initialize() {
        foreach (KeyValuePair<ulong, NetworkClient> kvp in NetworkManager.Singleton.ConnectedClients) {
            NetworkObject player = Instantiate(playerPrefab);
            player.SpawnAsPlayerObject(kvp.Key);
        }
    }

    public override void OnNetworkDespawn() {
        base.OnNetworkDespawn();

        PlayerFillManager.onPlayerEmpty -= PlayerEmptyCallback;
        PlayerController.onSpawned -= PlayerSpawnedCallback;
    }

    [Rpc(SendTo.Everyone)]
    private void StartGameRpc() {
        SetGameState(GameState.Game);
    }

    private void PlayerEmptyCallback(ulong losingPlayerId) {
        if (gameState != GameState.Game) {
            return;
        }

        GameEndedRpc(losingPlayerId);
    }

    [Rpc(SendTo.Everyone)]
    private void GameEndedRpc(ulong losingPlayerId) {
        ulong localPlayerId = NetworkManager.SpawnManager.GetLocalPlayerObject().OwnerClientId;

        if (losingPlayerId == localPlayerId) {
            SetGameState(GameState.Lose);
        } else {
            SetGameState(GameState.Win);
        }
    }

    public void ContinueButtonCallback() {
        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene(0);
    }

    public void SetGameState(GameState gameState) {
        this.gameState = gameState;

        // FindObjectsByType<MonoBehaviour>：查找场景中所有MonoBehaviour组件
        // OfType<IGameStateListener>()：筛选出实现了IGameStateListener接口的组件
        // LINQ查询：使用.NET LINQ进行类型过滤
        IEnumerable<IGameStateListener> gameStateListeners =
            FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<IGameStateListener>();

        // 观察者模式：通知所有监听器状态已改变
        // 解耦设计：GameManager不需要知道具体有哪些监听器
        // 自动发现：新增监听器无需修改GameManager代码
        foreach (IGameStateListener gameStateListener in gameStateListeners) {
            gameStateListener.GameStateChangedCallback(gameState);
        }
    }

    public bool IsGameState() {
        return gameState == GameState.Game;
    }
}

/// <summary>
/// 观察者接口：定义状态监听器必须实现的方法；
/// 解耦工具：允许任意组件监听游戏状态变化；
/// 回调方法：当游戏状态改变时会被调用；
/// </summary>
public interface IGameStateListener {
    void GameStateChangedCallback(GameState gameState);
}