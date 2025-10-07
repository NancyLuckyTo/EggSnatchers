using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour {
    [Header(" Components ")]
    private PlayerController playerController;

    [Header(" Elements ")]
    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        playerController = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update() {
        UpdateBlendTree();
    }

    private void UpdateBlendTree() {
        animator.SetFloat("xSpeed", playerController.XSpeed);
    }
}
