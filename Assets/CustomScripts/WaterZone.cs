using UnityEngine;

// Put this on a water object with a trigger collider
// (Box Collider, "Is Trigger" ticked, sized to cover the water).
// While the Player is inside, their move speed is multiplied by speedMultiplier
// and their jump height by jumpHeightMultiplier.
public class WaterZone : MonoBehaviour
{
    [SerializeField, Range(0.05f, 1f)] float speedMultiplier = 0.5f; // 0.5 = half speed
    [SerializeField, Range(0f, 1f)] float jumpHeightMultiplier = 0.15f; // 0.15 = jumps 15% as high, 0 = no jumping

    PlayerMovement _player;
    int _overlaps; // the player may have more than one collider

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement == null) return;

        _overlaps++;
        if (_overlaps == 1)
        {
            _player = movement;
            _player.AddSpeedModifier(this, speedMultiplier);
            _player.AddJumpModifier(this, jumpHeightMultiplier);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player") || _player == null) return;

        _overlaps--;
        if (_overlaps <= 0)
            ReleasePlayer();
    }

    // If the water is turned off or destroyed with the player inside, give speed back.
    private void OnDisable()
    {
        ReleasePlayer();
    }

    private void ReleasePlayer()
    {
        if (_player != null)
        {
            _player.RemoveSpeedModifier(this);
            _player.RemoveJumpModifier(this);
        }

        _player = null;
        _overlaps = 0;
    }
}
