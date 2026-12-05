using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện dùng để tải lại màn hình

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Nếu va chạm với đối tượng có gắn tag là Enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(10); // Bị trừ 10 máu mỗi khi chạm phải
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Máu hiện tại: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Game Over!");
        // Tải lại Scene hiện tại khi Player hết máu (Màn hình Game Over cơ bản)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}