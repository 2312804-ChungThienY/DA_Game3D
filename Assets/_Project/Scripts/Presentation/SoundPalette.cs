using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(menuName="Son Doong/Sound Palette")]
public sealed class SoundPalette:ScriptableObject
{
    [System.Serializable]
    public struct CueEntry
    {
        public SoundCue cue;
        public AudioClip[] clips;
        [Range(0f, 1f)] public float gain;
    }

    public AudioMixerGroup music,sfx,ui;
    public AudioClip menuMusic,explorationMusic,battleMusic,ambience;
    public AudioClip click,hover,pickup,success,hit,stone,door,drum,ghost;
    public AudioClip wind,bell,bird;
    public AudioClip endingMusic;
    public CueEntry[] journeyCues;

    public AudioClip Resolve(SoundCue cue, int variant, out float gain)
    {
        if (journeyCues != null)
        {
            foreach (var entry in journeyCues)
            {
                if (entry.cue != cue || entry.clips == null || entry.clips.Length == 0) continue;
                gain = entry.gain;
                return entry.clips[variant % entry.clips.Length];
            }
        }
        gain = cue == SoundCue.Hover ? .16f : .45f;
        return cue switch
        {
            SoundCue.Click => click, SoundCue.Hover => hover, SoundCue.Pickup => pickup,
            SoundCue.Success => success, SoundCue.Hit => hit, SoundCue.Stone => stone,
            SoundCue.Door => door, SoundCue.Drum => drum, SoundCue.Ghost => ghost,
            SoundCue.Wind => wind, SoundCue.Bell => bell, SoundCue.Bird => bird, _ => null
        };
    }
}
