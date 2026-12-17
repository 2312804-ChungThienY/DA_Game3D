# C5 — Gameplay độc lập sau audit, 05/12/2026

Nhánh `2312757_NguyenNgocBaoThinh`, HEAD giữ `8b1f4cf6d83efdafeaaa55890ee96807f2434f5c`, Unity 6000.4.8f1. Lượt này triển khai trong project gốc theo yêu cầu mới, không commit hoặc thao tác đổi nhánh/lịch sử. Không thay bảng audit 73 requirement ban đầu; đây là báo cáo delta sau khắc phục.

Nguồn: AGENTS, PROJECT_MEMORY/PROJECT_STATUS, CURRENT_ARCHITECTURE, đặc tả C5 và `00_Nen_tang_dung_chung`, audit JSON/CSV ngày 05/12, worklog và code/scene hiện tại. Yêu cầu mới cho phép C5 và bổ sung ID riêng C5 trong WorldIds; SaveService phải xin phép riêng nếu cần sửa. **SaveService, schema 4, legacy 1–5, migration, checkpoint mappings và code C1–C4 giữ nguyên.**

## Thay đổi

| File/nhóm | Lý do và hành vi |
| --- | --- |
| `Chapter05WaveArena.cs` | Ghi clear bằng ID đã đăng ký; không mở cổng/thắng RAM nếu ghi progression thất bại. Restore clear thành Completed/cổng mở/không spawn; restore snapshot cũ thành Ready. Thêm enum cuối danh sách để giữ giá trị cũ. Không bỏ slot thiếu, không đếm disable/destroy thành Died. |
| `Chapter05P3Progress.cs` mới | Quan sát giao dịch world/reward native, lưu sau clear/lore/quiz/claim bằng SaveAt hiện có. Giữ checkpoint đang lưu; chỉ fallback bridge khi chưa có snapshot C5. Retry lỗi ghi không trao thêm đồ. Restore/hủy quiz của P3, disable/re-enable không giữ retry của snapshot cũ. Không tự sinh completion hoặc relic. |
| `Chapter05P3Interaction.cs` mới | Nội dung sau trận chỉ tương tác khi có clear thật; khởi động dịch vụ C5 rồi gọi LoreStele/QuizPedestal native. Không viết một hệ quiz/reward mới. |
| `MemoryStele.cs` | Apply Restore đã xảy ra khi component bị tắt; hiện lại nội dung đã lưu và không mở lại quiz đã nhận Memory Ring. Không cấp ring hoặc bỏ bốn relic. |
| `EscapeSequence.cs` | Reset/disable/exit cập nhật timer/Wind ngay, dọn attempt/hazard/proof; component inactive từ chối start/advance. Timer vẫn 90 giây; Earth/Water null vẫn chặn stage 2/3. |
| `EndingController.cs` | Khi disable/Restore: hủy callback trước khi đóng đúng StoryCardPanel đang sở hữu để trả UI pause; không đóng panel của tác vụ khác. Inactive không bắt đầu/replay. Không đổi điều kiện/4–6 cards/commit kết. |
| `WorldIds.cs` | Chỉ thêm `c5_pz_chien_luy`, `c5_lore_p2`, `c5_lore_p3`, `c5_lore_p5`, `c5_qz_p3`, `c5_ped_p3` vào đúng tập. QuizWrong được catalog hiện có tự sinh. Không đổi ID/key/checkpoint cũ; không thêm Earth/Water int key. |
| Data C5 P2/P3/P5 | Thêm LR_C5_P2, LR_C5_P3, LR_C5_P5 và QZ_C5_P3 với .meta/GUID mới. Tái dùng nguyên nội dung và nguồn verified đã có ở các bia ôn C3/C4 và cặp LR_C5_P4/QZ_C5_Dai_5; ID thuộc C5, không sửa data/chương nguồn. |
| `06_TrucLinhMach.unity` | Nối Lore P2/P5 bằng adapter đọc bia C5 hiện có; thêm content P3 sau cửa, native reward đúng 3 thuốc, tracker native các bước QS_C5 từ P3 đến thoát; cập nhật danh mục lore cho credits. Không đổi geometry/collider/NavMesh cũ, player/input/rig hoặc BuildSettings. |
| `Chapter05IndependentContractTests.cs` mới | 5 ca EditMode: wiring/data/reward/slot thiếu, quest không khóa Memory Ring, restore clear/unclear và Lore P2/P5. |

