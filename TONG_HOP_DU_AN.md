# Tổng hợp dự án — Sơn Đoòng: Cõi Mộng Kỳ Thần

> Tổng hợp ngày 17/12/2026 từ `AGENTS.md`, `docs/` (PROJECT_MEMORY, PROJECT_STATUS, CURRENT_ARCHITECTURE, TASKS…), `spec/`, `PLAN_CHAPTER_5.md` và cấu trúc thư mục dự án. Đây là bản tóm lược để đọc nhanh. Khi có sai khác, tài liệu gốc trong `docs/` là nguồn đúng; mọi chỗ ghi "chưa kiểm" nghĩa là chưa có bằng chứng.

---

## 1. Tổng quan

| Mục | Nội dung |
| --- | --- |
| Tên | **Sơn Đoòng: Cõi Mộng Kỳ Thần** (*Echoes of the Ancient Realm*) |
| Thể loại | Phiêu lưu hành động 3D, góc nhìn thứ ba, khám phá và giải đố |
| Nền tảng | Windows x64, chơi đơn, offline, tiếng Việt |
| Engine | Unity **6000.4.8f1**, URP **17.4.0** |
| Mục tiêu thiết kế | 5 chương, 65–95 phút, một mức khó, một tuyến nhiệm vụ chính |
| Phong cách mỹ thuật | **Mid Poly Stylized Việt Nam**: texture 1K mặc định, 2K cho nhân vật và công trình chính, material URP Lit, LOD cho vật thể lớn |
| Nhánh Git | `2312755_NguyenThangThieng` (nhánh chính: `main`) |

**Cốt truyện.** An là một nhà khảo cổ trẻ rơi xuống giếng trời cấm của hang Sơn Đoòng. Ở đó An thấy trục linh mạch của đất nước đang bị "Hắc Sương" (tà khí) bào mòn. Để thoát ra và bảo vệ thế giới bên trên, An phải thức tỉnh các Linh Vật bằng cách phục dựng những cổ vật Trống Đồng bị phân tán. Công cụ chính là **Lồng Đèn Sen**.

**Nội dung tri thức** chia ba loại: **Lịch sử / Truyền thuyết / Tự nhiên**. Mỗi mục có nguồn, và phần hư cấu không được trình bày như sự thật.

---

## 2. Năm chương

| Chương | Tên / Linh Vật | Scene | Trùm | Trạng thái |
| --- | --- | --- | --- | --- |
| **C1** | Hang Linh Mạch — **Kim Quy** | `02_HangLinhMach` | Hộ Vệ Đá (PPO + FSM) | Có scene, runtime, kiểm Play Mode |
| **C2** | Giếng Trời — **Chim Lạc** | `03_GiengTroiChimLac` | Chim Lạc (PPO + FSM) | Có scene, runtime, kiểm Play Mode |
| **C3** | Thành Đá — **Sơn Tinh** | `04_ThanhDaSonTinh` | Rết Đá (PPO + FSM) | Gameplay giao ngày 15/12, kiểm bằng bot |
| **C4** | Sông Ngầm — **Thủy Tinh** | `05_SongNgamThuyTinh` | Thuồng Luồng (PPO + FSM) | Gameplay giao ngày 15/12, kiểm bằng bot |
| **C5** | Trục Linh Mạch — màn kết | `06_TrucLinhMach` | Hắc Sương Vương (320 máu, hai pha, PPO + FSM) | Giao ngày 17/12, kiểm bằng bot |

> Ghi chú: `docs/TASKS.md` và `docs/GAME_DESIGN.md` (ảnh chụp 06/11) còn ghi C3–C5 "chưa triển khai". Thông tin đó đã cũ. `PROJECT_MEMORY` và `PROJECT_STATUS` ngày 15–17/12 cho thấy C3, C4, C5 đã được giao và dựng. Nên cập nhật hai tệp kia khi có dịp.

### C1 — Hang Linh Mạch / Kim Quy
- Năm khu đi từ Trại Giếng Trời đến Đàn Kim Quy, nối nhau bằng bốn lối hang.
- Câu đố trống Đông Sơn thứ tự A–C–B, câu đố gương dùng đèn đặt trên đất, ba mảnh cổ vật và hai câu đố.
- Quái Hắc Ảnh và Hộ Vệ; trùm Hộ Vệ Đá.
- Chế **Bình máu trong túi (phím I)**, phím E tại lửa trại chỉ lưu game.
- Tượng Kim Quy mới theo PDF Blender: mặt trời 12 tia, kích thước 3,8 × 2,8 × 3,2 m, bốn khối mesh, LOD0 khoảng 9.163 và LOD1 khoảng 4.202 tam giác, đặt trong đình một tầng.
- 28 phiến đá mũi tên dẫn đường.

