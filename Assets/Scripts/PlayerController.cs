using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Animator animator;
    private float moveSpeed = 10f;
    private float rotationSpeed = 50f;
    private float jumpForce = 5f;
    private Rigidbody myRigidbody;
    void Awake()
    {
        myRigidbody = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = Input.GetAxis("Vertical");
        float rotationInput = Input.GetAxis("Horizontal");
        
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * rotationInput * rotationSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            myRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
    }
}
