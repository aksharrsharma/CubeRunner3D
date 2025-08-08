using UnityEngine;
using System.Collections;
public class CubeController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.1f;

    private Rigidbody rb;
    public float destroyThresholdY = -0.3f;


    public GameObject explosionPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Move left/right
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);

        // Jump on Space key if grounded
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            SoundManager.Instance.audioSource.PlayOneShot(SoundManager.Instance.JumpSound);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        if (transform.position.y <= destroyThresholdY)
        {
            Destroy(gameObject);
        }
        Debug.Log(IsGrounded());
    }

    bool IsGrounded()
    {
        Vector3 checkPosition = transform.position + Vector3.down * 0.1f;
        return Physics.CheckSphere(checkPosition, 0.2f, groundLayer);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 checkPosition = transform.position + Vector3.down * 0.1f;
        Gizmos.DrawWireSphere(checkPosition, 0.2f);
    }


    private void OnTriggerEnter(Collider other)
    {
        // Instantiate explosion at this position
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        
        Destroy(this.gameObject);
        Destroy(other.gameObject);
    }

    
}
