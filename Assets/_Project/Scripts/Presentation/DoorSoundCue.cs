using UnityEngine;

public sealed class DoorSoundCue:MonoBehaviour
{
    public static void PlayMovement(Vector3 position, bool opening = true)
    {
        SoundscapeRuntime.Play(SoundCue.Door, position, .8f, opening ? 1f : .84f);
    }
}
