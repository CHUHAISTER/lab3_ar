using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;
public class DragonController : MonoBehaviour
{
    public static DragonController ActiveDragon;

    [Header("Dragon Movement")]
    [SerializeField] private float groundSpeed = 0.6f;
    [SerializeField] private float flySpeed = 1.0f;

    private FixedJoystick fixedJoystick;
    private Animator animator;

    private bool isFlying = false;

    private void Awake()
    {
        fixedJoystick = FindAnyObjectByType<FixedJoystick>();
        animator = GetComponent<Animator>();

        ActiveDragon = this;
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float xVal = fixedJoystick.Horizontal;
        float yVal = fixedJoystick.Vertical;

        Vector3 input = new Vector3(xVal, 0f, yVal);

        // Prevent diagonal speed boost
        if (input.magnitude > 1f)
            input.Normalize();

        float inputMagnitude = Mathf.Clamp01(input.magnitude);

        // Send movement to Animator
        animator.SetFloat("Speed", inputMagnitude);

        // Rotate toward movement direction
        if (inputMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(xVal, yVal) * Mathf.Rad2Deg;
            transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        float currentSpeed = isFlying ? flySpeed : groundSpeed;

        // Move relative to AR marker
        transform.localPosition += input * currentSpeed * Time.deltaTime;
    }

    // ===============================
    // BUTTON METHODS
    // ===============================

    public void OnTakeOff()
    {
        Debug.Log("TakeOff called on: " + gameObject.name);

        if (animator == null)
            Debug.LogError("Animator is NULL on " + gameObject.name);

        if (isFlying) return;

        isFlying = true;

        animator.SetBool("IsFlying", true);
        animator.SetTrigger("TakeOff");
    }

    public void OnLand()
    {
        Debug.Log("OnLand called on: " + gameObject.name);

        if (!isFlying) return;

        isFlying = false;

        animator.SetBool("IsFlying", false);
        animator.SetTrigger("Land");
    }

    public void OnAttack()
    {
        Debug.Log("OnAttack called on: " + gameObject.name);

        if (isFlying) { animator.SetTrigger("FlyFireball"); } // јтака т≥льки в пов≥тр≥ (air-type)

        animator.SetTrigger("TailAttack");// јтака т≥льки на земл≥ (ground-type)
    }


}