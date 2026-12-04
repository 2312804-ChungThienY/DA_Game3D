using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

internal static class JourneyAudioSetup
{
    private const string AudioRoot = "Assets/_Project/Audio/Journey/";
    private const string InterfaceRoot = "Assets/_Project/Audio/Vendor/A32 - UI Audio/Audio/";
    private const string ImpactRoot = "Assets/_Project/Audio/Vendor/A33 - Impact Sounds/Audio/";

    [MenuItem("Tools/Son Doong/Audio/Apply Journey Palettes")]
    public static void Palettes()
    {
        var c1 = Palette("C1SoundPalette");
        var c2 = Palette("C2SoundPalette");
        foreach (string path in Directory.GetFiles(AudioRoot))
        {
            string extension = Path.GetExtension(path);
            if (extension is not (".mp3" or ".wav" or ".ogg")) continue;
            var importer = (AudioImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
            if (importer == null) throw new InvalidOperationException("Missing importer: " + path);
            bool music = Path.GetFileNameWithoutExtension(path) is "DarkShrineLoop" or "Rising_Moon";
            bool ambient = Path.GetFileNameWithoutExtension(path) is "Campfire" or "Cave_Drips";
            importer.forceToMono = !music;
            var settings = importer.defaultSampleSettings;
            settings.loadType = music ? AudioClipLoadType.Streaming :
                ambient ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = music ? .75f : .70f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        Configure(c1, false);
        Configure(c2, true);
        AssetDatabase.SaveAssets();
    }

    private static void Configure(SoundPalette palette, bool second)
    {
        palette.menuMusic = New("DarkShrineLoop.ogg");
        palette.endingMusic = New("Rising_Moon.mp3");
        palette.door = New("Gate_Stone.mp3");
        palette.journeyCues = new[]
        {
            Cue(SoundCue.Slash, .49f, New("Blade_Slash.wav")),
            Cue(SoundCue.Lunge, .50f, New("Blade_Lunge.wav")),
            Cue(SoundCue.Roll, .33f, Impact("impactSoft_medium_001"), Impact("impactSoft_medium_004")),
            Cue(SoundCue.Jump, .27f, Impact("impactSoft_medium_000"), Impact("impactSoft_medium_002")),
            Cue(SoundCue.Hurt, .34f, Impact("impactPunch_medium_001"), Impact("impactPunch_medium_003")),
            Cue(SoundCue.Heal, .41f, New("Herbal_Heal.wav")),
            Cue(SoundCue.Craft, .26f, Ui("switch23")),
            Cue(SoundCue.Checkpoint, .49f, New("Checkpoint_Chime.wav")),
            Cue(SoundCue.Lantern, .34f, Ui("switch21")),
            Cue(SoundCue.Focus, .32f, New("Lotus_Focus.wav")),
            Cue(SoundCue.FocusEmpty, .37f, New("Lotus_Empty.wav")),
            Cue(SoundCue.PuzzleWrong, .39f, New("Ritual_Wrong.wav")),
            Cue(SoundCue.QuizCorrect, .43f, New("Ritual_Right.wav")),
            Cue(SoundCue.PanelOpen, .22f, Ui("rollover4")),
            Cue(SoundCue.PanelClose, .19f, Ui("rollover6")),
            Cue(SoundCue.Restored, .60f, New(second ? "Restore_ChimLac.wav" : "Restore_KimQuy.wav")),
            Cue(SoundCue.Ability, .51f, New("Ability_Awaken.wav")),
            Cue(SoundCue.Victory, .51f, New("Victory.wav")),
            Cue(SoundCue.Death, .47f, New("Defeat.wav")),
            Cue(SoundCue.Wingbeat, .54f, New("ChimLac_Wingbeat.mp3")),
            Cue(SoundCue.Gust, .65f, New("Wind_Gust.wav")),
            Cue(SoundCue.Dive, .52f, New("Blade_Lunge.wav")),
            Cue(SoundCue.Slam, .59f, Impact("impactMining_002"), Impact("impactMining_004")),
            Cue(SoundCue.Throw, .43f, New("Shadow_Swipe.wav")),
            Cue(SoundCue.ProjectileImpact, .43f, Impact("impactMining_001"), Impact("impactMining_003")),
            Cue(SoundCue.Stunned, .40f, Impact("impactTin_medium_003"))
        };
        EditorUtility.SetDirty(palette);
    }

    [MenuItem("Tools/Son Doong/Audio/Apply Journey Emitters to Current Chapter")]
    public static void Emitters()
    {
        var scene = SceneManager.GetActiveScene();
        bool second = scene.name == GameSession.SecondChapterScene;
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.isDirty ||
            PrefabStageUtility.GetCurrentPrefabStage() != null ||
            (!second && scene.name != "02_HangLinhMach"))
            throw new InvalidOperationException("Open the saved scene for C1 or C2 in Edit Mode.");

        var palette = Palette(second ? "C2SoundPalette" : "C1SoundPalette");
        var campfire = New("Campfire.mp3");
        var water = New("Cave_Drips.mp3");
        var checkpoints = Find<CheckpointAltar>(scene);
        Transform sound = scene.GetRootGameObjects().FirstOrDefault(go => go.name == "Audio_Journey_3D")?.transform;
        if (!sound) sound = new GameObject("Audio_Journey_3D").transform;

        foreach (var camp in checkpoints)
        {
            var fireVisual = second ? camp.transform.Find("VIS_C2_Checkpoint_BurningFire") : null;
            if (second && !fireVisual) continue;
            if (!second && camp.CheckpointId != SaveService.CampCheckpointId) continue;
            Vector3 center = fireVisual ? fireVisual.position : camp.transform.position;
            Loop(sound, "Fire_" + camp.CheckpointId, center + Vector3.up * .35f, campfire, palette.sfx, .23f, 10f);
        }

        if (second)
        {
            var atmosphere = Find<Chapter02Atmosphere>(scene).Single();
            var anchors = new SerializedObject(atmosphere).FindProperty("zoneAnchors");
            if (anchors.arraySize != 5) throw new InvalidOperationException("C2 audio zones need the five existing anchors.");
            // Keep the drops near the covered lower zones and leave the open nest to the wind.
            for (int i = 0; i < 2; i++)
                Loop(sound, "Drips_P" + (i + 1), anchors.GetArrayElementAtIndex(i).vector3Value + Vector3.up * 2f,
                    water, palette.sfx, .22f, 13f);
        }
        else
        {
            foreach (string id in new[] { "cp_dien_trong", "cp_truoc_dan", "cp_kim_quy" })
            {
                var anchor = checkpoints.Single(checkpoint => checkpoint.CheckpointId == id);
                Loop(sound, "Drips_" + id, anchor.transform.position + Vector3.up * 2.7f + Vector3.right * 3f,
                    water, palette.sfx, .21f, 12f);
            }
        }

        var sources = Find<AudioSource>(scene);
        foreach (var source in sources)
        {
            if (source.outputAudioMixerGroup) continue;
            source.outputAudioMixerGroup = palette.sfx;
            PrefabUtility.RecordPrefabInstancePropertyModifications(source);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Chapter save failed.");
        Debug.Log($"Audio {scene.name}: {sound.childCount} spatial emitters, {sources.Length} active routed sources.");
    }

    private static void Loop(Transform parent, string name, Vector3 position, AudioClip clip,
        AudioMixerGroup mix, float volume, float range)
    {
        var emitter = parent.Find(name);
        if (!emitter)
        {
            emitter = new GameObject(name, typeof(AudioSource)).transform;
            emitter.SetParent(parent, false);
        }
        emitter.position = position;
        var source = emitter.GetComponent<AudioSource>();
        source.clip = clip;
        source.outputAudioMixerGroup = mix;
        source.loop = source.playOnAwake = true;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 1.4f;
        source.maxDistance = range;
        source.volume = volume;
        source.priority = 180;
    }

    private static T[] Find<T>(Scene scene) where T : Component =>
        scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>()).ToArray();

    private static SoundPalette Palette(string name) =>
        AssetDatabase.LoadAssetAtPath<SoundPalette>($"Assets/_Project/Data/Audio/Resources/{name}.asset");

    private static SoundPalette.CueEntry Cue(SoundCue cue, float gain, params AudioClip[] clips) =>
        new SoundPalette.CueEntry { cue = cue, clips = clips, gain = gain };

    private static AudioClip New(string file) => Clip(AudioRoot + file);
    private static AudioClip Ui(string file) => Clip(InterfaceRoot + file + ".ogg");
    private static AudioClip Impact(string file) => Clip(ImpactRoot + file + ".ogg");

    private static AudioClip Clip(string path)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (!clip || clip.length <= 0) throw new InvalidOperationException("Missing or empty clip: " + path);
        return clip;
    }
}
