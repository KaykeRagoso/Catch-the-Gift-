using UnityEngine;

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
    private float limit;

    private void Awake()
    {
        Camera cam = Camera.main;
        limit = cam.orthographicSize * cam.aspect - margin;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float difficulty = Mathf.Clamp01(elapsed / rampTime);
        Gift prefab = Random.value < badChance
            ? badPrefab
            : giftPrefabs[Random.Range(0, giftPrefabs.Length)];
        Vector3 pos = new Vector3(Random.Range(-limit, limit), transform.position.y, 0f);
        Instantiate(prefab, pos, Quaternion.identity)
            .Launch(Mathf.Lerp(startSpeed, maxSpeed, difficulty));

        timer = Mathf.Lerp(startInterval, minInterval, difficulty);
    }
}