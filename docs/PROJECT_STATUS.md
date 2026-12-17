# Trạng thái thực tế — Sơn Đoòng

## Menu và túi đồ tiếng Anh — 17/12/2026

Đổi chữ hiển thị ở Menu chính, Giới thiệu, Cài đặt và Túi đồ sang tiếng Anh. Giữ tên riêng Sơn Đoòng và tên thành viên. Ô túi dùng sprite Blender `InventorySlot` và chỉ bật icon khi có vật phẩm. Play Mode Unity 6000.4.8f1 đạt 4 kiểm tra gồm năm nút Menu, 12 ô trống, thêm vật phẩm có tên tiếng Anh và trả ô về trống khi lấy vật phẩm ra. Console 0 lỗi. Ảnh Game View ở `Temp/EnglishMenuEvidence/`.

## Giao diện, hướng dẫn và lửa trại C1–C5 — 17/12/2026

- `render_dong_son_ui.py` dựng và render 16 sprite RGBA trong Blender 5.2. `DongSonUi` áp khung 9-slice và chữ TMP cho Menu, Giới thiệu, Cài đặt, Túi đồ, Nhật ký, Sự kiện, Lửa trại và Hồi sinh. Title và nền Main Menu giữ thiết kế đã duyệt. Các mặt hiển thị dùng font Việt sẵn có trong dự án.
- `JourneyInventory` đọc vật phẩm nhiệm vụ theo cờ sở hữu và tiêu hao. Túi giữ 12 ô tài nguyên, trang Nhiệm vụ dùng phân trang. Chế 1 Lá cẩm + 1 Linh chi trong túi cả năm chương, Q dùng một Túi sơ cứu hồi 35 máu. Chìa Đền Ngập hiện sau nhặt và rời túi khi cắm vào ổ.
- `SaveService` ghi tập `UsedCampfires` trong WorldSnapshot schema 4. Bản lưu cũ thiếu tập này đọc như chưa dùng lửa. Chỉ đánh dấu sau ghi thành công, Continue và chuyển chương giữ tập. Hồi sinh xóa tập trên bản lưu trước khi nạp.
- `JourneyGuidance` đọc phím Input System, hiện hướng dẫn khi Chơi mới và dừng điều khiển trước khi đánh thức trùm. Bài mở đầu, ghi chú trùm và trụ đọc được lưu vào Nhật ký. Dùng lại 12 trụ C3–C4 và thêm 5 trụ C5. Chỉnh hai giá giấy C1, bỏ hai mảng vuông trang trí khỏi FBX lều và chỉnh mặt chữ, góc tiếp cận của 5 bia C4.

Unity 6000.4.8f1, Play Mode với bản lưu cô lập trong workspace: 16/16 kiểm tra luồng chính đạt, chìa C4 hiện và tiêu hao đúng, hai lửa C4 dùng độc lập, 5/5 bia C4 rọi và mở bảng đọc được, bốn đấu trường C2–C5 giữ trùm chờ rồi kích hoạt đúng, 5/5 trụ C5 ghi Nhật ký. Chuyển C1 → C2 giữ hai Túi sơ cứu và cờ lửa đã dùng. Console 0 lỗi ở lượt xác minh cuối. Ảnh Game View 1920×1080 ở `Temp/JourneyUIEvidence/`. Các ca dùng thao tác API trong Editor, chưa chơi tay toàn tuyến hoặc build Windows. Kế hoạch ở [PLAN_UI_GUIDANCE](PLAN_UI_GUIDANCE_2026-12-17.md).

## Chương 5 Trục Linh Mạch và tượng Kim Quy bản 2 — 17/12/2026

Người dùng giao dựng trọn Chương 5 theo PDF "Hồ Sơ Kỹ Thuật 3D Blender – Tượng Kim Quy (C1) & Chương 5", rồi làm lại tượng Kim Quy ở C1. Kế hoạch và quyết định: `PLAN_CHAPTER_5.md`.

- **Scene `06_TrucLinhMach`** (đã thêm vào Build Settings, cổng cuối C4 nối sang): hành lang, hang suối, đấu trường Ø36 m, ngã rẽ, Kết 1 (+4,5 m) và Kết 2 (−6 m). Dựng lại bằng `Tools/Son Doong/C5/1` rồi `2`. Nguồn Blender ở `SourceAssets/C5`.
- **Trùm và quái:** Hắc Sương Vương 5 chiêu, hai pha, chạy `HacSuongVuongPolicy.onnx` (500.000 bước), FSM dự phòng; Hộ Trục, Tàn Ảnh, Vụ Ảnh là FSM. Huấn luyện: `SourceAssets/C5/ML/README.md`.
- **Mã dùng chung có sửa:** `WorldIds`, `GameSession`, `SaveService`, `SoundscapeRuntime`, `EarthTile`, `JournalPanel`, `InventoryPanel`. Save vẫn schema 4.
- **C1 Khu 5:** `PF_TuongKimQuy` 3,8 × 2,8 × 3,2 m, bốn khối mesh, mặt trời 12 tia, LOD0 9.163 và LOD1 4.202 tam giác, collider convex cho mai và thân; đình một tầng mái cao 6,8 m trên thềm; bỏ bệ cũ, bệ trống cao 1,1 m; NavMesh nướng lại. Mã: `kimquy2.py`, `c1_temple.py`, `C12BossArena.Statue()`. Scene trước khi sửa: `SourceAssets/SceneBackups/C1_KimQuy2/`.

Đã kiểm trong Play Mode Editor bằng `PlaytestBot`: `c5` (từ cổng tới đấu trường), `c5arena` (đủ bốn năng lực khắc chế, trùm bị hạ, ONNX quyết định toàn bộ, FSM 0), `c5end1`, `c5end2`, `c1r5`: đều đạt, Console 0 lỗi ở lượt cuối. Scene 02 và 06 không có script, tham chiếu hay material bị mất.

Còn lại: chưa có người chơi tay; chưa build Windows, chưa đo FPS; chưa so PPO với FSM; môi trường 167 nghìn tam giác (PDF ghi khoảng 120 nghìn). Ở lượt `c5arena`, bot đứng yên rọi đèn nên hay bị đòn của trùm ngắt; cần người chơi thử để chỉnh độ khó.

## Căn dao và vá lưới cổ áo An — 17/12/2026

`PF_An_Prototype.prefab` đặt tâm cán dao A16 vào lòng bàn tay phải và căn theo hàng ngón đang nắm. Scene `02_HangLinhMach.unity` bỏ ba giá trị vị trí ghi đè cũ của `KnifeGrip` để kế thừa bản sửa. `An_NecklineSkin.asset` có 278 tam giác lấy từ mẫu Base Male trong nguồn Blender Quaternius, thu vào dưới đường cổ áo và gắn vào tám xương sẵn có của An. Lưới vá dùng chung material da và giữ Avatar Humanoid của prefab.

Đã kiểm bằng ảnh cận cảnh trong scene xem trước của Unity 6000.4.8f1 ở tư thế đứng, đi và vung dao. Khe cổ kín từ góc ngắm phía trước và góc chếch trong các tư thế đã lấy mẫu. Kiểm tra scene C1 ở chế độ xem trước xác nhận điểm gắn dao kế thừa đúng prefab, tám tham chiếu xương hợp lệ và `CharacterController` hiện diện. Chưa chơi tay hoặc kiểm bản build Windows.

## Ngắm ô đất ở Hành Lang Đá Lăn C3, P4 — 17/12/2026

`InteractionScanner.cs` bỏ qua ô đất có tâm nằm sau An theo hướng ngắm ngang. Tia từ camera tiếp tục tìm điểm trúng gần nhất hợp lệ để chọn mục tiêu cho lời nhắc và phím E. Tia từ An đến điểm ngắm dùng cùng quy tắc và vẫn kiểm tra vật cản.

Kiểm tra trong Edit Mode trên Unity 6000.4.8f1 với collider mô phỏng L1/L2 theo kích thước và vị trí trong scene C3. Đạt 6/6 kiểm tra, gồm tia cũ chạm L1 trước, ngắm tới chọn L2, quay lại chọn L1, không có mục tiêu khi chỉ còn ô phía sau và hai kiểm tra giữ vật cản. Chưa chơi tay hoặc bấm E trong Play Mode ở P4.

## Trùm C1, C2 với ML-Agents, đấu trường, phiến đá dẫn đường và bia gợi ý — 17/12/2026

Người dùng giao huấn luyện Hộ Vệ Đá và Chim Lạc, sửa hai đấu trường, cùng sáu yêu cầu thêm về dẫn đường, gợi ý, vật phẩm, cửa và tượng Kim Quy.

- **Trùm:** `StoneGuardianElite.onnx` (1.000.000 bước) và `ChimLacElite.onnx` (800.000 bước, bản v3) ở `Data/Policies`, chạy offline bằng Inference Only; `BossHybridBrain` chuyển sang FSM khi mô hình lỗi. Sửa `StoneGuardian`, `BossChimLac`, `BossBase`, `EnemyProjectile`, `EnemyLanternReceiver`, `ChimLacFocusReceiver`.
- **Cảnh:** C1 có 28, C2 có 18 phiến đá mũi tên; 24 bia gợi ý ở C1–C4; vật cần nhặt phát sáng; bỏ cột che quái ném đá bên phải ở C2; cánh cửa vào sân Chim Lạc xoay mở; thay `PF_TuongKimQuy` ở C1. NavMesh 02–05 nướng lại.
- **Quyết định, số liệu, cách chạy lại:** `docs/C1C2_BOSS_ML_WORKLOG.md`. Scene trước khi sửa: `SourceAssets/SceneBackups/C1C2_BossML_20261217/`.

Đã kiểm trong Play Mode Editor bằng bot: C1–C4 chạy trọn chương, Console 0 lỗi; quái thường tắt ở lượt C1, C2 và được đo riêng. Windows Development Build 1920×1080 trên RTX 2050: trung vị C1 8,3 ms, C2 9,3 ms; hai trận trùm chạy ONNX, FSM 0. Qua 120 trận mỗi bản với bot, Hộ Vệ PPO ngang FSM; Chim PPO ra đòn nhiều hơn, tỷ lệ trúng tương đương.

Còn lại: bản build dùng DirectX 12 bị sập lúc đóng game nếu đã nạp scene 02 (lỗi có từ đợt dựng lại môi trường C1, không ảnh hưởng lúc chơi); DirectX 11 không bị, chờ người dùng quyết định. Chưa có người chơi tay, chưa chơi trọn chương trong bản build, Hộ Vệ Đá chưa né rọi đèn.

## Sửa bot kiểm thử C3, C4 — 17/12/2026

Người dùng giao sửa `PlaytestBot` để hai chương chạy hết. Chỉ sửa `DevTools/PlaytestBot.Chapter3.cs` và `PlaytestBot.Chapter4.cs`; không đổi mã game, scene, trùm.

- **Ngắm (`CanTarget`):** xoay camera tới khi tâm ngắm nằm trên vật hai khung liền, tối đa 2 giây. Trước đây bot chờ camera đứng yên, nhưng camera rung suốt lúc đất rung nên nâng ô `ArenaTile_W1` trễ 0,13 giây.
- **Hộ Vệ Đá Nhỏ:** tạm gỡ con thứ hai khi đo một đòn nện; trước đây hai con cùng đánh thành −40.
- **Ô làn L2:** đứng ở z = 59,6 thay vì sát ranh 59,8.
- **Nước dâng ở C4:** so độ cao nơi An được đưa về theo đúng luật `DeepWaterGuard`, thay cho ngưỡng y > −0,3.

Đã kiểm trong Play Mode Editor: `c3` ba lượt liền 115/115, `c4` hai lượt liền 160/160, Console 0 lỗi. Bot gọi thẳng `Interact` sau khi kiểm tia ngắm, không thay cho chơi tay.

Còn lại: lỗi trong game, chưa sửa. Ở P4 C3, An đứng giữa L1 và L2 (z từ khoảng 59,9 tới 60,3), nhìn về phía bắc thì tia ngắm từ camera trúng vùng ngắm của L1 sau lưng, nên E nâng L1 thay vì L2.

## Dựng lại môi trường, đạo cụ, sinh vật C1–C2 theo hồ sơ PDF — 17/12/2026

Người dùng giao dựng Chương 1 (Kim Quy) và Chương 2 (Chim Lạc) theo hồ sơ 32 trang, bằng Blender rồi tích hợp Unity.

- **Nguồn:** `SourceAssets/C1C2/` (mã dựng, `.blend`); art ở `Art/Chapter01_02`, prefab ở `Prefabs/Chapter01_02`, công cụ `Editor/C12*.cs`. Cách chạy lại, quyết định và bảng 15 điểm: `docs/C1C2_PDF_WORKLOG.md`.
- **Scene 02, 03:** tắt hình cũ (không xóa), thay hang, đạo cụ, ánh sáng, sương; NavMesh nướng lại vào asset cũ. Giữ An, ID, câu đố, checkpoint, FSM. Thềm thờ Khu 5 cùng `CP_KimQuy` nâng lên 1,8 m.
- **Mã dùng chung có sửa:** `EnemyProjectile.arcGravity`, `StoneGuardian.slamAtFists`, `BossChimLac` (chém cánh), `ChimLacArenaHUD`. Trường mới mặc định tắt.

Đã kiểm trong Play Mode Editor: `PlaytestBot` `c1r` và `c2r` đi bằng phím giả lập từ đầu tới cuối chương, gồm câu đố, cổng, hai trận trùm, phục dựng; quái thường tắt trong lượt này. `C12CreatureProbe` đo riêng nhịp đòn và sát thương quái; ở C2 phép thử choáng của probe không áp dụng được vì An phải lơ lửng trong cột gió, bot `c2r` đã gây choáng 3 lần. Console 0 lỗi. Development Build Windows 1920×1080, RTX 2050: C1 trung vị 124 FPS (P95 10,3 ms), C2 109 FPS (P95 12,1 ms). Sau khi đo có thêm khối chặn camera ở bia đá, chưa build lại.

Còn lại: chưa có người chơi tay; chưa chơi trọn trong bản build; chưa thử save cũ lưu tại `CP_KimQuy`; bot cũ `c1`, `c2`, `c2s` vẫn theo map trước. Bản scene trước khi sửa: `SourceAssets/SceneBackups/C1C2_PDF_20261217/`.

## HUD Việt Nam dựng bằng Blender cho C1–C4 — 16/12/2026

Người dùng giao thay HUD theo hồ sơ PDF "Blender → Unity 6" và ba ảnh mẫu.

- **Nguồn:** `SourceAssets/VietnameseHUD/` (`VietnameseHUD.blend`, `hud_kit.py`, `build_hud.py`), render 36 PNG có alpha. Sprite và font (Noto Serif Bold, Be Vietnam Pro SemiBold, kèm giấy phép OFL) ở `Art/UI/VietnameseHUD/`.
- **Unity:** prefab `Prefabs/UI/PF_HUD_VietNam`; mã `HudFillBar`, `HudLabelFormat`, `HudTextFrame`, `VietnameseHud`; công cụ `Editor/VietnameseHudSetup.cs`. Scene 02–05 đã bỏ HUD cũ và nối lại tham chiếu. `HudBars`, `Chapter03Hud`, `Chapter04Hud` chỉ đổi phần hiển thị. `PF_AppRootUI`: thông báo chuyển lên trên lời nhắc [E].
- **Kích thước:** lúc thường theo tỉ lệ ảnh mẫu (gấp 1,5 số px trong PDF). Khi đấu trùm, hai cụm góc thu về đúng số px của PDF để thanh trùm không chồng.

Đã kiểm trong Play Mode Editor ở 1920×1080 và 1920×1200: máu 51 và 17, vệt máu trễ, rọi đèn, hết túi sơ cứu, ba bậc Ấn Núi, mực nước, báo triều, thanh trùm cả bốn chương, túi 12 ô. Các trạng thái này do kịch bản tạm dựng, kịch bản đã xóa. Ảnh: `docs/qa/hud_vietnam/`. `PlaytestBot` `c4` đạt 160/160, `c3arena` 36/36; Console 0 lỗi. Trung vị khung hình trong Editor: 11,3 ms có HUD, 11,2 ms tắt HUD.

Còn lại: chưa có lượt bot `c3` trọn chương nào đạt. Bốn lượt dừng ở ba chỗ khác nhau; lượt đối chứng trên scene HUD cũ cũng dừng ở ca `ArenaTile_W1`, vì bot ngắm 1,33 giây trong khi đất rung 1,2 giây. Bot đã sửa ngày 17/12/2026 (mục trên). `Template_Chapter` và `92_EnvironmentPreview` còn HUD cũ. Chưa chơi tay, chưa build Windows. Bản trước khi sửa: `SourceAssets/SceneBackups/VietnameseHUD/Before_2026-12-16/`.

## Trùm C3, C4 với Hybrid AI, giáp Ma Trảo Vỏ Đá và khựng đèn — 16/12/2026

Người dùng giao triển khai hồ sơ PDF (hình, hoạt ảnh, ba chiêu mỗi trùm, PPO, FSM dự phòng), sửa hai quái cuối C4 không đánh được và thêm khựng ngắn khi rọi đèn. ML chỉ dùng cho Rết Đá và Thuồng Luồng.

- **Trùm:** model, rig, clip, hiệu ứng mới ở `Art/Chapter03_04/Boss`, `Prefabs/Chapter03_04/Boss`; điều khiển ở `BossRetDa`, `BossThuongLuong`; phần chung ở `Scripts/AI/Boss`. Scene 04, 05 giữ object trùm, ID, cổng, save. Đền đấu trường C4 giữ nước cạn 6 giây (trước là 7), ba đền câu đố không đổi.
- **ML-Agents:** PPO 500.000 bước mỗi trùm, ONNX ở `Data/Policies/`; cảnh huấn luyện `92_Train_BossRetDa`, `93_Train_BossThuongLuong` nằm ngoài tuyến build. Cách chạy lại: `SourceAssets/C3C4/Boss/ppo/README.md`.
- **Gói:** `com.unity.ml-agents` 4.0.3; `com.unity.ai.inference` 2.6.1 nhúng ở `Packages/` và bỏ DLL Protobuf trùng, vì bản gốc làm hỏng mọi bản build.
- **Hai quái cuối C4** (`HacAnhVoDa_C4_1`, `HacAnhVoDa_C4_2`): collider, layer, tầm dao đúng. Lỗi ở `ArmorShellReceiver`: tiến độ rọi về 0 sau 0,25 giây ngắt đèn, ngắn hơn một nhát dao (0,65 giây), và dao chạm giáp không có phản hồi. Nay khoảng ngắt là 1,2 giây, vẫn phải rọi đủ 1,5 giây; dao chạm giáp tóe mảnh đá, giáp rực dần khi bị rọi, lời nhắc lặp lại mỗi 7 giây.
- **Khựng đèn:** `AI/LanternFlinch`, 0,35 giây (chỉnh 0,25–0,5), hồi 2,5 giây, gắn vào `EnemyLanternReceiver` và `ArmorShellReceiver`; bỏ qua mọi `IArenaBoss`. Choáng dài sẵn có sau 1 giây rọi ở quái C1–C3 giữ nguyên.
- **Luật thêm sau huấn luyện:** chiêu bị bỏ quá 4 đòn phải được dùng; Thuồng Luồng không lặn tiếp khi gần hết 10 giây canh; hồi vồ mồi 8 giây.

Đo 20 trận với bot né, cùng luật (`docs/qa/c34_boss/kpi_*.txt`):

| | Trúng đòn | Tỉ lệ ba chiêu | Trận trung bình | Quyết định ML / FSM |
|---|---|---|---|---|
| Rết Đá ML | 40,1% | 45 / 18 / 38% | 90 giây | 479 / 0 |
| Rết Đá FSM | 34,9% | 33 / 33 / 35% | 92 giây | 0 / 466 |
| Thuồng Luồng ML | 63,6% | 21 / 40 / 39% | 127 giây | 611 / 0 |
| Thuồng Luồng FSM | 35,6% | 57 / 26 / 17% | 126 giây | 0 / 518 |

Kẹt 4,00–4,03 giây, mắc cạn 5,93–6,07 giây, không trận nào kẹt. Suy luận trong scene 0,3–0,5 ms.

Đã kiểm trong Play Mode Editor: `PlaytestBot` `c3` và `c4` chạy hết chương bằng ONNX; `c3brain`, `c4brain` thử mất ONNX, lỗi suy luận, sai hai lần liền, quá 10 giây; `voda`, `vodaweave`, `flinch`, `early` đánh bằng đường dao và đèn thật ở C1, C2, C4. Console 0 lỗi.

Còn lại: KPI Rết Đá chỉ hơn FSM 15% tương đối, trận bot ngắn hơn mốc 2 phút; Thuồng Luồng ML mạnh, cần người chơi thử để cân. Chưa có 5 lượt người thật, chưa build Windows bản game, chưa đo khung hình trên bản build. Kịch bản bot `c1`, `c2s` cũ không còn khớp map nên chưa chạy hết C1–C2. Bản scene trước khi sửa: `SourceAssets/SceneBackups/C34BossHybrid/`.

## Phù điêu Sân Dáng Núi và chỗ nhặt Ấn Núi Lớn, Ngọc Triều — 16/12/2026

Người dùng báo tranh ở C3 P3 không khớp đáp án và không nhặt được Ấn Núi Lớn.

