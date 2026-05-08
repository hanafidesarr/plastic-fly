using UnityEngine;
using TMPro;

public class PlayerHeightUI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public TextMeshProUGUI heightText;

    [Header("Settings")]
    [Tooltip("Multiplier jika ingin convert unit ke meter/game scale")]
    public float heightMultiplier = 1f;

    void Update()
    {
        if (player == null || heightText == null)
            return;

        float height = player.position.y * heightMultiplier;

        heightText.text = "Height: " + Mathf.FloorToInt(height).ToString() + " m";
    }
}