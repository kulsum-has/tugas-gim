using UnityEngine;

public class GerakKeKiri : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Baris ini yang membuat batu bergerak ke kiri
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // Baris ini untuk menghapus batu kalau sudah lewat layar (biar laptop tidak berat)
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}