### C2 — Giếng Trời / Chim Lạc
- Năm phòng, cột gió (Lông Chim Lạc để bay lên bệ cao), ba chuông, bia đá cùng quiz, quái ném đá (Thrower), trùm Chim Lạc.
- Trạm chế riêng, có 3 Lá cẩm và 3 Linh chi rải trên tuyến.
- Đèn checkpoint dùng ngọn lửa động.
- Đã làm 7 lượt (cơ chế 0–6, art/âm thanh/HUD ở lượt 7); có 18 phiến mũi tên.

### C3 — Thành Đá / Sơn Tinh
- **Ấn Núi** nâng ô đất lên ba mức 0/1/2 m (An chỉ nhảy cao 1,2 m).
- Câu đố dáng núi, 5 bia, 4 bệ câu hỏi, 3 mảnh Vành Núi.
- 2 Hắc Ảnh và 2 Hộ Vệ Đá Nhỏ.
- Bẫy **Hành Lang Đá Lăn** (P4): nghe báo trước rồi nâng ô đất chặn đá đúng lúc. Thất bại chỉ mất máu, không chết ngay.
- Trùm Rết Đá; nhiệm vụ 9 bước, 3 mốc lưu.

### C4 — Sông Ngầm / Thủy Tinh
- **Ngọc Nước** và đền đổi ba mực nước; bè nổi; nước sâu trừ 10 máu rồi đưa về chỗ khô (An không bơi).
- Hai cần gạt cùng cửa van, chìa và ổ chìa.
- Cơ chế **Triều Ngầm** (P3): nước ở mức Thấp chỉ giữ 10 giây, biến việc lấy chìa thành cuộc chạy đua.
- 3 Hắc Ảnh Nước, 2 Hắc Ảnh Vỏ Đá (phải rọi đèn để vỡ giáp), trùm Thuồng Luồng, 3 mảnh Vành Sóng, 3 mốc lưu.
- Trong đấu trường, đền chỉ rút nước, có nhịp rút → đánh → dâng → né.

### C5 — Trục Linh Mạch / màn kết
- Hành lang, hang suối, đấu trường đường kính 36 m, ngã rẽ và hai kết.
- Trùm **Hắc Sương Vương**: 5 chiêu, hai pha, chạy `HacSuongVuongPolicy.onnx` (500.000 bước), FSM dự phòng. Ba quái còn lại (Hộ Trục, Tàn Ảnh, Vụ Ảnh) chỉ dùng FSM.
- Hai kết: **Bình Minh Linh Mạch** và **Phong Ấn Vĩnh Hằng**.
- Có vũng Tà Khí, đền tẩy rửa, bốn năng lực khắc chế.
- Nguồn: PDF "Hồ Sơ Kỹ Thuật 3D Blender – Tượng Kim Quy (C1) & Chương 5". Kế hoạch 11 giai đoạn ở `PLAN_CHAPTER_5.md`, tất cả đã đánh dấu xong ngày 17/12/2026.

---

## 3. Người chơi và điều khiển

**An** là nhà khảo cổ dạng người, nam, tóc đen ngắn. Hình dạng dựa trên Quaternius A02+A03 Standard (CC0), thay robot A01 từ 13/11. Motor, camera, input, chiến đấu, dao, đèn, ID và save được giữ nguyên khi đổi hình.

| Phím | Chức năng |
| --- | --- |
| WASD / chuột | Di chuyển / nhìn |
| Space / Shift trái | Nhảy / chạy nhanh |
| Ctrl trái / chuột trái | Lướt né / tấn công |
| F / chuột phải | Bật tắt đèn / **Focus** (rọi đèn) |
| E / Q | Tương tác / dùng bình máu |
| Chuột giữa | Khóa mục tiêu |
| I / J | Túi đồ / Nhật ký |
| Esc / F9 | Tạm dừng / tải debug (chỉ Editor và Development) |

