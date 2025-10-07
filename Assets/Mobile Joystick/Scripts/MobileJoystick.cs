using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

// 轻量移动端虚拟摇杆：读取触摸输入，输出归一化移动向量 [-1,1]
public class MobileJoystick : MonoBehaviour {
    // 摇杆区域与可视组件
    [Header(" Elements ")]
    [SerializeField] private RectTransform joystickZone;
    [SerializeField] private RectTransform joystickOutline;
    [SerializeField] private RectTransform joystickKnob;

    // 位移倍率（屏幕到摇杆移动的缩放系数）
    [Header(" Settings ")]
    [SerializeField] private float moveFactor;
    // 记录按下时的屏幕坐标与当前输出向量
    private Vector3 clickedPosition;
    private Vector3 move;
    private bool canControl;

    // Start is called before the first frame update
    void Start() => HideJoystick();

    private void OnEnable() {
        // 启用 EnhancedTouch，并在编辑器/桌面用鼠标模拟触摸
        EnhancedTouchSupport.Enable();
        TouchSimulation.Enable();
    }

    private void OnDisable() {
        // 关闭模拟，重置摇杆显示/输出
        TouchSimulation.Disable();
        EnhancedTouchSupport.Disable();
        HideJoystick();
    }

    // Update is called once per frame
    void Update() {
        // 仅在可控状态下计算摇杆，否则输出零向量
        if (canControl)
            ControlJoystick();
        else
            move = Vector3.zero;
    }

    public void ClickedOnJoystickZoneCallback() {
        // I think in here I need to detect which touch is controlling the joystick
        // 在摇杆区域中锁定一个活动触点，作为本次拖拽的来源
        bool touchFound = false;

        for (int i = 0; i < Touch.activeTouches.Count; i++) {
            var touch = Touch.activeTouches[i];
            var pos = touch.screenPosition;

            bool isInside = RectTransformUtility.RectangleContainsScreenPoint(joystickZone, pos);

            if (!isInside)
                continue;

            touchFound = true;

            clickedPosition = new Vector3(pos.x, pos.y, 0f);

            ShowJoystick();
            break;
        }

        if (!touchFound) {
            // 未在区域内找到触点则关闭控制
            canControl = false;
            HideJoystick();
        }
    }

    private void ShowJoystick() {
        joystickOutline.gameObject.SetActive(true);
        canControl = true;
    }

    private void HideJoystick() {
        canControl = false;
        move = Vector3.zero;

        joystickOutline.gameObject.SetActive(false);
    }

    private void ControlJoystick() {
        // 基于当前触点位置，计算方向与位移，限定在摇杆半径内
        Vector3 currentPosition = GetCurrentTouchPosition();
        Vector3 direction = currentPosition - clickedPosition;

        float canvasScale = GetComponentInParent<Canvas>().GetComponent<RectTransform>().localScale.x;

        float moveMagnitude = direction.magnitude * moveFactor * canvasScale;

        float absoluteWidth = joystickOutline.rect.width / 2;
        float realWidth = absoluteWidth * canvasScale;

        moveMagnitude = Mathf.Min(moveMagnitude, realWidth);

        move = direction.normalized;
        Vector3 knobMove = move * moveMagnitude;

        // 将位移归一化到 [-1,1] 区间，作为输出移动向量
        move = knobMove / realWidth;

        Vector3 targetPosition = joystickOutline.position + knobMove;

        joystickKnob.position = targetPosition;

        // 释放按键或无触点时，结束控制并隐藏摇杆
        if ((Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) || Touch.activeTouches.Count <= 0)
            HideJoystick();
    }

    Vector3 lastTouchPos;
    private Vector3 GetCurrentTouchPosition() {
        // 返回仍在摇杆区域内的活动触点位置；若暂未检测到，则回退为上次位置避免跳变
        for (int i = 0; i < Touch.activeTouches.Count; i++) {
            var touch = Touch.activeTouches[i];
            var pos = touch.screenPosition;

            bool isInside = RectTransformUtility.RectangleContainsScreenPoint(joystickZone, pos);

            if (!isInside)
                continue;

            lastTouchPos = new Vector3(pos.x, pos.y, 0f);
            return lastTouchPos;
        }

        return lastTouchPos;
    }

    // 供外部（如玩家控制器）读取当前归一化移动向量
    public Vector3 GetMoveVector() => move;
}
