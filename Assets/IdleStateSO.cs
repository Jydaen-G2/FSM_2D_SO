using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Idle")] // Agar bisa dibuat dari menu klik kanan
public class IdleStateSO : StateSO
{
    public StateSO chaseState; // Referensi ke state Chase (diisi di Inspector)

    public override void Enter(EnemyController enemy)
    {
        Debug.Log("Memasuki state: Idle");
    }

    public override void Execute(EnemyController enemy)
    {
        // Setiap frame cek: apakah player sudah masuk jangkauan?
        if (enemy.DistanceToPlayer() < enemy.chaseRange)
        {
            enemy.ChangeState(chaseState); // Mulai kejar!
        }
    }

    public override void Exit(EnemyController enemy) { }
}