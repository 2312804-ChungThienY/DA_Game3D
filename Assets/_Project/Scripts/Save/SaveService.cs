using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Nơi duy nhất đọc/ghi file lưu, dùng chung cho mọi chương (mỗi scene chương có một bản).
// Object trong scene chỉ đọc WorldStateStore/InventoryService, không tự đọc file.
public class SaveService : MonoBehaviour
{
    public const string CampCheckpointId = "cp_trai";
    public const string KimQuyCheckpointId = "cp_kim_quy";

    [Header("State")]
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private InventoryService inventory;
    [SerializeField] private LanternController lantern;

    [Header("Chỉ chương 1 (để trống ở chương khác)")]
    [SerializeField] private SealTarget campSeal;
    [SerializeField] private GameObject lanternPickup;
    [SerializeField] private GameObject drumAPickup;
    [SerializeField] private GameObject drumBPickup;
    [SerializeField] private GameObject drumCPickup;
    [SerializeField] private LightPuzzleReceiver mirrorReceiver;

    [Header("Checkpoints")]
    [Tooltip("Điểm xuất hiện mặc định khi không tìm thấy mốc.")]
    [SerializeField] private Transform campSpawn;
    [SerializeField] private CheckpointAltar[] checkpoints;

    private readonly List<ICheckpoint> sceneCheckpoints = new List<ICheckpoint>();
    private PlayerMotor motor;
    private PlayerVitals vitals;
    private PlayerStamina stamina;
    private PlayerCameraController cameraController;
    private InputReader input;
    private LanternPickup lanternPickupComponent;
    private float loadedElapsed;
    private float elapsedStartTime;
    private bool ready;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "save_v1.json");
    private static string BackupPath => SavePath + ".bak";
    private static string TemporaryPath => SavePath + ".tmp";

#if UNITY_EDITOR
    private string editorTestSavePath;

    // Explicit test-only slot, confined to project C5 P4 fixtures.
    // Explicit fixtures select the same reader when the writer belongs to C5.
    // C1/C2 test writers retain their existing independent test behavior.
    public bool UseEditorTestSlot(string fileName)
    {
        if (ready || string.IsNullOrEmpty(fileName) || Path.GetFileName(fileName) != fileName ||
            !fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) return false;
        editorTestSavePath = Path.GetFullPath(Path.Combine(Application.dataPath,
            "../SourceAssets/TestSaves/C5_P4/", fileName));
        if (gameObject.scene.name == "06_TrucLinhMach") editorContinueTestPath = editorTestSavePath;
        return true;
    }

    private const string EditorC5ContextKey = "SonDoong.C5.NormalSaveContext";
    private static string EditorC5Path => Path.GetFullPath(Path.Combine(Application.dataPath,
        "../SourceAssets/EditorSaves/C5/C5_Editor.json"));
    public static bool EditorC5SlotSelected => !string.IsNullOrEmpty(editorContinueTestPath);

    // Normal Editor play is separate from both personal saves and test fixtures.
    public bool UseEditorC5Slot()
    {
        if (ready || gameObject.scene.name != "06_TrucLinhMach") return false;
        if (!EditorC5SlotSelected)
        {
            editorContinueTestPath = EditorC5Path;
            UnityEditor.SessionState.SetBool(EditorC5ContextKey, true);
        }
        editorTestSavePath = editorContinueTestPath;
        return true;
    }

    public static void LeaveEditorC5Slot()
    {
        editorContinueTestPath = null;
        UnityEditor.SessionState.SetBool(EditorC5ContextKey, false);
    }
#endif
    private string SlotPath
    {
        get
        {
#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(editorTestSavePath)) return editorTestSavePath;
#endif
            return SavePath;
        }
    }
    private string SlotBackupPath => SlotPath + ".bak";
    private string SlotTemporaryPath => SlotPath + ".tmp";
    private bool TryReadSlot(out SaveData data) => TryRead(SlotPath, out data) || TryRead(SlotBackupPath, out data);

    public bool IsReady => ready;

    public static bool IsKnownCheckpoint(string id) => WorldIds.IsKnownCheckpoint(id);

    public static bool HasValidSave() => TryReadSaved(out _);

