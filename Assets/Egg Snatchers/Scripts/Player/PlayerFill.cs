using UnityEngine;

[RequireComponent(typeof(PlayerDetection))]
public class PlayerFill : MonoBehaviour {

    [Header(" Elements ")]
    [SerializeField] private Renderer[] renderers; // 玩家身上的所有材质组件（如身体、头部等）
    private PlayerDetection playerDetection;

    [Header(" Settings ")]
    private float fillAmount; // 填充进度，范围 0（空）到 1（满）
    private const string fillAmountRef = "Fill_Amount"; // 材质Shader中的属性名称，用于控制视觉效果

    private void Awake() {
        playerDetection = GetComponent<PlayerDetection>();
        fillAmount = 1; // 必须在 Awake 中初始化，确保在网络RPC调用前就已设置
    }

    void Start() {
        UpdateRenderers();
    }

    void Update() {

    }

    public bool UpdateFill(float fillStep) {
        if (playerDetection.IsHoldingEgg) {
            fillAmount += fillStep; // 持有鸡蛋：增加填充
        } else {
            fillAmount -= fillStep; // 没有鸡蛋：减少填充
        }

        fillAmount = Mathf.Clamp01(fillAmount);
        UpdateRenderers();

        return fillAmount <= 0;
    }

    public void UpdateRenderers() {
        foreach (Renderer renderer in renderers) {
            renderer.material.SetFloat(fillAmountRef, fillAmount);
        }
    }

}