QS_C5 **PARTIAL toàn chương**: các bước 3–8 đã nối theo world state thật, bước cuối hiện “Thoát lên mặt đất”; UI ẩn sau ending đã lưu. Giữ objective P1 đã duyệt. Bước 2 và việc bàn giao tuyến P1/P2 chờ Cầu Tứ Linh chính thức, không tạo cờ qua cầu giả.

Save cũ không có cờ P3 vẫn đọc bằng reader native; không suy thắng P3 từ checkpoint P4/P5 để tự cấp cờ hoặc thuốc. Những save đó có thể còn objective Chiến Lũy cho đến khi thật sự hoàn tất encounter; không thêm điều kiện P3 mới để chặn đàn/ending của save cũ.

## Bằng chứng chạy mới

Toàn bộ bằng chứng, source/DLL QA và save mới nằm ở `Builds/C5_Independent_2026-12-05/`, ngoài Assets/commit. Adapter QA chỉ chuyển đường writer/reader sang Builds; vẫn gọi reader/validation/writer/atomic transaction native. Không chạy các test có đường ghi TestSaves cố định tại chỗ.

| Kiểm tra | Kết quả | Evidence tương đối trong thư mục trên |
| --- | --- | --- |
| Unity compile + Test Runner EditMode cuối | 0 lỗi C#; **54/54**, 0 fail/skip | `EditMode54_Final.json` |
| P3 persistence/content | **43 assertions**, 0 fail/runtime error | `P3Persistence.json` |
| Lifecycle trước/sau | Trước: 8 đạt, 4 fail. Sau: **12 đạt**, 0 fail | `LifecycleBefore.json`, `LifecycleAfter.json` |
| Lore P2/P5 | **15 assertions**, 0 fail/error | `LorePlayMode.json` |
| P1 combat | **92 assertions**, 0 fail/error | `ProbeReports/C5_P1_2026-11-11/PlayMode.json` |
| P1 nội dung/checkpoint/quiz tùy chọn/2 thuốc | **70 assertions**, 0 fail/error | `ProbeReports/C5_P1_Content_2026-11-12/P1ContentPlayMode.json` |
| P4 relic/5 quiz/ring/Memory Ring/native Load | **92 assertions**, 0 fail/runtime error | `ProbeReports/C5_P4_2026-11-11/P4PlayMode.json` |
| P5 hai pha thật Kim Quy/Chim Lạc, 120 HP | Lần chạy lại **113 assertions**, 0 fail/error | `ProbeReports/C5_P5B_2026-11-12/P5BPlayMode.json` |
| P6 + hai ending | **90 assertions**, 0 fail/runtime error | `ProbeReports/C5_P6A_2026-11-12/P6PlayMode.json` |
| Save cũ/legacy 1–5 | **20/20** assertion NUnit gọi trực tiếp từ bản test chỉ đổi đường ghi; không gọi là 20 ca Unity Test Runner | `CompatibilityIsolated.json` |
| C1/C2 native điều khiển/Pause/SaveAt/Load | **26 assertions**, 0 fail; **2 log lỗi asset C2 cũ** | `ProbeReports/C5_P4_2026-11-11/SharedSavePlayMode.json` |

