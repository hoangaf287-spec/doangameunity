using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    public int expValue = 1; // Số điểm kinh nghiệm nhận được khi ăn viên ngọc này

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra nếu đối tượng chạm vào là Player
        if (collision.CompareTag("Player"))
        {
            // Lấy component quản lý Player để tăng điểm và kích thước (sẽ viết ở phần sau)
            PlayerGrowth playerGrowth = collision.GetComponent<PlayerGrowth>();
            if (playerGrowth != null)
            {
                playerGrowth.AddExp(expValue);
            }

            // Hủy viên ngọc sau khi ăn
            Destroy(gameObject);
        }
    }
}