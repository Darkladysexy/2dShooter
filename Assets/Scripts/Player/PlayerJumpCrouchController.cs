using UnityEngine;

/// <summary>
/// Quản lý trạng thái Nhảy và Ngồi theo kiểu top-down (không có trọng lực).
/// - Nhảy (giữ Space): player to ra → đạn của mình xuyên chướng ngại vật.
/// - Ngồi (giữ Ctrl): player nhỏ lại → đạn địch hụt (MISS!).
/// - Ngồi ưu tiên hơn Nhảy khi cả hai cùng được giữ.
/// Gắn vào: Player prefab.
/// </summary>
public class PlayerJumpCrouchController : MonoBehaviour
{
    [Header("Jump State — giữ Space")]
    [SerializeField] private Vector3 m_jumpScale   = new Vector3(1.5f, 1.5f, 1f);

    [Header("Crouch State — giữ Ctrl")]
    [SerializeField] private Vector3 m_crouchScale = new Vector3(0.6f, 0.6f, 1f);

    [Header("Collider Resize (chỉ cho BoxCollider2D)")]
    [SerializeField] private BoxCollider2D m_boxCollider;
    [SerializeField] private Vector2 m_normalColliderSize = new Vector2(0.8f, 0.8f);
    [SerializeField] private Vector2 m_jumpColliderSize   = new Vector2(1.2f, 1.2f);
    [SerializeField] private Vector2 m_crouchColliderSize = new Vector2(0.5f, 0.5f);

    public bool IsJumping   { get; private set; }
    public bool IsCrouching { get; private set; }

    private Vector3      m_normalScale;
    private InputManager m_inputManager;

    private void Start()
    {
        m_inputManager = InputManager.instance;
        m_normalScale  = transform.localScale;
        if (m_boxCollider == null) m_boxCollider = GetComponent<BoxCollider2D>();

        #if UNITY_EDITOR
        if (m_boxCollider == null)
            Debug.LogWarning("PlayerJumpCrouchController: No BoxCollider2D found. If using PolygonCollider2D, scale transform sẽ tự động scale collider.");
        #endif
    }

    private void Update()
    {
        bool wantJump   = m_inputManager != null && m_inputManager.jumpHeld;
        bool wantCrouch = m_inputManager != null && m_inputManager.crouchHeld;

        // Ngồi ưu tiên hơn Nhảy
        IsCrouching = wantCrouch;
        IsJumping   = wantJump && !wantCrouch;

        if (IsJumping)
        {
            transform.localScale = m_jumpScale;
            if (m_boxCollider != null) m_boxCollider.size = m_jumpColliderSize;
        }
        else if (IsCrouching)
        {
            transform.localScale = m_crouchScale;
            if (m_boxCollider != null) m_boxCollider.size = m_crouchColliderSize;
        }
        else
        {
            transform.localScale = m_normalScale;
            if (m_boxCollider != null) m_boxCollider.size = m_normalColliderSize;
        }
    }
}
