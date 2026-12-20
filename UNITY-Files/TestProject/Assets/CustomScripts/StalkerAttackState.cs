using UnityEngine;


public class StalkerAttackState : IStalkerState
{
    public void EnterState(StalkerAI stalker)
    {
        // Attack the player immediately upon entering this state
        stalker.player.TakeDamage(stalker.player.maxHealth);
    }


    public void UpdateState(StalkerAI stalker)
    {
        
    }

    public void ExitState(StalkerAI stalker)
    {
        stalker.transform.position = new Vector3(0f, -500f, 0f); // Move back to hidden position
        stalker.SwitchState(new StalkerSpawnState());
    }



}