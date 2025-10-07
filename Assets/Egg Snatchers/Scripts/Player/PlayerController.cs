using UnityEngine;

public class PlayerController : MonoBehaviour {
    enum PlayerState { Grounded, Air }
    private PlayerState playerState;
    [Header(" Components ")]
    [SerializeField] private PlayerDetection playerDetection;
    [Header(" Elements ")]
    [SerializeField] private MobileJoystick joystick;
    [SerializeField] private BoxCollider groundDetector;
    [SerializeField] private LayerMask groundMask;

    [Header(" Settings ")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;
    // Vertical speed
    private float ySpeed;

    void Start() {
        playerState = PlayerState.Grounded;
    }

    void Update() {
        MoveHorizontal();
        MoveVertical();
    }

    // Move the player horizontally
    private void MoveHorizontal() {
        Vector2 moveVector = joystick.GetMoveVector();
        moveVector.x *= moveSpeed;

        float targetX = transform.position.x + moveVector.x * Time.deltaTime;

        Vector2 targetPosition = transform.position.With(x: targetX);

        if (playerDetection.CanGoThere(targetPosition, out Collider firstCollider)) {
            transform.position = targetPosition;
        }
    }

    // Move the player vertically
    private void MoveVertical() {
        switch (playerState) {
            case PlayerState.Grounded:
                MoveVerticalGrounded();
                break;
            case PlayerState.Air:
                MoveVerticalAir();
                break;
        }
    }

    private void MoveVerticalGrounded() {
        if (!playerDetection.IsGrounded()) {
            StartFalling();
            return;
        }
    }

    private void MoveVerticalAir() {
        float targetY = transform.position.y + ySpeed * Time.deltaTime;
        Vector3 targetPosition = transform.position.With(y: targetY);

        // 触地时立刻将速度置零，否则角色与地面穿模
        if (!playerDetection.CanGoThere(targetPosition, out Collider firstCollider)) {
            float minY = firstCollider.ClosestPoint(transform.position).y;

            if (firstCollider != null) {
                // 如果检测到碰撞器，将玩家位置Y坐标设置为碰撞点的高度
                targetPosition.y = minY;
            } else {
                float maxY = firstCollider.ClosestPoint(transform.position).y;
                targetPosition.y = maxY - 2.4f;
                ySpeed = 0;
            }
        } else {
            ySpeed += Physics.gravity.y * Time.deltaTime;
        }

        transform.position = targetPosition;

        if (playerDetection.IsGrounded()) {
            Land();
        }
    }

    private void StartFalling() {
        playerState = PlayerState.Air;
    }

    private void Land() {
        playerState = PlayerState.Grounded;
        ySpeed = 0;
    }

    public void Jump() {
        playerState = PlayerState.Air;
        ySpeed = jumpSpeed;
    }
}
