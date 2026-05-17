using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public StateSO currentState;    // State yang sedang aktif
    public Transform player;        // Referensi ke posisi player
    public float speed = 2f;        // Kecepatan mengejar
    public float chaseRange = 3f;   // Jarak mulai ngejar
    public float attackRange = 1f;  // Jarak mulai menyerang

    void Start()
    {
        // Masuk ke state awal saat game dimulai
        if (currentState != null)
            currentState.Enter(this);
    }

    void Update()
    {
        if (currentState != null)
        {
            Debug.Log("State: " + currentState.name);
            currentState.Execute(this); // Jalankan logika state aktif setiap frame
        }
    }

    // Fungsi untuk berpindah state — selalu lewat sini agar Exit & Enter terpanggil
    public void ChangeState(StateSO newState)
    {
        if (currentState != null)
            currentState.Exit(this);   // Beritahu state lama bahwa ia selesai

        currentState = newState;

        if (currentState != null)
            currentState.Enter(this);  // Beritahu state baru bahwa ia mulai
    }

    // Helper: hitung jarak ke player
    public float DistanceToPlayer()
    {
        if (player == null) return Mathf.Infinity;
        return Vector2.Distance(transform.position, player.position);
    }
}