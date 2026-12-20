using UnityEngine;


public class StalkState : IStalkerState
{
    public void EnterState(StalkerAI stalker)
    {
        
    }

    public void UpdateState(StalkerAI stalker)
    {
        // Create method in flashlight class that has rays checking for the stalker tag, and returns a bool
        if (stalker.NearbyLight())
        {
            stalker.SwitchState(new StalkerSpawnState());
        }
        else if (stalker.flashlight.isOn && stalker.flashlight.SeeStalker())
        {
            stalker.transform.position -= stalker.moveSpeed * Time.deltaTime * stalker.player.transform.forward;
        }
        if(stalker.transform.position == stalker.player.transform.position)
        {
            stalker.SwitchState(new StalkerAttackState());
        }
    }

    public void ExitState(StalkerAI stalker)
    {
        
    }
}