#if UNITY_EDITOR
    private static string editorContinueTestPath;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEditorContinueTestSlot() => editorContinueTestPath =
        UnityEditor.SessionState.GetBool(EditorC5ContextKey, false) ? EditorC5Path : null;
    // Explicit Continue fixtures; a C5 writer activated after selection binds this same path.
    public static bool UseEditorContinueTestSlot(string fileName)
    {
        if (string.IsNullOrEmpty(fileName) || Path.GetFileName(fileName) != fileName ||
            !fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) return false;
        string candidate = Path.GetFullPath(Path.Combine(Application.dataPath,
            "../SourceAssets/TestSaves/C5_P4/", fileName));
        if (!(TryRead(candidate, out SaveData data) || TryRead(candidate + ".bak", out data)) ||
            data.chapterId != "c5" || data.sceneName != "06_TrucLinhMach") return false;
        editorContinueTestPath = candidate;
        return true;
    }
    public static void ClearEditorContinueTestSlot() => editorContinueTestPath = null;
#endif
    public static bool TryReadSaved(out SaveData data)
    {
#if UNITY_EDITOR
        if (!string.IsNullOrEmpty(editorContinueTestPath))
        {
            bool read = TryRead(editorContinueTestPath, out data) || TryRead(editorContinueTestPath + ".bak", out data);
            if (read && data.chapterId == "c5" && data.sceneName == "06_TrucLinhMach") return true;
            data = null;
            return false;
        }
#endif
        return TryRead(SavePath, out data) || TryRead(BackupPath, out data);
    }

    // Chơi mới: xóa ô lưu chính, bản sao lưu và file tạm.
    public static void DeleteSaveFiles()
    {
        string selectedPath = SavePath;
#if UNITY_EDITOR
        if (EditorC5SlotSelected) selectedPath = editorContinueTestPath;
#endif
        foreach (string path in new[] { selectedPath, selectedPath + ".bak", selectedPath + ".tmp" })
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Không xóa được {path}: {exception.Message}");
            }
        }
    }

    private void Awake()
    {
#if UNITY_EDITOR
        if (gameObject.scene.name == "06_TrucLinhMach" && string.IsNullOrEmpty(editorTestSavePath))
            UseEditorC5Slot();
#endif
        // Thu mọi mốc trong scene một lần (CheckpointAltar và CheckpointTrigger).
        if (checkpoints != null)
            foreach (CheckpointAltar altar in checkpoints)
                if (altar != null) sceneCheckpoints.Add(altar);
        foreach (MonoBehaviour behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            if (behaviour is ICheckpoint cp && behaviour.gameObject.scene == gameObject.scene && !sceneCheckpoints.Contains(cp))
                sceneCheckpoints.Add(cp);
    }

    private void Start()
    {
        // Các thành phần của An nằm cùng object với LanternController.
        if (lantern != null)
        {
            motor = lantern.GetComponent<PlayerMotor>();
            vitals = lantern.GetComponent<PlayerVitals>();
            stamina = lantern.GetComponent<PlayerStamina>();
            cameraController = lantern.GetComponent<PlayerCameraController>();
        }

        if (lanternPickup != null) lanternPickupComponent = lanternPickup.GetComponent<LanternPickup>();

        input = AppRoot.Instance != null ? AppRoot.Instance.Input : null;
        elapsedStartTime = Time.time;

        ready = worldState != null && inventory != null && lantern != null && lantern.isActiveAndEnabled &&
                motor != null && campSpawn != null && (lanternPickup == null || lanternPickupComponent != null);

        if (!ready)
        {
            Debug.LogError("SaveService: Thiếu tham chiếu trong Inspector hoặc An thiếu PlayerMotor.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        // F9 chỉ dùng để thử trong Editor và bản Development: nạp lại scene rồi áp bản lưu như hồi sinh.
        if (!ready || !Debug.isDebugBuild || input == null || !input.GameplayEnabled) return;

        if (input.DebugLoad.WasPressedThisFrame() && AppRoot.Instance != null && HasValidSave())
            AppRoot.Instance.Session.Respawn();
    }

    public bool SaveAtCamp() => SaveAt(CampCheckpointId);

    public bool SaveAt(string checkpointId)
    {
        if (!ready || (vitals != null && vitals.IsDead)) return false;

        SaveData data = Capture(checkpointId, gameObject.scene.name);
        if (!IsValid(data, out string reason))
        {
            Debug.LogError($"Trạng thái hiện tại không hợp lệ để lưu: {reason}", this);
            ShowToast("Chưa lưu được tiến trình");
            return false;
        }

        if (!WriteFile(data)) return false;

        // Tại mốc lưu hồi đầy máu, thể lực và năng lượng đèn.
        RestorePlayerResources();
        Debug.Log($"Đã lưu tại {checkpointId}: {SlotPath}", this);
        ShowToast("Đã lưu tiến trình");
        return true;
    }

    // Ảnh chụp trạng thái hiện tại; dùng để lưu và để mang sang chương sau.
    public SaveData Capture(string checkpointId, string sceneName)
    {
        // Trạng thái đèn và phong ấn nằm trên component; đồng bộ vào world state trước khi chụp.
        if (lantern.HasLantern) worldState.TryAdd(StateSet.Flags, WorldIds.FlagLantern);
        if (campSeal != null && campSeal.IsSolved) worldState.TryAdd(StateSet.Seals, WorldIds.SealGarden);

        return new SaveData
        {
            buildVersion = Application.version,
            timestampUtcTicks = DateTime.UtcNow.Ticks,
            chapterId = ChapterOf(sceneName),
            sceneName = sceneName,
            checkpointId = checkpointId,
            inventory = inventory.Export(),
            world = worldState.Export(),
            elapsedPlaySeconds = loadedElapsed + (Time.time - elapsedStartTime)
        };
    }

    // Gọi bởi GameSession sau khi scene vừa nạp xong (Continue, hồi sinh, F9).
    public void LoadGame()
    {
        if (!ready) return;

        if (!TryReadSlot(out SaveData data))
        {
            Debug.LogWarning("Không có bản lưu hợp lệ để tải.", this);
            return;
        }
        ApplySnapshot(data);
        Debug.Log($"Đã tải game tại {data.checkpointId}.", this);
    }

    // Áp toàn bộ ảnh chụp: world state (phát Changed một lần), túi, đèn, vật chương 1, vị trí mốc.
    public void ApplySnapshot(SaveData data)
    {
        if (!ready || data == null) return;

        worldState.Restore(data.world);
        inventory.Restore(data.inventory);
        // Ô đất vừa được đặt lại mức đã lưu: đồng bộ collider trước khi đặt An.
        Physics.SyncTransforms();

        bool hasLantern = worldState.Has(StateSet.Flags, WorldIds.FlagLantern);
        lantern.ApplySavedState(hasLantern);
        if (campSeal != null) campSeal.ApplySavedState(worldState.Has(StateSet.Seals, WorldIds.SealGarden));
        if (lanternPickupComponent != null) lanternPickupComponent.ApplySavedState(hasLantern);
        if (drumAPickup != null) drumAPickup.SetActive(!worldState.HasRelic(WorldStateStore.DrumA));
        if (drumBPickup != null) drumBPickup.SetActive(!worldState.HasRelic(WorldStateStore.DrumB));
        if (mirrorReceiver != null) mirrorReceiver.ApplySolvedState(worldState.HasSolvedPuzzle(WorldStateStore.MirrorPuzzleId));
        if (drumCPickup != null) drumCPickup.SetActive(!worldState.HasRelic(WorldStateStore.DrumC));

        Transform spawn = FindSpawn(data.checkpointId);
        motor.Teleport(spawn.position, spawn.rotation);
        if (cameraController != null) cameraController.SetAngles(spawn.eulerAngles.y, 0f);
        RestorePlayerResources();

        loadedElapsed = data.elapsedPlaySeconds;
        elapsedStartTime = Time.time;
    }

    private Transform FindSpawn(string checkpointId)
    {
        foreach (ICheckpoint checkpoint in sceneCheckpoints)
            if (checkpoint != null && checkpoint.CheckpointId == checkpointId && checkpoint.SpawnPoint != null)
                return checkpoint.SpawnPoint;

        return campSpawn;
    }

    private void RestorePlayerResources()
    {
        if (lantern.HasLantern) lantern.RefillEnergy();
        if (vitals != null) vitals.RestoreFull();
        if (stamina != null) stamina.RestoreFull();
    }

    private bool WriteFile(SaveData data)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SlotPath));

            using (FileStream stream = new FileStream(SlotTemporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)))
            {
                writer.Write(JsonUtility.ToJson(data, true));
                writer.Flush();
                stream.Flush(true);
            }

            if (!TryRead(SlotTemporaryPath, out _))
            {
                Debug.LogError("Bản lưu tạm không hợp lệ; giữ file cũ.", this);
                ShowToast("Chưa lưu được tiến trình");
                return false;
            }

            if (File.Exists(SlotPath))
            {
                // Giữ bản sao lưu hợp lệ nếu file chính đã hỏng.
                string backupForReplace = !TryRead(SlotPath, out _) && TryRead(SlotBackupPath, out _) ? null : SlotBackupPath;
                File.Replace(SlotTemporaryPath, SlotPath, backupForReplace);
            }
            else
            {
                File.Move(SlotTemporaryPath, SlotPath);
            }
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Không lưu được game: {exception.Message}", this);
            ShowToast("Chưa lưu được tiến trình");
            return false;
        }
    }

    private static string ChapterOf(string sceneName)
    {
        switch (sceneName)
        {
            case GameSession.SecondChapterScene: return "c2";
            case "06_TrucLinhMach": return "c5";
            case GameSession.ThirdChapterScene: return "c3";
            case GameSession.FourthChapterScene: return "c4";
            default: return "c1";
        }
    }

    private static void ShowToast(string message)
    {
        if (AppRoot.Instance != null && AppRoot.Instance.UI != null)
            AppRoot.Instance.UI.ShowToast(message);
    }

    private static bool TryRead(string path, out SaveData data)
    {
        data = null;

        try
        {
            if (!File.Exists(path)) return false;

            string json = File.ReadAllText(path);
            LegacySaveData header = JsonUtility.FromJson<LegacySaveData>(json);
            if (header == null) return false;

            SaveData candidate;
            if (header.schemaVersion == SaveData.CurrentSchema)
                candidate = Normalize(JsonUtility.FromJson<SaveData>(json));
            else if (header.schemaVersion == 0 && header.version >= 1 && header.version <= 5)
                candidate = MigrateLegacy(header);
            else
                return false; // Phiên bản cao hơn hoặc lạ: không đọc, giữ nguyên file.

            if (!IsValid(candidate, out _)) return false;

            data = candidate;
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Không đọc được bản lưu: {exception.Message}");
            return false;
        }
    }

    // Bản v4 đầu tiên (02/11) ghi phục dựng chương 1 là Flags "relic_restored"; chuyển sang Puzzles c1_relic_restored.
    private static SaveData Normalize(SaveData data)
    {
        if (data?.world?.sets == null) return data;
        StringSetDto flags = data.world.sets.Find(s => s != null && s.set == StateSet.Flags.ToString());
        if (flags != null && flags.ids != null && flags.ids.Remove(WorldIds.LegacyRelicRestoredFlag))
            AddTo(data.world, StateSet.Puzzles, WorldIds.RelicRestoredC1);
        if (string.IsNullOrEmpty(data.sceneName)) data.sceneName = WorldIds.SceneOfCheckpoint(data.checkpointId);
        return data;
    }

    // Save chương 1 cũ (version 1–5, chưa có schemaVersion) → schema 4 trong bộ nhớ.
    // Giữ nguyên file trên đĩa cho tới lần lưu tiếp theo thành công.
    private static SaveData MigrateLegacy(LegacySaveData old)
    {
        if (old == null) return null;
        if (old.version == 5 && (old.inventory == null || old.inventory.Count != InventoryService.SlotCount ||
                                 old.collectedPickups == null || old.collectedRelics == null ||
                                 old.solvedPuzzles == null || old.defeatedEnemies == null)) return null;

        string checkpointId = string.IsNullOrWhiteSpace(old.checkpointId) && old.version <= 2
            ? CampCheckpointId : old.checkpointId;
        SaveData data = new SaveData { checkpointId = checkpointId };
        if (old.hasLantern) AddTo(data.world, StateSet.Flags, WorldIds.FlagLantern);
        if (old.campSealSolved) AddTo(data.world, StateSet.Seals, WorldIds.SealGarden);
        if (old.collectedRelics != null)
            foreach (string id in old.collectedRelics) AddTo(data.world, StateSet.Fragments, id);
        if (old.version >= 2 && old.solvedPuzzles != null)
            foreach (string id in old.solvedPuzzles) AddTo(data.world, StateSet.Puzzles, id);
        if (old.version >= 3 && old.defeatedEnemies != null)
            foreach (string id in old.defeatedEnemies) AddTo(data.world, StateSet.Bosses, id);
        if (old.version >= 4 && old.relicRestored)
        {
            AddTo(data.world, StateSet.Puzzles, WorldIds.RelicRestoredC1);
            AddTo(data.world, StateSet.Abilities, WorldIds.MovementKit);
        }
        if (checkpointId == "cp_truoc_dan" || checkpointId == KimQuyCheckpointId ||
            data.world.Get(StateSet.Bosses).Contains(WorldIds.GuardianBoss))
            AddTo(data.world, StateSet.Doors, WorldIds.DoorKimQuy);

        if (old.version == 5)
        {
            for (int i = 0; i < old.inventory.Count; i++)
            {
                LegacyInventorySlot slot = old.inventory[i];
                if (slot == null) return null;
                if (string.IsNullOrEmpty(slot.itemId))
                {
                    if (slot.quantity != 0) return null;
                    continue;
                }
                int maxStack = slot.itemId == InventoryService.ThuocMau ? 5 :
                    slot.itemId == InventoryService.LaCam || slot.itemId == InventoryService.LinhChi ? 10 : 0;
                if (maxStack == 0 || slot.quantity < 1 || slot.quantity > maxStack) return null;
                data.inventory.Add(new InventorySlotDto { slot = i, itemId = slot.itemId, quantity = slot.quantity });
            }
            foreach (string pickupId in old.collectedPickups)
            {
                string migratedId = pickupId == "pickup_la_cam_001" ? "pickup_la_cam_01" :
                    pickupId == "pickup_linh_chi_001" ? "pickup_linh_chi_01" :
                    pickupId == "pickup_thuoc_mau_001" ? "pickup_thuoc_mau_01" : pickupId;
                AddTo(data.world, StateSet.Pickups, migratedId);
            }
        }
        return data;
    }

    private static void AddTo(WorldSnapshot world, StateSet set, string id)
    {
        string key = set.ToString();
        StringSetDto dto = world.sets.Find(s => s != null && s.set == key);
        if (dto == null)
        {
            dto = new StringSetDto { set = key };
            world.sets.Add(dto);
        }
        if (!dto.ids.Contains(id)) dto.ids.Add(id);
    }

    private static bool IsValid(SaveData data, out string reason)
    {
        reason = null;
        if (data == null || data.schemaVersion != SaveData.CurrentSchema) { reason = "schema"; return false; }
        if (!IsKnownCheckpoint(data.checkpointId)) { reason = "checkpoint"; return false; }
        if (WorldIds.SceneOfCheckpoint(data.checkpointId) != data.sceneName) { reason = "mốc không thuộc scene"; return false; }
        if (data.world == null || data.world.sets == null || data.inventory == null) { reason = "thiếu dữ liệu"; return false; }

        // Mọi ID phải thuộc danh mục, không trùng, không lặp tập.
        HashSet<string> seenSets = new HashSet<string>(StringComparer.Ordinal);
        foreach (StringSetDto dto in data.world.sets)
        {
            if (dto == null || dto.ids == null || !Enum.TryParse(dto.set, out StateSet set) || !seenSets.Add(dto.set))
            { reason = "tập world state"; return false; }

            HashSet<string> unique = new HashSet<string>(StringComparer.Ordinal);
            foreach (string id in dto.ids)
                if (!WorldIds.IsKnown(set, id) || !unique.Add(id)) { reason = $"ID {id}"; return false; }
        }

        if (data.world.ints != null)
        {
            HashSet<string> keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (IntEntryDto entry in data.world.ints)
                if (entry == null || !WorldIds.IsValidInt(entry.key, entry.value) || !keys.Add(entry.key))
                { reason = $"mức {entry?.key}"; return false; }
        }

        HashSet<int> usedSlots = new HashSet<int>();
        foreach (InventorySlotDto slot in data.inventory)
        {
            if (slot == null || string.IsNullOrEmpty(slot.itemId) || slot.quantity <= 0 ||
                slot.slot < 0 || slot.slot >= InventoryService.SlotCount || !usedSlots.Add(slot.slot))
            { reason = "ô túi"; return false; }
        }

        WorldSnapshot w = data.world;
        bool lanternOwned = w.Get(StateSet.Flags).Contains(WorldIds.FlagLantern);
        bool sealCleared = w.Get(StateSet.Seals).Contains(WorldIds.SealGarden);
        List<string> fragments = w.Get(StateSet.Fragments);
        List<string> puzzles = w.Get(StateSet.Puzzles);
        bool hasA = fragments.Contains(WorldStateStore.DrumA), hasB = fragments.Contains(WorldStateStore.DrumB), hasC = fragments.Contains(WorldStateStore.DrumC);
        bool drumSolved = puzzles.Contains(WorldStateStore.DrumPuzzleId);
        bool mirrorSolved = puzzles.Contains(WorldStateStore.MirrorPuzzleId);
        bool doorOpen = w.Get(StateSet.Doors).Contains(WorldIds.DoorKimQuy);
        bool guardianDown = w.Get(StateSet.Bosses).Contains(WorldIds.GuardianBoss);
        bool restored = puzzles.Contains(WorldIds.RelicRestoredC1);
        bool kit = w.Get(StateSet.Abilities).Contains(WorldIds.MovementKit);
        bool inChapter2 = data.sceneName == GameSession.SecondChapterScene;

        // Ràng buộc tiến trình chương 1: không thể có bước sau khi thiếu bước trước.
        if (sealCleared && !lanternOwned) { reason = "phong ấn cần đèn"; return false; }
        if ((hasA || hasB || hasC || drumSolved || mirrorSolved) && (!lanternOwned || !sealCleared))
        { reason = "tiến trình cần đèn và phong ấn"; return false; }
        if (hasB && !drumSolved) { reason = "mảnh B"; return false; }
        if (hasC && !mirrorSolved) { reason = "mảnh C"; return false; }
        if (doorOpen && (!(hasA && hasB && hasC) || !drumSolved || !mirrorSolved)) { reason = "cổng Đàn"; return false; }
        if (guardianDown && !doorOpen) { reason = "Hộ vệ"; return false; }
        if (restored && !guardianDown) { reason = "phục dựng"; return false; }
        if (kit && !restored) { reason = "Quà Kim Quy"; return false; }
        if (data.checkpointId == KimQuyCheckpointId && !guardianDown) { reason = "mốc Kim Quy"; return false; }
        // Chương 2 chỉ mở sau khi hoàn thành chương 1.
        if (inChapter2 && !restored) { reason = "chương 2 cần hoàn thành chương 1"; return false; }

        if (data.sceneName == "06_TrucLinhMach")
        {
            var integerKeys = new HashSet<string>(StringComparer.Ordinal);
            int bossPhase = 0;
            if (w.ints != null) foreach (IntEntryDto entry in w.ints)
            {
                if (entry == null || !WorldIds.IsValidIntValue(entry.key, entry.value) || !integerKeys.Add(entry.key))
                { reason = "C5 integer state"; return false; }
                if (entry.key == "c5_boss_phase") bossPhase = entry.value;
            }
            bool bossDefeated = w.Get(StateSet.Bosses).Contains("c5_boss_hac_suong");
            if ((bossPhase != 0 && !puzzles.Contains("c5_pz_trong_bon_vanh")) ||
                (bossDefeated && bossPhase != 4) ||
                (data.checkpointId == "c5_cp_boss" && bossPhase == 0) ||
                (data.checkpointId == "c5_cp_escape" && !bossDefeated))
            { reason = "C5 boss phase/checkpoint prerequisites"; return false; }
            bool ending1 = w.Get(StateSet.Flags).Contains("ending_1_seen");
            bool ending2 = w.Get(StateSet.Flags).Contains("ending_2_seen");
            if (((ending1 || ending2) && !bossDefeated) ||
                (ending2 && !w.Get(StateSet.Flags).Contains("hidden_memory_ring")))
            { reason = "C5 ending prerequisites"; return false; }
            if (w.Get(StateSet.Pickups).Contains("c5_ped_p1") &&
                !w.Get(StateSet.QuizAnswered).Contains("c5_qz_p1"))
            { reason = "C5 P1 reward requires its answered quiz"; return false; }
            bool placed = puzzles.Contains("c5_relics_placed");
            bool grand = puzzles.Contains("c5_dai_van_dap");
            bool rings = puzzles.Contains("c5_pz_trong_bon_vanh");
            bool origin = puzzles.Contains("c5_qz_coi_nguon");
            if (placed && !(puzzles.Contains(WorldIds.RelicRestoredC1) && puzzles.Contains("c2_relic_restored") &&
                puzzles.Contains("c3_relic_restored") && puzzles.Contains("c4_relic_restored")))
            { reason = "C5 altar requires all four restored relics"; return false; }
            if ((grand && !placed) || (rings && !grand) || (origin && !rings) ||
                (w.Get(StateSet.Flags).Contains("hidden_memory_ring") && !origin))
            { reason = "C5 P4 progression prerequisites"; return false; }
        }
        // Chương 3 chỉ mở sau khi hoàn thành chương 2; các bước sau cần bước trước.
        if (data.sceneName == GameSession.ThirdChapterScene && (!restored || !puzzles.Contains("c2_linhthan_done")))
        { reason = "chương 3 cần hoàn thành chương 2"; return false; }
        bool c3Door = w.Get(StateSet.Doors).Contains(WorldIds.DoorArenaC3);
        bool c3Boss = w.Get(StateSet.Bosses).Contains(WorldIds.BossRetDa);
        bool c3Restored = puzzles.Contains(WorldIds.RelicRestoredC3);
        if (c3Door && (!fragments.Contains("c3_frag_1") || !fragments.Contains("c3_frag_2") || !fragments.Contains("c3_frag_3") ||
                       !w.Get(StateSet.BossTools).Contains(WorldIds.ToolAnNuiLon))) { reason = "cổng Điện Sơn Tinh"; return false; }
        if (c3Boss && !c3Door) { reason = "Rết Đá"; return false; }
        if (c3Restored && !c3Boss) { reason = "phục dựng Vành Núi"; return false; }
        if (puzzles.Contains(WorldIds.LinhThanDoneC3) && !c3Restored) { reason = "lời Sơn Tinh"; return false; }

        // Chương 4 chỉ mở sau khi hoàn thành chương 3.
        if (data.sceneName == GameSession.FourthChapterScene && (!restored || !puzzles.Contains(WorldIds.LinhThanDoneC3)))
        { reason = "chương 4 cần hoàn thành chương 3"; return false; }
        if (puzzles.Contains(WorldIds.PuzzleCuaVan) && (!puzzles.Contains(WorldIds.LeverA) || !puzzles.Contains(WorldIds.LeverB))) { reason = "cửa van"; return false; }
        if (puzzles.Contains(WorldIds.PuzzleDenNgap) && !w.Get(StateSet.Pickups).Contains(WorldIds.KeyDenNgap)) { reason = "chìa Đền Ngập"; return false; }
        bool c4Door = w.Get(StateSet.Doors).Contains(WorldIds.DoorArenaC4);
        bool c4Boss = w.Get(StateSet.Bosses).Contains(WorldIds.BossThuongLuong);
        bool c4Restored = puzzles.Contains(WorldIds.RelicRestoredC4);
        if (c4Door && (!fragments.Contains("c4_frag_1") || !fragments.Contains("c4_frag_2") || !fragments.Contains("c4_frag_3") ||
                       !w.Get(StateSet.BossTools).Contains(WorldIds.ToolNgocTrieu))) { reason = "cổng Vực Thuồng Luồng"; return false; }
        if (c4Boss && !c4Door) { reason = "Thuồng Luồng"; return false; }
        if (c4Restored && !c4Boss) { reason = "phục dựng Vành Sóng"; return false; }
        if (puzzles.Contains(WorldIds.LinhThanDoneC4) && !c4Restored) { reason = "lời Thủy Tinh"; return false; }

        // Điểm đúng lần đầu phải là câu đã trả lời.
        List<string> answered = w.Get(StateSet.QuizAnswered);
        foreach (string id in w.Get(StateSet.QuizFirstTry))
            if (!answered.Contains(id)) { reason = $"câu {id} chưa trả lời"; return false; }

        return true;
    }
}
