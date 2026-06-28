using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gerak : MonoBehaviour
{
    public float kecepatan = 5f;
    public float kekuatanlompat = 10f;

    private Rigidbody2D rb;

    public bool balik;
    public int pindah;

    public bool tanah;
    public LayerMask tanahLayer;
    public Transform deteksitanah;
    public float jangkauan = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        balik = false;
    }

    void Update()
    {
        // Cek apakah menyentuh tanah
        tanah = Physics2D.OverlapCircle(deteksitanah.position, jangkauan, tanahLayer);

        // Gerak kanan kiri
        float move = Input.GetAxisRaw("Horizontal");

        rb.velocity = new Vector2(move * kecepatan, rb.velocity.y);

        if (move > 0)
            pindah = 1;
        else if (move < 0)
            pindah = -1;
        else
            pindah = 0;

        // Lompat
        if (Input.GetKeyDown(KeyCode.Space) && tanah)
        {
            rb.velocity = new Vector2(rb.velocity.x, kekuatanlompat);
        }

        // Balik badan
        if (pindah > 0 && balik)
        {
            balikBadan();
        }
        else if (pindah < 0 && !balik)
        {
            balikBadan();
        }
    }

    void balikBadan()
    {
        balik = !balik;
        Vector3 karakter = transform.localScale;
        karakter.x *= -1;
        transform.localScale = karakter;
    }
}

