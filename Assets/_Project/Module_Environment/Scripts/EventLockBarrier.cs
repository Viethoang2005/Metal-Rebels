using System.Collections;
using UnityEngine;

namespace MetalRebels.Module_Environment
{
    /// <summary>
    /// Rào chắn vật lý hai đầu khu vực Event Lock, ngăn người chơi đi tiếp
    /// hoặc quay lại cho đến khi tiêu diệt sạch các đợt quái.
    /// </summary>
    public class EventLockBarrier : MonoBehaviour
    {
        [Header("Thành phần")]
        [SerializeField] private Collider2D barrierCollider;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool showVisualBarrier = false;

        [Header("Hiệu ứng chuyển động (Trồi lên / Hạ xuống)")]
        [SerializeField] private bool useMovementAnimation = true;
        [SerializeField] private float moveDistance = 6f;
        [SerializeField] private float moveDuration = 0.5f;

        private Vector3 closedPosition;
        private Vector3 openPosition;
        private Coroutine moveCoroutine;

        public float ColliderHalfWidth
        {
            get
            {
                if (barrierCollider is BoxCollider2D box)
                {
                    return Mathf.Abs(box.size.x * transform.lossyScale.x) * 0.5f;
                }
                return barrierCollider != null ? barrierCollider.bounds.extents.x : 0.3f;
            }
        }

        private void Awake()
        {
            if (barrierCollider == null) barrierCollider = GetComponent<Collider2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

            if (barrierCollider != null)
            {
                // Tránh người chơi bị dính/lơ lửng khi nhảy giữ nút di chuyển tì vào rào chắn
                barrierCollider.sharedMaterial = new PhysicsMaterial2D("Barrier_ZeroFriction")
                {
                    friction = 0f,
                    bounciness = 0f
                };

                // Cho phép quái từ ngoài mép màn hình tiến vào đấu trường trong lúc khóa màn
                int enemyMask = LayerMask.GetMask("Enemy_Biker", "Enemy_Rifle", "Enemy_Tank");
                if (enemyMask != 0)
                {
                    barrierCollider.excludeLayers |= enemyMask;
                }
            }

            closedPosition = transform.position;
            openPosition = closedPosition - new Vector3(0f, moveDistance, 0f);

            // Khởi đầu ở trạng thái mở
            SetOpenImmediate();
        }

        public void SetHorizontalPosition(float worldX)
        {
            Vector3 pos = transform.position;
            pos.x = worldX;
            transform.position = pos;
            closedPosition.x = worldX;
            openPosition.x = worldX;
        }

        public void Close()
        {
            if (moveCoroutine != null) StopCoroutine(moveCoroutine);
            if (useMovementAnimation && gameObject.activeInHierarchy)
            {
                moveCoroutine = StartCoroutine(MoveRoutine(closedPosition, true));
            }
            else
            {
                SetClosedImmediate();
            }
        }

        public void Open()
        {
            if (barrierCollider != null) barrierCollider.enabled = false;
            if (moveCoroutine != null) StopCoroutine(moveCoroutine);
            if (useMovementAnimation && gameObject.activeInHierarchy)
            {
                moveCoroutine = StartCoroutine(MoveRoutine(openPosition, false));
            }
            else
            {
                SetOpenImmediate();
            }
        }

        private void SetClosedImmediate()
        {
            transform.position = closedPosition;
            if (barrierCollider != null) barrierCollider.enabled = true;
            if (spriteRenderer != null) spriteRenderer.enabled = showVisualBarrier;
        }

        private void SetOpenImmediate()
        {
            transform.position = openPosition;
            if (barrierCollider != null) barrierCollider.enabled = false;
            if (spriteRenderer != null) spriteRenderer.enabled = false;
        }

        private IEnumerator MoveRoutine(Vector3 targetPos, bool enableColliderOnFinish)
        {
            if (enableColliderOnFinish && barrierCollider != null) barrierCollider.enabled = true;
            if (spriteRenderer != null) spriteRenderer.enabled = enableColliderOnFinish && showVisualBarrier;

            Vector3 startPos = transform.position;
            float elapsed = 0f;

            while (elapsed < moveDuration)
            {
                transform.position = Vector3.Lerp(startPos, targetPos, elapsed / moveDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPos;
            if (!enableColliderOnFinish && barrierCollider != null) barrierCollider.enabled = false;
            if (!enableColliderOnFinish && spriteRenderer != null) spriteRenderer.enabled = false;

            moveCoroutine = null;
        }
    }
}