- **Phù điêu C3 P3:** tranh cũ bị lật gương khi đặt xoay 180° (người chơi thấy cao – vừa – thấp – cao) và vẽ mức 0 như một ngọn núi. Nay `C3_Relief_Mountain.fbx` vẽ bốn khối đá chồng đúng số tầng 2 – 0 – 1 – 2 từ trái sang, cùng tỉ lệ khối thật, có vạch mức 1, mức 2 và chấm đếm mức. Đáp án, ID, vị trí không đổi. Nguồn: hàm `C3_Relief_Mountain` trong `SourceAssets/C3C4/Tools/c34_kit.py`.
- **Ấn Núi Lớn (C3 P4) và Ngọc Triều (C4 P4):** vật bày trên trụ cách bệ câu hỏi 2,9 m và 6,7 m, còn chỗ bấm E chỉ có ở bệ. Thêm `InteractionProxy` và hộp va chạm trên trụ, bấm E tại vật mở đúng câu hỏi của bệ. Phần thưởng, điều kiện và bản lưu không đổi; bệ cũ vẫn dùng được.
- Bản trước khi sửa: `SourceAssets/SceneBackups/C34Relief/`.

Đã kiểm: `PlaytestBot` `c3` 109 và `c4` 154 phép kiểm đều đạt, Console 0 lỗi. Bot giờ nhận cả hai vật bằng cách ngắm thẳng vào vật trên trụ. Hai lượt `c4` trước đó hỏng ở ca rọi giáp và ca bè P1; khi đo lại, Editor có đợt khựng khoảng 0,5 giây lúc cửa sổ đang được focus (RAM trống khoảng 1 GB), dài hơn khoảng ngắt 0,25 giây mà ca rọi giáp cho phép. Ảnh: `docs/qa/c34_arrow_passage/c3_phu_dieu_dang_nui.jpg`. Chưa chơi tay, chưa build.

## Dấu hiệu ô đất nâng được dưới hồ C4 — 16/12/2026

Người dùng yêu cầu một dấu nhỏ để biết đất nâng được. Nguyên nhân khó thấy: khi hồ ở mức Thấp, mặt nước vẫn cao hơn mặt ô 10 cm nên che kín ô ở mức 0.

- **Thêm:** `DauHieu_NangDat` dưới `Tile_P2_1`, `Tile_P3_1`, `Tile_P3_2` (scene 05): chỏm núi đá có vạch hổ phách ở bốn góc, viền sáng dâng lên khi An có Ấn Núi và ở trong 7 m. Ẩn khi ô đang chạy, đã nâng hoặc đã khóa. Không có collider, không đổi `EarthTile`.
- **Mã:** `Presentation/EarthTileHint`, `Editor/C34TileHint` (menu `Dau hieu o dat duoi nuoc (scene 05)`); nguồn `SourceAssets/C3C4/TileHint/`.
- **Sửa kèm:** phiến mũi tên `P3_GianDuoi` cũng bị lớp nước này che, nay nâng 12 cm để nhô khỏi mặt nước.
- **Đã kiểm:** `PlaytestBot` `c4` đạt 153 phép kiểm, Console 0 lỗi; trong lượt đó dấu ẩn khi từng ô được nâng. Ảnh trong Play Mode: `docs/qa/c34_arrow_passage/c4_dau_hieu_nang_dat.jpg`. Chưa chơi tay, chưa build.

## Mở rộng lối đi và phiến mũi tên C3, C4 — 16/12/2026

Người dùng giao mở rộng các lối đi giống ngách nhỏ và thêm mũi tên chỉ đường khắc đá theo bảng thiết kế 8 phiến.

- **Lối C4 P1 → P2:** khe lọt 1,5 → 3,8 m; lối men vách 2,5 → 3,6 m; thêm `Ledge_West_Landing`, khung cổng đá (chỉ là hình) và `Light_Passage_P1P2`. Cụm pha lê tím từng chắn miệng lối dời từ (−6,6; 10,6) sang (4,4; 10,5).
- **Cầu thang C3 P2 → P3:** 4,0 → 5,4 m; thêm `Light_Passage_P2P3`. Rễ cây không còn rủ xuống giữa lối ở cả hai chương.
- **Giữ nguyên bề rộng** hành lang đá lăn C3 P4 và các cửa có cổng, vì bề rộng thuộc câu đố.
- **Phiến mũi tên:** 14 phiến C3, 16 phiến C4 ở `World_Geometry/C34_ArrowSlabs`. Rãnh khắc thật, đáy rãnh là vật liệu riêng có Emission. Phiến không có collider riêng: mặt phiến cao hơn sàn 2,5 cm, An đi trên collider sàn cũ nên không vấp.
- **Mã mới:** `Editor/C34PassageArrows`, `Presentation/LanternGlowSlab` (phiến LanternReveal sáng khi Đèn Sen bật trong 5 m, chỉ đổi hình). Nguồn: `SourceAssets/C3C4/Arrow/`, vị trí đặt ở `placement.json`.
- Bản scene trước khi sửa: `SourceAssets/SceneBackups/C34PassageArrows/Before_2026-12-16/`.

Đã kiểm trong Editor Unity 6000.4.8f1:
- So collider và script trước/sau: C3 chỉ đổi 7 collider của cầu thang; C4 chỉ đổi 3 và thêm 1, thêm 2 `LanternGlowSlab`.
- `PlaytestBot` đạt: `c3` 108 phép kiểm, `c4` 153 (hai lượt). Console 0 lỗi. Sau lượt `c3` chỉ sửa thêm hình rễ cây, không đổi collider.
- Phiến LanternReveal: mức sáng 0 khi An ngoài 5 m, lên 1 khi vào trong, ở cả hai phiến.
- NavMesh scene 04 và 05 đã bake lại vào asset cũ (giữ GUID): phủ phần lối mới, quái vẫn đứng trên NavMesh, đi thông P1 → P2 (C4) và P2 → P3 (C3). Sau khi bake, `c3` 108 và `c4` 153 phép kiểm đều đạt, Console 0 lỗi.
- Ảnh: `docs/qa/c34_arrow_passage/`.

Còn lại:
- Chưa chơi tay, chưa build Windows, chưa đo FPS; chưa chạy lại `c3link`, `c4link`.
- Phiến `P3_GianDuoi` nằm ở đáy hồ C4 P3, chỉ thấy khi nước ở mức Thấp.
- Nếu sau `C34CaveRework.Apply` khung hình Editor đen và Console báo `ReflectionProbeManager` NullReference: mở scene trống rồi mở lại scene.

## Khối đá nâng và quái nhỏ C3, C4 — 16/12/2026

Người dùng giao thay khối đá nâng và ba loại quái nhỏ theo PDF "Kế Hoạch Thay Thế Khối Đá Nâng & Quái Vật Nhỏ Việt Nam".

- **Hình mới:** Khối Đá Nâng Đông Sơn – Tản Viên cho 19 ô C3 và 3 ô C4; Nghê Đá Hộ Vệ thay `HoVeDaNho_C3_*`; Hổ Đá Sơn Thần thay `HacAnh_C3_*`; Ma Trảo Thủy Ngầm thay `HacAnhNuoc_C4_*` và `HacAnhVoDa_C4_*` (thêm 4 mảnh giáp). Tất cả tự dựng, không dùng asset ngoài.
- **Cách gắn:** hình là con `Visual_KhoiDaNang` hoặc `VIS_Folk` của GameObject cũ. Tên, ID, vị trí, collider, máu, sát thương, NavMeshAgent không đổi.
- **Mã:** `EnemyBrain` nhận thêm `animatedHitbox` tùy chọn do Animation Event mở và đóng; để trống thì chạy như cũ. Mới: `EnemyAttackHitbox`, `FolkEnemyVisual`, `EarthTileVisual`, `FolkDebris`, `Editor/C34FolkSetup`, `Editor/C34FolkEffects`, `DevTools/FolkVisualProbe`.
- **Gameplay đổi theo PDF:** Nghê có thể choáng 4 giây; Hổ choáng 3 giây thay vì 4; vùng đánh của Hổ 1,8 × 1,2 m, của Ma Trảo dài 2,5 m. Bảng đầy đủ: [PLAN_STONE_TILE_AND_ENEMY_REWORK.md](../PLAN_STONE_TILE_AND_ENEMY_REWORK.md).
- Bản scene trước khi sửa: `SourceAssets/SceneBackups/C34FolkRework/Before_2026-12-16/`.

Đã kiểm trong Editor Unity 6000.4.8f1, Play Mode:
- `PlaytestBot` đạt: `c3` 108 phép kiểm, `c4` 153, `c3link`, `c4link`. Console 0 lỗi. `c3` và `c4` đã chạy lại trên bản cuối. Một lượt `c4` giữa chừng báo lỗi ở ca 8: bot đòi An được đưa về y > −0,3, còn `DeepWaterGuard` lấy mẫu chỗ khô mỗi 0,25 giây nên có lúc trả về giữa dốc (y = −0,82). Ngưỡng của bot quá chặt, chưa sửa.
- `FolkVisualProbe` đạt ở cả hai scene: mỗi loại quái ra 3 đòn, vùng đánh mở chậm hơn mốc báo đòn khoảng 0,02 giây, mỗi đòn trúng tối đa 1 lần, đóng khi choáng hoặc chết; vỏ giáp vỡ sau 1,5 giây Focus; khối lên đúng 1 m và 2 m; chỏm núi rút khi An đứng lên.
- Quái C1, C2 (2 con mỗi chương): đòn vẫn gây 15 máu ở 0,40 giây như trước.
- Ảnh so với PDF: `docs/qa/c34_enemy_tile/sosanh_*.jpg`.

Còn lại:
- Chưa chơi tay, chưa build Windows, chưa đo FPS.
- Bot `c1c2` dừng ở bước nhặt Linh chi đầu tiên vì tọa độ trong bot cũ hơn scene C1 đã commit; chưa sửa.
- `PlaytestBot.Showcase.cs` là tệp tạm để dự án biên dịch được: `PlaytestBot.cs` gọi `Showcase` và `EndShowcase` nhưng chưa có ai viết.

## Sửa kẹt dưới hồ C4 P2 khi Play thẳng scene — 16/12/2026

Người dùng báo không leo lại được từ đáy hồ P2 sau khi xả nước. Nguyên nhân: bấm Play thẳng ở scene 05 nên An không có Ấn Núi (để nâng `Tile_P2_1`) và Đèn Sen.

- **Sửa:** `GameSession` trong Editor tự cấp tiến trình các chương trước khi Play thẳng scene 04 hoặc 05, chỉ áp vào phiên chơi, không ghi bản lưu. Dữ liệu lấy từ `PlaytestBot.Chapter3Data/Chapter4Data`. Bản build không đổi.
- **Đã kiểm:** Play thẳng scene 05 có Ấn Núi và Đèn Sen, `Tile_P2_1` cho phép nâng, bản lưu không bị ghi. Đường leo lên đã đạt trong lượt bot `c4` cùng ngày, trước khi sửa mã này. Chưa thử lại bằng tay; chưa thử Play thẳng scene 04.

## Cải tạo đồ họa hang động C3, C4 — 16/12/2026

Người dùng giao thay toàn bộ hình môi trường 10 phòng của C3 và C4 theo PDF "Hướng Dẫn Cải Tạo Đồ Họa Hang Động Cổ Kính", giữ nguyên gameplay và bố cục.

- **Hình mới:** vách và vòm karst liền khối, tường đá xếp cổ có phù điêu, sàn phiến nứt, rêu có độ dày, dương xỉ, rễ, nhũ đá, đá tảng, vũng nước. Khối rune đẽo thô, khắc lõm thật. Bệ lửa đá có muội khói trên vách. Ánh sáng teal từ khe vòm, cam từ lửa. C3 giữ tông ấm, C4 giữ tông lam ngọc.
- **Cách gắn:** hình mới nằm ở `World_Geometry/C34_CaveRework` và `Lighting/C34_CaveRework_Light`, không có collider. Khối rune là con `Visual_RuneMonolith` của từng ô. Hình cũ chỉ bị tắt `MeshRenderer`, không xóa.
- **Đèn cũ đã chỉnh:** giảm đèn nền phòng và đèn hướng, chỉnh màu và độ sáng đèn lửa, tắt chùm sáng vàng cũ, đổi màu ambient và fog của riêng scene 04, 05.
- **Công cụ:** `Editor/C34CaveRework.cs`, `Editor/C34ReworkAudit.cs`, `SourceAssets/C3C4/Rework/`. Kế hoạch, bảng từng phòng và cách dựng lại: [PLAN_CAVE_GRAPHICS_REWORK.md](../PLAN_CAVE_GRAPHICS_REWORK.md).
- **Lưu ý:** lệnh `Rebuild scene 04/05` xóa lớp hình này. Sau khi dùng phải chạy lại menu `Tools/Son Doong/C3-C4/Ap lop hinh hang dong co`.
- Bản scene trước khi sửa: `SourceAssets/SceneBackups/C34CaveRework/Before_2026-12-16/`.

Đã kiểm trong Editor Unity 6000.4.8f1:
- So collider và script trước, sau: 176 collider ở C3 và 172 ở C4 không đổi. Khác biệt script duy nhất là màu chữ lưu đệm của `TXT_Chapter` (TextMeshPro).
- Play Mode, `PlaytestBot`: `c3` 108 và `c4` 153 phép kiểm đạt, không lỗi console từ game. Một lượt `c3` trước đó dừng ở `Tile_P2_1` do hết giờ chờ, trùng lúc đang chụp ảnh trong Editor; chạy lại không chụp thì đạt.
- Quét vùng đi được: đá hiển thị chỉ lấn khoảng 0,2 m trong góc tường.
- Ảnh cùng góc nhìn: `docs/qa/c34_cave_rework/before/` và `after/`.
- Một mẫu đo ở cổng C3 P1–P2, cửa sổ Game 1153 × 551, RTX 2050: khoảng 3,1 triệu tam giác, 207 draw call, 7 ms mỗi khung. Đây không phải benchmark.

Chưa kiểm: chơi tay, build Windows, FPS theo tuyến ở 1080p. Bộ FBX mới nặng khoảng 130 MB, cần cân nhắc Git LFS trước khi đưa lên kho.

## Chuyển động của An — 15/12/2026

Người dùng báo An bị ngửa ra sau khi hành động và động tác vung dao quá thô.

- **Nguyên nhân:** clip cũ viết tay bằng số và sai dấu trục gập lưng, nên động tác tương tác ngửa 18° ra sau. Đòn chém chỉ quay cánh tay, hông và chân đứng yên. Avatar của An còn khai `Hips` là xương `root` dưới sàn thay vì `pelvis`.
- **Sửa:** avatar ánh xạ `Hips = pelvis` (không đổi mesh, xương hay tỷ lệ). Thay 8 clip `AN_*` (hai nhát chém, đâm, lộn, trúng đòn, tương tác, cầm đèn, chết) bằng chuyển động từ Universal Animation Library 1 và 2 của Quaternius (CC0), giãn thời gian cho khớp nhịp cũ. Ba đòn chém bật IK chân. GUID clip và controller giữ nguyên.
- **PlayerAnimator:** bỏ đoạn code tự xoay cả người khi lộn và khi chết. Chém xong đứng yên thì An thu người về tự nhiên, bước đi thì ngắt ngay.
- **Đèn:** `LanternHandSocket` giữ đèn trong bàn tay trái ở mọi chương. C3 và C4 dùng đèn sen của C2 thay khối trứng tạm. Túi hông trong prefab đã ép sát người. Nếu dựng lại scene 04 hoặc 05, mở scene đó và chạy `Tools/Son Doong/Attach Lotus Lantern To Open Scene` rồi lưu.
- **Không đổi:** sát thương 0,15–0,30 giây, đòn 0,65 giây, lộn 0,45 giây, tốc độ đi, chạy và độ cao nhảy.
- **Công cụ:** `Editor/AnMotionSetup.cs`, `Editor/AnMotionCapture.cs`, `Tests/AnMotionProbe.cs`. `MeleeVisualSetup` không còn ghi đè clip chém. Nguồn và cách dựng lại: [SourceAssets/AnMotion](../SourceAssets/AnMotion/README.md). Bản trước khi sửa: `SourceAssets/AnMotionBackups/2026-12-15/`.

Đã kiểm trong Editor Unity 6000.4.8f1, Play Mode: [113 phép kiểm điều khiển và chiến đấu ở C1](reports/AnMotion_PlayMode_2026-12-15.json), bot chơi trọn C3 (108) và C4 (153) đều đạt. Trong các động tác đứng, thân ngửa nhiều nhất 6° (lúc kết thúc nhát chém thứ nhất). Ảnh: [dải động tác](images/an-motion-2026-12-15.png). `CharacterPolishSmokeProbe` được cập nhật ngưỡng tốc độ đi 5 m/s, quãng dừng, vị trí dao và bỏ qua bàn chế tác đã gỡ khỏi C1.

Chưa kiểm: chơi tay, bản build Windows, lượt chơi riêng C2. Chạy, đi và nhảy vẫn là clip Starter Assets cũ.

## Sửa lỗi thiếu prefab cột gió C2 — 15/12/2026

Người dùng yêu cầu sửa dứt điểm lỗi `VIS_Vefects_JadeUpdraft (Missing Prefab)` ở scene 03.

- **Nguyên nhân:** 7 cột gió dùng prefab Vefects nằm trong thư mục bị `.gitignore` loại. Kho GitHub công khai, còn giấy phép Vefects không cho đưa nguồn lên kho công khai, nên mọi máy clone từ Git đều thiếu prefab.
- **Sửa:** thay bằng hiệu ứng tự làm `Art/Chapter02Approved/JadeWind/PF_C2_JadeWind.prefab` (4 lớp hạt, 3 texture sinh bằng code), cùng kiểu trắng ngọc xoắn nhẹ. Scene 03 không còn phụ thuộc file ngoài Git. Lực nâng, collider, ID và điều kiện mở không đổi.
- **Công cụ:** `Editor/Chapter02JadeWindSetup.cs`, menu `Tools/Son Doong/Chapter 02 Approved/Rebuild Jade Wind`. Công cụ Vefects cũ chuyển vào `SourceAssets/Archive/C2WindVefects_2026-12-15/` để không cài lại lỗi. Bản scene trước khi sửa ở `SourceAssets/SceneBackups/C2JadeWind/2026-12-15/`.
- Sửa 4 cảnh báo biên dịch ở `C34ArtLibrary`, `Chapter01RevisionArt`, `Chapter01EnvironmentSetup`. Gỡ ngoại lệ "lỗi đã biết" trong `PlaytestBot.Chapter3.cs`.

Đã kiểm trong Editor Unity 6000.4.8f1: 6 scene và 136 prefab không thiếu prefab, script hay material của MeshRenderer; [Play Mode cột gió](reports/C2_JadeWind_PlayMode_2026-12-15.json) đạt 45 kiểm tra; `c3link` qua C1, C2, C3 với 0 lỗi console. Ảnh: [cột gió mới](images/c2-jade-wind-0-2026-12-15.png). Chưa build Windows, chưa đo FPS.

## Gameplay Chương 4 — 15/12/2026

Người dùng giao triển khai gameplay C4. Scene `05_SongNgamThuyTinh` chơi được từ cổng C3 tới thẻ kết Chương 4 theo `spec/chapters/C4_Thuy_Tinh.md`. C5 chưa có.

- **Đã có:** Ngọc Nước và đền đổi ba mực nước, bè nổi, xử lý nước sâu (−10 máu, về chỗ khô), hai cần gạt và cửa van, Triều Ngầm, chìa và ổ chìa, 3 Hắc Ảnh Nước trồi lên, 2 Hắc Ảnh Vỏ Đá phải rọi đèn vỡ giáp, trùm Thuồng Luồng, 5 bia, 4 bệ câu hỏi, 3 mảnh Vành Sóng, phục dựng, lời và 3 câu hỏi của Thủy Tinh, thẻ hòa giải, nhiệm vụ, 3 mốc lưu, HUD chương.
- **Mã mới:** `Scripts/Chapters/C4/`, `Editor/Chapter04Data.cs`, `Editor/Chapter04GameplaySetup.cs`, `Scripts/DevTools/PlaytestBot.Chapter4.cs` (chỉ chạy trong Editor). Dữ liệu ở `Data/Chapters/C4`, `Data/Knowledge/*c4*`, `Data/Enemies/ED_HacAnhNuoc`, `ED_HacAnhVoDa`, `ED_ThuongLuong`.
- **Mã dùng chung đã sửa:** WorldIds, GameSession, SaveService, RewardService, ChapterMemoryNotes, JournalPanel, InventoryPanel, SoundscapeRuntime, EnemyHealth (thêm `Heal`). Save vẫn schema 4; mực nước nằm ở `WorldSnapshot.ints`.
- Scene 05 đã vào Build Settings, có NavMesh riêng. Dựng lại bằng `Tools/Son Doong/C4 Gameplay/Rebuild scene 05 (art + gameplay)`; lệnh này ghi đè chỉnh tay trong scene 05. Bản trước gameplay ở `SourceAssets/SceneBackups/C4Gameplay/BeforeGameplay_2026-12-15/`.

Đã kiểm trong Editor Unity 6000.4.8f1, Play Mode, bằng `PlaytestBot`:
- `c4`: một lượt liền mạch từ P1 tới thẻ kết, 153 phép kiểm đạt, 0 lỗi console, phủ 8 ca nghiệm thu của spec (ca 7 dừng ở thẻ kết vì chưa có `06_TrucLinhMach`). Bot đẩy An bằng vận tốc và gọi thẳng tương tác, sát thương, đèn; không dùng bàn phím, chuột.
- `c4link`: qua cổng C3 sang C4, giữ tiến trình; phím giả lập đi tới và đổi được mực nước ở P1.
- Hồi quy: `c3` 108 phép kiểm đạt; `c3link` nạp C1, C2, C3 đạt. Cảnh báo thiếu prefab Vefects của scene 03 đã được sửa ở mục trên.

Khác spec:
- Mực nước và vài vị trí đã đổi để An (nhảy 1,2 m, không bơi) đi được. Số liệu ở mục "Khác biệt khi triển khai" của spec C4.
- Đền đấu trường nằm ở đảo giữa vực, không ở rìa tây. Nước rút giữ 7 giây thay vì 6.
- Cổng cuối hiện thẻ kết Chương 4 vì chưa có C5.
- Nguồn kiến thức C4 gồm trang học liệu, Wikipedia, trang du lịch và một trang Bảo tàng Lịch sử quốc gia. Bài của VNU về thạch nhũ chỉ xem qua kết quả tìm kiếm. Nên đối chiếu lại trước khi công bố.

