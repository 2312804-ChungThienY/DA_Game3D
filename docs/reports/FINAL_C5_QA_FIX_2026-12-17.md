# Final C5 QA Fix — Maximum Independent Completion

**Ngày:** 17/12/2026  
**Project:** `D:\Unity\DA_Game3D` · **Branch:** `2312757_NguyenNgocBaoThinh` · **Unity:** `6000.4.8f1`  
**Trạng thái:** **PARTIAL — không READY.** Không dùng fixture để tuyên bố full route. C3/C4 source chưa có trong repository theo thông tin người dùng; lượt này không tìm/kiểm/tích hợp source C3/C4. Chỉ tìm prefab Vỏ Đá trong thư mục prefab hiện hành theo yêu cầu P3.

## 1. Phạm vi và bảo toàn

Đọc audit [FINAL_C5_QA_AUDIT_2026-12-16.md](FINAL_C5_QA_AUDIT_2026-12-16.md), đặc tả C5, code C5 và contract tests liên quan trước khi sửa. Không sửa C1/C2, không thay shared API, Save schema, gameplay design, collider/GUID/prefab reference hoặc prototype B15 R4. Không merge/checkout branch; không commit/push/reset/clean/stash.

Git branch vẫn là `2312757_NguyenNgocBaoThinh`. Các thay đổi tracked/untracked đã có từ trước được giữ nguyên. File `EscapeSequence.cs` vốn đã có thay đổi chưa commit trước batch; phần do batch này thêm chỉ là một guard trong `TryStart()`. Không chạy test có thể ghi đè các slot fixture hiện có trong `SourceAssets/TestSaves`.

## 2. Kết quả theo phần

| Phần | Kết quả | Chi tiết |
|---|---|---|
| P3 — Vỏ Đá wave 1 | **BLOCKED — dependency thiếu** | Tìm trong `Assets/_Project/Prefabs` theo `VoDa`, `ArmorShell`, `Armored`, `C4`, `Shell` không thấy prefab Vỏ Đá chính thức. Active scene `Chapter05WaveArena.waveOne[2].template` vẫn `null`. Không thay slot bằng Hộ vệ Đá/Hắc Ảnh và không tạo placeholder. Hai wave, victory, reward và death/retry thật vì vậy chưa thể nghiệm thu. |
| P5 — pha 3 Sơn Tinh / pha 4 Thủy Tinh | **BLOCKED — giữ fail-closed** | Contract `HacSuongPhaseMechanic` yêu cầu mechanic ready và damage gate chặn khi slot trống. Active scene vẫn có `[HacSuongShieldPhase, HacSuongAirPhase, null, null]`. Chưa có Earth/Water module chính thức, nên không viết mechanic giả hoặc làm boss nhận damage/chuyển pha khi điều kiện chưa có. HacSuongPhaseFlow test bảo đảm chỉ chuyển sau khi save thành công và retry save không skip phase. |
| P6 — bắt đầu escape | **ĐÃ SỬA, EditMode PASS; runtime chưa verify** | `EscapeSequence.TryStart()` giờ kiểm `DependenciesReady` trước khi bật dịch vụ, ghi checkpoint `c5_cp_escape` hoặc khởi chạy countdown. Khi Earth/Water proof null/not-ready, attempt bị từ chối ngay, tránh bắt người chơi vào đoạn không thể hoàn thành và tránh ghi checkpoint không cần thiết. Khi module chính thức được gắn và `IsReady`, đường bắt đầu hoạt động lại theo flow hiện có. |
| P6 — timer, stage order, timeout/reset | **ĐÃ CÓ CONTRACT; chưa full runtime** | `EscapeRunState` giữ 90 giây, pause khi `canAct=false`, chặn delta invalid, chỉ chấp nhận stage theo thứ tự 1→4 và exit sau khi đủ stage. Test state/scene-contract pass. Không thể nghiệm thu E2/E3/exit tự nhiên vì hai proof đang thiếu. |
| Ending 1/2, EndingShrine | **Không thấy lỗi độc lập an toàn cần sửa; transaction được kiểm contract một phần** | Code yêu cầu boss/escape prerequisites, ghi ending flag qua transaction và rollback world state nếu save thất bại; Ending 2 yêu cầu ring và đủ card/credits. StoryCard assets tồn tại. Không sửa vì không có evidence lỗi logic trong fixture/contract hiện có; không tuyên bố hai ending chạy end-to-end. |
| Save/Load / Continue | **Không thay đổi; PARTIAL** | Schema không đổi. Chỉ các contract không ghi save cá nhân được chạy. Nhóm SaveCompatibility tạo/ghi fixture cố định dưới `SourceAssets/TestSaves`, nên được bỏ qua để tránh ghi đè file có sẵn. Cold start/Continue và profile save người dùng không được đụng tới. |
| P2 | **WAITING FOR C3/C4** | Không tạo WaterBody/EarthTile/WaterShrine/Seal hoặc orchestration giả. Không có module để kiểm tuyến sáu bước. |

## 3. Files thay đổi

- `Assets/_Project/Scripts/Chapters/C5/EscapeSequence.cs` — thêm guard `!DependenciesReady` ở đầu `TryStart()`. File này đã có các thay đổi chưa commit trước batch; diff tổng còn chứa những thay đổi đó. Batch không sửa các dòng khác.
- `docs/reports/FINAL_C5_QA_FIX_2026-12-17.md` — báo cáo này.