**Chỉ số motor.** Đi 3,5 m/s, chạy 5,5 m/s, Focus 2 m/s, nhảy cao 1,2 m, trọng lực −20. Có đệm nhảy 0,15 s và coyote 0,12 s.

**Lồng Đèn Sen.**
- Rọi đèn (Focus): tầm 10 m với quái, 8 m với puzzle.
- Góc ngang 90°, phong ấn 1 giây.
- Rọi đủ lâu thì quái choáng (Hắc Ảnh 4 giây, Hộ vệ 2 giây). Quái C1–C4 còn có khựng đèn ngắn 0,35 giây.

**Không có** (theo phạm vi đã chốt): sinh tồn, nỏ, móc dây, đu dây, cưỡi chim, bơi.

---

## 4. Kiến trúc kỹ thuật

### Gói chính
Cinemachine 3.1.7, Input System 1.19.0, AI Navigation 2.0.12, ProBuilder 6.0.9, Test Framework 1.6.0, **ML-Agents 4.0.3**, **Unity Inference Engine 2.6.1** (bản nhúng ở `Packages/`).

### Cấu trúc mã — `Assets/_Project/Scripts/`
Core · Player · Interaction · Combat · AI (gồm `Boss/`) · Puzzles · Inventory · Quests · Save · Knowledge · UI · Presentation · Audio · Training · DevTools · Chapters (`C2`–`C5`).

Mã dùng **global namespace**. Quy ước: lớp, method và property viết PascalCase. Tiền tố asset: `PF_` (prefab), `ID_`, `ED_`, `QZ_`, `LR_` (ScriptableObject).

### Hợp đồng runtime
- `AppRoot` giữ Settings/Input/Session/UI dùng chung.
- `GameSession` trong mỗi scene chứa `WorldStateStore`, `InventoryService`, `SaveService` và phần thưởng.
- Một motor điều khiển vị trí cho mỗi actor. An dùng `PlayerMotor` và `InputReader`, cùng một asset `PlayerControls.inputactions` (map Gameplay/UI).
- ScriptableObject giữ dữ liệu thiết kế. State runtime đi qua `StateSet`, `WorldStateStore`, `WorldIds`.
- **Save schema 4**, đọc được legacy 1–5. Đổi ID cần migration, ref và kiểm tra Continue.
- Thưởng và chế đồ phải nguyên tử, phát sự kiện sau khi commit, không trao lại khi replay.
- Dùng Cinemachine 3, không trộn API 2.x.

### Hệ thống AI trùm (Hybrid AI)
- `BossHybridBrain` chạy mô hình ONNX; nếu lỗi thì chuyển sang FSM.
- `BossPolicyAgent` là lớp ML-Agents (Inference Only, chạy offline).
- Chính sách huấn luyện sẵn trong `Assets/_Project/Data/Policies/`:

| Trùm | Policy | Số bước |
| --- | --- | --- |
| Hộ Vệ Đá (C1) | `StoneGuardianElite.onnx` | 1.000.000 |
| Chim Lạc (C2) | `ChimLacElite.onnx` (v3) | 800.000 |
| Rết Đá (C3) | `RetDaPolicy.onnx` | 500.000 |
| Thuồng Luồng (C4) | `ThuongLuongPolicy.onnx` | 500.000 |
| Hắc Sương Vương (C5) | `HacSuongVuongPolicy.onnx` | 500.000 |

- Scene huấn luyện (ngoài tuyến build): `92_Train_BossRetDa`, `93_Train_BossThuongLuong`, `94_Train_HoVeDa`, `95_Train_ChimLac`, `96_Train_HacSuongVuong`.
- Cách chạy lại: `docs/C1C2_BOSS_ML_WORKLOG.md`, `SourceAssets/C3C4/Boss/ppo/README.md`, `SourceAssets/C5/ML/README.md`.

### Scene trong Build Settings
`00_Boot` → `01_MainMenu` → `02_HangLinhMach` → `03_GiengTroiChimLac` → `04_ThanhDaSonTinh` → `05_SongNgamThuyTinh` → `06_TrucLinhMach`.

Ngoài tuyến build có các scene thử nghiệm và huấn luyện (`90_`–`96_`, `Template_Chapter`).

