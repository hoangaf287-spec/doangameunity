using UnityEngine;

public class WeaponController : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        // 1. Lấy vị trí con trỏ chuột trên màn hình và chuyển đổi sang tọa độ thế giới trong game
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; // Đặt z về 0 vì đây là game 2D

        // 2. Tính toán hướng từ nhân vật đến vị trí con trỏ chuột
        Vector3 direction = mousePosition - transform.position;

        // 3. Tính góc quay (Angle) bằng hàm Atan2
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 4. Xoay vũ khí quanh trục Z hướng về phía con trỏ chuột
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}