Không sửa scene/prefab/asset, không đổi collider, ID, GUID, API shared hoặc schema. Không tạo test fixture/save file mới trong batch này.

## 4. Kiểm thử và xác minh

### Compile / Editor / scene

- Unity Editor compile sau chỉnh sửa: `is_compiling=false`, compile bắt đầu/kết thúc bình thường; Unity Console filter `error` trả **0 entries**.
- Unity C5 scene active: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, Edit Mode, `isDirty=false`.
- `manage_scene validate` sau tests: **0 issues, 0 missing scripts, 0 broken prefabs**. Đây là validation cấu trúc; không chứng nhận gameplay, tổng collider hay NavMesh bake.
- Console có warning C# obsolete `FindObjectsByType/FindObjectsSortMode` ở PlayerCameraController và probe C1/C2; không có C# error. Không sửa vì ngoài phạm vi.

### EditMode

Chạy qua Unity Test Runner, assembly `SonDoong.C5.EditorTests`, chỉ chọn test state/contract/preview-scene không ghi save:

- Sau thay đổi: **42 passed / 0 failed / 0 skipped**.
- Bao gồm phase-flow transitions/save retry, P6 90s/pause/order/anti-skip, scene P6 xác nhận Earth/Water proof đang null và marker Earth không có collider gameplay, references Ending cards/lore, P3 giữ null armor slot, P3 reward/progression restore contract, P1/P4 contracts và 5 checkpoint contracts.
- Một lượt kiểm tra trước sửa guard cũng đạt 16/16 tests chọn lọc; kết quả sau sửa 42/42 là regression cuối dùng để báo cáo.

### Chưa chạy

- Không chạy PlayMode probe, input vật lý, boss combat, P3 waves, full P6 hay Windows build. Với P3/P5/P6 còn dependency thiếu; giả lập prerequisite để đánh dấu pass sẽ trái yêu cầu.
- Không chạy nhóm SaveCompatibility vì test ghi các file tên cố định vào `SourceAssets/TestSaves/C5_P4/Compatibility` và `SourceAssets/TestSaves/C5_P4`; không có quyền ghi đè fixture/save đã tồn tại.
- Không xác nhận lượt `TryStart()` thực trong PlayMode; guard được compile và regression state/scene-contract xác nhận dependency đang thiếu. Ghi nhận là **đã sửa nhưng runtime chưa verify**.

## 5. Phân loại bàn giao

### Đã sửa và có test PASS

- P6 chặn start/save nếu thiếu proof chính thức; compile C# không lỗi và 42 EditMode assertions pass.
- P3/P4/checkpoint/phase-flow static contracts tiếp tục pass; các test này không chứng minh các encounter bị dependency thiếu.

### Đã sửa nhưng chưa runtime verify

- P6 `TryStart()` dependency guard. Cần test runtime sau khi Earth/Water proof chính thức đã được tích hợp.

### Chờ C3/C4 merge

1. P2 Water/Earth/Seal và puzzle 6 bước.
2. Prefab/actor Vỏ Đá và contract dùng cho slot P3 `waveOne[2]`.
3. Phase 3 Earth/Sơn Tinh và phase 4 Water/Thủy Tinh cho boss; giữ damage gate hiện hành đến khi mechanic tương ứng ready.
4. Earth/Water proof cho P6 E2/E3; sau khi IsReady, chạy E1–E4, timeout, death/retry, reset và exit.
5. Handoff relic/ability/lore thật để nghiệm thu P4, hidden ring và hai ending từ tuyến người chơi.

### Không thể hoàn thành trong batch này

- Không thể tích hợp Vỏ Đá thật vì không tìm được prefab chính thức trong `Assets/_Project/Prefabs`.
- Không thể triển khai/kiểm P2, boss phase 3/4, hoặc P6 Earth/Water mà không có source/API chính thức. Không tự suy diễn contract hay tạo module thay thế.
- Không thể tuyên bố P3/P5/P6, Ending 1/2 hoặc C5 full-route PASS.

## 6. Rủi ro và việc tiếp theo

- Guard mới làm `TryStart()` trả false khi một trong hai proof thiếu hoặc chưa ready; đây là chặn có chủ đích. Sau khi merge, xác minh proof readiness không bị phụ thuộc vòng lặp vào việc timer đã chạy.
- `HacSuongPhaseMechanic` phase 3/4 vẫn null, nên boss fail-closed; không được nới damage gate trước khi mechanic thật được tích hợp.
- P3 thiếu waveOne Vỏ Đá và chặn theo thiết kế; không nghiệm thu chiến thắng arena/reward bằng save fixture.
- Sau merge C3/C4, chạy compile và C5 test; verify P2 step order/persistence, P3 hai wave + death/retry/reward, boss bốn pha + checkpoint, P6 timer 90 giây + retry, rồi hai route ending bằng save QA riêng. Chạy Windows build chỉ sau khi route này thông.

**Kết luận cuối:** Hoàn tất tối đa phần độc lập có bằng chứng trong batch này. C5 vẫn **PARTIAL / NOT READY** vì P2, P3 slot Vỏ Đá, P5 pha 3–4, P6 Earth/Water và nghiệm thu ending phụ thuộc các module C3/C4 chưa merge. Không có fixture nào được dùng làm bằng chứng full route.
