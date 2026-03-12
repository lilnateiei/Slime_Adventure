using UnityEngine;
using UnityEngine.UI;
public class PlayerContoller : MonoBehaviour
{
    public float speed = 1.0f;
    public float maxspeed = 9f;
    public float jumpspeed = 9f;
    public float jumppower = 20f;
    public float jumprate = 1.0f;
    public float nextjumppress = 0.0f;
    public int healthbar = 100;
    public Text healtText;
    public bool grounded;
    private Rigidbody2D ridigbody2D;
    private Physics2D physics2D;
    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ridigbody2D = this.gameObject.GetComponent<Rigidbody2D>();
        animator = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        healtText.text = "HEALTH:" + healthbar;
        if (healthbar <= 0)
        {
            healthbar = 0;
            animator.SetTrigger("death");
        }
        if (Input.GetKey(KeyCode.L)){
            TakeDamage(10);
        }

        animator.SetBool("grounded", true);
        animator.SetFloat("speed", Mathf.Abs(Input.GetAxis("Horizontal")));
        if (Input.GetAxis("Horizontal") < -0.1f)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            transform.eulerAngles = new Vector2(0, 180);
        }
        else if (Input.GetAxis("Horizontal") > 0.1f)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            transform.eulerAngles = new Vector2(0, 0);
        }
        if (Input.GetButtonDown("Jump") && Time.time > nextjumppress)
        {
            animator.SetBool("Jump", true);
            nextjumppress = Time.time * jumprate;
            ridigbody2D.AddForce(jumpspeed * (Vector2.up * jumppower));
        }
        else
        {
            animator.SetBool("Jump", false);
        }
        
    }
    void TakeDamage(int damage) {
        healthbar=  healthbar - damage;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "health")
        {
            healthbar = healthbar + 50;
            Destroy(other.gameObject);
        }
        if (other.gameObject.tag == "enemy")
        {
            TakeDamage(10);
        }
    }
}
