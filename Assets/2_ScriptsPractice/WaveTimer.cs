using System.Collections;
using UnityEngine;

public class WaveTimer : MonoBehaviour
{
    [ContextMenu("fortest")]
    public void test1()
    {
        for (int i = 0; i <= 3; i++)
        {
            Debug.Log(i);
        }
    }
    public float waveTime = 2f;

    void Start()
    {
        StartCoroutine(waveRun());
    }

    IEnumerator waveRun()
    {
        for (int i = 0; i < 3; i++)
        {
            Debug.Log("웨이브 " + (i + 1) + "시작");
            yield return new WaitForSeconds(waveTime);
        }
        Debug.Log("모든 웨이브 끝");
    }
}
