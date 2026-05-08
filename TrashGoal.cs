using UnityEngine;
using UnityEngine.UI;

public class TrashGoal : MonoBehaviour
{
    public GameObject winPanel;
    public Text winText;

    void OnTriggerEnter(Collider other)
    {

        Debug.Log("TRIGGER ENTER: " + other.name + " | tag: " + other.tag);
        if (other.CompareTag("Player"))
        {
            Debug.Log("SUCCESS 🎉 masuk tong sampah!");

            if (winPanel != null)
                winPanel.SetActive(true);

            if (winText != null)
                winText.text = "ANDA MENANG 🎉";
        }
    }
}