P3 đã kiểm clear/gate, thiếu địch không clear, đủ hai wave trong fixture mới clear, lore/quiz sai–retry/3 thuốc đúng một lần, ghi lỗi–retry, Load snapshot cũ, Load clear và Menu→Continue sang scene mới. Slot Vỏ Đá chỉ được gán template melee native trong RAM để kiểm điều phối; luôn null trong scene production và sau Continue. Đây **không phải nghiệm thu Vỏ Đá hoặc combat P3 đủ loại địch**. P3 quest/reward chạy sau clear; không mở nội dung để né wave.

P4 dùng prior relics trong fixture cô lập để kiểm các nhánh đúng; đã kiểm 0/2/3 relic không mở đàn. P6 dùng boss victory/prior progression và hai proof Earth/Water fixture trong RAM ở nhánh kiểm ending. Đường production thiếu hai proof vẫn không qua stage 2/3. Không lưu fixture vào scene/prefab/data. Các probe là kiểm tra Editor Play Mode, **không phải ca Unity Test Runner PlayMode**, chơi tay hoặc build Windows.

Không che lần kiểm chưa đạt:

- P5B lần đầu 106 đạt/7 fail, bắt đầu tại focus/input guard, kéo theo cửa sổ LMB pha 2 và các assertion phase 3. Giữ `Attempts/P5B_InputFocusFailed.json`; chạy lại cùng source/assertion với GameView focus đạt 113/0. Không sửa boss để làm test đạt.
- Probe Lore lần đầu đặt An phía bên kia cổng P4 còn đóng nên không đọc P5; giữ `Attempts/Lore_P5BehindClosedGate.json`. Chỉ sửa vị trí fixture sang cùng phía cổng với bia; không mở cổng/cấp relic hoặc đổi scene cho PASS.
- P4 hoàn tất 92 assertion nhưng harness chưa tạo thư mục xuất report; đã tạo thư mục, lấy report nguyên vẹn từ instance trong RAM rồi thoát Play. Không bỏ assertion hoặc đổi gameplay. Ghi nhận lỗi hạ tầng QA này, không gọi lần đó là một job Test Runner sạch.
- Các lỗi I/O chủ đích chỉ tác động slot GUID mới dưới Builds; được giữ trong report, không lẫn với lỗi code.

## Trạng thái và dependency

| Phần | Trạng thái có phạm vi |
| --- | --- |
| P1 nội dung/địch sẵn có/camp/lối quiz tùy chọn | PASS trong các phép thử trên; encounter đủ spec vẫn BLOCKED_BY_C3_C4 vì Vỏ Đá |
| P2 lore | PASS độc lập; Cầu Tứ Linh vẫn BLOCKED_BY_C3_C4 và chưa có orchestration C5 hoàn chỉnh |
| P3 persistence/lore/quiz/3 thuốc/quest | PASS trong kiểm thử điều phối và native Save/Load; encounter production BLOCKED_BY_C3_C4 |
| P4 + Memory Ring | PASS nhánh kiểm độc lập; tuyến thật BLOCKED_BY_C3_C4 ở relic C3/C4 |
| P5 pha Kim Quy/Chim Lạc | PASS có phạm vi test; boss bốn pha BLOCKED_BY_C3_C4 |
| P6 timer/rocks/Wind/reset và ending orchestration | PASS có phạm vi test; escape thật và đường tới ending BLOCKED_BY_C3_C4 |
| QS_C5 toàn chương | PARTIAL: P3 trở đi đã hoạt động, không tự đánh dấu hoàn thành P2 |

Điểm chờ chính xác:

