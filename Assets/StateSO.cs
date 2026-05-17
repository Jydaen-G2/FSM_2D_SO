using UnityEngine;

// Abstract class = blueprint, tidak bisa di-instantiate langsung
public abstract class StateSO : ScriptableObject
{
    public abstract void Enter(EnemyController enemy);   // Dipanggil saat masuk state
    public abstract void Execute(EnemyController enemy); // Dipanggil setiap frame
    public abstract void Exit(EnemyController enemy);    // Dipanggil saat keluar state
}