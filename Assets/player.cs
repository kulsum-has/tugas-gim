using UnityEngine;

public class player : MonoBehaviour
{
    public float kecepatan = 10f;

    void Update()
    {
        // Ambil input mentah
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Buat arah gerak
        Vector3 arah = new Vector3(moveX, moveY, 0).normalized;

        // PINDAHKAN PAKSA (Pasti jalan kalau skrip aktif)
        transform.position += arah * kecepatan * Time.deltaTime;

        // Putar sudutnya
        if (arah != Vector3.zero)
        {
            float sudut = Mathf.Atan2(arah.y, arah.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, sudut);
        }
    }
}