using UnityEngine;

public class enemy_run : MonoBehaviour
{
    public float runSpeed = 2.0f;
    private int direction = 1; // 1 คือขวา, -1 คือซ้าย

    void Update()
    {
        // สั่งให้เดินไปข้างหน้าตามทิศทาง
        transform.Translate(Vector2.right * direction * runSpeed * Time.deltaTime);

        // --- ระบบเช็คพื้นและกำแพงแบบง่าย ---
        // ยิงลำแสงจากกลางตัวเฉียงลงพื้น (Vector2(1, -1) คือเฉียงลงหน้า)
        Vector2 checkPos = new Vector2(transform.position.x + (direction * 0.5f), transform.position.y);
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, 1.0f);

        // ถ้าลำแสงไม่เจออะไรเลย (พื้นหาย/สุดเหว) ให้กลับตัว
        if (hit.collider == null)
        {
            Flip();
        }
    }

    // ฟังก์ชันชนกำแพง (ใช้ Collider เดิมที่มีอยู่แล้ว)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ถ้าชนอะไรก็ตามที่ไม่ใช่ผู้เล่น ให้กลับตัว
        if (!collision.gameObject.CompareTag("Player"))
        {
            Flip();
        }
    }

    void Flip()
    {
        direction *= -1; // สลับทิศทาง
        // กลับด้านรูปตัวละคร
        Vector3 newScale = transform.localScale;
        newScale.x *= -1;
        transform.localScale = newScale;
    }
}