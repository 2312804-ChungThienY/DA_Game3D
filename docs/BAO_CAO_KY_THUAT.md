# Báo cáo kỹ thuật: Sơn Đoòng, Cõi Mộng Kỳ Thần

**Ngày lập:** 15/12/2026 · **Phạm vi:** toàn bộ dự án Unity tại thời điểm lập báo cáo · **Nhánh:** `main` (37 commit, từ 30/10/2026)

Báo cáo này mô tả kiến trúc, các hệ thống, dữ liệu, nội dung, công cụ và mức kiểm chứng của game. Số liệu được đếm trực tiếp từ repository. Thông tin về các lần kiểm thử lấy từ nhật ký [PROJECT_STATUS](PROJECT_STATUS.md) và các báo cáo trong [reports/](reports/). Chi tiết API theo từng lượt sửa nằm ở [CURRENT_ARCHITECTURE](CURRENT_ARCHITECTURE.md). Báo cáo này là bản tổng hợp, không thay thế tài liệu đó.

---

## Mục lục

1. [Tổng quan sản phẩm](#1-tổng-quan-sản-phẩm)
2. [Nền tảng công nghệ](#2-nền-tảng-công-nghệ)
3. [Cấu trúc dự án và quy mô mã nguồn](#3-cấu-trúc-dự-án-và-quy-mô-mã-nguồn)
4. [Kiến trúc runtime](#4-kiến-trúc-runtime)
5. [Các hệ thống gameplay](#5-các-hệ-thống-gameplay)
6. [Trạng thái thế giới, ID và lưu game](#6-trạng-thái-thế-giới-id-và-lưu-game)
7. [AI kẻ thù và trùm](#7-ai-kẻ-thù-và-trùm)
8. [Nội dung các chương](#8-nội-dung-các-chương)
9. [Đồ họa, âm thanh và giao diện](#9-đồ-họa-âm-thanh-và-giao-diện)
10. [Công cụ Editor và quy trình sản xuất](#10-công-cụ-editor-và-quy-trình-sản-xuất)
11. [Kiểm thử và build](#11-kiểm-thử-và-build)
12. [Hạn chế đã biết và rủi ro kỹ thuật](#12-hạn-chế-đã-biết-và-rủi-ro-kỹ-thuật)
13. [Lộ trình kỹ thuật cho C3–C5](#13-lộ-trình-kỹ-thuật-cho-c3c5)
14. [Phụ lục](#14-phụ-lục)

---

## 1. Tổng quan sản phẩm

| Hạng mục | Nội dung |
| --- | --- |
| Tên | Sơn Đoòng: Cõi Mộng Kỳ Thần (*Echoes of the Ancient Realm*) |
| Thể loại | Phiêu lưu hành động 3D góc nhìn thứ ba, khám phá, giải đố môi trường, chiến đấu nhẹ, lớp tri thức lịch sử/truyền thuyết/tự nhiên |
| Nền tảng | Windows x64, chơi đơn offline, bàn phím và chuột, tiếng Việt, một mức khó |
| Nhân vật | An, nhà khảo cổ trẻ, dùng Lồng Đèn Sen và dao đồng |
| Phạm vi thiết kế | 5 chương, tổng 65–95 phút |
| Phong cách | Mid Poly Stylized Việt Nam: texture 1K mặc định, 2K cho nhân vật và công trình chính, URP Lit, LOD cho vật thể lớn |

**Tiến độ theo chương:**

| Chương | Năng lực / cơ chế chính | Trùm | Trạng thái |
| --- | --- | --- | --- |
| C1 Kim Quy, Hang Linh Mạch | Lồng Đèn Sen, trống đồng, gương phản xạ, dao | Hộ Vệ Đá | Đã dựng, chơi được từ đầu đến cuối |
| C2 Chim Lạc, Giếng Trời | Cột gió, lộn né, chuông, quái ném | Chim Lạc | Đã dựng, chơi được từ đầu đến cuối |
| C3 Sơn Tinh, Thành Đá | Ấn Núi (khối đất 3 mức), bẫy Đá Lăn | Rết Đá | Mới có đặc tả |
| C4 Thủy Tinh, Sông Ngầm | Ngọc Nước (3 mực nước), Triều Ngầm | Thuồng Luồng | Mới có đặc tả |
| C5 Trục Linh Mạch | Ghép 4 năng lực, Đại Vấn Đáp, 2 kết | Hắc Sương Vương | Mới có đặc tả |

**Vòng chơi của mỗi chương:** khám phá → nhận năng lực mới → vượt thử thách môi trường → đọc bia đá → trả lời Bệ Vấn Đáp để nhận mảnh cổ vật (3 mảnh) → nhận công cụ trùm → hạ trùm → phục dựng vành Trống Đồng → trả lời Linh Thần 3 câu → sang chương sau.

---

## 2. Nền tảng công nghệ

| Thành phần | Phiên bản | Vai trò |
| --- | --- | --- |
| Unity Editor | **6000.4.8f1** (revision `f8b72d3d7343`) | Engine |
| Universal Render Pipeline | 17.4.0 | Render; quality `PC` và `Mobile`, UI ánh xạ Thấp/Vừa |
| Cinemachine | 3.1.7 | Camera góc 3 và góc 1, chống xuyên vách |
| Input System | 1.19.0 | Một asset `PlayerControls.inputactions`, hai map Gameplay/UI |
| AI Navigation | 2.0.12 | NavMesh cho quái thường |
| ProBuilder | 6.0.9 | Greybox, dốc |
| Animation Rigging | 1.4.1 | Gắn dao/đèn lên rig |
| Test Framework | 1.6.0 | Probe Editor/Play Mode |
| Unity MCP (`com.coplaydev.unity-mcp`) | gói trong `Packages/` | Điều khiển Editor từ AI agent |
| TextMesh Pro + Noto Sans | — | Chữ tiếng Việt đủ dấu, có fallback |

**Thiết lập dự án:** serialize Force Text, metadata hiển thị, GUID đi cùng asset. Git có `.gitignore` bỏ `Library/Temp/Obj/Builds/UserSettings`. Git LFS đã cài nhưng chưa có `.gitattributes`.

Spec gốc ghi Unity 6.3 LTS. Dự án cố ý giữ 6000.4.8f1 và không tự đổi phiên bản.

---

## 3. Cấu trúc dự án và quy mô mã nguồn

```
Assets/_Project/
├── Scripts/        120 tệp C#, 10.942 dòng (runtime)
├── Editor/         48 tệp C#, 11.059 dòng (công cụ dựng cảnh, kiểm tra)
├── Tests/          20 tệp C#, 3.781 dòng (probe Editor/Play Mode)
├── Data/           38 ScriptableObject (Items, Knowledge, Enemies, Chapters…)
├── Prefabs/        40 prefab (Player, Enemies, Interactables, Shared, Environment, UI)
├── Scenes/         12 scene (4 trong build)
├── Art/            mesh/material/texture theo chương + Vendor/Imported
├── Animations/     clip, controller, override
├── Audio/          C1, C2, Journey, Mixers, Vendor
├── Input/          PlayerControls.inputactions
└── UI/             sprite, font, icon
SourceAssets/       nguồn model gốc, bản sao lưu theo lượt, công cụ Python
spec/               đặc tả thiết kế (tầm nhìn, kế hoạch 55 phần, 5 chương)
docs/               tài liệu dự án, worklog, báo cáo kiểm thử, ảnh
```

**Mã runtime theo module:**

| Module | Tệp | Dòng | Lớp chính |
| --- | --- | --- | --- |
| Player | 13 | 1.827 | `PlayerMotor`, `PlayerActionState`, `PlayerCameraController`, `CombatController`, `DodgeController`, `LanternController`, `LanternFocusScanner`, `LockOnController`, `PlayerVitals`, `PlayerStamina`, `PlayerAnimator`, `PlayerMeleeVisual`, `PotionUser` |
| UI | 16 | 1.158 | `AppRootUI`, `HudBars`, `InventoryPanel`, `JournalPanel`, `QuizPanel`, `StoryCardPanel`, `MainMenuController`, `CraftingPanel`, `ChapterAreaBanner` |
| DevTools | 3 | 1.060 | `PlaytestBot` (C1, C2) |
| Presentation | 18 | 1.007 | `EnemyPresentation`, `SoundscapeRuntime`, `SoundPalette`, `DoubleLeafGate`, `LotusLanternVisual`, `ChimLacPresentation`, `ChimLacArenaHUD`, `Chapter02Atmosphere`, `CaveCameraCollisionGuard` |
| AI | 7 | 997 | `EnemyBrain`, `StoneGuardian`, `BossBase`, `EnemyHealth`, `EnemyLanternReceiver`, `EnemyProjectile`, `EnemyDefinition` |
| Puzzles | 14 | 977 | `DrumPuzzleController`, `MirrorBeamEmitter`, `MirrorRotator`, `LightPuzzleReceiver`, `SequencePuzzle`, `SequenceInputNode`, `RelicAltar`, `SealTarget`, `PuzzleCluePickup` |
| Core | 10 | 838 | `AppRoot`, `GameSession`, `InputReader`, `SettingsService`, `WorldStateStore`, `StateSet`, `WorldIds`, `StateRequirement`, `BootLoader`, `KillZone` |
| Interaction | 13 | 749 | `InteractionScanner`, `IInteractable`, `IInteractRange`, `ILanternTarget`, `RequirementDoor`, `ChapterExit`, `AbilityPickup`, `ItemPickup`, `RelicPickup`, `LanternRevealSurface` |
| Save | 4 | 618 | `SaveService`, `SaveData`, `CheckpointAltar`, `CheckpointTrigger` |
| Chapters/C2 | 4 | 607 | `BossChimLac`, `ChimLacFocusReceiver`, `ThrowerBrain`, `WindColumn` |
| Knowledge | 8 | 419 | `LoreStele`, `QuizPedestal`, `QuizSequence`, `RewardService`, `LoreDefinition`, `QuizDefinition`, `ChapterMemoryNotes` |
| Combat | 5 | 303 | `IDamageable`, `DamageInfo`, `DamageZone`, `ArenaGate` |
| Inventory | 2 | 225 | `InventoryService`, `ItemDefinition` |
| Quests | 2 | 123 | `QuestTracker` (C1), `ChapterQuestTracker` (C2) |
| Audio | 1 | 34 | `RoutedAudio` (assembly `SonDoong.Audio`) |

**Quy ước mã:**
- Mã gameplay dùng **global namespace**. Đây là quyết định có chủ ý, không di chuyển hàng loạt.
- Lớp, method và property đặt tên PascalCase. Không đổi tên serialized field.
- Tiền tố asset: `PF_` cho prefab, `ID_` cho item, `ED_` cho enemy, `QZ_` cho quiz, `LR_` cho lore, `SC_` cho story card.

---

## 4. Kiến trúc runtime

### 4.1 Hai tầng dịch vụ

```mermaid
flowchart TB
  subgraph Persistent["AppRoot (DontDestroyOnLoad, tạo trước scene đầu)"]
    Settings[SettingsService]
    Input[InputReader]
    Session[GameSession: state machine phiên]
    Sound[SoundscapeRuntime]
    UIRoot[PF_AppRootUI: EventSystem + panel chung]
  end
  subgraph Scene["Scene chương (02_HangLinhMach / 03_GiengTroiChimLac)"]
    GS[GameSession object của scene]
    World[WorldStateStore]
    Inv[InventoryService]
    Save[SaveService]
    Reward[RewardService]
    Actors[An, quái, câu đố, cửa, bệ…]
  end
  Session -- LoadChapter / Continue / Respawn --> Scene
  GS --- World & Inv & Save & Reward
  Actors -- đọc/ghi qua API --> World
  Actors -- giao dịch --> Inv
  Input --> Actors
```

- **AppRoot** tự khởi tạo trước scene đầu và tồn tại qua các lần chuyển scene. Nó giữ phần dùng chung: cài đặt, input, máy trạng thái phiên, âm thanh và UI chung.
- **GameSession của scene** giữ state của chương: thế giới, túi đồ, lưu game và phần thưởng. Khi chuyển chương, state đi qua snapshot trong `GameSession.LoadChapter`, không đi qua một singleton dữ liệu toàn cục.

### 4.2 Máy trạng thái phiên

`GameSession.SessionState`: `Boot → MainMenu → Loading → Playing ⇄ Paused / InMenu → Dead / ChapterComplete`.

- `PushUiPause/PopUiPause` quản lý chủ sở hữu panel. Esc đóng đúng lớp panel đang mở.
- `NewGame`, `Continue`, `Respawn`, `LoadChapter` và `ReturnToMainMenu` điều khiển việc tải scene. Continue và Respawn tải lại scene rồi áp snapshot.
- Khi mất focus cửa sổ, input gameplay bị khóa. Con trỏ chỉ khóa khi đang ở trạng thái Playing.

### 4.3 Nguyên tắc thiết kế

1. **Một motor cho mỗi actor.** Chỉ `PlayerMotor` được dịch chuyển An. Quái thường đi bằng NavMeshAgent, Hộ Vệ dùng transform motor riêng. Root motion tắt, và lớp presentation không được ghi vị trí.
2. **Một đường input.** Mọi lệnh đi qua `InputReader` (map Gameplay/UI). Các component Starter Assets cũ còn trong dự án nhưng đã bị gỡ khỏi prefab An.
3. **Tách dữ liệu thiết kế, state runtime và DTO lưu.** ScriptableObject chỉ giữ dữ liệu thiết kế. State chạy đi qua `WorldStateStore` và `InventoryService`. `SaveData` là DTO thuần.
4. **Giao dịch nguyên tử.** Thưởng, chế đồ, phục dựng và mở cửa đều chuẩn bị trên bản nháp rồi mới commit. Sự kiện chỉ phát sau khi commit, và không trao thưởng lại khi replay hay restore.
5. **Tách gameplay root và visual.** Model trang trí nằm dưới `VIS_*`. Gameplay root giữ collider, script, ID và ref, nên thay hình không làm vỡ logic.
6. **Restore an toàn khi lặp lại.** Object trong scene nghe `World.Changed` và tự áp trạng thái. `RestoreVersion` tăng mỗi lần thay snapshot để hủy coroutine hoặc input đang chờ.

---

## 5. Các hệ thống gameplay

### 5.1 Điều khiển nhân vật

| Thông số | Giá trị (serialized) |
| --- | --- |
| Capsule | cao 1,8 m, bán kính 0,3 m, tâm Y 0,9 m, step 0,3 m, slope 45° |
| Đi / chạy nhanh | Prefab `PF_An_Prototype`: 3,5 / 5,5 m/s. Scene C1 ghi đè thành **5 / 7,5 m/s**; C2 dùng giá trị của prefab (xem mục 12) |
| Nhảy / trọng lực | 1,2 m / −20 m/s² |
| Gia tốc / giảm tốc | 30 / 45 m/s², xoay tối đa 0,06 s |
| Bộ đệm nhảy / coyote | 0,15 s / 0,12 s |
| Lộn né | 25 thể lực, 0,45 s, bất tử 0,10–0,30 s; chỉ có sau khi nhận `movement_kit` cuối C1 |
| Né đúng lúc | 0,15 s đầu khoảng bất tử: làm chậm 0,3 s, hồi 15 năng lượng đèn |

- `PlayerMotor` có các API `Teleport`, `RequestLift` (cột gió), `AddExternalVelocity`, `BeginDash/CancelDash` và `SetLow`.
- Kiểm tra mặt đất dùng SphereCast có xét normal. Bước dịch chuyển lớn được chia nhỏ để không xuyên vật.
- `Teleport` hủy đòn đánh và lộn, rồi báo warp cho Cinemachine để camera không kéo xuyên vách.
- `PlayerActionState` phân quyền theo các trạng thái: sống, pause, focus, hit reaction 0,18 s, đánh và lộn. Phím E và Q bị chặn khi đang có hành động xung đột.

### 5.2 Camera

- Cinemachine 3 Third Person Follow, pitch −35°..65°, tránh vật cản bán kính 0,2 m. Mask gồm Default và Environment.
- **Con lăn chuột** (cập nhật 26–27/11):
  - Camera góc 3 có ba mức khoảng cách: 2,72 m, 4 m (mặc định) và 6,2 m.
  - Lăn tiếp ở mức gần nhất thì chuyển sang góc 1 ở tầm mắt 1,82 m. Khi đó mesh da của An chỉ còn đổ bóng.
- Chỉ `PlayerCameraController` được ghi pivot, và ghi trong LateUpdate. `LockOnController` cung cấp điểm ngắm, tầm 15 m. Khóa mục tiêu tự bỏ khi mục tiêu bị che quá 1 giây.

### 5.3 Input

| Phím | Hành động | Phím | Hành động |
| --- | --- | --- | --- |
| WASD / chuột | Di chuyển / nhìn | F / chuột phải | Bật đèn / Focus |
| Space / Shift | Nhảy / chạy nhanh | E / Q | Tương tác / dùng thuốc |
| Ctrl / chuột trái | Lộn / đánh | Chuột giữa | Khóa mục tiêu |
| I / J | Túi / Nhật ký | Con lăn | Zoom, chuyển góc 1–3 |
| Esc | Tạm dừng / quay lại | F9 | Tải nhanh (chỉ Editor/Development) |

Khi đổi map hoặc lấy lại focus, `InputReader.Revision` xóa bộ đệm lệnh. Nút đang giữ phải được nhả ra trước. Trong hai frame chuyển tiếp, delta chuột bị chặn để tránh camera giật.

### 5.4 Tương tác

- `InteractionScanner` bắn tia từ tâm camera, xa 15 m (giá trị serialized). Nó lấy collider đầu tiên và tìm `IInteractable` trên object cha.
- Tầm tương tác đo từ `InteractionOrigin` của An, mặc định 3 m, có kiểm LOS. Object có thể đặt tầm riêng qua `IInteractRange`.
- Chỉ một prompt hiển thị tại một thời điểm, và prompt chỉ ghi lại khi nội dung đổi.
- Mask scanner 2313 gồm Default, Environment, Interactable và PuzzleBeam.

### 5.5 Lồng Đèn Sen

| Chức năng | Thông số |
| --- | --- |
| Reveal (bật đèn) | 5 m, có LOS, không tốn năng lượng; hiện `LanternRevealSurface` |
| Focus quái | 10 m; ngang 90°, dọc ±45° theo hướng camera; 1 s → **yếu ×1,5** trong 4 s |
| Focus câu đố / phong ấn | 8 m; giữ 1 s, mất chiếu quá 0,25 s thì reset |
| Choáng | Hắc Ảnh 4 s, Hộ Vệ 2 s, miễn choáng lặp 3 s; phải nhả rồi chiếu lại mới gây choáng lần mới |
| Năng lượng | 100; tiêu 12/s; nghỉ 1 s thì hồi 20/s |

- Interface `ILanternTarget` gồm `AimPoint`, `CanReceiveFocus` và `ReceiveFocus(float)`.
- Logic đèn độc lập với Light, VFX và chất lượng đồ họa. Khi pause, tiến độ Focus không tăng.
- Bấm chuột trái sẽ ngắt Focus cho đến khi nhả chuột phải, và không có tia sáng khi đánh.

### 5.6 Chiến đấu

- Dao: 20 sát thương, 10 thể lực, chu kỳ 0,65 s, cửa sổ active 0,15–0,30 s, tầm khoảng 1,8 m. Có hai nhát chém và một nhát đâm sau lộn (×1,25).
- Vùng trúng dùng `OverlapCapsule`, kiểm LOS chống chém xuyên tường. Mỗi lần vung, một actor chỉ bị trúng một lần dù có nhiều collider.
- `DamageInfo` mang team, attackId và hướng. `IDamageable` nhận sát thương qua `TryTakeDamage`.
- Báo đòn của quái đã **bỏ vùng đỏ trên mặt đất** theo yêu cầu thiết kế. Nhịp báo đòn vẫn giữ, thể hiện bằng VFX kỹ năng.
- Choáng hiển thị ba ngôi sao (`EnemyStunIndicator`) và tư thế cúi đầu. Thân quái không đổi màu khi bị làm yếu.

### 5.7 Túi đồ, thuốc và chế tạo

- `InventoryService` có 12 ô. Nguyên liệu stack tối đa 10, thuốc 5. Dao, đèn, mảnh cổ vật và cổ vật không chiếm ô.
- Các API chính: `TryAdd`, `TryRemove`, `CanAdd`, `CanCraft` và `TryCraft`. Hàm `TryCraft` chạy trên bản sao túi rồi mới commit.
  - Ô vừa trống do tiêu nguyên liệu dùng được ngay cho thành phẩm.
  - Nếu thất bại, túi giữ nguyên.
- Công thức: 1 Lá cẩm + 1 Linh chi → 1 **Túi sơ cứu** (`item_thuoc_mau`), hồi 35 máu.
- Phím Q dùng thuốc, cooldown 2 giây. Không dùng được khi đầy máu, đã chết hoặc hết thuốc.
- Chế đồ ngay trong túi (phím I) và **không tự lưu**. Tương tác E ở lửa trại chỉ để lưu game.
- Mỗi chương rải 3 Lá cẩm và 3 Linh chi.

### 5.8 Giải đố

| Câu đố | Lớp | Luật |
| --- | --- | --- |
| Trống đồng C1 `pz_trong_01` | `DrumPuzzleController`, `DrumInteractable` | Thứ tự A→C→B (Mặt Trời → Sóng Nước → Cánh Chim), debounce 0,2 s; gõ sai có phản hồi và reset lượt |
| Gương C1 `pz_guong_01` | `MirrorBeamEmitter`, `MirrorRotator`, `LightPuzzleReceiver` | 2 gương × 4 nấc. Tia raycast bị chặn bởi tường và mặt lưng gương, tối đa 3 lần phản xạ và 40 m. Giữ tia vào ngọc 1 s |
| Phong ấn | `SealTarget` | Focus đèn 1 s |
| Chuông C2 | `SequencePuzzle` + `SequenceInputNode` | Thứ tự 2–3–1; gợi ý tăng dần khi sai lần đầu và các lần sau |
| Phục dựng | `RelicAltar` | Chụp snapshot → phục dựng → `SaveAt`. Nếu lưu thất bại thì rollback và không mở kết chương |

`SequencePuzzle` là lớp dùng chung, được thiết kế để tái dùng cho trống bốn vành ở C5.

### 5.9 Tri thức và nhiệm vụ

- `LoreStele` (bia đá) gắn nhãn `ContentTag`: **LichSu / TruyenThuyet / TuNhien**.
- `QuizPedestal` hỏi câu lấy từ bia và trao mảnh cổ vật qua `RewardService`. `QuizSequence` là chuỗi câu hỏi của Linh Thần.
- Điểm Tri Thức được tính từ tập `QuizFirstTry`, nên giữ đúng qua save và restart. Cờ trả lời sai lưu trong `Flags` dạng `quiz_wrong_<quizId>`, không dùng biến static.
- Dữ liệu C2 có `Chapter02KnowledgeBuildGate`: build sẽ bị chặn nếu dữ liệu C2 chưa được xác minh.
- `QuestTracker` (C1) và `ChapterQuestTracker` (C2) suy mục tiêu từ world state, không dùng bộ đếm sự kiện. Vì vậy replay không làm sai tiến độ.

---

## 6. Trạng thái thế giới, ID và lưu game

### 6.1 WorldStateStore

Khi chạy, store là `Dictionary<StateSet, HashSet<string>>` gồm 12 tập:

`Fragments, Puzzles, Pickups, Seals, Doors, Bosses, BossTools, Abilities, Lore, QuizAnswered, QuizFirstTry, Flags`

- Các API: `Has`, `TryAdd`, `TryAddBatch`, `PublishChange`, `Export` và `Restore`. Hai hàm `Export/Restore` thay toàn bộ các tập rồi phát `Changed`.
- `WorldIds` là catalog tĩnh. Nó chứa ID của C1, C2 và bốn năng lực chung: `movement_kit`, `ability_wind`, `ability_earth`, `ability_water`.

**ID tiêu biểu:**

| Loại | ID |
| --- | --- |
| Mảnh C1 | `relic_drum_a/b/c` (giữ tên lịch sử, chỉ đổi khi có migration) |
| Câu đố C1 | `pz_trong_01`, `pz_guong_01` |
| Checkpoint C1 | `cp_trai`, `cp_dien_trong`, `cp_truoc_dan`, `cp_kim_quy` |
| Checkpoint C2 | `c2_cp_start`, `c2_cp_mid`, `c2_cp_arena` |
| Trùm / phục dựng | `guardian_01`, `c1_relic_restored`, `c2_relic_restored`, `c2_linhthan_done` |

### 6.2 Định dạng lưu

**Native schema 4** (`SaveData.cs`) gồm các trường: `schemaVersion`, `buildVersion`, `timestampUtcTicks`, `chapterId`, `sceneName`, `checkpointId`, `inventory`, `world { sets, ints }` và `elapsedPlaySeconds`.

- Tệp lưu: `Application.persistentDataPath/save_v1.json`, kèm `.bak` và `.tmp`. Số trong tên tệp không phải số schema.
- Save cũ **legacy version 1–5** được migration trong bộ nhớ sang schema 4. Ví dụ: pickup `_001` được đổi thành `_01`.

### 6.3 Quy trình ghi an toàn

```mermaid
sequenceDiagram
  participant G as Gameplay (checkpoint/altar/door)
  participant S as SaveService
  participant FS as Ổ đĩa
  G->>S: SaveAt(checkpointId)
  S->>S: Capture snapshot (world + inventory + header)
  S->>FS: Ghi save_v1.json.tmp, flush
  S->>FS: Đọc lại .tmp, validate
  S->>FS: Replace save_v1.json, giữ .bak
  S-->>G: true / false
  Note over G: false → Restore snapshot trước đó,<br/>không phát sự kiện hoàn thành
```

- Chỉ một writer, chạy trên main thread. Ghi lỗi thì bản cũ được giữ nguyên.
- Khi tải: thay toàn bộ state, reset các trạng thái tạm và đặt An ở spawn của checkpoint. Gọi `Physics.SyncTransforms` trước khi teleport, hồi đầy máu, thể lực và năng lượng đèn, cuối cùng mới bật input và AI.
- Khi chết: quay về snapshot của checkpoint gần nhất, mất các vật phẩm nhặt sau lần lưu đó.

---

## 7. AI kẻ thù và trùm

| Actor | Lớp | Trạng thái FSM | Di chuyển | Thông số chính |
| --- | --- | --- | --- | --- |
| Hắc Ảnh | `EnemyBrain` | Idle, Patrol, Chase, Attack, Search, Return, Dead, Stunned | NavMeshAgent | 60 máu, LOS, leash, respawn hữu hạn |
| Hắc Ảnh Ném (C2) | `ThrowerBrain` | Idle, Aim, Cooldown, Melee, Dead, Stunned | Đứng gờ, không NavMesh | Tầm 14 m, báo trước 0,6 s, hồi 2,5 s, đạn 7 m/s, 12 sát thương; cận chiến 2 m/10 sát thương |
| Hộ Vệ Đá (trùm C1) | `StoneGuardian` | Dormant, Chase, Sweep, Slam, Dead, Stunned | Transform motor + CapsuleCast chặn Environment | 180 máu, quét/nện, choáng 2 s |
| Chim Lạc (trùm C2) | `BossChimLac : BossBase` | Waiting, Perched, Gust, DiveTelegraph, Dive, Landed, Stunned, FlyToPerch, Dead | Script | 200 máu; đậu cột → quạt gió → lao; Focus khi An lơ lửng trên cột gió 1,5 s thì rơi choáng 4 s (trần 60 sát thương); ≤ 100 máu đổi nhịp |

**`BossBase` dùng chung cho các trùm:**
- `FilterDamage` chặn sát thương khi trùm đang chờ, đã chết hoặc đang bay.
- `BeginStunWindow(duration, cap)` mở cửa sổ choáng có trần sát thương.
- `ResetBoss` kèm hook `OnReset`.
- Trạng thái `DefeatSavePending` và hàm `TrySaveDefeat()` cho phép lưu lại nếu lần lưu sau khi thắng bị lỗi.

`ArenaGate` khóa đấu trường khi An bước vào và mở lại khi trùm chết hoặc khi An chết và reset.

**Presentation tách khỏi logic.** `EnemyPresentation` và `ThrowerPresentation` chỉ đọc FSM và máu để phát animation; chúng không sở hữu sát thương hay chuyển động.
- Hắc Ảnh dùng model Ghost (Quaternius A08, CC0).
- Hộ Vệ dùng Golem (Kevin Iglesias) với 6 clip do dự án tự tạo, Animator generic, root motion tắt.

---

## 8. Nội dung các chương

### 8.1 Chương 1: Hang Linh Mạch (`02_HangLinhMach`)

| Khu | Tâm X/Z | Kích thước | Nội dung |
| --- | --- | --- | --- |
| Trại Giếng Trời | 0 / 0 | 36 × 36 m | Spawn, lửa lưu `cp_trai`, nhận đèn, giấy hướng dẫn, phong ấn Z = 20 |
| Vườn Rêu | 18 / 70 | 48 × 48 m | Mảnh A, Hắc Ảnh đầu tiên |
| Điện Trống | −14 / 145 | 40 × 38 m | Câu đố trống, mảnh B, `cp_dien_trong` |
| Hành Lang Quang | 25 / 215 | 48 × 42 m | Câu đố gương, mảnh C |
| Đàn Kim Quy | 0 / 290 | 46 × 44 m | Cổng cần 3 mảnh + 2 câu đố, Hộ Vệ Đá, phục dựng, `cp_kim_quy` |

- Trục chính dài khoảng 330 m. Bốn đường nối uốn cong, nền rộng 10,5 m.
- Môi trường đang dùng nằm ở `World_Geometry/ENV_C1_ExpandedWorld`. Các nhóm art cũ vẫn giữ nhưng để inactive.
- NavMesh được bake bằng Physics Colliders. Lá và cỏ không có collider riêng.

### 8.2 Chương 2: Giếng Trời Chim Lạc (`03_GiengTroiChimLac`)

| Phòng | Nội dung |
| --- | --- |
| P1 Đáy Giếng Gió | Nhận Lông Chim Lạc (`ability_wind`), cột gió đầu tiên, mảnh 1, `c2_cp_start` |
| P2 Vách Gió | Hai cột gió lên bệ +9 và +13 m, mảnh 2 |
| P3 Nhà Sàn Đá Treo | Ba chuông 2–3–1, cột gió cuối mở sau khi giải, mảnh 3, `c2_cp_mid` |
| P4 Cầu Mây Gãy | Cầu 3 m có hai khe 1,5 m, 2 Hắc Ảnh + 2 Hắc Ảnh Ném, Lông Gió Lớn, `c2_cp_arena` |
| P5 Đỉnh Tổ Chim | Đấu trường tròn 18 m, ba cột đậu, cột gió giữa, Chim Lạc, phục dựng, Vấn Đáp, cổng ra |

- `WindColumn` nâng An qua `RequestLift`, giữ An lơ lửng ở `hoverTopY`, rồi An nhảy sang bệ.
- Bản đồ được dựng theo bộ concept người dùng duyệt ngày 08/11.
- Màn kết dùng `ChapterExit`. Vì C3 chưa có, game lưu tại checkpoint C2 rồi hiện màn kết; game không đăng ký một scene C3 giả.

### 8.3 Chương 3–5 (đặc tả)

Đặc tả kỹ thuật đầy đủ nằm ở [spec/chapters/](../spec/chapters/): bố cục theo tọa độ, collider/layer, script mới, FSM của trùm, ID lưu và ca nghiệm thu. Hai cơ chế mới được duyệt ngày 15/12/2026 là **Hành Lang Đá Lăn** (C3) và **Triều Ngầm** (C4); xem mục 13.

---

## 9. Đồ họa, âm thanh và giao diện

### 9.1 Đồ họa

- URP Lit, sương URP Exp2 kết hợp bank particle thưa. Không dùng volumetric fog của HDRP.
- **Trống đồng câu đố:** model ndnguyen3d, CC BY 4.0, texture 2K.
  - Vật liệu `DongSon_EngravedBronze` gồm BaseMap 2K, normal BC5 và BC7 chứa metallic + smoothness.
  - Ký hiệu gameplay nằm trên bảng riêng, không che hoa văn.
- **Nhân vật An:** Quaternius Universal Base Characters + Modular Outfits (CC0). Rig Humanoid, dao gắn vào `hand_r`.
- **Tượng kết chương:** Kim Quy và Chim Lạc Thần, dựng theo bản vẽ đã duyệt ngày 26/11.
- **Cột gió C2:** hiệu ứng tự làm của project (`PF_C2_JadeWind`), trắng ngọc xoắn nhẹ, thay bản Vefects từ 15/12/2026.
- `PlayerGraphicsShutdown` giải phóng GPU Resident Drawer khi thoát bản build, tránh rò rỉ buffer.
- Root scene C2 dùng `DisallowGPUDrivenRendering` để tránh lỗi BatchDrawCommand khi chuyển scene.

**Kho asset:** các gói nhập nằm ở `Assets/_Project/Art/Vendor/Imported/`. Ngày 26/11, dự án đã dọn 6.671 tệp không dùng (khoảng 1,7 GB). Mọi GUID còn lại đều phân giải đúng. Giấy phép theo từng gói ghi ở [CHAPTER01_ASSET_CREDITS](CHAPTER01_ASSET_CREDITS.txt) và [CHAPTER02_ASSET_CREDITS](CHAPTER02_ASSET_CREDITS.md).

### 9.2 Âm thanh

- `MainAudioMixer` (trong Resources) có ba nhóm Master/Music/SFX, điều khiển bằng exposed dB. Giá trị lưu trong PlayerPrefs `settings.*`.
- `SoundscapeRuntime` và `SoundPalette` cung cấp các cue theo chương: 35 cue ở C1 và 38 ở C2.
  - Nhạc chuyển từ khám phá sang giao chiến khi AI vào trận.
  - Tối đa 12 nguồn 3D tái sử dụng.
- Bước chân và tiếp đất được kích bằng Animation Event.
- Âm thanh riêng C2 được tổng hợp bằng `SourceAssets/Tools/c2_audio.py`, không dùng mẫu thu ngoài.

### 9.3 Giao diện

- Phong cách đã duyệt: **ngọc xanh, viền đồng, chữ ngà**.
- Các panel: HUD (máu, thể lực, mục tiêu, thuốc), túi đồ 12 ô kèm nút chế, Nhật ký, bảng câu hỏi, thẻ truyện, cài đặt và menu chính (Tiếp tục / Chơi mới / Cài đặt / Thoát).
- Chữ dùng TextMesh Pro với Noto Sans (SIL OFL), đủ dấu tiếng Việt và có fallback.
- Toàn bộ UI dùng một EventSystem. Con lăn chuột trong UI có binding riêng, tách khỏi zoom camera.

---

## 10. Công cụ Editor và quy trình sản xuất

### 10.1 Công cụ dựng cảnh (48 script Editor)

- Các tool chính:
  - Dựng cảnh: `Chapter01ExpandedLayout`, `Chapter01RevisionSetup`, `Chapter02ApprovedWorld`, `Chapter02ArtSetup`.
  - Asset: `DongSonDrumSetup`, `EndingStatueArt`, `AnAnimationBuilder`.
  - Dựng nền: `SharedPrefabBuilder`, `ChapterBuilder`.
- Quy ước an toàn của tool:
  - Tool **từ chối chạy** khi scene đang dirty, đang ở Play Mode, hoặc world đã được dựng (không dựng chồng).
  - Tool chỉ xử lý request tường minh (apply / validate / inspect / test).
  - Trước khi sửa, tool sao lưu scene và `.meta` vào `SourceAssets/SceneBackups/`.

### 10.2 Quy trình có AI agent

- **Unity MCP:**
  - Trước khi gửi lệnh: chọn đúng instance và đọc `editor/state`.
  - Sau khi sửa script: chờ compile xong rồi đọc Console.
  - Sau khi sửa scene: kiểm hierarchy, component và dirty state, và chỉ lưu đúng scene được giao.
- **Blender MCP:** dùng để khảo sát scene và object trước. Chỉ export/import khi đã xác định object, đơn vị và cách giữ bản nguồn.
- Mỗi thay đổi đáng kể được ghi vào [PROJECT_STATUS](PROJECT_STATUS.md), kèm ngày, tệp, bằng chứng và phần còn lại.

### 10.3 Quản lý asset

- Asset luôn đi cùng `.meta` và GUID. Di chuyển hay đổi tên đều làm qua `AssetDatabase`.
- Không sửa file nguồn nhập. Dùng prefab variant, material hoặc mesh dẫn xuất trong `_Project`.
- Model gốc giữ ở `SourceAssets/Models/`, kèm thông tin giấy phép.

---

## 11. Kiểm thử và build

### 11.1 Cách kiểm thử

Dự án dùng **probe** (20 tệp, 3.781 dòng trong `Assets/_Project/Tests`). Probe là script chạy trong Editor hoặc Play Mode, gọi API thật và Input System giả lập, rồi xuất báo cáo JSON vào `docs/reports/`. Mỗi probe ứng với một lượt thay đổi, ví dụ:

| Probe | Phạm vi | Kết quả ghi nhận |
| --- | --- | --- |
| `Chapter01CompletionProbe` / ExpandedC1 | Đi hết C1: 4 đường nối, chế/lưu, 2 câu đố có tia phản xạ thật, 3 mảnh, cổng, Continue, chết/hồi sinh | 569 checks, 0 lỗi |
| `CharacterPolishSmokeProbe` | Motor, nhảy, chạy, camera | 76 checks |
| CharacterAim / MeleeVisual / FocusCombat | Hướng đánh, chuột dọc, combo dao, tách Focus và đánh | 91 / 106 + 23 pose / 116 checks |
| `Chapter02TraversalProbe` | Cột gió P1–P3, 40 góc camera | 20 Editor / 150 Play |
| `Chapter02BridgeProbe` | Cầu, quái ném, cửa, restore save | 25 Editor / 117 Play |
| `Chapter02ArenaProbe` | Trận Chim Lạc, death/Continue, lưu lại khi lỗi | 8 Editor / 87 Play |
| `Chapter02EndingProbe` | Phục dựng, Vấn Đáp, kết chương, rollback khi lưu lỗi | 7 Editor / 71 Play |
| `CampEnvironmentSmokeProbe` | Trại: camera, chế, lưu, Continue | 53 checks |

Ngoài ra còn bot `PlaytestBot` cho C1 và C2. Bot C1 cần sửa lại cho flow chế đồ mới trước khi chạy lại.

### 11.2 Build

- Danh sách scene build: `00_Boot → 01_MainMenu → 02_HangLinhMach → 03_GiengTroiChimLac`. Windows Build Profile nằm ở `Assets/Settings/Build Profiles/Windows.asset`.
- Bản build gần nhất được ghi nhận (26/11/2026): Windows x64 thành công, 0 lỗi, 485 cảnh báo, chủ yếu là cảnh báo shader ConvGeneric và API cũ.
  - Kích thước khoảng 333 MB.
  - Đã chạy được menu và tải cả C1 lẫn C2.
  - Thư mục `Builds/` bị Git bỏ qua. Khi lập báo cáo này, các bản build cũ không còn trong workspace.

### 11.3 Mức bằng chứng

Báo cáo phân biệt các mức: **thiết kế → có file trên đĩa → cấu hình Editor → Play Mode → Windows build → chơi tay → benchmark**. Hiện C1 và C2 đã đạt tới mức Play Mode có probe và Windows build khởi chạy được. Các mức chưa đạt:

- Chơi tay liền mạch C1 → C2 bởi người chơi mới, đo thời lượng thật.
- Benchmark FPS: chưa có máy tham chiếu, chưa có số median/P95. Mục tiêu 60 FPS ở 1080p chưa được chứng minh.
- Nghe cân âm trên loa và tai nghe, chạy trên máy thứ hai.

---

## 12. Hạn chế đã biết và rủi ro kỹ thuật

| # | Vấn đề | Ảnh hưởng | Hướng xử lý |
| --- | --- | --- | --- |
| 1 | `NewGame()` xóa save trước khi scene mới tải thành công | Mất save nếu khởi tạo lỗi | Chỉ thay ô lưu sau khi khởi tạo an toàn |
| 2 | Validation save chưa đủ: inventory chưa đối chiếu catalog/maxStack; `world.ints`, `elapsed` và header chưa được kiểm hết | Save hỏng có thể được nhận một phần | Thêm validator trước khi chấp nhận snapshot |
| 3 | `WorldStateStore` chưa export/restore int-state, dù DTO đã có `ints` | Chặn C3 (mức ô đất) và C4 (mực nước) | Thêm `GetInt/SetInt` + export/restore |
| 4 | Chưa có `WorldIdCatalog` dạng SO, ID vẫn là catalog tĩnh | Khó kiểm trùng/thiếu ID khi thêm chương | Catalog + validator khi build |
| 5 | World/Inventory theo scene, chưa nằm ở AppRoot | Chuyển chương phụ thuộc snapshot | Giữ nguyên trừ khi có yêu cầu |
| 6 | Mảnh C1 còn `relic_drum_*` thay cho chuẩn `fragment_*` | Không thống nhất tên | Chỉ đổi kèm migration |
| 7 | Animator `AC_An` có state `Fly` trỏ tới GUID không tồn tại | Có thể lỗi animation | Xác nhận trong Unity rồi gỡ |
| 8 | Một số asset (A21–A24, bia Chùa Hiến) chưa đủ hồ sơ tác giả/giấy phép | Rủi ro khi phát hành | Bổ sung hồ sơ trước khi công bố |
| 9 | 485 cảnh báo build | Nhiễu khi theo dõi lỗi | Lọc theo nguồn, sửa API cũ |
| 10 | Chưa có Git LFS cho tệp nhị phân lớn | Repo phình to | Quyết định chính sách LFS |
| 11 | Chim Lạc dùng combat proxy, các model trùm C3/C4 chưa có | Thiếu art cuối | Xem hồ sơ thiết kế C3/C4 |
| 12 | Tốc độ An khác nhau giữa hai chương: C1 ghi đè 5/7,5 m/s, C2 dùng prefab 3,5/5,5 m/s | Cảm giác điều khiển đổi khi sang C2; thông số thời gian của bẫy C3/C4 phụ thuộc giá trị được chọn | Chốt một bộ giá trị, đặt vào prefab và bỏ ghi đè |

---

## 13. Lộ trình kỹ thuật cho C3–C5

**Điều kiện tiên quyết (dùng chung cho C3–C5):**
1. Thêm int-state vào `WorldStateStore`: `GetInt/SetInt` và export/restore `world.ints` theo schema 4. Có thể cần nâng schema kèm migration.
2. Đăng ký ID và checkpoint C3–C5 trong `WorldIds` (hoặc catalog mới), thêm scene vào build và nối `ChapterExit` C2 → C3.
3. Tách `SegmentChain` sang `Scripts/AI/` để Rết Đá và Thuồng Luồng dùng chung.

**C3: Sơn Tinh** (spec: [C3_Son_Tinh.md](../spec/chapters/C3_Son_Tinh.md))
- `EarthTile : IInteractable, IInteractRange`: 3 mức 0/1/2 m.
  - Di chuyển khối bằng Rigidbody kinematic `MovePosition`.
  - Không cho nâng khi có người hoặc quái đứng trong vùng khối.
  - `NavMeshObstacle` carve; mức được lưu bằng intKey `tile:<id>`.
- `EarthShapePuzzle`: dáng núi 2-0-1-2 kết hợp `LanternRevealSurface`.
- `RollingBoulderTrap` (bẫy Hành Lang Đá Lăn, duyệt 15/12): pool 2 tảng, nhịp 4,5 s, báo trước 1 s, 7 m/s. Ô làn ở mức 2 làm đá vỡ. Đá gây 20 sát thương cho An (kèm đẩy lùi) và 40 cho quái; bẫy không lưu state.
- `BossRetDa : BossBase` có các trạng thái Burrowed → Rumble → ChargeTelegraph / Charge hoặc Stuck. `ArenaTile` điều khiển từ xa 25 m và tự hạ sau 3 s.

**C4: Thủy Tinh** (spec: [C4_Thuy_Tinh.md](../spec/chapters/C4_Thuy_Tinh.md))
- `WaterBody`: 3 mức nước. Mặt nước và thể tích trigger nội suy theo thời gian; bè `FloatingPlatform` bám mặt nước.
- `WaterShrine`: hai chế độ Cycle và DrainOnly. **Triều Ngầm** (duyệt 15/12): thêm `lowHoldTime = 10` s, cảnh báo trước 3 s, và mức Thấp không bao giờ được lưu.
- `DeepWaterHandler` + `SafeGroundTracker`: thay cho việc bơi. Rơi vào nước sâu thì mất 10 máu và về vị trí an toàn gần nhất.
- `SluiceLever`, `TempleKey`, `ArmorShellReceiver : ILanternTarget` (Hắc Ảnh Vỏ Đá: rọi 1,5 s cho vỡ giáp).
- `BossThuongLuong : BossBase` có các trạng thái Submerged → SurfaceTelegraph → TailSlam, và Stranded khi nước bị rút.

**C5:** Đại Vấn Đáp 5 câu, trống bốn vành (dùng lại `SequencePuzzle`), Hắc Sương Vương 4 pha (mỗi pha một Linh Thần trợ lực), chạy thoát 90 s, hai kết và bí mật Vành Ký Ức.

**Rủi ro khi triển khai C3–C4:**
- Bè nổi chở CharacterController đang đứng trên (platform di động).
- Cần `Physics.SyncTransforms` trước khi teleport sau restore.
- NavMesh carve thay đổi liên tục khi khối đất chuyển động.
- Hiệu năng của shader nước trong URP.

---

## 14. Phụ lục

### 14.1 Scene

| Scene | Vai trò | Trong build |
| --- | --- | --- |
| `00_Boot` | Khởi tạo AppRoot | Có |
| `01_MainMenu` | Menu chính | Có |
| `02_HangLinhMach` | Chương 1 | Có |
| `03_GiengTroiChimLac` | Chương 2 | Có |
| `90_TestMechanics`, `91_TestCombat`, `92_TestSave`, `93_TestEnvironment` | Scene thử cơ chế | Không |
| `92_EnvironmentPreview` | Bản sao toàn C1 để thử art | Không |
| `Template_Chapter` | Khuôn chương | Không |

### 14.2 ScriptableObject dữ liệu (38)

| Thư mục | Số lượng | Nội dung |
| --- | --- | --- |
| `Data/Items` | 10 | `ID_*`: Lá cẩm, Linh chi, Túi sơ cứu, mảnh cổ vật, cổ vật… |
| `Data/Knowledge` | 15 | `LR_*` bia, `QZ_*` câu hỏi |
| `Data/Enemies` | 4 | `ED_*` thông số quái |
| `Data/Chapters` | 4 | `SC_*` thẻ truyện |
| `Data/Audio` | 2 | Bảng âm C1, C2 |
| `Data/Combat`, `Data/Puzzles` | 3 | Cấu hình đòn đánh, định nghĩa câu đố |

### 14.3 Prefab dùng chung (`Prefabs/Shared`)

`PF_AbilityPickup`, `PF_BoundaryWall`, `PF_ChapterExit`, `PF_CheckpointAltar`, `PF_CheckpointTrigger`, `PF_EnemyProjectile`, `PF_HacAnhNem`, `PF_ItemPickup`, `PF_KillZone`, `PF_LoreStele`, `PF_QuizPedestal`, `PF_RelicAltar`, `PF_RequirementDoor`, `PF_SequenceBell`, `PF_WindColumn`. Ngoài ra còn `PF_An_Prototype` (Player) và `PF_HacAnh` (Enemies).

### 14.4 Tài liệu liên quan

| Tài liệu | Nội dung |
| --- | --- |
| [PROJECT_MEMORY](PROJECT_MEMORY.md) | Quyết định thiết kế hiện hành |
| [PROJECT_STATUS](PROJECT_STATUS.md) | Nhật ký thay đổi kèm bằng chứng |
| [CURRENT_ARCHITECTURE](CURRENT_ARCHITECTURE.md) | API/ID chi tiết theo từng lượt |
| [REQUIREMENTS_MATRIX](REQUIREMENTS_MATRIX.md) | Yêu cầu đối chiếu thực tế |
| [ART_BIBLE](ART_BIBLE.md) | Nguyên tắc mỹ thuật |
| [SPEC_INDEX](SPEC_INDEX.md) | Chỉ mục đặc tả |
| [Bao_cao_thiet_ke_C3_C4_cho_AI.docx](Bao_cao_thiet_ke_C3_C4_cho_AI.docx) | Hồ sơ ngữ cảnh để thiết kế hình ảnh C3/C4 |
