using UnityEngine;

/// <summary>
/// Spawns falling objects and increases the difficulty over time.
/// </summary>
public class GiftSpawner : MonoBehaviour
{
    [SerializeField] private Gift[] giftPrefabs;
    [SerializeField] private Gift badPrefab;
    [SerializeField, Range(0f, 1f)] private float badChance = 0.25f;
    [SerializeField] private float startInterval = 1.4f;
    [SerializeField] private float minInterval = 0.5f;
    [SerializeField] private float startSpeed = 5f;
    [SerializeField] private float maxSpeed = 12f;
    [SerializeField] private float rampTime = 60f;
    [SerializeField] private float margin = 0.7f;

    private float elapsed;
    private float timer;
    private float horizontalLimit;

    private void Awake()
    {
        Camera cam = Camera.main;
        horizontalLimit = cam.orthographicSize * cam.aspect - margin;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        // Difficulty goes from 0 to 1 and drives both fall speed and spawn rate.
        float difficulty = Mathf.Clamp01(elapsed / rampTime);
        Spawn(Mathf.Lerp(startSpeed, maxSpeed, difficulty));
        timer = Mathf.Lerp(startInterval, minInterval, difficulty);
    }

    private void Spawn(float fallSpeed)
    {
        Gift prefab = Random.value < badChance
            ? badPrefab
            : giftPrefabs[Random.Range(0, giftPrefabs.Length)];

        float x = Random.Range(-horizontalLimit, horizontalLimit);
        Vector3 position = new Vector3(x, transform.position.y, 0f);

        Instantiate(prefab, position, Quaternion.identity).Launch(fallSpeed);
    }
}