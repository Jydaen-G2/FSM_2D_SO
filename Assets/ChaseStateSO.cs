using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Chase")]
public class ChaseStateSO : StateSO
{
    public StateSO idleState;   // Kalau player kabur
    public StateSO attackState; // Kalau player terlalu dekat

    public override void Enter(EnemyController enemy)
    {
        Debug.Log("Memasuki state: Chase");
    }

    public override void Execute(EnemyController enemy)
    {
        // Gerakkan enemy mendekati player setiap frame
        enemy.transform.position = Vector2.MoveTowards(
            enemy.transform.position,
            enemy.player.position,
            enemy.speed * Time.deltaTime // Kalikan deltaTime agar framerate-independent
        );

        float distance = enemy.DistanceToPlayer();

        if (distance < enemy.attackRange)
            enemy.ChangeState(attackState);      // Sudah dekat → serang
        else if (distance > enemy.chaseRange)
            enemy.ChangeState(idleState);        // Keburu jauh → balik idle
    }

    public override void Exit(EnemyController enemy) { }
}