1. C4: prefab Hắc Ảnh Vỏ Đá/ArmorShellReceiver thật, HP60/damage18, damage/focus/armor đúng contract; slot P1 và waveOne[2] P3 giữ nguyên thiếu.
2. C3: EarthTile chính thức + ability/relic/restore của C3. C5 chưa tạo lớp hoặc prefab thay thế.
3. C4: WaterBody/WaterShrine/FloatingPlatform, deep-water/safe-ground và ability/relic/restore chính thức; không có module thay thế trong C5.
4. C5 P2: nối thứ tự Seal→nước→đất→chuông→Wind sau khi có module thật; giữ/gọi state/reset của module đó, bổ sung ID riêng đúng quyền được duyệt, không tự ghi completion.
5. P4: `RelicPlacementAltar` tiếp tục yêu cầu cả bốn restored relic; không cấp `c3_relic_restored`/`c4_relic_restored` trong production.
6. P5: `BossHacSuongVuong.phaseMechanics[2]`/`[3]` null. Điểm gắn có sẵn `HacSuongPhaseMechanic`: IsReady, CanReceiveDamage, EnterPhase, LeavePhase, ResetPhase. Adapter C5 sau này phải dựa trên Earth/Water thật. Null giữ bất tử, không tự chuyển thắng.
7. P6: `EscapeSequence.earthProof`/`waterProof` null. Điểm gắn `EscapeChallengeProof`: IsReady, IsSatisfied, ResetAttempt; phải chứng minh thao tác cơ chế thật, không chỉ overlap vị trí. Reset phải chịu được death/Restore/disable.

C2 còn thiếu `PF_C2_Vefects_JadeUpdraft.prefab`, GUID `fc436daef083db74f9eb18c29b456957`, 7 instance. Không sửa C2, tạo prefab giả hoặc bỏ reference. Hai log scene/prefab này tách khỏi compile/gameplay C5.

## Bảo toàn và công việc tiếp

Hash baseline bao phủ **10.213 file**, gồm **1.875 file** dưới EditorSaves/TestSaves/SceneBackups. Mọi file có sẵn trong các thư mục đó và **1.820 untracked ban đầu** giữ nguyên; không mất file. Save cá nhân primary/bak/tmp vẫn không tồn tại; các probe có kiểm riêng hash personal path. Hai config modified ban đầu giữ byte; PROJECT_STATUS đã modified trước lượt và chỉ thêm mục mới, giữ nội dung cũ. Ba font TMP tự sinh và thiết lập test Editor được lưu bằng chứng rồi trả đúng SHA-256 baseline. LiberationSans được khôi phục từ blob Git đọc với CRLF sau khi chứng minh khớp SHA-256 ban đầu, không dùng checkout/reset. Xem `Preservation.json`, `IncidentalRestore.json` và `FinalSceneValidation.json` trong Builds.

Scene cuối 6 root, 0 missing script, không serialized fixture; .meta/GUID cũ, P1/P3 NavMesh, An/input/rig, BuildSettings giữ nguyên. Chỉ những binding/root bổ sung C5 cần thiết được lưu; camera/URP-light/hint serialization tự phát ngoài phạm vi được trả về block baseline. Không lưu scene C1/C2.

Ưu tiên tiếp theo:

1. Nhận module C3/C4 và contract thực tế; xác minh native Save/Restore/ability/relic trước khi nối C5. Không bắt đầu bằng stub trong production.
2. Nối Vỏ Đá vào P1/P3, chạy combat đủ loại và death/retry/clear/save thật; bỏ fixture sequencing khỏi tiêu chí nghiệm thu production.
3. Nối P2 đầy đủ và quest bước 2; test thứ tự/gating/sai thao tác/Continue/softlock.
4. Nối P5 Sơn Tinh/Thủy Tinh và P6 Earth/Water; kiểm bốn pha 120 HP, phase save, retry và chuỗi 90 giây thật.
5. Playthrough toàn tuyến cả normal/secret không fixture; kiểm inventory đầy ở bệ P3 bằng thao tác tay, P3 E/camera ở vị trí thực tế, cold Editor Continue và Windows x64 exit/relaunch/Continue. Chưa kiểm Windows build, chưa nghiệm thu toàn project/art.

**Kết luận: phần độc lập đã nêu được hoàn thiện và kiểm chứng có phạm vi; C5 vẫn PARTIAL, tuyến chính BLOCKED_BY_C3_C4, chưa hoàn thành toàn tuyến.**
