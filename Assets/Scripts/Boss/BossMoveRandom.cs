using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class BossAI : MonoBehaviour
{
    [Header("NavMesh Settings")]
    public float wanderRadius = 20f;       // Bán kính di chuyển quanh vị trí ban đầu
    public float waitTime = 2f;           // Thời gian nghỉ giữa các lần di chuyển

    private NavMeshAgent agent;
    private Animator animator;
    private Vector3 startPos;
    private float waitTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // 🔹 Tự động gán Animator (nếu quên gán trong Inspector)
        animator = GetComponent<Animator>();

        // 🔹 Đảm bảo NavMeshAgent xoay theo hướng di chuyển
        agent.updateRotation = true;
        agent.updatePosition = true;

        startPos = transform.position;
        PickNewDestination();
    }

    void Update()
    {
        // 🔹 Khi đến nơi thì đợi một lúc rồi chọn vị trí mới
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                PickNewDestination();
                waitTimer = 0f;
            }
        }

        // 🔹 Tính hướng di chuyển local để đưa vào Blend Tree
        Vector3 velocity = agent.velocity;
        Vector3 localVel = transform.InverseTransformDirection(velocity);

        Vector2 moveDir = new Vector2(localVel.x, localVel.z);

        // Nếu di chuyển mạnh thì chuẩn hóa để blend rõ ràng hơn
        if (moveDir.magnitude > 0.1f)
            moveDir.Normalize();
        else
            moveDir = Vector2.zero;

        // 🔹 Gửi giá trị vào Animator
        animator.SetFloat("moveX", moveDir.x);
        animator.SetFloat("moveY", moveDir.y);
    }

    void PickNewDestination()
    {
        // 🔹 Lấy vị trí ngẫu nhiên quanh điểm gốc
        Vector3 randomDir = new Vector3(
            Random.Range(-wanderRadius, wanderRadius),
            0,
            Random.Range(-wanderRadius, wanderRadius)
        );

        Vector3 targetPos = startPos + randomDir;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetPos, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    // 🔹 Hiển thị vùng di chuyển trong Scene
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(startPos == Vector3.zero ? transform.position : startPos, wanderRadius);
    }
}