Lưu ý: lần đầu nhìn vào một khu trong Editor, tường có thể hiện màu xanh lơ phẳng vài giây. Hiện tượng hết khi chạy lại và khớp với tùy chọn biên dịch shader bất đồng bộ đang bật của Editor; chưa đối chứng trên bản build.

Chưa kiểm: chơi tay toàn chương, đánh trùm bằng input thật, độ khó, thời lượng 10–15 phút, build Windows, FPS.

## Gameplay Chương 3 — 15/12/2026

Người dùng giao triển khai gameplay C3 trước; C4 vẫn chỉ có đồ họa. Scene `04_ThanhDaSonTinh` chơi được từ cổng C2 tới thẻ kết Chương 3 theo `spec/chapters/C3_Son_Tinh.md`.

- **Đã có:** Ấn Núi nâng ô đất mức 0/1/2, câu đố dáng núi, 5 bia và 4 bệ câu hỏi, 3 mảnh Vành Núi, 2 Hắc Ảnh và 2 Hộ Vệ Đá Nhỏ, Hành Lang Đá Lăn, trùm Rết Đá, phục dựng, lời và 3 câu hỏi của Sơn Tinh, nhiệm vụ 9 bước, 3 mốc lưu, HUD chương.
- **Mã mới:** `Scripts/Chapters/C3/`, `Scripts/Presentation/StateVisual.cs`, `Editor/Chapter03Data.cs`, `Editor/Chapter03GameplaySetup.cs`, `Scripts/DevTools/PlaytestBot.Chapter3.cs` (chỉ chạy trong Editor). Dữ liệu ở `Data/Chapters/C3`, `Data/Knowledge/*c3*`, `Data/Enemies/ED_HoVeDaNho` và `ED_RetDa`.
- **Mã dùng chung đã sửa:** WorldIds, WorldStateStore, SaveService, GameSession, ChapterExit, InteractionScanner, QuizSequence, RewardService, ChapterMemoryNotes, EnemyBrain, EnemyPresentation, SoundscapeRuntime, InventoryPanel, JournalPanel. Save vẫn schema 4; mức ô đất nằm ở `WorldSnapshot.ints`.
- Scene 04 đã vào Build Settings. Dựng lại bằng `Tools/Son Doong/C3 Gameplay/Rebuild scene 04 (art + gameplay)`; lệnh này ghi đè chỉnh tay trong scene 04.

Đã kiểm trong Editor Unity 6000.4.8f1, Play Mode, bằng `PlaytestBot`:
- `c3`: 108 phép kiểm đạt, 0 lỗi, phủ 8 ca nghiệm thu của spec. Ca này đẩy An bằng vận tốc, gọi thẳng tương tác, sát thương và đèn; không dùng bàn phím, chuột.
- `c3link`: nạp C1, C2 và đi qua cổng C2 sang C3, giữ tiến trình. Phím E giả lập nâng được ô đất, chuột trái giả lập hạ đủ 4 địch ở P4.
- (Đã sửa, xem mục đầu.) Scene 03 báo thiếu prefab `VIS_Vefects_JadeUpdraft` (7 cột gió). Gói này bị `.gitignore` loại vì giấy phép nên máy này không có. Scene 03 không bị sửa trong lượt này.

Khác spec hoặc cần quyết định:
- Hang của Rết Đá là 2 lỗ phía đông và 2 lỗ phía tây, không phải bốn hướng.
- Ô đấu trường vỡ khi Rết Đá đâm vào, để lộ đầu cho An đánh.
- Vùng bẫy đá lăn bao cả hốc tránh.
- Khi làm C3, cổng cuối hiện thẻ kết Chương 3; từ lượt C4 cổng này mở scene 05.
- Nguồn kiến thức C3 là Wikipedia, trang học liệu và trang du lịch, yếu hơn nguồn bảo tàng của C1/C2. Nên đối chiếu lại trước khi công bố.

Chưa kiểm: chơi tay toàn chương, đánh trùm bằng input thật, độ khó, thời lượng 10–15 phút, build Windows, FPS.

## Đồ họa Chương 3 và Chương 4 — 15/12/2026

Người dùng giao dựng toàn bộ đồ họa C3/C4 theo hồ sơ PDF 30 trang. Đã có hai scene dựng hình: `04_ThanhDaSonTinh` (P1–P5) và `05_SongNgamThuyTinh` (P1–P5). **Đây là lượt đồ họa, gameplay C3/C4 chưa có.**

- Dựng mới 61 model, texture, material, hiệu ứng, HUD chương, hai trùm ở dạng trưng bày và hai tượng thần 3,8 m. Quái dùng Golem C1 tỷ lệ 0,6 và Ghost A08 với material riêng. Không sửa prefab An hay tài nguyên C1/C2.
- Kế hoạch, số liệu và mục chưa kiểm: `docs/PLAN_GRAPHICS_CHAPTER_3_4.md`. Nguồn asset: `docs/CHAPTER03_04_ASSET_CREDITS.md`. Ảnh đối chiếu với PDF: `docs/qa/c3c4/sosanh_hinh*.jpg`.
- Công cụ dựng ở menu `Tools/Son Doong/C3-C4 Graphics`. Chạy lại sẽ ghi đè hai scene.

Đã kiểm trong Editor Unity 6000.4.8f1: Play Mode cả hai scene không có lỗi game; không thiếu material hoặc script; script di chuyển An theo từng đoạn không rơi xuyên sàn, và chỉ dừng ở các cửa đang đóng.

Còn lại:
- (Cả C3 và C4 đã có gameplay, Build Settings và NavMesh ở các mục trên; danh sách dưới là hiện trạng lúc xong lượt đồ họa.) Script cơ chế: ô đất, đền nước, bè, cần gạt, cửa van, hai bẫy, AI trùm và quái, quest C3/C4. Vì chưa có quest, ô mục tiêu đang hiện "Chương đã hoàn thành".
- HUD chương mặc định tắt, chờ script bật.
- Scene chưa vào Build Settings. Chưa build Windows, chưa đo FPS, chưa chơi tay, chưa bake NavMesh.
- C4 có 92 đèn và khoảng 860 nghìn tam giác toàn cảnh, nên đo hiệu năng trước khi thêm nội dung.

## Spec bẫy C3/C4 và hồ sơ thiết kế cho AI — 15/12/2026

Người dùng duyệt hai cơ chế mới, đã ghi vào spec. Đây vẫn là thiết kế, chưa có code hay scene:
- **C3 Hành Lang Đá Lăn** ở P4, mục 3b của `spec/chapters/C3_Son_Tinh.md`. P4 chia thành sảnh Hộ Vệ, hành lang rộng 3 m có 3 ô làn `Tile_P4_L1..L3` và hốc tránh, và sân cuối. Thêm `RollingBoulderTrap`, ID `tile:c3_tile_p4_l1..l3` và ca kiểm thử 8.
- **C4 Triều Ngầm** ở P3, mục 2b của `spec/chapters/C4_Thuy_Tinh.md`. Mức nước Thấp tự dâng về Giữa sau 10 giây; mức Thấp không bao giờ được lưu. Thêm bậc Ấn Núi `Tile_P3_1/2`, ID `tile:c4_tile_p3_1/2` và ca kiểm thử 8.

Đã tạo `docs/Bao_cao_thiet_ke_C3_C4_cho_AI.docx`, 32 trang, 42 hình. Hồ sơ gồm ngữ cảnh game, những gì C1/C2 đã làm, kịch bản và bố cục C3/C4, kho asset kèm giấy phép, ràng buộc và danh sách sản phẩm cần giao. File dùng để giao việc thiết kế hình ảnh C3/C4 cho AI.

Có 23 ảnh mới chụp từ `02_HangLinhMach` và `03_GiengTroiChimLac`, lưu ở `Builds/C3C4DesignBrief/shots/`. Ảnh chụp trong Edit Mode bằng camera URP tạm có cờ HideAndDontSave và tắt occlusion culling; sau khi chụp, cả hai scene vẫn ở trạng thái không dirty. Script tạo file Word ở `Builds/C3C4DesignBrief/build_brief.js`.

Chưa kiểm: ảnh Edit Mode không có hậu kỳ Play Mode. C3/C4 chưa triển khai, và thông số hai bẫy cần chơi thử để chỉnh.

## Chuyển động lướt né của An — 27/11/2026

Đã chỉnh clip `AN_Roll` trên rig nhà khảo cổ của An. Cú lộn có nhịp hạ thân, đưa một vai và gối tới trước, thu người rồi duỗi chân đứng lại. Đường cong Humanoid gồm chuyển động thân và điểm đặt riêng của hai bàn chân. Xoay phần hình ảnh tăng tốc khi thu người rồi chậm lại trước khi đứng. Animator vào và ra trạng thái Roll nhanh hơn, còn lớp tay cầm đèn nhường chỗ cho cú lộn. Clip giữ GUID và thời lượng 0,45 giây. PlayerMotor và luật lướt như quãng đường, thể lực và cửa sổ né giữ nguyên.

Đã biên dịch với Unity 6000.4.8f1 và lấy mẫu trạng thái Roll trên prefab An trong Play Mode C2. Clip có 29 đường cong. Trong các mốc đo, phần thân hạ trong lúc thu người rồi trở lại độ cao ban đầu, hai chân tách nhịp khi lấy đà và hạ xuống khi kết thúc. Console hiện có 0 lỗi. Phép thử điều khiển trạng thái animation và pha lộn bằng script. Chưa thử phím né và tiếp xúc mặt đất bằng chơi tay.

## Con lăn chuyển góc thứ nhất và thứ ba — 27/11/2026

C1 và C2 dùng hai góc nhìn. Lăn lên để vào góc thứ nhất ở tầm mắt An khoảng 1,82 m. Lăn xuống để trở về camera góc thứ ba với khoảng cách gốc 4 m. Lăn tiếp ở cùng phía giữ góc hiện tại. Cinemachine giữ hướng ngắm và xử lý va chạm như trước. Các phần thân có da của An chỉ đổ bóng trong góc thứ nhất và hiện lại khi về góc thứ ba. Con lăn UI giữ binding riêng khi mở bảng.

Play Mode C1/C2 đã kiểm bằng giá trị cuộn giả lập truyền vào bộ điều khiển. Camera Main ở cách điểm tầm mắt dự kiến 0,008 m, chín renderer chuyển sang chỉ đổ bóng và phục hồi đúng chế độ khi trở về góc thứ ba. Hướng ngắm, rig 4 m và near clip gốc trở về đúng cấu hình. Khi mở túi, action cuộn gameplay tắt và action cuộn UI vẫn bật. Chưa thử bằng con lăn vật lý trong môi trường này.

## Con lăn đổi tầm nhìn camera — 26/11/2026

C1 và C2 có ba mức camera góc nhìn thứ ba. Lăn lên để đưa camera gần An, lăn xuống để lấy khung cảnh rộng hơn. Mức mặc định là 4 m, gần 2,72 m và rộng 6,20 m trên camera hiện tại. Camera chuyển mượt và tiếp tục dùng chống xuyên vách của Cinemachine. Điều khiển xoay, lock-on và Focus đi qua cơ chế hiện có. Con lăn của UI tiếp tục hoạt động khi gameplay tắt.

Đã kiểm binding Gameplay/CameraZoom trỏ tới trục dọc con lăn. Play Mode C1/C2 kiểm bằng trục chuột giả lập và truyền giá trị vào bộ điều khiển camera. Các phép thử đạt cho ba mức, giới hạn hai đầu và tách input khi mở túi. Editor mất focus trong môi trường điều khiển nên chưa thử con lăn vật lý trong Game View. Console không có lỗi mới. Editor trở về menu sạch.

## Dọn các gói môi trường và VFX — 26/11/2026

Đã kiểm 3.677 tài nguyên trong Unity 6000.4.8f1, gồm 54 scene và 197 prefab trước khi dọn. Phạm vi gồm 12 thư mục trong ảnh, cùng ba tài liệu Readme mẫu có tham chiếu đến TutorialInfo. Đối chiếu dependency Unity từ 2.878 mục dự kiến giữ lại, GUID trong văn bản tuần tự hóa, cấu hình, đường dẫn dựng cảnh và tài nguyên của importer. Phần URP trong Settings, lõi TextMesh Pro và các asset gắn nhãn bundle của Eric VFX được giữ theo vai trò hiện có. Vefects giữ đường dẫn gốc và quy tắc Git hiện hành. Giữ prefab/nguồn cột gió, đuốc, sương, Hộ Vệ và VFX đòn đánh.

Đã xóa 798 tệp không còn dùng, tổng 597.329.130 byte tính cả .meta. Nhóm chính gồm nguồn Dungeon Modular Pack, mẫu Kevin Iglesias, Unity Particle Pack, bản mẫu URP và phần ví dụ TextMesh Pro. Biên dịch phát hiện một script camera của AURW vẫn được UI editor của gói dùng trực tiếp. Đã khôi phục script cùng GUID từ bản sao lưu. Danh sách đã xóa cuối cùng nằm trong `Builds/VendorCleanup-2026-11-26/deleted.tsv`. Bản sao lưu `removed-assets.zip` được kiểm SHA-256 và có cả mục camera đã khôi phục.

Sáu gói còn dùng được chuyển vào `Assets/_Project/Art/Vendor/Imported/`, gồm Dungeon Modular Pack, Eric VFX Studio, Fog Particles, Kevin Iglesias, Phantom Studios và UnityTechnologies. Chuyển 184 tài nguyên bằng AssetDatabase, giữ GUID và đường dẫn nội bộ của từng gói. Cập nhật sáu công cụ dựng cảnh và kiểm thử. Dọn 87 thư mục rỗng, gồm Screenshots. Công cụ chụp ảnh sẽ tạo lại thư mục khi cần. Các đường dẫn trước/sau ở `Builds/VendorCleanup-2026-11-26/moves-applied.tsv`.

Sau khi dọn, Unity phân giải đúng cả 2.879 GUID còn lại và khớp dependency của 275 tài nguyên, gồm scene, prefab, Resources và các mục đã chuyển. Bốn khóa Resources và 11 prefab/model kiểm riêng đều tải được. Các nhãn asset bundle đã giữ khớp bản gốc. Tuyến build cùng Resources vẫn có 1.916 đường dẫn dependency.

Play Mode mở được menu và hai chương. Cả C1 và C2 có đủ 3 Lá cẩm và 3 Linh chi với hình hiện hành. C2 có đủ 7 cột và 7 cụm Vefects. Console sau bản sửa có 0 lỗi mới. Build Windows x64 thành công với 0 lỗi và 485 cảnh báo. Tệp kiểm thử ở `Builds/VendorCleanup-2026-11-26/Windows/SonDoong.exe`. Editor được trả về menu sạch ở Edit Mode. Phép thử bao phủ khởi chạy, tải scene và kiểm tham chiếu của hiệu ứng. Chưa chơi tay toàn tuyến.

## Dọn các gói nguồn A01–A24 — 26/11/2026

Đã kiểm 9.550 tài nguyên bằng Unity 6000.4.8f1, gồm 57 scene và 369 prefab. Truy dependency theo GUID từ scene, prefab, asset ngoài các gói được giao, tài nguyên nạp động và công cụ dựng cảnh. Kiểm thêm GUID trong tệp tuần tự hóa, nguồn giấy phép và tệp đi cùng importer. Đã dùng AssetDatabase chuyển 15 gói chứa 298 tài nguyên cần giữ. Gói điều khiển và animation A01 ở `Assets/_Project/Animations/Vendor/Imported/`. Các gói model, môi trường và vật phẩm ở `Assets/_Project/Art/Vendor/Imported/` cùng cấu trúc nội bộ. Các bản A21/A22 đã nằm dưới `Art/Vendor/` từ lượt trước.

Trong C1/C2, bỏ 28 object hình hoặc đèn cũ đã tắt bên dưới các điểm nhặt. Ba điểm Linh chi của scene preview chuyển từ mẫu Mushroom_2 sang cụm nấm hiện tại. C1 và C2 giữ ba Lá cẩm, ba Linh chi, các ID vật phẩm/điểm nhặt và collider. Model Plant_2 tiếp tục được dùng cho mẫu Lá cẩm hiện hành và cảnh quan. Các asset còn được prefab hoặc scene thử tham chiếu vẫn được giữ.

Đã xóa 5.867 tệp nguồn sau khi kiểm dependency từ 3.683 tài nguyên sẽ giữ lại. Dung lượng ra khỏi Assets là 1.124.901.666 byte tính cả .meta. Bản sao lưu được kiểm SHA-256, kèm đường dẫn khôi phục tại `Builds/PackCleanup-2026-11-26/removed-assets.zip`. Các scene trước khi bỏ hình cũ ở `Builds/PackCleanup-2026-11-26/BeforeHerbs/`, bảng đường dẫn chuyển ở `Builds/PackCleanup-2026-11-26/moves.tsv`.

Dọn thêm 6 tệp cũ của Lá cẩm/Linh chi gồm hai định nghĩa IT_, ba vật liệu và một icon. Tổng cộng xóa 5.873 tệp tài nguyên và 46 thư mục rỗng. Dung lượng giảm 1.124.931.699 byte tính tệp tài nguyên và meta đi kèm. Bản sao lưu sáu tệp ở `Builds/PackCleanup-2026-11-26/old-herb-assets.zip`. Các GUID còn lại (3.677) phân giải đúng. Đối chiếu dependency theo GUID cho 589 tài nguyên, gồm tất cả scene/prefab còn lại, tài nguyên đã chuyển và mục Resources. Bốn khóa Resources của game đều tải được. Có 1.916 dependency thuộc tuyến build và bốn khóa này, không thấy GUID đã xóa.

Play Mode sau khi dọn đã mở qua Boot vào menu rồi tải trực tiếp C1 và C2. Cả hai chương đọc đúng nhạc, bảng âm, UI và mixer. An dùng AC_An và mỗi chương hiển thị đủ 3 Lá cẩm, 3 Linh chi. Console ghi 0 lỗi mới. Phiên thử bao phủ khởi chạy/chuyển scene và hình vật phẩm. Chưa chơi tay toàn tuyến.

Build Windows x64 thành công với bốn scene, 0 lỗi và 485 cảnh báo. BuildReport ghi 333.027.153 byte, giảm 1.140.496 byte so với bản build của lượt sắp xếp trước. Tệp kiểm thử ở `Builds/PackCleanup-2026-11-26/Windows/SonDoong.exe`. Editor đã về menu sạch ở Edit Mode.

## Sắp xếp và dọn tài nguyên Unity — 26/11/2026

Đã chuyển 76 tệp/thư mục gốc qua Unity AssetDatabase, tương ứng 850 tài nguyên trước khi dọn. Trong `Assets/_Project/`, `Art` chứa mesh, model, texture môi trường và nguồn A21/A22; `Materials` chứa vật liệu theo chương/nhóm; `Animations` chứa clip, controller và override; `Prefabs` chứa mẫu C1/C2 và UI dùng chung; `UI` chứa sprite, font và icon. `Audio` chứa clip, mixer và nguồn audio bên thứ ba; `Data/Audio` chứa hai bảng âm. Cập nhật các đường dẫn trong 47 tệp công cụ. Asset và `.meta` đi cùng nhau, giữ GUID và bốn khóa tải `Resources`.

Trước khi xóa, Unity 6000.4.8f1 kiểm 9.727 tài nguyên, gồm 57 scene và 369 prefab. Đối chiếu đường dẫn, GUID tuần tự hóa, dependency importer, `Resources`, nhãn bundle và công cụ nạp theo tên. Play Mode mở menu qua Boot rồi tải C1 và C2 để kiểm UI, mixer, bảng âm, nhạc và Animator của An. Sau khi ghi và kiểm SHA-256 của bản sao lưu (kể cả `.meta`), xóa 176 biến thể âm A32/A33/A34/A39 và `Assets/AllModels.blend` trùng SHA-256 với bản còn lại trong gói A11. Tổng cộng 41.746.763 byte (39,81 MiB) ra khỏi `Assets`. Bản sao lưu và bảng đường dẫn nằm ở `Builds/AssetOrganization-2026-11-26/unused-assets-verified.zip` và `Builds/AssetOrganization-2026-11-26/moves.tsv`.

Sau khi dọn, 9.550 GUID còn lại phân giải đúng. So khớp dependency theo GUID cho 1.200 tài nguyên bao gồm mọi scene, prefab, mục `Resources`, mục gắn nhãn bundle và các tài nguyên đã chuyển và được giữ lại; tuyến build và tài nguyên nạp động vẫn có 1.921 đường dẫn dependency, cả bốn khóa nạp được. Giữ cây gói 3D và VFX có quan hệ importer/đường dẫn nội bộ, cùng scene thử, bản phục hồi và nguồn tác giả. Mục ngoài nhóm đã xác minh vẫn cần đối chiếu workflow trước khi dọn.

Build Windows x64 với bốn scene thành công, 334.167.649 byte, 0 lỗi và 492 cảnh báo, chủ yếu cảnh báo shader ConvGeneric và API cũ. Tệp kiểm thử cục bộ ở `Builds/AssetOrganization-2026-11-26/Windows/SonDoong.exe`. Đã kiểm lại Play Mode sau khi dọn: menu, C1 và C2 đọc đúng bảng âm, nhạc, UI và mixer; An hiện mesh và chạy AC_An ở cả hai chương. Console có 0 lỗi mới. Editor trở về scene menu sạch ở Edit Mode. Phép thử bao phủ khởi chạy và chuyển scene; chưa chơi tay toàn tuyến.

## Âm thanh từ menu đến hết C2 — 26/11/2026

