using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerDetection : MonoBehaviour {
    [Header(" Components")]
    private PlayerController playerController;

    [Header(" Elements")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask trampolineMask;
    [SerializeField] private BoxCollider boxCollider;
    [SerializeField] private CapsuleCollider capsuleCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        playerController = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update() {
        DetectTrampolines();
    }

    // public bool CanGoThere(Vector3 targetPosition) {
    //     // Calculate the center of the box collider
    //     Vector3 center = targetPosition + boxCollider.center;
    //     // Check if the box collider is colliding with the ground
    //     return Physics.OverlapBox(center, boxCollider.bounds.extents / 2, Quaternion.identity, groundMask).Length <= 0;
    // }

    private void DetectTrampolines() {
        if (!IsGrounded()) {
            return;
        }

        if (Physics.OverlapBox(boxCollider.transform.position, boxCollider.size / 2, Quaternion.identity, trampolineMask).Length > 0) {
            playerController.Jump();
        }
    }

    public bool CanGoThere(Vector3 targetPosition, out Collider firstCollider) {
        Vector3 center = targetPosition + capsuleCollider.center;

        // Calculate the half height of the capsule collider, minus the radius
        float halfHeight = (capsuleCollider.height / 2) - capsuleCollider.radius;
        Vector3 offset = transform.up * halfHeight;
        Vector3 point0 = center + offset;
        Vector3 point1 = center - offset;

        Collider[] colliders = Physics.OverlapCapsule(point0, point1, capsuleCollider.radius, groundMask);

        if (colliders.Length > 0) {
            firstCollider = colliders[0];
        } else {
            firstCollider = null;
        }

        return colliders.Length <= 0;
    }

    public bool IsGrounded() {
        return Physics.OverlapBox(boxCollider.transform.position, boxCollider.size / 2, Quaternion.identity, groundMask).Length > 0;
    }
}