### Công cụ Editor
Các lệnh dựng lại scene nằm ở menu `Tools/Son Doong/…`, ví dụ `C3 Gameplay/Rebuild scene 04`, `C4 Gameplay/Rebuild scene 05`, `C5/1` rồi `C5/2`. **Các lệnh này ghi đè chỉnh tay trong scene.** `Assets/_Project/Editor/` chứa builder cho C1–C5, tạo HUD và chụp QA.

### Bot kiểm thử
`PlaytestBot` (`Scripts/DevTools/`, chỉ chạy trong Editor) có các kịch bản `c1`…`c5`, `c3link`, `c4link`, `c5arena`, `c5end1`, `c5end2`, `c1r5`. Bot đẩy An bằng vận tốc và gọi thẳng tương tác, sát thương, đèn, không đại diện cho người chơi thật.

---

## 5. Giao diện, âm thanh, lưu game

- **HUD / Túi đồ / Cài đặt:** phong cách ngọc xanh, viền đồng, chữ ngà (đã duyệt 19–26/11). 12 ô túi, biểu tượng Túi sơ cứu, HUD mở đầu Vườn Rêu, tiến độ 3 mảnh và 2 câu đố.
- **Menu chính:** giếng trời, cổng đá và Lồng Đèn Sen, bốn nút Tiếp tục / Chơi mới / Cài đặt / Thoát.
- **Âm thanh:** ba thanh Master / Music / SFX, qua `MainAudioMixer`. Có soundscape riêng từng chương.
- **Lưu game:** checkpoint (lửa/đèn), mức ô đất C3 và mực nước C4 nằm ở `WorldSnapshot.ints`. Tiến trình giữ qua các cổng chương.
- Cảnh báo đòn của quái/boss C1–C2 đã bỏ vòng tròn đỏ dưới đất, giữ VFX và nhịp gameplay.

---

## 6. Cấu trúc thư mục

```
DA_Game3D/
├─ AGENTS.md                  Hướng dẫn làm việc cho agent
├─ PLAN_CHAPTER_5.md          Kế hoạch C5
├─ PLAN_CAVE_GRAPHICS_REWORK.md, PLAN_STONE_TILE_AND_ENEMY_REWORK.md
├─ Assets/
│  ├─ _Project/               Scripts, Scenes, Prefabs, Data, Art, Input, Editor
│  └─ ML-Agents/              Timers huấn luyện
├─ Packages/, ProjectSettings/
├─ SourceAssets/              Nguồn Blender (C1C2, C3C4, C5), SceneBackups, ML
├─ spec/                      Tầm nhìn và đặc tả chương (chapters/C2…C5)
└─ docs/                      Tài liệu, báo cáo, ảnh QA (qa/), lịch sử (history/)
```

**Tài liệu cần đọc trước khi làm việc:**

| Tài liệu | Dùng để |
| --- | --- |
| `docs/PROJECT_MEMORY.md` | Quyết định và quy tắc đang áp dụng |
| `docs/PROJECT_STATUS.md` | Trạng thái thật, bằng chứng, việc còn lại (mục mới nhất ở đầu file) |
| `docs/CURRENT_ARCHITECTURE.md` | Component, API, ID, save, input |
| `docs/REQUIREMENTS_MATRIX.md` | Yêu cầu, khoảng thiếu, mức kiểm chứng |
| `docs/SPEC_INDEX.md` | Tìm đúng phần trong `spec/` |
| `docs/ART_BIBLE.md` | Hướng mỹ thuật |

**Thứ tự ưu tiên khi tài liệu mâu thuẫn:** yêu cầu mới nhất của người dùng, rồi đặc tả chương và §55, rồi §40–54, rồi §1–39. `docs/history/` chỉ là lịch sử.

---

## 7. Kết quả kiểm chứng gần nhất (đã ghi trong PROJECT_STATUS)

| Hạng mục | Kết quả |
| --- | --- |
| Bot C1–C4 chạy trọn chương (Play Mode, Editor) | Đạt, Console 0 lỗi |
| Bot C3 / C4 | 108 và 153 phép kiểm đạt (lượt 15/12) |
| Bot C5 (`c5`, `c5arena`, `c5end1`, `c5end2`, `c1r5`) | Đạt, ONNX quyết định toàn bộ, FSM 0 lần |
| Windows Development Build 1920×1080, RTX 2050 | Trung vị khung hình C1 8,3 ms, C2 9,3 ms |
| 120 trận mỗi bản (bot): Hộ Vệ PPO so với FSM | Ngang nhau |
| 120 trận mỗi bản (bot): Chim Lạc PPO so với FSM | PPO ra đòn nhiều hơn, tỷ lệ trúng tương đương |
| Người chơi xác nhận | Lỗi W + Focus của An đã hết (C1, C2) |

