using UnityEngine;

public class Spawner : MonoBehaviour // Nama di sini harus SAMA dengan nama file .cs kamu
{
    [Header("Setting Spawner")]
    public GameObject prefabObjek; // Ini yang akan memunculkan kotak di Inspector
    public float intervalWaktu = 2f;
    
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= intervalWaktu)
        {
            if (prefabObjek != null)
            {
                Instantiate(prefabObjek, transform.position, Quaternion.identity);
            }
            timer = 0;
        }
    }
}