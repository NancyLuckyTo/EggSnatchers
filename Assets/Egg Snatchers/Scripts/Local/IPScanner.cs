using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IPScanner : MonoBehaviour, ILocalGameStateListener {
    [Header(" Elements ")]
    [SerializeField] private IPButton ipButtonPrefab;
    [SerializeField] private Transform ipButtonParent;

    [Header(" Settings ")]
    private List<Ping> pings = new List<Ping>();
    private float timer;

    private void Scan() {
        StopAllCoroutines();

        // 重置计时器和 ping 列表
        timer = 0;
        pings.Clear();

        // 取本机 IP 和子网掩码
        string localIp = NetworkUtilities.GetLocalIPv4();
        string subnetMask = NetworkUtilities.GetSubnetMask(localIp);

        // 同时创建所有 IP 的 Ping 对象
        List<string> ipAddresses = NetworkUtilities.GetIPRange(localIp, subnetMask);

        Debug.Log("Scanning Network");

        foreach (string ipAddress in ipAddresses) {
            pings.Add(new Ping(ipAddress));
        }

        StartCoroutine(CheckPingsCoroutine());
    }

    IEnumerator CheckPingsCoroutine() {
        bool allDone = false;

        while (!allDone) {
            allDone = true;

            for (int i = pings.Count - 1; i >= 0; i--) {
                Ping ping = pings[i];

                if (ping.isDone) {
                    if (ping.time >= 0) {
                        IPFound(ping.ip);
                        pings.RemoveAt(i);
                    }
                } else {
                    allDone = false;
                }
            }

            timer += Time.deltaTime;

            if (timer >= 10) {
                allDone = true;
                Debug.Log("Timeout");
            }

            yield return null;
        }

        Debug.Log("Scan Completed.");
    }

    private void IPFound(string ip) {
        for (int i = 0; i < ipButtonParent.childCount; i++) {
            IPButton childButton = ipButtonParent.GetChild(i).GetComponent<IPButton>();

            // 检查该 IP 是否已经创建了按钮（去重）
            if (childButton.IP == ip) {
                return;
            }
        }

        IPButton button = Instantiate(ipButtonPrefab, ipButtonParent);
        button.Configure(ip);
    }

    public void LocalGameStateChangedCallback(LocalGameState localGameState) {
        if (localGameState != LocalGameState.Scanning) {
            return;
        }

        Scan();
    }
}
