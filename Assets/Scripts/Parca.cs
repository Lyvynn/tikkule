using UnityEngine;

public class Parca : MonoBehaviour
{
    public float hiz = 1.5f;
    public float genislik = 2.5f;
    public float dususHizi = 8f;
    public float merkezX;
    public bool dusuyor;
    public float ruzgar;

    float zaman;

    void Update()
    {
        if (dusuyor)
        {
            transform.position += new Vector3(ruzgar, -dususHizi, 0) * Time.deltaTime;
        }
        else
        {
            zaman += Time.deltaTime * hiz;
            float x = merkezX + Mathf.Sin(zaman) * genislik;
            transform.position = new Vector3(x, transform.position.y, 0);
        }
    }
}