Đã bổ sung 21 tệp âm thanh và cấu hình bảng âm theo chương. Menu phát **Dark Shrine Loop**. C1/C2 chuyển nhạc khám phá sang nhạc giao chiến khi AI vào trận và phát **Rising Moon** ở màn kết. Hai chương có bước chân và tiếp đất đã có, chém, lộn né, bật và Focus đèn, nhặt đồ, chế và dùng Túi sơ cứu, mở/đóng giao diện, lưu ở điểm lửa, cửa đá, phản hồi câu đố, phục dựng, thắng và thua. C1 giữ ba âm trống và có tiếng Hộ Vệ quét/nện. C2 giữ ba cao độ chuông và cột gió, thêm âm Hắc Ảnh ném/va chạm và Chim Lạc vỗ cánh, quạt gió, lao/đáp, choáng. Đặt tám nguồn lửa/nước 3D trong hai scene. [Nguồn và giấy phép](AUDIO_JOURNEY_CREDITS.md).

Giữ Master/Music/SFX. Các hiệu ứng 3D dùng tối đa 12 nguồn tái sử dụng, được dừng khi chuyển scene. Tiếng cửa phát lúc mở/đóng hoặc xóa phong ấn. C2 dùng đúng bảng âm cả khi mở thẳng scene để thử. Cơ chế và thông tin lưu giữ nguyên.

Unity 6000.4.8f1 compile đạt. Play Mode xác nhận nhạc menu, 35 cue có clip ở C1, 38 ở C2, 4 nguồn môi trường 3D mỗi chương, nhạc đấu trường khi kích hoạt AI Chim Lạc, nhạc màn kết ở cả hai chương và UI có tiếng khi thế giới tạm dừng. Đã gọi tương tác trống và sát thương An thật ở C1. Đo peak đầu ra menu 0,04250 và nhạc kết C1 0,02222 trong các cửa sổ 1.024 mẫu. Console không có lỗi mới kể cả khi đóng C1. Hai lỗi `WorldAudio_Door` trước lượt này còn trong lịch sử và compiler báo cảnh báo API cũ. Editor trở về Boot sạch. Kiểm trận và kết dùng kích hoạt AI và thẻ kết trong phiên thử. Bỏ qua Chơi mới vì có tệp lưu. Chưa chơi tay liền mạch hai chương, nghe cân âm trên loa/tai nghe hoặc chạy bản Windows.

## Tượng kết C1–C2 và boss Chim Lạc — 26/11/2026

- **C1, Đàn Kim Quy:** tượng đồng xanh, khảm mặt trời trên mai và bệ đá khắc sóng. Tượng đứng sau bệ Trống Đồng 3,95 m. Collider tương tác của bệ giữ vị trí cũ. Collider của tượng cũ được thay bằng hộp chặn khớp chân bệ tượng mới. Ánh vàng trên mai bật khi phục dựng. [Ảnh trong Unity](images/c1-kim-quy-statue-in-game-2026-11-26.png).
- **C2, Đỉnh Tổ Chim:** tượng Chim Lạc Thần dùng dáng thu cánh, cùng mỏ dài, cổ cong, đồng patina và khảm mặt trời với boss. Chuyển tượng và điểm ngắm Vấn Đáp sang bên cạnh bệ phục dựng, trên nền cao độ 18 m. Tượng hiện sau `c2_relic_restored` và vẫn dùng `QuizSequence` hiện có. [Ảnh tượng](images/c2-chim-lac-statue-in-game-2026-11-26.png).
- **Boss C2:** cánh, cổ và đuôi chuyển động theo trạng thái AI, với thế đậu, quạt gió, mở cánh trước khi lao, thu cánh khi lao và gục đầu khi choáng. Thanh máu, sao choáng, VFX đòn, hitbox, Focus và root do gameplay hiện có điều khiển. [Ảnh boss](images/c2-chim-lac-boss-in-game-2026-11-26.png).

Ba mẫu dựng trực tiếp trong Blender từ bản vẽ của dự án. Tệp nguồn và script xuất ở `SourceAssets/Models/EndingStatues/`. FBX, vật liệu URP Lit và texture patina 1K ở `Assets/_Project/Art/EndingStatues/`. Unity đọc LOD0/LOD1 lần lượt là 7.104/3.338 tam giác cho Kim Quy, 7.198/3.382 cho tượng Chim Lạc và 9.178/4.310 cho boss. Mép chạm và hoa văn là cách điệu hư cấu lấy cảm hứng Đông Sơn.

Unity 6000.4.8f1 biên dịch đạt. Play Mode kiểm đèn C1 theo cờ phục dựng, tượng C2 trước/sau phục dựng, bệ C2 chạm sàn và ray hướng vào collider Vấn Đáp. Kiểm các dáng boss bằng cách đặt trạng thái trong phiên thử và gọi kích hoạt AI thật để quan sát bay đến cột rồi quạt gió. Ảnh chụp bằng camera tạm trong các scene thật, với cờ phục dựng và tư thế boss đặt để kiểm hình. Khi dừng C1 tái hiện lỗi dọn `WorldAudio_Door` đã ghi từ trước. Editor trở về Boot sạch. Chưa chơi tay trọn hai đoạn kết hoặc chạy Windows build.

## Menu chính theo bản vẽ đã duyệt — 26/11/2026

