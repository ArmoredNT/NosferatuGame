using UnityEngine;
using UnityEngine.AI;

public class RatSwarm : MonoBehaviour
{
    [SerializeField, Min(0f)] private float spawnRadius = 1.2f;

    private void Awake()
    {
        var rats = GetComponentsInChildren<Rat>(true);
        if (rats.Length == 0)
            return;

        int count = Random.Range(3, 8);
        for (int i = count; i < rats.Length; i++)
            rats[i].gameObject.SetActive(false);

        for (int i = rats.Length; i < count; i++)
        {
            Vector2 circle = Random.insideUnitCircle * spawnRadius;
            Vector3 position = transform.position + new Vector3(circle.x, 0f, circle.y);
            if (NavMesh.SamplePosition(position, out var hit, 2f, NavMesh.AllAreas))
                position = hit.position;
            else
                position = transform.position;

            var rat = Instantiate(rats[0], position, rats[0].transform.rotation, transform);
            rat.transform.localScale = rats[0].transform.localScale;
        }
    }
}
