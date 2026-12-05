using UnityEngine;

public class PlayerGrowth : MonoBehaviour
{
    public int currentScore = 0;
    public float scaleIncrement = 0.05f; // Mức tăng kích thước mỗi khi ăn ngọc
    public float maxScale = 3.0f;       // Kích thước tối đa của nhân vật

    public void AddExp(int amount)
    {
        currentScore += amount;

        // Tăng kích thước nhân vật (transform.localScale) nhưng giới hạn không quá maxScale
        float newScale = 1f + (currentScore * scaleIncrement);
        if (newScale > maxScale)
        {
            newScale = maxScale;
        }

        transform.localScale = new Vector3(newScale, newScale, 1f);
    }
}