Đã lưu bố cục mới vào `01_MainMenu.unity`. Menu dùng nền minh họa tĩnh tách từ bản vẽ đã duyệt, với cổng đá, ánh giếng trời và Lồng Đèn Sen. Canvas có bốn nút thật, các trạng thái rê chuột, chọn và vô hiệu. Khi có bản lưu hợp lệ, menu chọn Tiếp tục. Khi chưa có bản lưu, menu làm mờ Tiếp tục và chọn Chơi mới. Khi mở Cài đặt hoặc hộp xác nhận từ menu, lựa chọn bàn phím chuyển sang hộp thoại và trở lại nút trước đó khi đóng. Font Noto Serif và bản giấy phép SIL OFL 1.1 nằm trong `Assets/_Project/Art/UIApproved/MainMenu/`. [Bản duyệt](images/main-menu-proposal-2026-11-26.png) · [Ảnh menu trong Unity](images/main-menu-applied-title-2026-11-26.png) · [Ảnh Cài đặt](images/main-menu-applied-settings-2026-11-26.png) · [Nguồn Google Fonts](https://github.com/google/fonts/tree/main/ofl/notoserif).

Play Mode Unity 6000.4.8f1 ở 1920×1080. Đã kiểm Boot vào menu, trạng thái chưa có bản lưu, điều hướng dọc, mở/đóng Cài đặt và chuyển lựa chọn khi hủy hộp xác nhận. Nút Chơi mới đã mở `02_HangLinhMach` tới trạng thái Playing trong phiên không có tệp save. Compile đạt. Khi dừng Play sau khi vào C1, Console ghi lại lỗi dọn `WorldAudio_Door` đã biết và còn các cảnh báo biên dịch từ mã cũ. Editor trở về `00_Boot` sạch. Chưa chạy nhánh Tiếp tục với bản lưu hợp lệ hoặc build Windows. Công cụ dựng lại menu ở `SourceAssets/Tools/ApplyMainMenuConcept.cs`.

## Giao diện HUD, Túi đồ, Cài đặt đã duyệt — 26/11/2026

Người dùng đã duyệt cả ba mẫu giao diện và xác nhận lỗi W + Focus của An đã hết khi chơi thật ở C1/C2. Đã áp phong cách đá ngọc/đồng/chữ ngà lên menu chính, HUD, Túi đồ, tạm dừng, Cài đặt và các hộp xác nhận trong `PF_AppRootUI`, scene C1 và C2. HUD có biểu tượng Máu/Thể lực/Đèn, ô nhanh Túi sơ cứu, tâm ngắm đổi sáng/kích thước khi Focus; C2 thêm tên chương trên thẻ nhiệm vụ. Túi giữ 12 ô, hiện icon vật phẩm chọn và hình Túi sơ cứu cạnh công thức. Các nút và thanh Cài đặt giữ binding runtime cũ. Bản áp dụng có thể chạy lại bằng `SourceAssets/Tools/ApplyApprovedUI.cs`; asset mới kèm `.meta` ở `Assets/_Project/Art/UIApproved/`. [Mẫu đã duyệt, ảnh áp dụng và giới hạn](UI_HUD_PROPOSAL_2026-11-19.md).

Unity 6000.4.8f1 Play Mode 1920×1080: [C1 HUD](images/ui-applied-02_HangLinhMach-hud-2026-11-26.png), [C2 HUD](images/ui-applied-03_GiengTroiChimLac-hud-2026-11-26.png), [C2 Túi đồ](images/ui-applied-03_GiengTroiChimLac-inventory-2026-11-26.png), [C1 Cài đặt](images/ui-applied-02_HangLinhMach-settings-2026-11-26.png). [Probe C1](reports/UI_Approved_Runtime_02_HangLinhMach_2026-11-26.txt) và [probe C2](reports/UI_Approved_Runtime_03_GiengTroiChimLac_2026-11-26.txt) đều xác nhận 12 slot, Focus ring, icon Túi sơ cứu, Open/Close Túi và Cài đặt, Master/Music/SFX có binding. So với bản sao trước UI, C1 thêm 13 GameObject, C2 thêm 17, số collider giữ nguyên (553 và 153 theo các loại đếm trong YAML). Sau áp dụng, Editor ở Boot sạch, Play tắt, compile đạt và Console hiện thời 0 error/0 warning. Chưa kiểm chơi tay toàn bộ điều hướng menu, màn hình khác 16:9 hoặc Windows build.

## An Focus và mẫu HUD chờ duyệt — 19/11/2026

Đã sửa **hướng hình An khi Animator chạy** trong prefab chung C1/C2: bỏ yaw 180° của `An_HumanVisual`, giữ actor/motor/input/camera/dao/đèn và không lưu scene. Play Mode đo hướng mặt so với hướng tiến từ −0,862 lên +0,864 ở C1, C2 sau sửa +0,864; dao vẫn bám tay, tay trái gần đèn hơn. [Nguyên nhân, bản sao lưu, phép đo và giới hạn](FOCUS_DIRECTION_AND_UI_REVIEW_2026-11-19.md).

Phần W + RMB làm *tọa độ* An đi về camera chưa được tái hiện bằng input ảo vì Editor không có OS focus; `PlayerMotor` hiện không có nhánh đảo hướng khi Focus. Cần chơi tay sau sửa để xác nhận cảm giác và vị trí. [Bộ mẫu HUD/Túi đồ/Cài đặt](UI_HUD_PROPOSAL_2026-11-19.md) đã vẽ để duyệt; **Canvas/UI runtime chưa thay**. Editor cuối lượt ở Boot sạch, Play tắt, compile đạt; Console hiện thời 0 lỗi, lịch sử có lỗi dọn `WorldAudio_Door` khi đóng C1 như trước.

## An dạng người Quaternius — 13–14/11/2026

Đã tải và kiểm ZIP Standard miễn phí CC0 của A02/A03, chọn An **nam tóc đen ngắn**, ghép đầu/tóc với trang phục vải, gán 5 material URP Lit (texture tối đa 2K), dùng túi A17 đã có. `PF_An_Prototype` giữ motor/input/camera/HP/dao/đèn/ID/save; Avatar Humanoid hợp lệ. C1 bỏ đúng override vị trí dao cũ; C2 chỉ nhận prefab chung. [Ảnh Game View, nguồn, file và giới hạn](AN_QUATERNIUS_IMPLEMENTATION_2026-11-13.md).

Unity 6000.4.8f1 Play Mode C1: Animator hoạt động, dao bám bàn tay phải, Console trong lúc chạy 0 error/0 warning; một lần dừng/đóng C1 ở phiên Editor trước báo lỗi dọn `WorldAudio_Door` của hệ âm thanh cảnh. Ngày 14/11, Play Mode C2 phát hiện túi A17 quá lớn; đã thu nhỏ và chuyển ra sau hông, [ảnh cuối](images/an-quaternius-c2-play-fitted-2026-11-14.png) không còn che thân. C2 kiểm Avatar/Idle/dao, Console trong và sau Play 0 error/0 warning, Editor về Boot clean. Chưa chơi tay đủ mọi clip, kiểm từ camera sau lưng trên Windows build hoặc duyệt gương mặt/trang phục cuối. Hai ZIP lớn giữ cục bộ ngoài Git; bản Blender, FBX chọn, texture và giấy phép lưu trong dự án.

Kiểm thêm 14/11 trong preview scene: [7 clip Humanoid lấy mẫu thành công](reports/An_Quaternius_Retarget_2026-11-14.txt) trên Avatar An mới; 5 clip đầu đổi góc xương, Roll/LanternHold đổi vị trí tay tại thời điểm lấy mẫu. Đây là kiểm retarget tĩnh, chưa thay cho chơi tay để duyệt chuyển động. Editor cuối lượt ở `00_Boot.unity` sạch, Play tắt, Console 0 error/0 warning, compile không lỗi.

## C1 gương có nguồn sáng và C1–C2 bỏ cảnh báo đỏ — 12/11/2026

Đã đặt đèn sen A21 trên bệ đá A24 ngay tại `BeamSource` C1, thêm lõi/đèn cục bộ; nguồn ray giữ nguyên và tia đầu tiên vẫn trúng `MirrorSurface`. Ẩn 12 renderer cảnh báo đỏ của enemy/boss hai chương; giữ nhịp ra đòn, sát thương và VFX kỹ năng. Sửa gợi ý HUD Chim Lạc để không nhắc vệt đỏ. [Ảnh, file và audit](C1_MIRROR_AND_WARNING_REVISION_2026-11-12.md). Unity 6000.4.8f1 compile đạt, Console hiện hành 0 error; chưa chơi tay/Play Mode toàn puzzle và trận đánh.

Ở thời điểm 12/11, An vẫn là mesh robot A01 và đã [đề xuất model người miễn phí](AN_HUMAN_MODEL_OPTIONS_2026-11-12.md); phần thay người được ghi riêng ở mốc 13/11 bên trên. Không cần asset skill mới cho các đòn hiện tại.

## C1–C2 — rung trống/chuông và VFX đòn enemy/boss — 12/11/2026

Đã gắn chuyển động tắt dần cho **3 mặt trống C1** và **3 thân chuông C2**, cùng VFX có sẵn A25 cho Hắc Ảnh hai chương, Hắc Ảnh Ném, Hộ Vệ Đá và Chim Lạc. VFX phát đúng nhịp cận chiến/ném/va chạm/quét/nện/quạt gió/lao xuống; pooling một instance mỗi kiểu đòn/actor. Giữ root, collider, damage, câu đố, ID/save. [Thay đổi và giới hạn](C1C2_ATTACK_VISUALS_2026-11-12.md).

Unity 6000.4.8f1 biên dịch đạt; [audit scene](reports/C1C2_AttackVisual_Verify_2026-11-11.txt) xác nhận 3 trống + 3 chuông + 8 actor gắn VFX; [Play Mode fixture](reports/C1C2_AttackVisual_PlayMode_2026-11-11.txt) **19/19, 0 lỗi runtime**. Chưa chơi tay/duyệt bằng Game View các đòn thực trong cả hai chương hoặc chạy Windows build.

## C1 — đèn sen và nguyên liệu đồng bộ với C2 — 11/11/2026

Đã lưu scene Hàng Linh Mạch với model sen A21 và quai đồng C2 ở tay An và trên bệ nhặt đèn; 3 Lá cẩm dùng cây hai màu C2, 3 Linh chi dùng cụm ba nấm C2. Giữ `LanternController`, actor/socket, ID/vị trí/trigger, 4 checkpoint và NavMesh; hình cũ ẩn. [Ảnh và chi tiết](C1_SON_DOONG_REVISION_2026-11-11.md), [audit Edit Mode](reports/C1_C2_VisualMatch_Audit_2026-11-11.txt): 7/7 điểm nhặt gần NavMesh, 0 collider mới, Console không có lỗi mới. Chưa kiểm Play Mode/chơi tay/Windows build mới.

## C1 — hang Sơn Đoòng, Túi sơ cứu và Hắc Ảnh — 11/11/2026

Đã lưu riêng scene Hàng Linh Mạch: đổi hình vật phẩm hồi máu trước Hộ Vệ Đá thành FirstAidKit/Túi sơ cứu A16, làm rõ 3 Lá cẩm và 3 Linh chi hiện có, cho 2 Hắc Ảnh dùng clip choáng lắc thân riêng, thêm 40 thạch nhũ LOD tại bốn khu và ba lối nối. Giữ 7 pickup ID, 4 checkpoint, vị trí nhặt, collider/NavMesh, AI, save và model An. [Chi tiết và ảnh](C1_SON_DOONG_REVISION_2026-11-11.md); [audit Edit Mode](reports/C1_SonDoong_Audit_2026-11-11.txt) xác nhận 7/7 pickup gần NavMesh, 40 LOD/0 collider mới, Túi sơ cứu hiển thị. Unity 6000.4.8f1 compile thành công, Console hiện hành 0 lỗi mới. Chưa chạy Play Mode mới, chơi tay tuyến C1, Windows build hoặc benchmark.

## C2 — chuông tương tác và lửa checkpoint — 11/11/2026

Đã hạ collider của **3 chuông** xuống đúng thân model GLB (tâm y17,32 →14,77) để `InteractionScanner` bắt được khi ngắm; giữ node/controller/ID/thứ tự câu đố. Hai checkpoint tương tác C2 đổi visual đèn sen thành củi, lửa và tàn lửa chuyển động theo mẫu C1; giữ ID/spawn/logic lưu. Checkpoint tự động ở đấu trường không có đèn sen nên giữ nguyên. [Ảnh, nguyên nhân và chi tiết](C2_BELL_FIRE_REPAIR_2026-11-11.md).

[Audit Edit Mode 11/11](reports/C2_BellFire_Audit_2026-11-11.txt) kiểm raycast đúng cả ba chuông và visual hai checkpoint; [Play Mode chạy lại 29/29, 0 failure/0 runtime error](reports/C2_Followup_PlayMode_2026-11-09.json) kiểm thêm tia ngắm và hạt lửa runtime. Unity6000.4.8f1 compile thành công, không có lỗi mới trong Console. Chưa chơi tay bấm E với focus Game View hoặc chạy Windows build mới.

## C2 — chuông và lông chim GLB, cầu tây, vòng cổng thoát — 11/11/2026

Đã nhập ba GLB người dùng cung cấp thành FBX/prefab URP dẫn xuất, thay hình cho **3 chuông**, **3 bệ lông**, **13 lông sàn** trong scene C2; giữ root tương tác, ID và bản nguồn. Ẩn khối đá che gần nửa lối cầu tây và dựng lại NavMesh C2; khoảng nhảy cầu gãy vẫn nguyên. Khôi phục đúng transform cổng thoát từ bản sao scene chưa lưu rồi căn vòng ngọc vào lòng vòm bằng tọa độ local, không dịch root cổng khi căn vòng. [Ảnh, nguồn và chi tiết](C2_USER_GLB_REVISION_2026-11-11.md).

[Audit Edit Mode 10/10](reports/C2_UserGLB_FinalAudit_2026-11-11.txt), [Play Mode chạy lại 25/25, 0 failure/0 runtime error](reports/C2_Followup_PlayMode_2026-11-09.json); Unity 6000.4.8f1 compile thành công, Console cuối lượt 0 lỗi. Chưa chơi tay toàn tuyến, chạy Windows build mới hoặc benchmark. Ba GLB chưa có hồ sơ tác giả/giấy phép đủ để công bố.

## C2 — nguyên liệu, cửa, bệ lông chim, chuông và choáng Hắc Ảnh — 10/11/2026

Đã lưu scene C2 với **3 Lá cẩm + 3 Linh chi** đang nhặt được, rải P1/P3/P5; Lá cẩm A11 được làm rõ bằng lá xanh tím. Cửa vào Chim Lạc dùng đúng hai cánh vòm A10, chạm nền và cao gần4m; giữ bản lề mở lùi vào trong và collider. Cổng ra dời gần bệ phục dựng, vòm/viền ngọc hiện sau `c2_relic_restored` nhưng chỉ kết chương sau `c2_linhthan_done`; cây không collider che lối nhìn đã dời. Ba bệ lông xếp quạt; ba chuông lớn hơn, khắc vòng/dấu lông, phù điêu có ánh sáng và gợi ý tăng dần khi giải sai. Bốn Hắc Ảnh C2 dùng clip lắc thân ±7° riêng, không xoay actor; C1 và ID/schema save giữ nguyên. Không nhập asset ngoài vì A10/A11/mesh chuông/lông/clip nguồn đã có. [Chi tiết và ảnh](C2_FOLLOWUP_2026-11-10.md).

[Play Mode25 đạt/0 lỗi/0 runtime error](reports/C2_Followup_PlayMode_2026-11-09.json) kiểm số lượng/độ rải, NavMesh, cổng trước/sau phục dựng và vấn đáp, chuông2–3–1, clip xương choáng. [Craft/native Continue19 đạt/0 lỗi/0 runtime error/1 nhóm bỏ qua](reports/C2_UserRevision_PlayMode_2026-11-08.json) chạy lại, save cá nhân nguyên byte; Q hồi35/cooldown chưa kiểm vì thiếu focus OS. Unity6000.4.8f1 compile không lỗi. Chưa chơi tay toàn tuyến, build Windows mới hay benchmark; model Chim Lạc cuối vẫn cần bổ sung. Các ghi nhận09/11 bên dưới là trạng thái trước lượt sửa này.

## C2 — đèn sen, cổng vào/ra, Lá cẩm và bệ lông chim — 09/11/2026

Đã lưu riêng scene C2: thay đèn prototype bằng model sen **A21 sẵn có**, đồng bộ đèn checkpoint; cổng rời chương dùng vòm A10 đối xứng, chân sát sàn/tâm interaction. Hai cánh cửa vào đàn quay quanh bản lề ngoài95° lùi vào trong2,8s, đóng khi khóa trận/mở sau hạ trùm. Giữ collider chặn, tắt renderer khối tím. Sáu Lá cẩm đổi từ cỏ nhỏ sang lá rộng A11 có icon, hai cây P1 dời ra tuyến tiếp cận; sáu Linh chi giữ. Bốn bệ thưởng, bệ đầu và đàn cuối dùng đá giật cấp/mặt đồng Đông Sơn1K; bệ đầu tồn tại sau nhặt, Túi sơ cứu P4 đặt khay cạnh. Giữ ID/schema4/ref/gameplay, C1 và model/rig An. A21 còn thiếu tác giả/URL/license trong RAR; hồ sơ và nguồn giữ riêng. [Thay đổi, ảnh, nguồn](C2_ART_FEEDBACK_2026-11-08.md).

[Kiểm dựng17/0](reports/C2_ArtFeedback_2026-11-08.json); [Play Mode29/0, runtime errors0](reports/C2_ArtFeedback_PlayMode_2026-11-08.json) có trigger khóa trận thật và kiểm hướng mở. [Craft/native Continue chạy lại19 đạt/0 lỗi kiểm tra/0 runtime errors/1 nhóm bỏ qua](reports/C2_UserRevision_PlayMode_2026-11-08.json): giữ pickup đã nhận, cửa đã mở, công thức/không autosave và điều kiện đàn cuối. Hồi35/cooldown bị bỏ qua do thiếu OS focus, không bypass guard. Save cá nhân chính/bak/tmp được bảo toàn nguyên byte. Unity6000.4.8f1 compile không lỗi; còn warning API/mã cũ. Editor cuối stopped/C2 sạch, không Prefab Stage. Có fixture tiến trình/AI cô lập; chưa chơi tay toàn tuyến, build Windows hoặc benchmark mới. Model Chim Lạc cuối còn cần bổ sung. Các ghi nhận08/11 bên dưới mô tả trạng thái trước phản hồi này.

## C2 — cột gió Vefects trắng ngọc đã duyệt — 08/11/2026

Đã nhập phần VFX của Wind URP từ release Vefects chính thức v1.0.0, tạo prefab/material dẫn xuất trắng ngọc xoắn nhẹ, lá/bụi mỏng ở chân và lưu lên cả bảy cột C2. [Báo cáo đối chiếu9/0](reports/C2_WindVefects_2026-11-08.json) xác nhận nguyên vẹn visual/world ref, ID, điều kiện mở, transform, collider, liftSpeed và hoverTopY. [Play Mode49/0, runtime errors0](reports/C2_WindVefects_PlayMode_2026-11-08.json): hạt chuyển động qua frame/time thật, trigger nâng P1, puzzle/công cụ bật tắt/restore và shader; save cá nhân không bị ghi. Có fixture năng lực/world và AI cô lập, không phải chơi tay toàn tuyến/kiểm nhảy đáp. Compile không lỗi, Console hiện hành không error/warning. Không đổi runtime/package hoặc cơ chế. [Nguồn, license, ảnh và chuyển máy](C2_WIND_VEFECTS_WORKLOG.md); vendor/derivative bỏ qua Git theo giới hạn mirror nguồn của license, cần sao chép riêng cùng meta/LICENSE khi chuyển dự án riêng sang máy khác. Chưa build Windows/benchmark mới.

## C2 — bia ZIP, Túi sơ cứu, nguyên liệu và cửa hai cánh — 08/11/2026

Đã lưu đúng scene C2: năm bia dùng bản dẫn xuất từ ZIP người dùng giao, atlas nhúng GLB chuyển1K/URP Lit, LOD22.256/7.790 mặt; giữ lore/ref/ID. Túi I thêm chế **Túi sơ cứu** (FirstAidKit A16), giữ `item_thuoc_mau`, công thức1+1/hồi35/cooldown; E checkpoint C2 chỉ lưu/hồi phục, chế trong túi không tự lưu. Chín pickup mới có ID cộng thêm (không đổi ID cũ/schema4), tổng12 nguyên liệu, mỗi khu3/2/2/3/2. Cổng A10 tách hai cánh trượt2,8s giữ blocker đến khi mở xong; đàn cuối dùng bệ A24 của C1, giữ yêu cầu hạ chim/phục dựng/Vấn Đáp. [Thay đổi, nguồn và ảnh](C2_USER_REVISION_2026-11-08.md), [kiểm cấu hình](reports/C2_Approved_user_revision_2026-11-08.json).

[Play Mode](reports/C2_UserRevision_PlayMode_2026-11-08.json): **19 kiểm tra đạt/0 lỗi kiểm tra/0 runtime errors/1 nhóm bỏ qua** — craft/không autosave, cửa/collider, native Continue/pickup và bệ cuối bằng API tương tác thật, fixture C1 và AI cô lập; save cá nhân chính/bak/tmp khôi phục nguyên byte. Bỏ qua hồi35/cooldown dùng đồ vì thiếu OS focus; guard focus vẫn giữ, không giả lập phím Q. Compile hoàn tất không lỗi. Không build Windows/chơi tay toàn tuyến trong lượt này. Cột gió đã tìm nguồn Vefects miễn phí Unity6/URP, đang chờ duyệt; bảy cột gameplay giữ nguyên. ZIP bia chưa có tác giả/URL/LICENSE trong gói, đã ghi khoảng thiếu credit.

## Tìm nguồn model C2 và bia đá cổ — 08/11/2026

Theo yêu cầu tìm toàn bộ nguồn còn thiếu và lựa chọn **bia đá cổ khắc chữ/hoa văn**, đã lập [danh sách 12 nguồn cụ thể](C2_ASSET_SOURCES_2026-11-08.md), cập nhật [model thiếu](C2_MISSING_MODELS.md). Bao phủ Chim Lạc/Linh Thần, cổ vật/ba mảnh, Lông Gió Lớn, hai vai trò Hắc Ảnh và bia. Phân biệt nguồn free cần chỉnh, nguồn đã có trong project, mẫu trả phí và tư liệu chưa có quyền tải; không đánh dấu Chim Lạc đúng concept là đã tìm được bản free hoàn chỉnh. Bia ưu tiên nguồn thân đá stylized để thay mặt khắc theo C2; mẫu Việt Chùa Trầm chỉ tham khảo khi chưa xác minh quyền dùng.

Đã đọc trang/metadata nguồn và kho cục bộ; một số trang Sketchfab403, thông tin tương ứng ghi rõ dựa trên trang được lập chỉ mục. Chưa tải model/kiểm archive/rig/license trong gói, nhập Unity, tạo asset hoặc thay scene/runtime. Không chạy Play/build vì lượt này chỉ nghiên cứu và sửa tài liệu. URL/license gốc A22/A24 vẫn là khoảng thiếu riêng, chưa suy từ tên `portal_COMPLETE.fbx`/`pillar_04.obj`.

## C2 map vòng theo concept đã duyệt — 08/11/2026

Đã dựng/lưu toàn tuyến **P1–P5** trong `03_GiengTroiChimLac`: bố cục vòng, ba đoạn nối có collider/ranh giới, vỏ/trần hang và lỗ giếng trời, đá vôi khối lớn, thạch nhũ bám trần, rêu/cây có nền đỡ, hình xem trước vật phẩm trên bệ và lát sàn nhà bằng asset có sẵn. Đổi vùng tên khu của `Chapter02Atmosphere` sang không gian XZ; mở rộng KillZone **trong scene**, giữ source `KillZone.cs`, An, gameplay/ID/schema4 và GUID NavMesh C2. Material URP Lit/texture đá painted dẫn xuất **1K**, mesh UV riêng và LOD cho cụm lớn; không nhập/mua pack mới. [Ảnh từng khu, tọa độ, nguồn và giới hạn](C2_APPROVED_WORLD_WORKLOG.md).

[Editor cuối](reports/C2_Approved_validate_2026-11-08.json): **368 checks/0 failures**. [Play Mode sau sửa lối vào cầu](reports/C2_Approved_PlayMode_2026-11-08.json): **44 checks/0 failures/0 runtime errors/0 skipped** — trigger gió/Space P1, bốn đoạn nối bằng InputReader thật, tên khu, năm Game View, Save→menu→Continue ba checkpoint và khôi phục save chính/bak/tmp nguyên byte. Có fixture C1 hoàn tất/năng lực và cô lập AI; không phải chơi tay toàn tuyến. Bài đã phát hiện/sửa lan can đầu cầu chặn hướng rẽ từ P3; lỗi focus và lần va lan can lưu riêng trong report attempt. Lượt chỉnh **chỉ material/đạo cụ cuối** nằm sau Play44, được kiểm Editor368 và chụp lại ảnh Editor; ảnh Game View vẫn thuộc palette trước đó.

Model cuối **Chim Lạc/Linh Thần, Hắc Ảnh theo concept, ba mảnh cổ vật và Lông Gió Lớn** còn cần bổ sung theo [danh sách](C2_MISSING_MODELS.md); bản thử Chim Lạc v01 không gắn làm boss cuối. Không coi lượt địa hình này là nghiệm thu toàn bộ đồ họa/animation hoặc cân bằng chương. Chưa build Windows mới, chơi tay chuông/cầu/trùm/kết liên tục hoặc benchmark bố cục mới; các kết quả ngày06/11 thuộc map cũ. C1 và model/rig An không sửa; thay đổi atlas TMP tự phát sinh trong Editor được trả về nguồn ban đầu.

## Bộ hình duyệt đầy đủ C2 — 07/11/2026 (chờ xác nhận trước khi dựng)

Đã bổ sung [bảy hình concept và thuyết minh](C2_VISUAL_DESIGN_2026-11-07.md): P1–P5, mười vật phẩm/đạo cụ và Hắc Ảnh/Hắc Ảnh Ném/Chim Lạc dáng thần điểu trang nghiêm theo lựa chọn mới. Giữ đề xuất tuyến vòng ngày06/11 và đối chiếu luật gió/chuông/cầu/trùm/save; nêu rủi ro LOS, camera, vị trí checkpoint và thời lượng khi đổi địa hình. Kiểm kho A08–A11/A17/A19 và prefab/mesh C2 trên đĩa; chỉ model/rig Chim Lạc cuối còn là thiếu hụt rõ, kèm ba link nguồn free để thử trước khi tạo. Hình là bản duyệt, không phải asset game hoặc kiểm chứng scene. **Chưa sửa scene, prefab, script, ID/save, import asset, Play Mode hay build**; Unity MCP không có trong phiên này. Chờ người dùng xác nhận hình trước khi dựng từng khu và kiểm cơ chế toàn tuyến.

## Bản vẽ đề xuất bố cục mới C2 — 06/11/2026 (chờ duyệt)

Theo yêu cầu mới, đã vẽ [phối cảnh và sơ đồ toàn map](C2_MAP_PROPOSAL.md) với tuyến vòng P1 tây nam → P2 đông nam → P3 đông bắc → P4 qua vực → P5 tây bắc. Đối chiếu đặc tả C2, ảnh Game View cũ và asset có trên đĩa; liệt kê ba link thử model chim miễn phí vì Chim Lạc hiện còn hình/rig tạm. Đây là đề xuất hình ảnh, **chưa sửa scene, collider, NavMesh, gameplay, ID, save, prefab hay nhập asset**. SVG parse XML thành công; Unity MCP không có trong phiên nên chưa kiểm Editor/Console/Play Mode. Chờ người dùng duyệt hình trước khi dựng.

## Trại Giếng Trời C1 theo phác thảo đã duyệt — 06/11/2026

Đã sửa `Assets/_Project/Scenes/02_HangLinhMach.unity` ở `ENV_01_TraiGiengTroi` và đầu đường nối sang Vườn Rêu: tia nắng, 14 thạch nhũ có LOD, 30 phiến lát bất quy tắc, 6 dương xỉ rìa và biến thể màu vách. Giữ gameplay root, `cp_trai`, bệ đèn, phong ấn, collider nền và NavMesh. [Ảnh, file và kiểm chứng](C1_GIENG_TROI_WORKLOG.md): Unity Edit Mode validate 0 issues, 5 điểm NavMesh/4 đoạn PathComplete, 0 collider mới; Console không có lỗi. Chưa kiểm Play Mode sau lượt art, Windows build, chơi tay hoặc FPS; cần người dùng duyệt ảnh trước khi chuyển sang khu C1 kế tiếp.

## Chuẩn art Mid Poly Stylized Việt Nam — 06/11/2026 (quyết định, chưa chuyển asset)

Người dùng chốt texture 1K mặc định, 2K cho nhân vật/công trình chính, material URP Lit và LOD cho vật thể lớn. Đã cập nhật tài liệu hướng dẫn và project skills liên quan; không sửa model, texture, material, prefab hay scene và không chạy test Unity/Blender trong lượt này. Chưa đo hiệu năng theo chuẩn mới; số polygon, ngưỡng chuyển LOD, bảng màu và phạm vi chuyển đổi C1/C2 vẫn cần quyết định khi triển khai.

## Bốn project skills Codex — 06/11/2026 (chỉ hướng dẫn)

Đã tạo `.agents/skills/unity-scene-builder`, `blender-asset-creator`, `unity-test-and-debug`, `vietnam-world-builder` theo `skill-creator`. Mỗi skill có phạm vi kích hoạt, quy trình MCP, giới hạn thao tác và điều kiện kiểm chứng riêng; phong cách Stylized Việt Nam cho phép chi tiết cao hơn. Đã kiểm tra chỉ đọc Unity MCP (Editor mở `MCP_Test`, Edit Mode) và Blender bridge (`Scene`: Cube/Light/Camera); không chỉnh scene, model hay chạy test game trong lượt tạo skill. Bộ `quick_validate.py` của skill-creator chưa chạy được vì môi trường Python thiếu `PyYAML`; đã kiểm tra frontmatter/cấu trúc riêng. Cần mở phiên Codex mới để thử kích hoạt từng skill.

## Định hướng Stylized Việt Nam —06/11/2026 (chỉ quyết định thiết kế)

Ở thời điểm ghi nhận, người dùng chọn **Stylized Việt Nam** và **cho phép mức chi tiết cao hơn**; low poly không còn là giới hạn bắt buộc. Đã đồng bộ AGENTS, ART_BIBLE, GAME_DESIGN, TASKS, MEMORY, MATRIX và chỉ mục; chưa đổi scene, prefab, model, material, shader hoặc build. C1/C2 vẫn là bản dựng/kiểm thử trước quyết định này. Khi đó chưa có concept, bảng màu hoặc ngân sách polygon/texture/LOD định lượng; chuẩn mới nhất xem đầu tài liệu. Không ghi kết quả Play Mode/build cũ là kiểm chứng cho phong cách mới.

## Bộ hướng dẫn Codex —06/11/2026 (chỉ tài liệu)

Đã rà soát repository và tạo bộ định hướng [AGENTS](../AGENTS.md), [ART_BIBLE](ART_BIBLE.md), [GAME_DESIGN](GAME_DESIGN.md), [TECHNICAL_DESIGN](TECHNICAL_DESIGN.md), [TASKS](TASKS.md); cập nhật [chỉ mục](README.md). Nguồn quyết định/bằng chứng hiện hành vẫn ở MEMORY/STATUS/MATRIX/ARCHITECTURE/spec; các tệp mới đánh dấu điều chưa chốt thay vì đặt yêu cầu game mới.

Kiểm tĩnh xác nhận Unity `6000.4.8f1`, URP qua Graphics/Quality, package trong manifest, Git LFS cài nhưng chưa theo dõi file, `.gitignore` bỏ cache. Unity MCP chỉ đọc trạng thái Editor: `MCP_Test` đang mở, Edit Mode, scene sạch; Blender MCP chỉ đọc scene `Scene` gồm Cube/Light/Camera. Không sửa code, scene, prefab, asset, package hoặc cache; không chạy Play Mode/build/test trong lượt tài liệu. Kiểm tra liên kết Markdown và `git diff --check` đạt; các lượt kiểm thử gameplay trước đây không được chạy lại ở đây.

## Ba trống giải đố Đông Sơn mới —06/11/2026 (mới nhất)

Đã thay ba `VIS_DongSon_Playable` ở Điện Trống trong Preview→Main bằng FBX/texture2K từ ZIP người dùng: **ndnguyen3d, CC BY4.0** đã xác minh API nguồn và ghi credit. URP PBR giữ hoa văn gốc, bảng Mặt Trời/Cánh Chim/Sóng Nước tách khỏi thân, ba spot không shadow giúp đọc hoa văn. Giữ component/root/collider/ref, chuỗi/giấy/Journal/ID/schema4; không đổi An hoặc model đàn/mảnh ở nơi khác. [Worklog/ảnh/giấy phép](DONGSON_DRUM_WORKLOG.md).

[12Editor](reports/DongSonDrums_Editor_2026-11-06.json), [33Play](reports/DongSonDrums_PlayMode_2026-11-06.json), [40delivery](reports/DongSonDrums_Delivery_2026-11-06.json) đạt,0failures/0runtime errors ở bài cuối. API gõ sai/làm lại/chuỗi đúng, ray chọn collider, cửa/thưởng và native save/menu/Continue đã thử; fixture đèn/phong ấn/vị trí, không E tay/toàn tuyến. Nguồn/meta/prefab overrides/save cá nhân được kiểm, C2/NavMeshC1/PlayerMotor/script puzzle giữ SHA. [Editor cuối](reports/DongSonDrums_EditorState_2026-11-06.json) dừngPlay/Boot sạch. Chưa build lại Windows trong lượt này; executable trước vẫn dùng model cũ. Cần duyệt hình/người mới bằng tay; không coi model mới là âm gõ xác thực hoặc bằng chứng hiện vật khảo cổ cụ thể.

## C2 lượt7 — đồ họa/âm thanh/HUD và Windows —06/11/2026

Đã thực hiện “Tiếp theo”. [Worklog/ảnh](C2_ENVIRONMENT_WORKLOG.md), [asset/âm thanh](CHAPTER02_ASSET_CREDITS.md). Scene03 có bản dựng đủ năm khu: vách kín/đá/cây theo cụm, nhà sàn mái cong/chuông, cầu và trụ đậu, bệ/cổng A24/A22, cổ vật và Chim Lạc cách điệu tự tạo. Giữ An, collider tuyến, hai khe cầu, ID/schema4 và NavMesh C2. Chưa xem đây là duyệt mỹ thuật/rig cuối hoặc nghiệm thu người mới10–15phút; C3 chưa triển khai.

`Chapter02EnvironmentArt/ArtSetup` chỉ author C2. `Chapter02Atmosphere`, `C2_HUD_Theme` có tên khu/tiến độ riêng, nguồn gió3D và cue theo FSM; không ghi state hoặc điều khiển actor. Sửa hint đè thanh đèn; InventoryPanel C2 hiển thị đúng mảnh Mặt Trời Lông Chim/năng lực/công cụ và trạm chế C2, nhánh C1 giữ cũ. Palette C2 dùng group Music/SFX/UI hiện có, cue/nhạc tổng hợp có script nguồn, crossfade giao chiến/pausing; không tải hoặc mua bộ mới.

[10Editor](reports/C2_Art_Editor_2026-11-06.json), [77Art/UI/audio Play](reports/C2_Art_PlayMode_2026-11-06.json), [140tuyến P1–P3](reports/C2_Art_Traversal_2026-11-06.json), [123cầu/quái ném](reports/C2_Art_Bridge_2026-11-06.json), [87đấu trường](reports/C2_Art_Arena_2026-11-06.json), [71kết chương](reports/C2_Art_Ending_2026-11-06.json) đạt,0failures/0unexpected runtime errors ở các report cuối. E/RMB/W/Space/LMB qua Input System thật trong các bài tương ứng; camera40góc, hai khe/hai gờ, state/save lỗi/thử lại/Continue có hồi quy. C1 completion/vị trí đầu/aim/win dùng fixture tùy bài, AI cô lập; chưa một lượt tay liền mạch toàn game. Helper đọc progress chia sẻ file, probe cầu chờ focus và đi vòng capsule NPC; đấu trường cần Game View phóng để nhận focus, không bỏ guard input.

[Windows development](reports/C2_Art_Build_2026-11-06.json) ở `Builds/Chapter02/Windows/SonDoong.exe`; [20kiểm standalone](reports/C2_Art_Windows_2026-11-06.json) có Boot/NewGame/C1→C2/phục dựng/ba câu/kết/menu/Continue, save cá nhân trả nguyên bytes. Có số liệu120frame/góc đứng yên P1/P3/P5,1920×1080/PC (Vừa), RTX3060Laptop/i5-12500H; không chứng nhận60FPS toàn tuyến hoặc máy tham chiếu đã thống nhất. Lượt cold build có485cảnh báo kernel compute; build cuối incremental0errors/0warnings, không tuyên bố sạch cold build. Log thoát đầu có GPU buffers/119allocations; stack trace chỉ GPU Resident Drawer. `PlayerGraphicsShutdown` dùng API public disabled→reinitialize **chỉ khi player quit**, không sửa pipeline trong lúc chơi/Editor. [Audit log](reports/C2_Art_WindowsLogAudit_2026-11-06.json) và diagnostic run xác nhận hết các cảnh báo buffer/TempJob đó sau sửa.

[Delivery](reports/C2_Art_Delivery_2026-11-06.json) kiểm SHA hai scene C1/PlayerMotor/NavMesh C2/C1 palette, metadata/save; [Editor cuối](reports/C2_Art_EditorState_2026-11-06.json). Backup theo `Logs/C2Art-backup.json`. Còn cần duyệt hình/animation Chim Lạc, nghe cân âm, trận tay200HP/toàn tuyến và thời lượng người mới; nguồn license riêng A22/A24 vẫn theo hồ sơ Sketchfab chưa đủ chi tiết. Không tự chuyển sang dựng C3.

## C2 lượt6 — phục dựng/Linh Thần/kết chương —06/11/2026

Đã thực hiện yêu cầu “tiếp theo”. [Worklog/ảnh](C2_ENDING_WORKLOG.md), [hàng đợi](CHAPTER02_MECHANICS_PLAN.md). **Tiếp theo lượt7: đồ họa/âm thanh/UI C2 và nghiệm thu**, chờ yêu cầu; không dựng C3 hoặc thay An.

`RelicAltar` commit/save trước công bố, rollback khi lỗi và chặn gọi lồng; C2 có thẻ phục dựng riêng dẫn sang Linh Thần. `QuizSequence` có context1/3–3/3, Esc/restore hủy lượt cũ, chống E lặp, pending-save và E thử lưu sau câu cuối; chưa ghi được thì chưa mở cổng. Đọc lại lời Chim Lạc không trao thưởng/event. `ChapterMemoryNotes`/Journal giữ lời “Vành của ta đứng thứ nhất” theo cờ hoàn tất, không đổi schema4/ID. `ChapterExit_C2` lưu túi mới nhất trước thẻ kết; lỗi giữ game để thử lại; nói rõ C3 chưa có và về menu/Continue lại đỉnh tổ.

[7Editor](reports/C2_Ending_Editor_2026-11-06.json)/[71Play Mode](reports/C2_Ending_PlayMode_2026-11-06.json) đạt,0failures/0unexpected runtime errors,2diagnostic I/O dự kiến. Thiếu từng mảnh/trùm, save chưa ready/file khóa, retry/Esc/restore/world addition, điểm/cờ sai/không thưởng lặp, native lưu giữa/cuối/menu/Continue, Nhật ký/mốc an toàn đã thử. **E thật qua InputReader/scanner** tại bệ/Linh Thần/thử lưu/cổng; chọn đáp án và nút thẻ qua production API/listener. Hồi quy hẹp shared C1 altar/save lỗi/Phúc/nút chuyển C2 đạt. C1/C2 progression và boss đã thắng là fixture, AI dừng; chưa full C2 tay, cân nhịp/FPS/restart process hoặc Windows mới. Bệ/Linh Thần/cổng/art C2 còn placeholder.

Save primary/bak/tmp và Console Error Pause trả nguyên trạng. Hai scene C1, PlayerMotor/NavMesh C2 giữ SHA; [delivery](reports/C2_Ending_Delivery_2026-11-06.json), [Editor cuối](reports/C2_Ending_EditorState_2026-11-06.json). Backup `SourceAssets/SceneBackups/2026-11-06_C2Ending/004128`. Lỗi đầu bài thử E do harness không chờ An tiếp đất đã sửa ở harness, không bỏ guard game.

## C2 lượt5 — cơ chế đấu trường Chim Lạc —06/11/2026

Đã làm theo yêu cầu “tiếp theo”. [Worklog/ảnh](C2_ARENA_WORKLOG.md), [hàng đợi](CHAPTER02_MECHANICS_PLAN.md): **tiếp theo lượt6, phục dựng/Linh Thần/kết C2**, chờ yêu cầu. Cân nhịp người chơi thật, full camera/art/audio/model trùm/FPS và Windows còn ở lượt7; C3 chưa triển khai.

`BossChimLac` có lấy độ cao giữa hai lao pha2, dấu điểm đáp, sweep vật cản/LOS, đứng đất đúngfloorY, đọc enrage trong nhịp đậu, quay về An; pause/disable/reset xóa hoặc giữ cảnh báo đúng trạng thái. Giữ200HP, Focus1.5s từ hover, stun4s/x1.5/cap60, gust.8+2s, dive1+.4s, grounded1.5s, flight1s. `BossBase` chặn damage trước kích hoạt/sau chết/bay, phân biệt DefeatSavePending và TrySaveDefeat. Thắng mà chưa ghi được file vẫn mở lối trong phiên, có UI báo/thử lại, không báo giả đã lưu. ArenaGate guard cửa C2/Pause/dead/disabled boss. Focus collider không còn làm vật cản dưới chân An; chỉ ignore cặp với controller, không đổi collision matrix.

Scene03 có combat proxy chim do dự án tạo dưới `VIS_ChimLac_Combat`, không tải asset hoặc thay An; pose cánh/cổ/sao theo FSM, root vẫn một controller. `ChimLacArenaHUD`: thanh máu, tiến độ Focus, nhãn pha/hướng dẫn nền tối gần đáy và retry-save panel qua IUiPauseOwner. Dấu đáp không collider; NavMesh/C1 pipeline giữ nguyên, mesh mới dùng fallback render C2 hiện có. Không coi proxy là model/rig cuối.

[Editor](reports/C2_Arena_Editor_2026-11-06.json): **8checks,0failures**. [Play Mode cuối](reports/C2_Arena_PlayMode_2026-11-06.json): **87checks,0failures,0runtime errors**. Có kiểm gate/điều kiện gió, focus/pause/grace/delta lỗi, stun/cap/reset, gust thật có/không cột che, swept dive/né/không homing/vật cản, hai cú pha2/từng hit20, disable sạch. Native trước trận/death/Respawn khôi phục200HP/Waiting/cổng/focus/spawn; save thất bại có UI thử lại, Retry lưu được và Continue không hồi sinh trùm. **Input thật qua InputReader:** W qua trigger, RMB scanner gây choáng trên hover, Space/W/Shift xuống áp sát, LMB CombatController gây damage. [Input riêng19checks](reports/C2_Arena_Input_2026-11-06.json) có trước chỉnh tương phản HUD;87cuối đã chạy lại sau chỉnh.

C1 completion/C2 prerequisites/vị trí đầu/aim camera/damage chiến thắng là fixture; AI P4 dừng, đòn riêng gọi coroutine production sau cô lập vòng AI; pha2 dùng vòng AI thật. Không gọi đây là trận200HP tay/toàn C2 đã cân. Save primary/bak/tmp và Console Error Pause trả nguyên trạng. Hai scene C1, PlayerMotor, NavMesh C2 giữ SHA. Shared BossBase/ArenaGate sửa, chưa full C1 regression; hợp đồng Waiting không nhận damage thay ca reset-damage lịch sử lượt0. [Delivery](reports/C2_Arena_Delivery_2026-11-06.json), [Editor cuối](reports/C2_Arena_EditorState_2026-11-06.json). Backup `SourceAssets/SceneBackups/2026-11-05_C2Arena/234952` trước sửa.

## C2 lượt4 — Cầu Mây Gãy và Hắc Ảnh Ném —05/11/2026

Đã làm theo yêu cầu “Lượt tiếp theo”. [Worklog/ảnh](C2_BRIDGE_WORKLOG.md), [hàng đợi](CHAPTER02_MECHANICS_PLAN.md). Lượt5 lúc đó là phần tiếp nối và hiện có kiểm chứng ở trên. C2 còn greybox, chưa full art/audio hoặc Windows mới.

Scene03 dùng Ghost A08/animation dự án cho hai tuần tra và hai quái ném; bật choáng4s/immunity3s, nhả chiếu để choáng lại, sao/cúi đầu, giữ màu thân. ThrowerPresentation đọc FSM, không thêm motor/root motion. Thrower về cấu hình spec14m/.6s/2.5s, đạn7m/s/12damage, melee10/hồi1.6s; LOS từ tay, gần mà đang hồi melee không xen ném. EnemyProjectile xử lý overlap đầu/Environment ưu tiên, consumed trước damage, chặn launch lỗi; receiver chặn delta NaN/Infinity. RequirementDoor chỉ công bố mở sau lưu thành công, lỗi rollback và thử lại được. Giữ collider cánh cửa Environment, E vẫn tìm script ở cha.

Thêm hai khối nấp `ART_C2_Bridge`, bake asset NavMesh C2 cũ; không nới jump/motor hoặc lấp khe cầu. Lỗi render BatchDrawCommand xuất hiện trong phiên chuyển scene; C2 thêm component Unity DisallowGPUDrivenRendering áp root/con để dùng đường vẽ thường, không đổi pipeline/C1. Có nguồn Unity và giới hạn FPS trong worklog.

[Editor](reports/C2_Bridge_Editor_2026-11-05.json): **25checks,0failures**. [Play Mode tích hợp](reports/C2_Bridge_PlayMode_2026-11-05.json): **117checks,0failures,0unexpected runtime errors**;1diagnostic I/O dự kiến khi khóa file tạm. Đã thử đạn/vách/overlap/pause/expiry, AI hai thrower/choáng/recovery/hướng model/không tint; từng điều kiện thiếu cửa, save-not-ready và khóa file không mất save chính, mở lại/menu/Continue/Respawn. **E/RMB/W/Space qua InputReader thật**: chọn cửa/chiếu quái và vách chắn, hai khe1.5m, hai gờ y21, trigger checkpoint ghi file mới. [Input riêng44checks](reports/C2_Bridge_Input_2026-11-05.json) cũng đạt. Helper chọn đúng Unity hiện tại/Ctrl+2, giữ guard focus; Console Error Pause tạm tắt cho ca lỗi I/O dự kiến rồi trả giá trị gốc.

Vị trí đầu bài/C1 completion là fixture; AI dừng để đo từng quái hoặc đi cầu, bật lại kiểm spawn an toàn. Không phải chơi tay/cân bằng toàn P4/P5, full C2 hoặc kiểm FPS. Save primary/bak/tmp trả byte-for-byte; hai scene C1, PlayerMotor và EnemyPresentation giữ SHA. Shared door/projectile/receiver có sửa, chưa chạy lại toàn tuyến C1. Backup `SourceAssets/SceneBackups/2026-11-05_C2Bridge`; [Delivery](reports/C2_Bridge_Delivery_2026-11-05.json), [Editor cuối](reports/C2_Bridge_EditorState_2026-11-05.json).

## C2 lượt3 — chuông, bia, quiz và phần thưởng —05/11/2026

Đã làm lượt3 theo yêu cầu “thực hiện tiếp”. [Worklog/ảnh](C2_KNOWLEDGE_WORKLOG.md), [nguồn tri thức](C2_KNOWLEDGE_SOURCES.md), [hàng đợi](CHAPTER02_MECHANICS_PLAN.md). Lượt4 lúc đó là phần kế tiếp và hiện đã đạt ở trên. Không dựng C3 hoặc thay An; C2 còn greybox, art/audio đầy đủ ở lượt7.

Scene03 thêm `ART_C2_Knowledge`, giấy tùy chọn `c2_clue_bells`, dấu lông tương ứng chuông/phù điêu2–3–1, P3 yêu cầu giải chuông trước bệ. Quiz có card/vùng giải thích cuộn/nút tách rõ. Nội dung5bia/7câu đối chiếu nguồn trực tiếp; `Chapter02KnowledgeBuildGate` kiểm riêng C2. Sửa hướng dẫn bia P1 nằm đáy giếng, bệ ở gờ cao. NavMesh C2 bake vào asset cũ, giữ GUID.

`RewardService`, `InventoryService`, `WorldStateStore`: toàn bộ item/world/claim commit trước event, thiếu chỗ/ID lỗi không trao gì; chống gọi thưởng lồng và claim lặp. `QuizPedestal` đưa claim vào giao dịch; P4 đã trả lời mà túi đầy giữ đủ tool/thuốc để nhận sau. `QuizPanel` bỏ static wrongThisSession, dùng Flags `quiz_wrong_<quizId>` theo snapshot checkpoint, chặn index lỗi/chọn khi chờ retry; Answered/FirstTry cùng batch. Không autosave khi sai, không đổi schema4/ID cũ. Sai chưa từng được lưu trong bản trước không thể suy ngược.

[Editor](reports/C2_Knowledge_Editor_2026-11-05.json): **23checks,0failures**, cấu hình/source, missing scripts, đường NavMesh cạnh giấy và build gate từ chối fixture chưa verified. [Play Mode](reports/C2_Knowledge_PlayMode_2026-11-05.json): **110checks,0failures,0runtime errors**. Năm bia kiểm đèn/tầm/vách/Journal; chuông sai/đúng và giải khác nhận mảnh; giấy/bệ có floor/capsule/ray trong3m. Bốn bệ/bảy câu kiểm sai/thoát/retry/không lặp; batch nhiều item đủ/thiếu chỗ, observer thấy toàn giao dịch, chống reentry. Native SaveAt/Menu/Continue kiểm P4 answered-unclaimed khi đầy túi, nhận đúng tool+2thuốc sau có chỗ, không nhân đồ khi Continue; cờ sai/giấy/lore/chuông được giữ khi scene/panel mới. Fresh snapshot xóa phạt cũ; save legacy Answered không có điểm không kiếm lại điểm qua bệ.

Phép thử dùng API/nút UI và vị trí fixture/physics, AI dừng, C1 completion là fixture; **không E tay, toàn tuyến C2, restart process hoặc Windows mới**. Save cá nhân primary/bak/tmp trả byte-for-byte. Backup `SourceAssets/SceneBackups/2026-11-05_C2Knowledge/192230`; [bàn giao SHA/meta](reports/C2_Knowledge_Delivery_2026-11-05.json), [Editor cuối](reports/C2_Knowledge_EditorState_2026-11-05.json). Ba bia C1 và QuizSequence kết C2/save lỗi không nằm trong nghiệm thu lượt3. Bản Windows C1 cũ chưa chứa sửa C2 hiện tại.

## C2 lượt2 — cột gió/tuyến P1–P3 —05/11/2026

Đã thực hiện theo lệnh tiếp theo. [Worklog/ảnh](C2_TRAVERSAL_WORKLOG.md), [hàng đợi](CHAPTER02_MECHANICS_PLAN.md). Lượt3 lúc đó là phần kế tiếp; hiện đã đạt ở mục trên.

Scene03 có `ART_C2_Traversal` với chín dấu đáp/lối trống, vật liệu URP trong suốt riêng cho7visual cột gió để thấy bệ phía sau; không đổi trigger/ability/tool. Camera C2 thêm `CaveCameraCollisionGuard` Cinemachine3 sẵn có. Vách/cửa/rào hiện hữu đủ khoảng trống trên tuyến đã thử, không cần dựng cầu tắt hay sửa thông số nhảy. Hai scene C1, PlayerMotor/WindColumn và NavMesh C2 **giữ SHA so với trước lượt**. Không thay An, ID/save/schema4 hoặc tải thêm asset.

[Editor](reports/C2_Traversal_Editor_2026-11-05.json): **20checks,0failures**, missing scripts0, guard/material/clearance tại cửa/lối trống và hai spawn. [Play Mode](reports/C2_Traversal_PlayMode_2026-11-05.json): **150checks,0failures,0runtime errors**. Di chuyển W bằng Input System/InputReader/PlayerMotor thật, bốn lần Space rời hover và đáp ở5/9/13/18m; pause đóng băng lift;40góc camera tại5điểm; chuông2–3–1 bật cột cuối; tới lối P4. Không teleport giữa bốn đoạn leo. Checkpoint giữa lưu qua SaveService thật; fixture rơi dưới map gây chết qua KillZone, Respawn và menu/Continue giữ hai mảnh đầu/gió, bỏ mảnh3/chuông/cột cuối chưa lưu.

Người dùng xác nhận focus; bài thử dùng helper kích hoạt đúng cửa sổ Unity, tự Pause/Resume khi OS mất focus, không bỏ guard sản phẩm. Tương tác pickup/quiz/chuông/checkpoint qua API sau kiểm tầm3m/LOS; C1 hoàn tất là fixture hợp lệ, AI chiến đấu dừng. Một số lượt phát triển harness dừng do focus, điểm đứng nằm trong collider pickup hoặc fixture thiếu điều kiện C1; giữ trong Logs, không coi là lỗi gameplay đã sửa. [Bàn giao](reports/C2_Traversal_Delivery_2026-11-05.json) xác nhận save chính/bak/tmp trả nguyên bytes, meta giữ GUID và SHA những phần không đổi. Chưa thử full P4/P5, tất cả đường tùy chọn/quay ngược, chơi tay/cân bằng/FPS hoặc build Windows mới; art C2 còn greybox và sẽ làm ở lượt7.

## C2 lượt1 — chuyển chương và mở đầu —05/11/2026

Đã thực hiện lượt1 theo yêu cầu “thực hiện tiếp”. [Worklog/ảnh](C2_OPENING_WORKLOG.md), [hàng đợi](CHAPTER02_MECHANICS_PLAN.md). Lượt2 hiện đã đạt ở trên; các giới hạn bên dưới thuộc mốc lượt1.

Phát hiện cổng C1 tại(-7,0,307) bị vách/trụ29–30 bao kín sau mở rộng; chuyển nguyên root `ChapterExit_C1` ra sân(-6,0,300) trong Main/Preview, giữ script/ref/điều kiện/đích. Lời dẫn Kim Quy nhắc luồng gió tới Chim Lạc. C2 có `ART_C2_Opening`, giấy `c2_guide_wind` đọc E/J, lông low poly của dự án tại(1.6,1.1,-2.4), dấu đường/vùng sáng và hai mục tiêu mở đầu. Story/Journal dùng khung cuộn riêng để chữ không đè nút. AbilityPickup giữ listener sống để restore trước nhặt hiện lại đúng hình/collider; GameSession đặt transfer snapshot trước LoadScene và chặn chuyển lúc pause/menu. Giữ ID cũ, schema4, model/rig An; không tải asset mới.

[Editor](reports/C2_Opening_Editor_2026-11-05.json): **21checks,0failures**; cổng có capsule/ray thông và NavMesh nối từ checkpoint cuối, ba scene không missing scripts, NavMesh C2 giữ asset riêng. [Play Mode](reports/C2_Opening_PlayMode_2026-11-05.json): **74checks,0failures,0runtime errors**, dùng SaveService thật tạo fixture C1 trước phục dựng, bệ/cổng/nút cuối C1 thật, chuyển scene và menu/Continue thật. Giữ đúng2thuốc/3lá/2chi, đèn, Phúc Kim Quy, lore/giấy C1; save `c2_cp_start`; nhặt giấy/lông, restore trước nhặt, lưu ở lửa và Continue giữ dữ kiện. Cổng bị khóa trước phục dựng; pause không cho chuyển; kiểm vị trí lông cạnh An và vùng chữ cuộn tách nút.

Đây là API/physics aim và vị trí fixture, **không E bằng bàn phím, đánh hết C1, đi toàn tuyến C2 hay Windows mới**. C1 prerequisites/boss được đặt bằng fixture; save cá nhân chính/bak/tmp trả byte-for-byte sau từng lượt thử. Lượt đầu dừng ở cổng đã được giữ riêng, không che lỗi bằng bỏ kiểm tra. Bản Windows C1 ở dưới có trước sửa C2 hiện tại. Backup `SourceAssets/SceneBackups/2026-11-05_C2Opening`; stage2–7 chưa nghiệm thu.

## Chương2 — chia việc, rà soát và sửa cơ chế có sẵn —05/11/2026 (lượt0)

Người dùng chọn **chia việc, kiểm tra và sửa phần đã có trước**. [Lộ trình C2](CHAPTER02_MECHANICS_PLAN.md) chia7lượt; ở thời điểm lượt0, phần kế tiếp là1. Lượt1 hiện đã đạt ở trên. Không tự triển khai C3. Scene03 vẫn là blockout; lượt0 không thay đồ họa/An, ID/schema4 hoặc nội dung scene.

Đã sửa `ThrowerBrain` đánh xuyên tầng/phụ thuộc telegraph hình ảnh, hủy đòn khi receiver được cấu hình choáng; `ChimLacFocusReceiver` buộc dùng cột gió khi chim đậu, chặn tiến độ trong pause/delta lỗi; `BossBase/BossChimLac` reset sạch bất tử/trần choáng/FSM/tiến độ/telegraph; `WindColumn` đồng bộ khi disable/enable và đọc đúng actor. `WorldStateStore.RestoreVersion` chỉ trong RAM giúp `SequencePuzzleController` hủy input đang chờ khi thay snapshot, không hủy lượt khi world có dữ kiện khác. Receiver C2 hiện **chưa bật choáng trong scene**; probe bật bằng fixture để kiểm hợp đồng, không tự bổ sung art/sao/animation quái C2.

[Editor](reports/C2_Mechanics_Editor_2026-11-05.json): **21 checks,0failures**, xác nhận7cột gió,4bệ,5bia,3chuông,2quái ném,1boss,3checkpoint đúng catalog và refs. [Play Mode](reports/C2_Mechanics_PlayMode_2026-11-05.json): **56 checks,0failures,0runtime errors**; trigger nâng/lơ lửng/ra cột thật, chuông sai/đúng/restore, bốn quiz và thưởng không lặp, quái ném, Focus trên cao/pause/grace, stun60damagecap và reset giữa choáng/bay. API/vị trí fixture, không phím E/RMB tay; dừng AI khác và autosave trigger để cô lập. Save cá nhân chính/bak/tmp được bảo vệ và trả byte-for-byte.

Chưa thử đi toàn tuyến C1→C2 hiện hành, nhảy cầu/tất cả bệ bằng input, pha cuồng nộ/giết boss/lưu-thua-thắng cuối C2 hoặc Windows mới. Bản Windows C1 dưới đây **có trước sửa C2 này**. Khoảng thiếu còn giữ: điểm quiz sai xuyên restart, giao dịch thưởng nhiều loại item, xử lý save lỗi ở QuizSequence, xác minh nguồn tri thức, cân bằng/đồ họa/audio. Backup `SourceAssets/SceneBackups/2026-11-05_C2MechanicsAudit`; scene03/meta giữ SHA so với backup. Kết quả này thay dòng “chưa có report C2 hiện hành” trong kiểm kê cũ, không biến nhật ký bot cũ thành nghiệm thu mới.

## Giấy hướng dẫn và căn bệ/vật phẩm —05/11/2026

Đã ghép Main/Preview, backup `SourceAssets/SceneBackups/2026-11-05_GuidesPedestals`. [Editor report](reports/C1_GuidesPedestals_Editor_2026-11-05.json) xác nhận15mesh A24 mỗi scene được căn đúng tâm/chạm nền, không còn `Top_Bronze_Rim`, ba mảnh đặt giữa và cách mặt bệ2,5cm. Nguyên nhân lệch là co Fit sau khi bù origin mà không căn lại tâm; đã sửa cả factory và instance hiện hữu bằng mesh bounds biến đổi, kể cả reward chưa active.

Thêm hai giấy tại trại (giới thiệu và điều khiển/lưu/chế thuốc), một giấy chuẩn bị trước Đàn Kim Quy; tổng5giấy, dùng chung E/Story/Journal và Flags. Ba ID mới `c1_guide_camp_intro`, `c1_guide_camp_controls`, `c1_guide_kim_quy`; ID cũ và schema4 giữ nguyên. Bệ đèn trước đây chỉ còn collider do renderer tắt; nay có A24 độc lập với pickup, các crystal/checkpoint/giấy được căn lại. Story mở ở đầu trang cho nội dung dài.

[Play Mode](reports/C1_GuidesPedestals_PlayMode_2026-11-05.json): **238 checks, 0 failures, 0 runtime errors**; [toàn tuyến](reports/C1_GuidesPedestals_Traversal_2026-11-05.json): **542 checks, 0 failures, 0 runtime errors**. Bệ đèn còn sau khi nhặt và Continue; năm giấy được thu thập/đọc lại/lưu. Unity mất focus nên phần tương tác của lượt này dùng API và physics ray, không xác nhận thao tác E/RMB bằng tay; guard input runtime giữ nguyên. Bài toàn tuyến dừng AI và dùng cờ thắng boss để cô lập đường đi/save. [Kiểm tra tiếp cận](reports/C1_GuidesPedestals_Access_2026-11-05.json) xác nhận năm giấy ở cả Main/Preview có chỗ đứng đủ khoảng trống capsule, nền đi được và tia tương tác không bị che.

[Windows x64](reports/C1_GuidesPedestals_Build_2026-11-05.json): **Succeeded, 0 errors, 485 shader warnings** từ AI Inference/Sentis; [BuildReport](reports/C1_GuidesPedestals_NativeBuildReport_2026-11-05.json). Bản cập nhật tại `Builds/Chapter01Revision/Windows/SonDoong.exe`, giữ cùng Data/DLL/CREDITS. [Bàn giao](reports/C1_GuidesPedestals_Delivery_2026-11-05.json) xác nhận SHA, credit và save cá nhân trả nguyên trạng; [Editor cuối](reports/C1_GuidesPedestals_EditorState_2026-11-05.json) dừng Play, mở Main sạch. Chưa chơi tay bản Windows hoặc nghiệm thu FPS. [Chi tiết và ảnh](C1_GUIDES_PEDESTALS.md); báo cáo các mục bên dưới là lịch sử trước bước này.

## Bỏ hiệu ứng màu suy yếu, giữ sao choáng —05/11/2026

Theo xác nhận mới nhất: `EnemyLanternReceiver` không còn ghi tint vào material; `EnemyPresentation` không còn thêm emission theo trạng thái suy yếu. `EnemyStunIndicator` giữ ngôi sao khi choáng. Cơ chế suy yếu/sát thương×1,5, choáng4s/2s, cúi đầu và khóa đòn giữ nguyên. Các ref serialized tint/surfaces cũ giữ ẩn để tương thích prefab/builder, không điều khiển material nữa.

[Play Mode riêng](reports/C1_NoWeaknessVisuals_PlayMode_2026-11-05.json): **52checks/0failures/0errors**, kiểm sao vẫn hiện, màu/emission của FBX trước/sau không đổi, multiplier×1,5 và khóa đòn/miễn choáng/pause cho cả hai actor. Focus cấp qua receiver API trong bài kiểm hình này; combat có fixture như ghi trong report. Save chính/bak/tmp và thiết lập cũ đã trả lại. [Windows cập nhật](reports/C1_NoWeaknessVisuals_Build_2026-11-05.json): **Succeeded/0errors/0warnings**, cùng đường dẫn `Builds/Chapter01Revision/Windows/SonDoong.exe`; chưa chơi tay bản Windows. [SHA và save](reports/C1_NoWeaknessVisuals_Delivery_2026-11-05.json); [Editor cuối](reports/C1_NoWeaknessVisuals_EditorState_2026-11-05.json) mở Main sạch, đã dừng Play. Các báo cáo Revision bên dưới thuộc mốc trước thay đổi này.

## Revision lửa/trống/gương/túi đồ C1 — 05/11/2026 (trước bỏ màu suy yếu)

Main và Preview đã có nhóm `World_Geometry/ART_C1_Revision`, mô hình tương tác vẫn nằm dưới root gameplay cũ. Chi tiết file/công cụ và bằng chứng ở [C1_REVISION_WORKLOG](C1_REVISION_WORKLOG.md). Không thay model/rig An.

- Bỏ bàn C1, thêm nút **I → Chế bình máu**, công thức1 Lá cẩm+1 Linh chi→1 Bình máu; giao dịch kiểm sức chứa sau khi trừ nguyên liệu, debounce0,25s unscaled, không autosave. E lửa giữ lưu riêng.
- Lửa particle chuyển động/khói/tàn/ánh dao động, ghế WoodLog dùng scale đều, bỏ vật cản của ghế cũ. Ba A20 có dấu Mặt Trời/Cánh Chim/Sóng Nước, gỡ `DrumVisualLabel` tự sinh A/B/C; enum/ID nội bộ giữ nguyên.
- A22 cửa có hoa văn đồng và đá khép lên tới6,15m; A23 gương được fit theo mặt phẳng riêng trước yaw, mặt bạc/đồng; A24 bệ cho ba mảnh và checkpoint. FBX tối ưu riêng, không sửa asset nguồn. Các refs đường đá bị bevel hai lần đã trả về mesh còn nguyên; generator chặn lặp.
- Hai giấy gợi ý tùy chọn nhặt bằng E, mở Story và giữ ở Nhật ký bằng Flags mới; không đổi schema4. Có scrollbar, icon túi và card UI mới. URP fog Exp2+năm bank particle thưa.
- Sửa visual yaw180 của cả hai Hắc Ảnh/Hộ vệ; `EnemyLanternReceiver` choáng4s/2s, immunity3s và lượt chiếu mới, cúi đầu/dấu sao/khóa đòn. Hắc Ảnh xóa path/velocity NavMesh khi choáng. Focus callback của InputReader hoãn đọc binding tới Update để tránh lỗi khi Unity tháo device/đổi layout.
- [Stun/combat](reports/C1Revision_Stun_2026-11-05.json): **50 checks** sau sửa marker bị thân che ở cự ly gần; [Integration](reports/C1Revision_PlayMode_2026-11-05.json): **213 checks**; [Traversal](reports/C1Revision_Traversal_2026-11-05.json): **542 checks**. Tất cả **0 failures/0 errors**. Toàn tuyến giải trống/gương thật, ba mảnh, cổng, checkpoint/Continue/rơi/hồi sinh; bài Integration kiểm death boss qua LMB/CombatController. Lượt Stun cuối mất focus ở đoạn chém nên kiểm boss death qua EnemyHealth API, ghi rõ trong report. Phép thử có fixture vị trí, mục tiêu đứng yên ở bài tầm chiếu5m và bất tử khi chém boss; khoảng kiểm khóa damage do choáng dùng người thử nhận damage thật.
- [Editor validation](reports/C1Revision_EditorValidation_2026-11-05.json): Main/Preview không missing scripts/material lỗi, đủ5A22/2A23/3A20,4spawn trên NavMesh, crown collider khép. [Metadata](reports/C1Revision_Metadata_2026-11-05.json):15meta trong backup trước revision giữ SHA; [Editor log](reports/C1Revision_EditorLog_2026-11-05.json) không có CS error/exception/assert/meta-write failure mới từ mốc Integration.
- Save cá nhân chính/backup/tmp được trả byte-for-byte sau các probe; PlayerPrefs được trả sau Integration. [Windows Revision cuối](reports/C1Revision_Build_2026-11-05.json) **Succeeded,0errors,0warnings** ở lượt incremental sau chỉnh marker; size292.831.876bytes. Lượt build đầy đủ trước đó có485cảnh báo Sentis, giữ trong `C1Revision_*_FullShaders_2026-11-05.json`; cache khiến lượt cuối không phát lại, không coi đã sửa shader package. Chạy `Builds/Chapter01Revision/Windows/SonDoong.exe` với Data/DLL/CREDITS cùng thư mục. Các kết quả Completion/Expanded dưới đây là lịch sử trước revision.

Người dùng xác nhận A22/A23/A24 từ Sketchfab free; URL/tác giả/giấy phép từng mẫu chưa nằm trong gói, đã ghi đúng mức biết được ở credit. Chưa cần thêm asset. Chưa nghiệm thu người chơi mới, FPS/máy thứ hai hoặc chơi tay bản Windows.

[Bàn giao cuối](reports/C1Revision_Delivery_2026-11-05.json) ghi SHA scene/EXE/runtime DLL, xác nhận sáu class runtime mới có trong bản chơi, bốn probe Editor bị loại, credit trùng nguồn và save cá nhân đã trả đúng hash. [Editor cuối](reports/C1Revision_EditorState_2026-11-05.json): Play=False, compile=False, mở `02_HangLinhMach`, dirty=False. [Ảnh kết quả và chi tiết](C1_REVISION_WORKLOG.md#ảnh-kết-quả).

## Hoàn thiện C1 theo ảnh lỗi — 05/11/2026 (trước revision)

Người dùng đã giao làm cả Hắc Ảnh/Hộ vệ, đèn sen, UI/audio/cửa và vật cảnh C1 bằng asset miễn phí đã nhập; **chỉ loại trừ model/rig An**. Không áp giới hạn chờ làm quái của lượt cũ lên công việc này. Chi tiết tại [CHAPTER01_COMPLETION_WORKLOG](CHAPTER01_COMPLETION_WORKLOG.md).

- Ba metadata DungeonModularPack đã ImportAsset + SaveAndReimport thành công, giữ GUID; [báo cáo](reports/C1Completion_Metadata_2026-11-05.json). Không có bằng chứng file readonly lúc kiểm tra, không khẳng định sai nguyên nhân cũ; không xóa meta/Library/ACL.
- Main + Preview có tám đầu nối hang khép kín, collider mặt ngược cho năm vách đá mỏng, NavMesh bake lại. Teleport báo warp cho Cinemachine3, có kiểm tra va chạm cuối pipeline và ẩn body lúc camera ép sát. Giữ giếng trời giữa khoang và toàn bộ root/ID/ref/save.
- Ghost A08 có năm clip; Golem Kevin có sáu clip bone do dự án tạo vì nguồn không kèm animation. EnemyPresentation theo FSM; AI/damage/motor hiện hành giữ nguyên. Cửa A10/sigil, tinh thể/bình A17, nấm A19/cây A11, mảnh đồng và đèn sen mới dưới object gameplay cũ. Không cần thêm asset trả phí.
- HUD mở đầu Vườn Rêu, 3 mảnh/2 câu đố; menu/settings/pause/death/confirm/toast/túi/nhật ký/story/boss bar đồng bộ, chữ Noto Sans. Ba slider âm lượng điều khiển mixer dB; có fallback khóa cũ, debounce flush, nhạc/ambience/crossfade/one-shots. Xem [audio](AUDIO_SETTINGS.md), [HUD](QUEST_HUD.md).
- RelicAltar rollback restoration/ability khi SaveAt false, không mở màn kết trước khi lưu thành công. Native schema4/migration legacy1–5 và WorldIds không đổi.
- [Integration](reports/C1Completion_PlayMode_2026-11-05.json): **150 checks, 0 failures/errors** sau sửa camera/collider; E qua Input System chọn riêng bàn và lửa; 80 góc camera có kiểm overlap; hoạt ảnh/quái gây damage; chuột trái qua CombatController; restoration/save lỗi/success/ending/Continue/death/respawn. Combat dùng fixture vị trí, trùm đứng yên và người thử bất tử khi chém, không là người chơi nghiệm thu cân bằng.
- [Traversal](reports/C1Completion_Traversal_2026-11-05.json): **569 checks, 0 failures/errors**, chạy lại sau collider mặt ngược: cả bốn đường nối, hai câu đố thật, ba mảnh, cổng và checkpoint/Continue/rơi/hồi sinh. Phần thắng boss ở bài này là fixture; bài Integration kiểm death/event boss qua health/combat thật.
- Mỗi probe trả save chính/backup/tmp byte-for-byte và Integration trả PlayerPrefs/chất lượng cũ. Ảnh native Game View 1920×1080: `docs/images/c1-complete-native-*`; capture UI thêm 1280×720/1600×900/1600×1000.

[Windows x64 Release mới](reports/C1Completion_Build_2026-11-05.json): **Succeeded, 0 errors, 485 shader warnings**, size theo BuildReport 282.066.148 bytes. Cảnh báo vẫn từ AI Inference/Sentis, không phải lỗi biên dịch game. Chạy `Builds/Chapter01Complete/Windows/SonDoong.exe` cùng Data/DLL/CREDITS; bản Chapter01Expanded dưới đây là mốc trước lượt hoàn thiện. Chưa nghiệm thu chơi tay Windows/máy thứ hai, FPS/bake GI hoặc cân âm trên loa; nhạc A38 và ba note A33 vẫn âm thử. Model An giữ nguyên theo yêu cầu.

[Bàn giao](reports/C1Completion_Delivery_2026-11-05.json) ghi SHA scene/EXE/assembly/report và xác nhận native assembly có runtime mới, không chứa ba probe Editor; credit bản chơi trùng nguồn. [Editor cuối](reports/C1Completion_EditorState_2026-11-05.json): dừng Play Mode, mở `02_HangLinhMach`, scene sạch. Các bước kiểm thử đã trả save cá nhân và thiết lập cũ.

## C1 mở rộng — 05/11/2026 (mốc nền trước lượt hoàn thiện)

Theo yêu cầu mới, đã thay địa hình hẹp bằng năm khoang lớn và bốn lối hang uốn cong trong `02_HangLinhMach`, sau khi dựng trong `92_EnvironmentPreview`. Nhóm hiện hành `World_Geometry/ENV_C1_ExpandedWorld`; hình cảnh trước đây lưu inactive. Các kích thước/tọa độ và kết quả ngày 04/11 bên dưới thuộc phiên bản trước mở rộng khi có khác biệt.

- Phạm vi dọc khoảng 330 m; hang cao 16–25 m, khoang rộng danh nghĩa 36–48 m. Đường nối có nền 10,5 m, dải lát đá giữa 4,5 m, cây/đá/trụ dẫn sáng ở mép. Cụm đá và dương xỉ đặt chạm nền; vòm có khe giếng trời.
- Asset đã nhập: A09/A10/A11/A14/A15/A16/A20; không cần thêm gói trả phí. Texture atlas A13 không được lát lặp; đã đổi sang bề mặt A14 để hết dải đen. Vật liệu, texture bản sao 1K và mesh mới ở `Assets/_Project/Art/Chapter01Expanded`.
- Giữ root/ref/ID gameplay và schema 4. Dời các khu theo nhóm, giữ hai gương cách 5 m; căn lại cổng, spawn, bounds đấu trường và KillZone. NavMesh bake lại bằng Physics Colliders. KillZone được tách khỏi nhóm cảnh lưu trữ để tiếp tục hoạt động.
- Backup scene và `.meta`: `SourceAssets/SceneBackups/2026-11-05_ExpandedC1`. SHA metadata của cả hai scene trùng bản đầu, [báo cáo GUID](reports/ExpandedC1_Metadata_2026-11-05.json).
- Công cụ mới `Assets/_Project/Editor/Chapter01ExpandedLayout.cs`; probe mở rộng trong `Assets/_Project/Tests/CampEnvironmentSmokeProbe.cs`. Không tự chạy stage/apply lên main đã mở rộng.
- Kiểm tra Editor: 206 mẫu tâm đường có nền và khoảng trống đi bộ; 149 mặt cắt kiểm tra vách/cổng đóng không có lối vòng tại các điểm lấy mẫu; bốn checkpoint có nền, material hỗ trợ, hai gương giữ khoảng cách. Cửa puzzle hẹp được căn rộng cùng vách, giữ object/collider/script gốc.
- [Play Mode](reports/ExpandedC1_PlayMode_2026-11-05.json): **569 checks, 0 failures, 0 runtime errors**, gồm Boot/New Game, chế đúng một thuốc, tia E chọn bàn và checkpoint riêng, bốn đường cong, A–C–B, tia phản xạ qua hai gương thật, ba mảnh/hai puzzle, cổng, 56 góc camera, lưu/Continue ở spawn mới, rơi vào KillZone và hồi sinh an toàn. Save chính/backup/tmp gốc được trả byte-for-byte.
- Phạm vi kiểm chứng: CharacterController/API, AI tạm dừng để đo đường; cờ thắng Hộ vệ dùng fixture cho phép thử save, không phải đánh trùm thật. Lượt đầu thiếu focus được lưu riêng; đã chỉnh đá lấn hai cửa hang. Tuyến đo trong Điện Trống được đưa về đường chính trước khi rẽ ra cửa để tránh cụm đá rìa. Check Continue chờ nhân vật ổn định chạm đất sau khi tải scene, không ép vị trí để làm phép thử đạt.
- [Windows x64 Release cuối](reports/ExpandedC1_Build_2026-11-05.json): **Succeeded, 0 errors, 485 shader warnings** từ gói AI Inference/Sentis (25 pixel shader, 460 ConvGeneric compute). [BuildReport gốc](reports/ExpandedC1_NativeBuildReport_2026-11-05.json); không sửa package ngoài phạm vi cảnh. Chạy `Builds/Chapter01Expanded/Windows/SonDoong.exe`, giữ cùng thư mục `SonDoong_Data` và DLL đi kèm. Toàn thư mục khoảng 275 MB, có `CREDITS.txt`.
- [Bàn giao](reports/ExpandedC1_Delivery_2026-11-05.json) ghi SHA scene/EXE/assembly/report, credit trùng nguồn và assembly Windows không chứa probe Editor. [Editor cuối](reports/ExpandedC1_Editor_2026-11-05.json) đã kiểm tra sau lượt hiển thị/normal map/bệ đỡ cuối. Unity đã dừng Play, mở `02_HangLinhMach`, scene sạch (dirty=False). Chưa chơi tay bản Windows.

[Bố cục, tọa độ, nguồn asset và ảnh](CHAPTER01_EXPANDED.md). Credit A20 Aaannnn/CC Attribution được giữ trong [CHAPTER01_ASSET_CREDITS](CHAPTER01_ASSET_CREDITS.txt) và `CREDITS.txt` cạnh bản Windows. Actor vẫn prototype; chưa bake GI, đo FPS/máy thứ hai hoặc nghiệm thu chiến đấu trùm bằng người chơi.

**Đồng bộ 04/11/2026, Asia/Bangkok.** Đối chiếu workspace trên nhánh `main`, HEAD `ba58ff7`, gồm thay đổi chưa commit sau merge và khu mẫu trại. Đợt đồng bộ tài liệu ban đầu chỉ đọc/đối chiếu; **lượt tiếp theo đã chỉnh cơ chế nhân vật theo yêu cầu mới**, chạy Play Mode và build Windows. Xem mục điều khiển bên dưới, không áp câu “chưa thử” trong audit cũ lên kết quả mới.

Đọc [PROJECT_MEMORY](PROJECT_MEMORY.md) để biết quyết định thiết kế; [CURRENT_ARCHITECTURE](CURRENT_ARCHITECTURE.md) để dùng đúng API/ID; [REQUIREMENTS_MATRIX](REQUIREMENTS_MATRIX.md) để tra yêu cầu và khoảng thiếu. Toàn bộ nhật ký cũ giữ tại [bản lưu trước đồng bộ](history/PROJECT_STATUS_before_sync_2026-11-04.md), không dùng các câu “hiện tại/chưa có” ở đó làm trạng thái mới.

## Quyết định hiện hành của người dùng

1. **5 chương**, ưu tiên **chương 1**. Yêu cầu 05/11 đã giao hoàn thiện cả Hắc Ảnh/Hộ vệ/UI/audio/đèn/cửa; model An vẫn loại trừ.
2. **Stylized Việt Nam**, cho phép chi tiết cao hơn, là quyết định phong cách mới nhất 06/11; low poly hoạt hình 3D là lựa chọn/bản dựng 04/11 trước đó. A09/A11/A16 đã dùng cho Trại Giếng Trời. Giữ collider nền/tuyến, gameplay root/ref/ID khi thay model.
3. **Chưa chốt hạn mới**. Lịch 7 ngày và 12 tuần chỉ là dự kiến/tham chiếu cũ.
4. Giữ **Master/Music/SFX** riêng; đã nối lại ba slider/mixer ở lượt 05/11.
5. Giữ HUD C1 bắt đầu **Vườn Rêu**, tiến độ **3 mảnh/2 câu đố**; QuestTracker đã khôi phục yêu cầu này ngày 05/11.
6. Trại C1 theo yêu cầu mới ngày05/11: **bỏ bàn chế, I mở túi để chế bình máu**, **E tại lửa lưu**; chế không tự lưu. C2 giữ altar mở panel chế.
7. **Điều khiển An nhanh, gọn, ít quán tính**, lựa chọn 04/11. Lượt 05/11 giữ cơ chế/rig An, sửa camera liên quan lỗi ảnh và làm quái đã được giao.

Các xác nhận phạm vi/lịch/audio/HUD được người dùng trả lời trong chính lượt đồng bộ ngày 04/11. Nguồn đã sửa ưu tiên trong AGENTS, MEMORY, SPEC_INDEX và bảng yêu cầu; không viết lại lịch sử hoặc tự giảm yêu cầu để khớp phần code còn thiếu.

## Kiểm kê nền ngày 04/11 (thay đổi C1 mới xem mốc 05/11 ở đầu)

| Phần | Trạng thái đã đối chiếu | Giới hạn |
| --- | --- | --- |
| Editor/package | Unity 6000.4.8f1; URP 17.4.0; Cinemachine 3.1.7; Input 1.19.0; AI Navigation 2.0.12; ProBuilder 6.0.9 | Khác 6.3 LTS trong spec gốc; không có quyết định đổi Editor |
| Code dự án | **109 file C#** trong `_Project` sau lượt art C1 (thêm Chapter01EnvironmentSetup sau lượt melee); input Gameplay/UI và cấu hình liên quan | Mã hiện diện/đọc được không phải chứng nhận nghiệm thu |
| Serialized asset | 10 scene, 35 prefab gồm Resources UI, 131 `.asset`, 154 material, 1 shader riêng, 1 controller, 9 clip, 3 mask, 1 mixer, 1 input, 1 asmdef trong `_Project` | `.asset` gồm 37 SO và dữ liệu khác; mesh/texture/audio nhập được kiểm kê metadata/ref, không kiểm nội dung nhị phân bằng Play |
| Build Settings | Bật đúng 00_Boot,01_MainMenu,02_HangLinhMach,03_GiengTroiChimLac; Windows profile dùng danh sách chung | Chưa có C3–C5; scene thử/Template không trong build |
| C1 | Năm khu, đèn/trống/gương/dao/Hắc Ảnh/Hộ vệ/cổng/phục dựng/save/UI/tri thức có code và cấu hình | Đã ghép art năm khu và thử hồi quy hình học/API; actor còn prototype, chưa duyệt chơi tay toàn tuyến/trùm |
| C2 | Scene 03, 5 phòng, Cột Gió, chuông, quái ném, Chim Lạc, quiz/reward/tri thức/chuyển chương có code/data | Bot nhánh cũ có lịch sử thử; chưa xác nhận lại full tuyến hiện hành/Windows |
| C3/C4/C5 | Có đặc tả trong `spec/chapters` | **Chưa có scene/runtime/data chương**; chưa có hai cái kết |
| Runtime | AppRoot: Settings/Input/Session/UI; WorldStateStore/InventoryService/SaveService theo scene; PlayerMotor điều khiển An | Chưa có ChapterContext/WorldIdCatalog SO/int-state API theo thiết kế |
| Save | Native schema 4, đọc legacy version 1–5; file `save_v1.json`+`.bak`/`.tmp` | Không còn dùng SaveData v5/PlayerInventory của nhánh prototype làm hợp đồng hiện hành |
| Art | C1 có ART_Camp và ART_C1_Environment cho năm khu; actor/quái còn prototype/khối, animation thử | Không gọi cảnh/model cuối hoặc đã bake/đạt FPS |

Kiểm kê máy đọc được và SHA nguồn nằm trong [ProjectAudit_2026-11-04.json](reports/ProjectAudit_2026-11-04.json). Chi tiết mã ở [RuntimeAudit](reports/RuntimeAudit_2026-11-04.md), phạm vi/chương ở [ScopeAudit](reports/ScopeAudit_2026-11-04.md). Có package `com.coplaydev.unity-mcp` trong manifest không chứng minh phiên này đã kết nối Editor.

## Khu mẫu Trại Giếng Trời

- Preview `Assets/_Project/Scenes/92_EnvironmentPreview.unity`; camera tham chiếu sau spawn, không actor mới. Cube mốc nằm trong `Layout_Markers_EditorOnly`, mặc định tắt.
- Màn chính: `World_Geometry/ENV_01_Camp/ART_Camp`; ENV được đổi tên từ Area_Camp, giữ object. Tắt hình thử cũ, giữ collider nền/vách; đá/lều có collider hộp, cây chặn thân, bụi/cỏ không collider.
- Nền trại 20×20 m, nền hành lang 4×10 m, lòng giữa vách 3 m. Vách bên 17–19 m, xa khoảng 13 m, giếng trời mở; đá xám lạnh/cây rêu/nắng ấm. Lửa trái, bàn giữa, lối đi phải trong camera tham chiếu.
- `Campfire_Placeholder` tại(-4,0,0) giữ CheckpointAltar `cp_trai`, spawn(0,.2,-5); `Gameplay/Camp_CraftingStation` tại(-3,0,3) dùng CampCraftingTable→InventoryService.TryCraft. Model tương tác là prefab con; không đổi ID pickup/save.
- A09/A11/A16 đã được người dùng nhập/chọn, không tải trùng. A10/A12/A14 không trong ART_Camp; A14 có trên đĩa. Vista cuối hành lang chỉ bật trong preview, main dùng Vườn Rêu hiện có.
- Backup scene+.meta: `SourceAssets/SceneBackups/2026-11-04_CampEnvironment`, có `BeforeIntegration_001345`. Công cụ Editor `CampEnvironmentSetup`; menu `Tools/Son Doong/Camp Environment`. Không chạy “stage/refine” để đọc tài liệu vì đó là thao tác dựng lại cảnh.
- [CAMP_ENVIRONMENT](CAMP_ENVIRONMENT.md) giữ ảnh/asset/cách kiểm tra. Scene có cấu hình đèn/probe thử, **chưa bake GI hoặc đo FPS thực**; Windows build mới và giới hạn nằm ở mục điều khiển.

## Bối cảnh toàn chương 1 theo năm ảnh — 04/11/2026

Đã dựng và kiểm tra trong `92_EnvironmentPreview`, ghép vào `02_HangLinhMach`. Năm khu có nền/vách/trần hang, nhũ đá, cây/rêu/dương xỉ, đạo cụ, khảm đồng/ngọc, tinh thể và ánh sáng riêng. Trại giữ `ART_Camp`; nhóm mới `World_Geometry/ART_C1_Environment` bổ sung năm khu, các model tương tác nằm dưới gameplay root cũ. Giữ ID/ref/spawn và collider cũ; thêm 17 collider đơn giản ở rìa/tượng, bake NavMesh bằng Physics Colliders. Không thêm actor/quái mới hoặc đổi tuyến/puzzle/save.

[Bản dựng, nguồn asset và năm ảnh](CHAPTER01_ENVIRONMENT.md). Đã kiểm tra **143 cụm cây chạm nền, 23 mesh rêu theo mặt đá**, material được hỗ trợ; tổng 720 renderer trang trí mới kể cả tượng dưới gameplay root, chưa phải số draw call/FPS. Tượng và collider của nó nằm dưới RelicAltar cũ để tia E không bị chặn bởi một object trang trí không có tương tác. A09/A10/A11/A16 đã có đủ; các chi tiết bổ sung là mesh/shader của dự án, không yêu cầu asset trả phí.

[Editor](reports/Chapter01Art_Editor_2026-11-04.json) và [Play Mode](reports/Chapter01Art_PlayMode_2026-11-04.json): **145 checks, 0 failures, 0 runtime errors**. Gồm Boot/Chơi mới, đi vòng các bệ qua năm khu, 56 góc camera, chế/lưu/Continue, A-C-B, quay gương, receiver/cổng và agent đứng trên NavMesh. Đây là controller/API; AI được dừng trong đoạn đo đường, receiver gương dùng API, không chứng nhận người thật đánh trùm/giải đầy đủ quang học. Các lượt probe đầu chạm bệ thưởng cũ khi đi thẳng; đã sửa tuyến đo đi vòng bệ. Một lượt chưa nhận đèn nên save từ chối đúng; đã bổ sung prerequisite nhận đèn vào phép thử, không sửa validator/save để làm phép thử đạt. Save chính/backup/tmp gốc được trả byte-for-byte.

[Windows x64 Release](reports/Chapter01Art_Build_2026-11-04.json): **Succeeded, 0 errors, 485 shader warnings Sentis**; `Builds/Chapter01Environment/Windows/SonDoong.exe`. Binary scene chứa nhóm art và model tượng gắn dưới altar cuối cùng; assembly không chứa probe Editor. Chưa chơi tay bản Windows.

Scene/.meta backup: `SourceAssets/SceneBackups/2026-11-04_Chapter01Art/`. Editor tool `Chapter01EnvironmentSetup`, menu `Tools/Son Doong/Chapter 01 Environment`. Chưa bake GI toàn chương, đo FPS trên máy tham chiếu hoặc duyệt chơi tay/hình cuối. Trạng thái này thay câu “ngoài trại còn blockout” ở audit trước; các báo cáo cũ giữ nguyên phạm vi lịch sử.

## Focus xa hơn và bỏ tia khi chém — 04/11/2026

Theo phản hồi mới: Focus quái tăng 8→10 m, puzzle giữ 8 m/reveal 5 m. FocusLight visual falloff 12 m/góc 90°. Tắt hẳn ribbon dao; LMB ngắt RMB và không tự chiếu lại cho tới khi thả/giữ lại RMB, có hint. Không thay animation/damage/stamina/AI/ID/schema.

[116 checks Play Mode](reports/FocusCombat_PlayMode_2026-11-04.json), 0 failures/errors: thêm kiểm tra quái 9.3 m, ngoài tầm, tường, puzzle giữ 8 m và tách LMB/RMB/không ranged damage. [Chi tiết + ảnh không tia](reports/FocusCombat_2026-11-04.md). Save gốc được trả byte-for-byte. Bản Windows mới: `Builds/FocusCombatValidation/Windows/SonDoong.exe`; các build trước giữ nguyên.

## Động tác dao sau xác nhận “cả hướng và động tác” — 04/11/2026

Đã làm lại Slash1/Slash2, thêm Lunge riêng, gắn Knife A16 vào RightHand, mask nắm cán và BladeTrail theo mũi dao trong .15–.30 s; bỏ cube SlashFX. Layer Melee fade/CrossFade giữ chân theo Idle A01, không root motion; roll/death/đèn giữ ưu tiên. Builder tái dựng tại chỗ, giữ GUID prefab/controller/2 clip cũ. Model vẫn mannequin A01, không phải tạo nhân vật/quái mới.

[Báo cáo + ảnh Play Mode](reports/MeleeVisual_2026-11-04.md): **106 checks Play Mode và 23 checks pose Editor, không failure/error**, gồm hướng camera và thêm wrist/foot/grip/trail/hai slash/lunge. Source save gốc đã được trả byte-for-byte. Đây là virtual input và số đo/ảnh engine, vẫn cần người dùng duyệt chơi tay.

[Windows Release mới](reports/MeleeVisual_Build_2026-11-04.json): **Succeeded, 0 errors, 485 shader warnings package Sentis**; `Builds/MeleeVisualValidation/Windows/SonDoong.exe`. Source backup: `SourceAssets/MeleeVisualBackups/2026-11-04`. Có 108 file C# _Project, 9 clip và 3 mask sau lượt này. Những report 76/91 ở dưới là các phiên bản trước, giữ để truy vết.

## Bản sửa hướng trước khi xác nhận cả động tác — 04/11/2026

Người dùng thử và báo điều khiển chuột khó, đánh không đúng. Đã sửa trục chuột dọc, đọc Look trước Combat/Motor trong cùng frame, dùng yaw hiện hành cho di chuyển và hướng camera cho đòn không lock-on. Đánh không còn lấy hướng S/A hoặc hướng đứng cũ; dừng trượt và locomotion animation trong đòn. Pivot được ghi sau chuyển động actor để tránh bị kéo theo.

[91 checks Play Mode](reports/CharacterAim_PlayMode_2026-11-04.json), 0 failures/errors: thêm 15 kiểm tra camera 4 hướng/hit đúng mục tiêu, đi lùi đánh và xoay+đánh cùng frame. Kết quả 76 checks bên dưới là phiên bản trước phản hồi, không dùng để bác bỏ trải nghiệm người chơi. [Nguyên nhân, phạm vi và bằng chứng](reports/CharacterAim_2026-11-04.md). Vẫn cần người dùng duyệt cảm giác tay; chưa thay model/clip động tác. Windows Release mới: `Builds/CharacterAimValidation/Windows/SonDoong.exe`, build thành công 0 errors/485 shader warnings Sentis; [build evidence](reports/CharacterAim_Build_2026-11-04.json). Bản build trước được giữ riêng.

## Điều khiển nhân vật — triển khai 04/11/2026

Đã áp dụng lên `PF_An_Prototype` và `AC_An` giữ GUID: phản hồi tăng/giảm tốc 30/45 m/s², xoay tối đa .06 s, đệm nhảy .15 s/coyote .12 s, ground normal/chạm trần/chia bước va chạm. `PlayerActionState` chia quyền đánh/lộn/đèn/E/Q và hit reaction; input giữ qua resume/focus không phát lại lệnh. Dao chốt hướng/LOS/dedup/đệm nối đòn; lộn lấy hướng cùng frame và reset đúng khi teleport. Camera chỉ có một nơi ghi pivot, lock-on ngắm thân, marker trước render Canvas; Animator giữ bind pose/cached params/reset pose, âm bước chân/tiếp đất nối SFX. Giữ tốc độ/ID/schema/luật C1 chưa lộn.

File chính: `Scripts/Player/{PlayerActionState,PlayerMotor,DodgeController,PlayerCameraController,LockOnController,PlayerAnimator,LanternController,LanternFocusScanner,PotionUser,PlayerVitals}.cs`, `Scripts/Combat/CombatController.cs`, `Scripts/Core/{InputReader,GameSession}.cs`, `Scripts/Interaction/{InteractionScanner,CampCraftingTable}.cs`, prefab An/controller dự án. Editor tool `CharacterPolishSetup`, opt-in `CharacterPolishSmokeProbe`; không thêm motor/input runtime thứ hai. Cả _Project hiện 106 file C# (103 ở audit ban đầu +3 file mới).

- [Nhân vật](reports/CharacterPolish_PlayMode_2026-11-04.json): **76 checks, 0 failures/errors**, virtual keyboard/mouse qua Input System, mô phỏng bước thời gian 30/60/120; gồm va chạm/nhảy/lộn/perfect/lunge/cột gió/lock-on/Focus/E/thuốc/craft/save/Continue/death. Không phải benchmark FPS hoặc chơi tay.
- [Trại chạy lại sau sửa](reports/CampEnvironment_PlayMode_2026-11-04.json): **53 checks, 0 failures/errors**, gồm 24 góc camera/3 vị trí, đường đi và craft/save/Continue.
- [Windows x64 Release](reports/CharacterPolish_Build_2026-11-04.json): **Succeeded, 0 errors, 485 shader warnings từ package AI Inference/Sentis**. Artifact: `Builds/CharacterPolishValidation/Windows/SonDoong.exe`. Khởi động nographics không managed exception; chưa thử gameplay có đồ họa trên Windows/máy thứ hai.
- Backup 38 file + SHA256 đã đối chiếu: `SourceAssets/CharacterPolishBackups/2026-11-04/manifest.json`; các probe đã trả primary/.bak/.tmp gốc byte-for-byte. Giữ thay đổi ngoài phạm vi, không tạo commit.

[Báo cáo chi tiết và giới hạn](reports/CharacterPolish_2026-11-04.md). Animation vẫn blockout; cần người chơi duyệt cảm giác tay, âm thanh, 4 hướng/khe thấp C2 và full C1→C2/boss. Actor sở hữu inventory, HUD/audio UI/save nhánh lỗi vẫn là gap riêng.

## Bằng chứng kiểm thử và phạm vi được kế thừa

| Bằng chứng | Có thể kết luận | Không được suy ra |
| --- | --- | --- |
| [Camp Play Mode 04/11](reports/CampEnvironment_PlayMode_2026-11-04.json) | **53 checks,0 failures,0 errors** sau merge: Boot/NewGame, đi quanh bàn tới hành lang, ray chọn bàn/lửa riêng, craft 1 thuốc, lưu cp_trai, 24 góc camera ở 3 vị trí, menu/Continue giữ thuốc, restore save gốc byte-for-byte | Không phải E/WASD thật, full C1/C2, edge-case craft, combat/boss hoặc Windows |
| [Camp Editor 04/11](reports/CampEnvironment_Editor_2026-11-04.json) |115 mẫu clearance, ảnh 4 góc, import/config/integration không failure trong lượt dựng trại | Không phải bake/performance hoặc nghiệm thu mỹ thuật của người chơi |
| Report Inventory/Crafting/Audio/Quest 02/11 trong `reports/` |76/57/35+5/64 checks và build của triển khai **trước merge** | Không gán các gate đó cho InventoryService/SettingsService/QuestTracker/schema 4 hiện tại |
| Nhật ký bot C1/C2 nhánh đã merge | Lịch sử mô tả nhiều phép thử Editor, `c2s` 212 s, một số thao tác khóa/khe kiểm tay | Không có raw report C2 hiện hành trong docs/reports; không phải Windows hoặc đo người chơi mới |
| [AssetTrials 30/10](reports/EnvironmentAssetTrials_2026-10-30.json), lịch sử import | Mẫu/phiên bản lúc đó có bằng chứng riêng;33 model vàGUID vẫn khớp manifest backup khi đọc lại | Không phải chạy lại import/Play với controller sau merge |

Bot `PlaytestBot.Chapter1.cs` vẫn đợi CraftingPanel mở khi E ở lửa; C1 nay dùng bàn riêng. Phải cập nhật kịch bản trước khi dùng bot toàn tuyến làm gate mới. Probe Camp là opt-in và không tự chạy khi chơi bình thường.

## Khoảng thiếu và rủi ro còn mở

Các mục dưới đây được phát hiện khi đọc mã/tài liệu, **được cập nhật theo lượt điều khiển tiếp sau**; các mục chưa giao ngoài phạm vi vẫn giữ nguyên. Nguồn/case chi tiết trong REQUIREMENTS_MATRIX và hai báo cáo audit.

| Nhóm | Hiện trạng cần giải quyết khi được giao |
| --- | --- |
| Bảo toàn save | NewGame xóa save trước tải scene thành công; RelicAltar vẫn công bố kết khi SaveAt false; native validation chưa đủ catalog/maxStack/ints/elapsed/header, Restore có thể bỏ slot sai |
| Combat/interact | Đã sửa LOS dao và action guard, có Play Mode. Ràng buộc actor sở hữu inventory ở bàn và full tuyến/case biên vẫn chưa đủ |
| Tri thức/reward | wrongThisSession không lưu qua restart; verified:1 không có hồ sơ KN01 độc lập/build gate; reward nhiều item chưa chứng minh nguyên tử |
| HUD/audio | C1 đã khớp Vườn Rêu/progress 3/2, ba slider/mixer và soundscape C1; còn nghe cân âm, nhạc cụ Việt và kiểm hai lần mở bản Windows; không suy thành hoàn thiện audio C2–C5 |
| Nền tảng C3–C5 | WorldIds có catalog nội dung/mốc C1/C2 và bốn ID năng lực chung, chưa WorldIdCatalog/ChapterContext/GetInt/SetInt; thiếu 3 scene, cơ chế, trùm, ending |
| ID | Runtime vẫn relic_drum_a/b/c; yêu cầu chuẩn fragment_* chưa làm. Không đổi lẻ, cần migration/ref/catalog |
| Dữ liệu legacy |5 SO còn trỏ script đã xóa: ATK_Guardian_Slam/Sweep và IT_LaCam/LinhChi/ThuocMau; chưa có ref tới chúng trong _Project, không tự xóa |
| Animation | Đã sửa Fly orphan bằng InAir trong AC_An giữ GUID, không sửa A01 nguồn. Animation vẫn blockout, chưa nghiệm thu mỹ thuật/cuối |
| Asset provenance | README A09 ghiC C0 khác catalog; License A11 có tiêu đề khác tên bộ; cần đối chiếu bản phân phối trước release, không sửa sourcelicense để khớp docs |
| Nghiệm thu | Chưa có chơi tay toàn C1→C2 hiện hành, toàngame 5 chương, gameplay Windows có đồ họa, máy thứhai, benchmark hoặc thời lượng người mới |

Quét tham chiếu serialized trong `_Project`, tra metadata ở Assets/Packages/PackageCache: **không trùng GUID asset, không thiếu/trùng local fileID ở 10 scene/34 prefab**; ở thời điểm audit có 6 tham chiếu ngoài chưa resolve (5 script legacy +1 motion Fly). Lượt điều khiển đã sửa Fly dự án, còn 5 SO script legacy chưa xử lý. Ba GUID nội bộ exposed parameter của mixer đã được loại khỏi phép kiểm asset-reference, không báo nhầm thành asset thiếu.

## Điểm tiếp nối

Đã xử lý yêu cầu điều khiển nhanh/gọn sau lượt đồng bộ; môi trường C1 vẫn là ưu tiên nội dung đã chốt. Các backlog khác không tự trở thành lệnh triển khai. Khi nhận công việc tiếp: đọc MEMORY/STATUS/MATRIX, kiểm lại file thật, chọn phần spec theo SPEC_INDEX, giữ thay đổi ngoài phạm vi. Nếu chuẩn bị build/nghiệm thu phải xử lý các gap bảo toàn dữ liệu và chạy hồi quy trên đúng phiên bản, không dùng report prototype cũ thay kết quả.

## Lịch sử và bảo toàn workspace

Merge `2312755_NguyenThangThieng` vào main tại `ba58ff7` đưa vào kiến trúc/chương mới; các Setup Audio/Crafting/Inventory/Quest cũ bị loại vì API không còn phù hợp. RoutedAudio/SonDoong.Audio được khôi phục phục vụ source A01 biên dịch. Nhật ký nhánh cũ và nhật ký prototype có chi tiết đầy đủ trong history, đã phân biệt khỏi trạng thái này.

Trước lượt tài liệu đã có thay đổi code/scene/font/audio và asset/report trại chưa commit; giữ nguyên. Đợt đồng bộ ban đầu chỉ thay tài liệu/báo cáo/AGENTS; lượt điều khiển sau đó có sửa code/prefab/controller và build như mục mới. Không reset, dọn asset nguồn hoặc tạo commit. Bản gốc MEMORY/STATUS được lưu trong docs/history trước khi thay nội dung; liên kết trong bản lưu đã đổi theo vị trí lưu trữ.