---

## 8. Việc còn lại và rủi ro

**Chưa có hoặc chưa kiểm**
- **Chơi tay liên tục** C1→C5 (hiện chủ yếu kiểm bằng bot). Chưa cân bằng độ khó, nhịp người mới và thời lượng 10–15 phút mỗi chương.
- **Build Windows** cho C3–C5 và chơi trọn chương trong bản build. Đo FPS (trung vị/P95) theo tuyến và cấu hình máy đích. Chưa kiểm trên máy thứ hai.
- **Hộ Vệ Đá** chưa né được rọi đèn. Trong lượt `c5arena`, bot đứng yên rọi đèn nên hay bị đòn của trùm ngắt, cần người chơi thử để chỉnh.
- **Chưa so sánh** PPO với FSM cho C3–C5.
- **Môi trường C5** khoảng 167 nghìn tam giác, vượt mốc ghi trong PDF (khoảng 120 nghìn).
- **Nguồn kiến thức** C3 và C4 yếu hơn C1/C2 (Wikipedia, học liệu, trang du lịch). Cần đối chiếu lại trước khi công bố.
- **Hệ NPC và hội thoại** chưa có.
- Chưa chốt: bảng màu số, ngân sách polygon, khoảng chuyển LOD, cấu hình máy đích. Chưa duyệt art cuối của An bản Quaternius.

**Rủi ro kỹ thuật đã biết**
- Bản build **DirectX 12** bị sập khi đóng game nếu đã nạp scene 02 (lỗi có từ đợt dựng lại môi trường C1, không ảnh hưởng lúc chơi). DirectX 11 không bị. Đang chờ người dùng quyết định.
- Gói VFX Vefects bị `.gitignore` loại vì giấy phép, nên máy khác có thể thiếu prefab cột gió C2.
- Lần đầu vào một khu trong Editor, tường có thể hiện màu xanh lơ phẳng vài giây (do biên dịch shader bất đồng bộ). Chưa đối chứng trên bản build.
- Các lệnh `Rebuild scene` ghi đè chỉnh tay. Phải sao lưu scene trước (`SourceAssets/SceneBackups/`).
- Git LFS đã cài, nhưng chính sách LFS chưa được chốt hoàn toàn.

---

## 9. Quy tắc làm việc (rút từ AGENTS.md)

1. Trao đổi với người dùng bằng **tiếng Việt**.
2. Đầu lượt xem `git status`, scene đang mở, Play Mode và Console. Không lưu hay đóng scene dirty ngoài phạm vi.
3. Sửa tối thiểu, đúng phạm vi giao. Không tự thêm cơ chế, chương, NPC. Không đổi ID/schema/save hoặc package nếu chưa được duyệt.
4. Giữ `.meta` và GUID. Để Unity di chuyển hoặc đổi tên asset.
5. Không `reset`/`clean`/force push và không tự commit.
6. Sau thay đổi mã, chờ compile và đọc Console. Sau thay đổi đáng kể, cập nhật `docs/PROJECT_STATUS.md` (ngày, file, bằng chứng, việc còn lại).
7. Phân biệt rõ: thiết kế, file có trên đĩa, cấu hình Editor, Play Mode, Windows build, chơi tay và benchmark.

---

## 10. Nguồn asset và giấy phép

- An: Quaternius (CC0). Credit và nguồn ở `docs/AN_QUATERNIUS_IMPLEMENTATION_2026-11-13.md`.
- Asset C1/C2/C3/C4 ghi ở `docs/CHAPTER01_ASSET_CREDITS.txt`, `CHAPTER02_ASSET_CREDITS.md`, `CHAPTER03_04_ASSET_CREDITS.md`, `AUDIO_JOURNEY_CREDITS.md`.
- Model C5, tượng Kim Quy, 4 sinh vật C5 và các trùm C3–C5 do dựng bằng Blender (nguồn ở `SourceAssets/`).
- Các GLB do người dùng cung cấp cho C2: chuông, lông chim trên bệ và lông chim trên sàn.
