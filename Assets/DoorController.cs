
using UnityEngine;

public class DoorController : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;

    public bool IsOpen { get; private set; }

    float leftAt = -1f;

    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p != null)
            {
                player = p.transform;
            }
        }
    }

    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (player == null || PauseMenu.IsPaused)
        {
            return;
        }

        bool near =
            (player.position - transform.position).sqrMagnitude
            <= range * range;

        if (near && Input.GetKeyDown(KeyCode.E))
        {
            SetOpen(!IsOpen);
            return;
        }

        if (IsOpen)
        {
            if (near)
            {
                leftAt = -1f;
            }
            else if (leftAt < 0f)
            {
                leftAt = Time.time;
            }
            else if (Time.time - leftAt >= closeDelay)
            {
                SetOpen(false);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
