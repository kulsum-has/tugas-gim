using UnityEngine;

public class PatroliOtomatis : MonoBehaviour
{
    public float kecepatan = 2f;
    public float jarakPatroli = 5f;
    private Vector2 posisiAwal;
    private bool bergerakKeKanan = true;

    void Start()
    {
        posisiAwal = transform.position;
    }

    void Update()
    {
        // Menghitung batas kiri dan kanan
        float batasKanan = posisiAwal.x + jarakPatroli;
        float batasKiri = posisiAwal.x - jarakPatroli;

        if (bergerakKeKanan)
        {
            transform.Translate(Vector2.right * kecepatan * Time.deltaTime);
            if (transform.position.x >= batasKanan) 
            {
                bergerakKeKanan = false;
                Flip();
            }
        }
        else
        {
            transform.Translate(Vector2.left * kecepatan * Time.deltaTime);
            if (transform.position.x <= batasKiri) 
            {
                bergerakKeKanan = true;
                Flip();
            }
        }
    }

    void Flip()
    {
        // Membalik arah hadap objek (Sudut Object)
        Vector3 skala = transform.localScale;
        skala.x *= -1;
        transform.localScale = skala;
    }
}