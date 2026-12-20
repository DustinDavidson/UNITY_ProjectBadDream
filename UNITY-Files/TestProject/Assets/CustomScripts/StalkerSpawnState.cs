using UnityEngine;

// The "waiting" state. The stalker is hidden far away while the player stays in
// the dark. Once enough dark time builds up, it rolls a chance to spawn behind
// the player and switches to StalkState.
public class StalkerSpawnState : IStalkerState
{
    public void EnterState(StalkerAI stalker)
    {
        stalker.darknessTimer = 0f;

        // Hide the model first, then park the stalker far from the map
        stalker.IsVisible(false);
        Vector3 hiddenPosition = new Vector3(0f, -500f, 0f);
        stalker.transform.position = hiddenPosition;
    }

    public void UpdateState(StalkerAI stalker)
    {
        // Still on cooldown from the last appearance: count down and do nothing else
        if(stalker.cooldownTimer > 0f)
        {
            stalker.cooldownTimer -= Time.deltaTime;
            return;
        }

        // Build up darkness time while no light is near the player,
        // and reset it as soon as they reach a light
        if (!stalker.NearbyLight())
        {
            stalker.darknessTimer += Time.deltaTime;
        }
        else
        {
            stalker.darknessTimer = 0f;
        }

        // The player has been in the dark long enough, so try to spawn
        if(stalker.darknessThreshold <= stalker.darknessTimer && stalker.cooldownTimer <= 0f)
        {
            // Random chance so the stalker doesn't appear at the same moment every time
            float roll = Random.Range(0f, 1f);
            if(roll <= stalker.spawnChance)
            {
                // Pick a spot behind the player, rotated a random amount
                // (up to 45 degrees either way) so it isn't perfectly predictable
                Vector3 behind = -stalker.player.transform.forward;
                behind.y = 0f;
                behind = Quaternion.Euler(0f, Random.Range(-45f, 45f), 0f) * behind;

                // Place it spawnRadius away at the player's height, then start stalking
                Vector3 spawnPoint = stalker.player.transform.position + behind.normalized * stalker.spawnRadius;
                spawnPoint.y = stalker.player.transform.position.y;
                stalker.transform.position = spawnPoint;
                stalker.SwitchState(new StalkState());
            }
            else
            {
                // Failed the roll: start the darkness timer over and try again later
                stalker.darknessTimer = 0f;
            }
        }
    }

    public void ExitState(StalkerAI stalker)
    {
        // Start the cooldown (it counts down the next time we're in this state)
        // and make the stalker visible again
        stalker.cooldownTimer = stalker.cooldownDuration;
        stalker.IsVisible(true);
        stalker.transform.position = new Vector3(0f, -500f, 0f); // Move back to hidden position after cooldown
    }
}