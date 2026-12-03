using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    public float timer = 0f;
    public float intervaledTime = 0f;

    void Start()
    {
        timer = 0f;
        intervaledTime = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            intervaledTime++;
            Debug.Log("Spawn " + intervaledTime);
        }
    }
}
