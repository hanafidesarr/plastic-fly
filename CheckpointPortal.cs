using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CheckpointPortal : MonoBehaviour
{
    [Header("Next Island")]
    public string nextIsland;

    [Header("Win UI")]
    public GameObject winPanel;
    public Text winText;

    [Header("Delay")]
    public float nextLoadDelay = 2f;

    [Header("Radius Trigger")]
    public float triggerRadius = 3f;

    private bool triggered = false;

    private Transform player;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
        {
            player = p.transform;
        }
    }

    private void Update()
    {
        if (triggered) return;

        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= triggerRadius)
        {
            TriggerGoal();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            TriggerGoal();
        }
    }

    void TriggerGoal()
    {
        triggered = true;

        Debug.Log("SUCCESS 🎉 Checkpoint reached!");

        if (winPanel != null)
            winPanel.SetActive(true);

        if (winText != null)
            winText.text = "ANDA MENANG 🎉";

        StartCoroutine(LoadNextIslandRoutine());
    }

    IEnumerator LoadNextIslandRoutine()
    {
        yield return new WaitForSeconds(nextLoadDelay);

        IslandManager.Instance.LoadNextIsland(nextIsland);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            triggerRadius
        );
    }
}