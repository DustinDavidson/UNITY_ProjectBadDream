using UnityEngine;

// The "hunting" state. The stalker walks toward the player. Shining the flashlight
// on it slows it down and builds up a timer. Once the timer fills, or the player
// reaches a light source, it despawns (back to StalkerSpawnState). If it gets
// close enough to the player, it attacks.
public class StalkState : IStalkerState
{
    private float originalSpeed;    // Normal walking speed
    private float seenSpeed;        // Slowed speed while lit by the flashlight

    public void EnterState(StalkerAI stalker)
    {
        // Cache speeds when the state starts so moveSpeed itself never changes
        originalSpeed = stalker.moveSpeed;
        seenSpeed = originalSpeed / 10f;
    }

    public void UpdateState(StalkerAI stalker)
    {
        // Flat direction from the stalker to the player (ignoring height)
        Vector3 directionToPlayer = stalker.player.transform.position - stalker.transform.position;
        directionToPlayer.y = 0f;
        directionToPlayer.Normalize();

        // Player reached a light source: the stalker retreats
        if (stalker.NearbyLight())
        {
            stalker.SwitchState(new StalkerSpawnState());
        }
        // Flashlight is on and pointed at the stalker
        else if (stalker.flashlight.isOn && stalker.flashlight.SeeStalker())
        {
            // Build up lit time, faster with a brighter flashlight
            stalker.seenTimer += Time.deltaTime * stalker.flashlight.BrightnessPercent();

            // Keep approaching, but much more slowly
            stalker.transform.position += seenSpeed * Time.deltaTime * directionToPlayer;
            stalker.transform.rotation = Quaternion.LookRotation(directionToPlayer);

            // Lit long enough: drive it off
            if(stalker.seenTimer >= stalker.seenThreshold)
            {
                stalker.SwitchState(new StalkerSpawnState());
            }
        }
        // Not being lit: approach at full speed and reset the lit timer
        else
        {
            stalker.transform.position += originalSpeed * Time.deltaTime * directionToPlayer;
            stalker.transform.rotation = Quaternion.LookRotation(directionToPlayer);
            stalker.seenTimer = 0f;
        }

        // Close enough to the player: attack
        if(Vector3.Distance(stalker.transform.position, stalker.player.transform.position) <= stalker.attackRange)
        {
            stalker.SwitchState(new StalkerAttackState());
        }
        
    }

    public void ExitState(StalkerAI stalker)
    {
        // Don't carry lit time over into the next time the stalker appears
        stalker.seenTimer = 0f;
    }
}