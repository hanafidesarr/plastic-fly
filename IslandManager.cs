using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class IslandManager : MonoBehaviour
{
    public static IslandManager Instance;

    private string currentIsland;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(LoadFirstIsland());
    }

    IEnumerator LoadFirstIsland()
    {
        yield return SceneManager.LoadSceneAsync(
            "Island_01",
            LoadSceneMode.Additive
        );

        currentIsland = "Island_01";

        MovePlayerToSpawn();
    }

    public void LoadNextIsland(string nextIsland)
    {
        StartCoroutine(Transition(nextIsland));
    }

    IEnumerator Transition(string nextIsland)
    {
        // TODO fade screen

        yield return SceneManager.LoadSceneAsync(
            nextIsland,
            LoadSceneMode.Additive
        );

        MovePlayerToSpawn();

        yield return SceneManager.UnloadSceneAsync(currentIsland);

        currentIsland = nextIsland;
    }

    void MovePlayerToSpawn()
    {
        GameObject spawn =
            GameObject.FindWithTag("SpawnPoint");

        GameObject player =
            GameObject.FindWithTag("Player");

        player.transform.position =
            spawn.transform.position;
    }
}