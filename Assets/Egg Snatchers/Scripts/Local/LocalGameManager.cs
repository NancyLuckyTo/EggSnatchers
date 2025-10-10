using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public enum LocalGameState { Menu, Waiting, Scanning, Joining }

public class LocalGameManager : MonoBehaviour {
    public static LocalGameManager instance;
    private LocalGameState localGameState;

    private void Awake() {
        if (instance == null) {
            instance = this;
        } else {
            Destroy(gameObject);
        }

        IPButton.onClicked += IPButtonClickedCallback;
    }

    private void OnDestroy() {
        IPButton.onClicked -= IPButtonClickedCallback;
    }

    private void IPButtonClickedCallback(string ip) {
        UnityTransport utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
        utp.SetConnectionData(ip, 7777);
    }

    private void Start() {
        SetGameState(LocalGameState.Menu);
    }

    public void SetGameState(LocalGameState localGameState) {
        this.localGameState = localGameState;

        IEnumerable<ILocalGameStateListener> localGameStateListeners =
            FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<ILocalGameStateListener>();

        foreach (ILocalGameStateListener localGameStateListener in localGameStateListeners) {
            localGameStateListener.LocalGameStateChangedCallback(localGameState);
        }
    }

    public void CreateButtonCallback() {
        SetGameState(LocalGameState.Waiting);

        UnityTransport utp = NetworkManager.Singleton.GetComponent<UnityTransport>();
        utp.SetConnectionData(NetworkUtilities.GetLocalIPv4(), 7777);

        NetworkManager.Singleton.StartHost();
    }

    public void BackFromWaitingCallback() {
        SetGameState(LocalGameState.Menu);
        NetworkManager.Singleton.Shutdown();
    }

    public void JoinButtonCallback() {
        SetGameState(LocalGameState.Scanning);

    }

    public void BackFromNetworkScanCallback() {
        SetGameState(LocalGameState.Menu);
    }
}

public interface ILocalGameStateListener {
    void LocalGameStateChangedCallback(LocalGameState localGameState);
}