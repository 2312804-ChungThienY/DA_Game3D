# Final C5 QA & Submission Readiness — Audit lượt 1

**Ngày:** 16/12/2026  
**Project:** `D:\Unity\DA_Game3D` · **Branch:** `2312757_NguyenNgocBaoThinh` · **Unity:** `6000.4.8f1`  
**Kết luận:** **NOT READY — C5 chưa thể hoàn tất tuyến chính hoặc được nghiệm thu build.** Đây là audit tĩnh và đọc evidence hiện có; không chạy PlayMode, build, hay thao tác lưu.

## 1. Phạm vi và phương pháp

Lượt này chỉ đọc tài liệu, Git, code, scene/component hiện hành, Unity Editor state và kết quả QA đã lưu. Không sửa code, scene, prefab, asset, package, Git hoặc save. Không chạy lại test/build. C1/C2 không được regression riêng; C3/C4 không được kiểm tra/tích hợp, theo phạm vi người dùng.

Đã đọc `AGENTS.md`; `docs/PROJECT_MEMORY.md`, `PROJECT_STATUS.md`, `CURRENT_ARCHITECTURE.md`, `REQUIREMENTS_MATRIX.md`, `TASKS.md`, `SPEC_INDEX.md`; `spec/Ke_hoach_game_Son_Doong_12_tuan.md` (§49–55, nhất là §49, §50, §53, §55); `spec/Tên_dự_án.md`; `spec/Các_kỹ_thuật_làm_game.md`; `spec/Danh_muc_asset_free_Son_Doong.md`; `spec/chapters/00_Nen_tang_dung_chung.md`; và `spec/chapters/C5_Truc_Linh_Mach.md`.

**Trạng thái ban đầu:** branch đúng; Git có 24 tracked modified entries, 255 untracked entries, không có staged changes. Diff đã tồn tại trước audit; không được quy cho lượt này. Unity MCP trả lời; Unity 6000.4.8f1 đang ở Edit Mode, scene `Assets/_Project/Scenes/06_TrucLinhMach.unity` active, `isDirty=false`, không mở Prefab Stage, không compiling và không chạy test. Scene validation read-only trả `0 issues / 0 missing scripts / 0 broken prefabs`. Console đọc được một warning transport Unity MCP (`WebSocket is not initialised`); đây không phải kết quả compile C#.

`manage_scene validate` chỉ xác nhận cấu trúc tham chiếu cơ bản; không chứng minh gameplay, collider tổng, NavMesh bake, serialization hay build. Editor snapshot không cung cấp kết quả compiler mới nhất, nên compile hiện tại là **NOT VERIFIED**. Báo cáo cũ ghi compile không lỗi ngày 06/12, nhưng không thay thế compile trên trạng thái source ngày 16/12.

## 2. Kết luận tổng thể

- **C5 đi hết tuyến được không?** Chưa. P2 thiếu các component nước/đất/phong ấn cần cho puzzle; P3 có slot Vỏ Đá rỗng; boss scene chỉ gắn mechanic pha 1–2; P6 thiếu Earth/Water proof. Các đường chặn từ chối tiến trình thay vì giả lập cơ chế.
- **Hai ending có hoạt động thật từ tuyến người chơi không?** Chưa được chứng minh. `EndingController` chứa luồng 4 StoryCard cho Ending 1 và 6 StoryCard + credits cho Ending 2, nhưng `Play()` yêu cầu thoát hợp lệ và boss đã bị đánh bại. Không có tuyến thật khả thi khi P2/P3/P5/P6 còn blocker. Các probe cũ dùng lịch sử/save fixture cô lập, không phải hoàn tất tuyến sản xuất.
- **Build nộp được không?** Chưa sẵn sàng để xác nhận. Chưa có Windows x64 build và smoke test cold launch/Continue cho trạng thái hiện tại; blocker gameplay P0 vẫn mở.

## 3. Bằng chứng hiện trạng C5

| Khu vực | Trạng thái audit | Bằng chứng hiện tại / giới hạn |
|---|---|---|
| P1 — Cửa Linh Mạch | **PARTIAL / NOT VERIFIED** | Có `Chapter05P1Progress` và nội dung quiz/reward C5. Báo cáo 06/12 có probe P1 70 assertion qua LoreStele/QuizPanel/QuizPedestal/RewardService/SaveAt/LoadGame trên Editor, với fixture cô lập. Không chứng minh chạy P1 từ tuyến thật, địch hỗn hợp đủ đội hình, hay C4 Vỏ Đá. |
| P2 — Cầu Tứ Linh | **BLOCKED (P0)** | Unity scene component search trả 0 cho `WaterBody`, `EarthTile`, `WaterShrine`, `LanternSealGate`. Đặc tả yêu cầu dâng nước, nâng đất, bè và seal theo 6 bước. `C5_Independent_Gameplay_2026-12-05.json` và `C5_Stability_2026-12-06.json` cũng ghi P2 full sequence/quest handoff chờ module thật. Có marker/visual và checkpoint không phải bằng chứng puzzle chơi được. |
| P3 — Chiến Lũy | **BLOCKED (P0)** | Unity MCP đọc `Chapter05WaveArena` hiện tại: `waveOne[2].template = null` ở spawn `Wave1_VoDa`; code `Chapter05WaveArena.SpawnWave/Update` chuyển `BlockedMissingEnemy` khi thiếu enemy và chỉ mở cổng sau khi đủ wave 2, không thiếu participant. Báo cáo 06/12 ghi probe 21 assertion chỉ nạp save hoàn tất lịch sử, không thắng encounter; C4 Vỏ Đá thật còn thiếu. |
| P4 — Đàn Đồng Tế | **PARTIAL / NOT VERIFIED** | Scene có `RelicPlacementAltar`, `QuizSequence`, `SequencePuzzleController`, `MemoryStele`; asset Ending và lore được tham chiếu. `Chapter05AltarState` đòi 4 relic progression trước khi quiz/bốn vành bật. Probe P4 lịch sử có 92 assertion cho orchestration/API/UI với fixture relic/save cô lập; không chứng minh handoff thật C1–C4, hoàn thành 5 quiz và rings trong tuyến production, hay bí mật đạt tự nhiên. Prototype B15 R4 được giữ nguyên; audit này không xác nhận chất lượng chơi/runtime của nó. |
| P5 — Lõi Hắc Sương | **BLOCKED (P0)** | Đọc trực tiếp component `Boss_HacSuongVuong`: `phaseMechanics = [HacSuongShieldPhase, HacSuongAirPhase, null, null]`. `BossHacSuongVuong.FilterPhaseDamage()` trả 0 nếu mechanic hiện tại chưa sẵn sàng/cho nhận damage; vì vậy pha 3–4 không thể nghiệm thu và fail-closed theo code. Probe 06/12 kiểm 2 pha thật (113 assertion) và phase flow; không xác nhận pha 3/4. |
| P6 — Lối Lên Mặt Đất | **BLOCKED (P0)** | Unity MCP đọc `EscapeSequence`: `earthProof=null`, `waterProof=null`, `DependenciesReady=false`; `VerifyStage(2/3)` yêu cầu proof tương ứng. `TryExit()` yêu cầu 4 stage, boss thắng và grounded ở exit. Probe 06/12 là bounded E1/timer/death-retry/pause/load/wind, dừng trước Earth/Water; không xác nhận thoát 90 giây hay ending đầu tiên thật. |

## 4. Hai ending

| Ending / hành vi | Trạng thái | Bằng chứng và giới hạn |
|---|---|---|
| Ending 1 — Ánh Sáng Trở Lại | **BLOCKED / NOT VERIFIED end-to-end** | `EndingController.Play()` yêu cầu `escape.ExitValidated` và `escape.BossDefeated`; chọn nhánh theo `hidden_memory_ring`, đóng 4 card, ghi `ending_1_seen`, `SaveAt("c5_cp_altar")` rồi về Main Menu. Asset `SC_Ending1_01..04` được gán trong scene. Không có evidence tuyến P1→P6 thật gọi được điều kiện này; P6 proof null. |
| Ending 2 — Ký Ức Không Tắt | **BLOCKED / NOT VERIFIED end-to-end** | Code yêu cầu flag bí mật trước khi kết thúc, đóng 6 card và credits rồi mới ghi `ending_2_seen` và save. `MemoryStele` hiện yêu cầu bốn vành, đứng trong radius, Focus 3 giây, quiz xong, sau đó thử lưu `hidden_memory_ring` ở altar. Scene có card assets và references. Probe cũ gồm memory-ring transaction/credits/replay trên prior-history fixture; không chứng minh bí mật kiếm được bằng tuyến thật hoặc chết sau nhận rồi tự tiếp tục đến Ending 2. |
| Continue / EndingShrine | **PARTIAL / NOT VERIFIED cold** | `EndingShrine` chỉ gọi `Replay()` nếu boss chết, đã xem ending và session cho phép. Historical ending replay probe có Continue lặp trên slot `Builds` cô lập; cold editor/process restart và normal-user save không được xác nhận. |

**Kết luận:** nhánh presentation và transaction đã có code/data; cả hai ending **chưa được xác nhận là hoạt động trong gameplay thực**. Không nên trình bày như hai ending đã nghiệm thu.

## 5. Save/Load, death/respawn và Continue

| Hạng mục | Trạng thái | Căn cứ |
|---|---|---|
| JSON save/restore, snapshot world/inventory và checkpoint | **PARTIAL** | `SaveService.SaveAt/Capture/WriteFile/LoadGame/ApplySnapshot` dùng `JsonUtility`; file tạm được đọc xác thực trước khi thay file save. `GameSession.Respawn/Continue` điều phối restore. Probe cũ dùng isolated Editor/Builds slots; chưa chạy cold process Continue cho trạng thái hiện tại. |
| Boss checkpoint/phase save và death/retry | **PARTIAL** | `Chapter05P5Progress.SaveNextPhase/SaveVictory`, `HacSuongPhaseFlow` và `BossHacSuongVuong` lưu phase. 06/12 probes bao gồm phase 1–2/death/reload với prior progression fixture; phase 3/4 vẫn thiếu mechanic. |
| P2 puzzle persistence sau mỗi bước | **BLOCKED** | Không có component nước/đất trong active scene; chưa thể chứng minh restore các mức đang di chuyển hoặc anti-skip. |
| P3 completed state / reward / Continue | **PARTIAL** | ID `c5_pz_chien_luy` hiện có trong catalog và code có save adapter; slot Vỏ Đá null ngăn kiểm encounter thật. Historical completed-save probe không phải victory thật. |
| P6 timeout reset / death / retry | **PARTIAL** | Bounded probe kiểm timer/reset trong fixture lịch sử; không xác minh các chướng ngại Earth/Water hay kết thúc tự nhiên. |
| Save cá nhân / Continue bình thường | **NOT VERIFIED** | Lượt audit không đọc/ghi profile save cá nhân và không thực hiện khởi động lại Editor/build. |

## 6. Test case nghiệm thu tối thiểu

Các con số bên dưới là **kết quả lịch sử của report ngày 05–06/12**, không phải lượt chạy mới. “PASS probe” chỉ áp dụng phạm vi được ghi, không nâng thành acceptance tuyến production.

| ID | Điều kiện / thao tác cần nghiệm thu | Mong đợi | Kết quả hiện có | Trạng thái |
|---|---|---|---|---|
| C5-01 | Spawn sạch, đi P1→P6, không fixture | Hoàn tất route | Blocker P2/P3/P5/P6; chưa có full route | **BLOCKED** |
| C5-02 | Thực hiện 6 bước Cầu Tứ Linh, sai thứ tự, death/save/load từng bước | Thứ tự bắt buộc, restore đúng, không skip | Cần Water/Earth/Seal chính thức; không có proof runtime | **BLOCKED** |
| C5-03 | 4 relic → 5 câu Đại Vấn Đáp → trống sai/đúng | Sai cho làm lại; đúng bật 4 tia và cổng | P4 Editor PlayMode probe 92 assertion với prerequisite fixture | **PARTIAL** |
| C5-04 | Đứng MemoryPoint, Focus 3s, quiz 2 câu | Nhận ring đúng điều kiện, lưu ngay | Code/data + fixture probe; không kiếm từ tuyến thật | **PARTIAL** |
| C5-05 | Boss đủ 4 pha, điều kiện hỗ trợ và thắng mỗi pha | 4 cơ chế, chuyển pha/save chuẩn | Chỉ pha 1–2 có thật; scene pha 3–4 null | **BLOCKED** |
| C5-06 | Chết ở mỗi pha boss rồi hồi sinh | Phase checkpoint và trợ lực đúng | Probe chuyển phase/death/retry chỉ phạm vi phase 1–2 | **PARTIAL** |
| C5-07 | Escape đủ E1–E4 dưới 90s và timeout/reset | Thắng/thua, reset đúng | Probe bounded timer/E1/wind; Earth/Water proofs null | **BLOCKED** |
| C5-08 | Không có memory ring, thoát thật | Chạy Ending 1, lưu flag, về menu | Code + 4 card; không gọi được qua route hiện tại | **BLOCKED** |
| C5-09 | Có ring hợp lệ trước boss, thoát thật | Chạy Ending 2/credits, lưu flag | Code + assets; chỉ fixture history, không route thật | **BLOCKED** |
| C5-10 | Có ring, chết trước boss, load rồi thắng | Ring không mất; chọn Ending 2 | Transaction/memory probe isolated; chưa tuyến thật | **PARTIAL** |
| C5-11 | Continue sau Ending 1 | Về `c5_cp_altar`, tiến trình giữ đúng | Có fixture/replay probe; cold normal save chưa chạy | **PARTIAL** |
| C5-12 | Sau boss chết, dùng EndingShrine xem Ending 2 | Chỉ replay khi đủ history, không phát thưởng lặp | `EndingShrine`/controller gate có code; fixture probe, runtime tự nhiên chưa kiểm | **PARTIAL** |
| C5-13 | Save→thoát tiến trình→mở lại→Continue | Restore chapter/checkpoint/progression | Save code + isolated-slot probes; không cold Windows/editor Continue | **NOT VERIFIED** |

### QA evidence cũ đã đọc

- `docs/reports/C5_Gameplay_Audit_2026-12-05.json`: audit cũ kết luận `NOT READY`, đếm 43 PASS / 11 PARTIAL / 3 UNVERIFIED / 14 NOT_IMPLEMENTED / 2 FAIL tại thời điểm đó. Các finding cũ phải đối chiếu code hiện tại; ví dụ ID `c5_pz_chien_luy` hiện đã có trong `WorldIds`, nên không bê nguyên mọi finding cũ sang như lỗi hiện hành.
- `docs/reports/C5_Independent_Gameplay_2026-12-05.json`: tổng kết C5 `PARTIAL`, full route `BLOCKED_BY_C3_C4`; ghi P5 pha 1–2, P6 giới hạn, ending orchestration; dùng fixture, chưa full route.
- `docs/reports/C5_Stability_2026-12-06.json`: EditMode 58/58; PlayMode probes gồm P1 70, P4 92, P5 hai pha thật 113, P6 bounded 49, ending replay 33, P3 completed history 21; probe transition/death 17, boss disable 7. Đây là assertion probes, không phải toàn bộ Unity Test Runner PlayMode route; fixture và giới hạn từng probe được ghi trong JSON.
- `docs/reports/C5_Integration_Readiness_2026-12-06.json` và `C5_C3_C4_Integration_Checklist_2026-12-06.csv`: các dependency C3/C4 và acceptance còn chờ.
- `Assets/_Project/Tests/C5/Editor/` có contract tests P1/P3/P4/P5/P6, save compatibility, checkpoint/stability; PlayMode test source có các suite UI/camera/collision. **Không chạy lại trong lượt audit**; tồn tại test source không chứng minh test đang pass.

## 7. Lỗi và rủi ro theo mức độ

### P0 — blocker trước nghiệm thu

1. **P2 không có puzzle modules thiết yếu trong scene.** Water/Earth/Shrine/Seal component search trả rỗng. Không thể hoàn thành Cầu Tứ Linh theo yêu cầu.
2. **P3 có wave slot Vỏ Đá null.** Mã arena chủ động chặn khi thiếu slot; wave một không thể hoàn tất đúng thiết kế.
3. **Boss pha 3/4 chưa được triển khai/tích hợp.** Scene `phaseMechanics[2]` và `[3]` null; damage gate làm boss miễn nhiễm ở pha không có mechanic.
4. **P6 Earth/Water proof null.** Stage 2/3 và exit không thể vượt qua bằng luồng hợp lệ.
5. **Do 1–4, route và hai ending thật không thể nghiệm thu.** Không được chữa bằng fixture, cấp cờ thủ công hay placeholder Earth/Water/Vỏ Đá.

### P1 — major / phải đánh giá sau khi gỡ P0

- Death/Continue ở giữa C5, restore trình tự P2, reset P3 thật và resume cả route sau cold restart chưa được chứng minh.
- Tính đúng của luồng handoff bốn relic/năng lực và kiến thức C3/C4 chưa được xác minh theo phạm vi; đặc tả yêu cầu dữ liệu đến từ tuyến thật.
- Cân bằng toàn tuyến, softlock, anti-skip, camera/input thực và thời lượng chưa được nghiệm thu thủ công.

### P2 — minor / xác minh trước nộp nếu còn thời gian

- Compile hiện hành chưa có bằng chứng trực tiếp. Unity Editor chỉ báo không compiling; Console có warning WebSocket MCP, không phải log compiler.
- P4/Ending real sequence, UI, dấu tiếng Việt, StoryCard và interaction cần xem trong build thực. Không đánh giá bằng reference asset.
- Windows x64 build, crash-on-exit, memory/performance và cold save compatibility chưa đo.

### P3 — cosmetic

- Art acceptance P1–P6, boss animation/VFX, ánh sáng/material và quality gate chưa được nghiệm thu trong lượt này; ưu tiên đóng băng trong giai đoạn submission nếu không chặn gameplay.

## 8. Kiểm kê công nghệ thực sự được dùng

| Công nghệ | Mục đích / bằng chứng C5 hoặc dependency trực tiếp | Trạng thái |
|---|---|---|
| FSM truyền thống | `Assets/_Project/Scripts/AI/EnemyBrain.cs` có state AI rule-based; `HacSuongPhaseFlow.cs` quản lý lifecycle pha. Không phải Machine Learning. | **Đã triển khai** (hành vi cụ thể cần runtime verify) |
| NavMesh | C5 P1/P3 có `NavMeshSurface`; P3 wave arena yêu cầu agent ở NavMesh (`Chapter05WaveArena.SpawnWave`). | **Đã cấu hình/dùng**; bake/đường chạy hiện tại chưa runtime verify |
| Raycast / Trigger | `LanternFocusScanner`, `InteractionScanner`, C5 trigger arena/escape/checkpoint và physics checks. | **Đã triển khai**; input thực chưa verify |
| Input System | `LanternController` và `InteractionScanner` đọc `InputAction`; shared Input System 1.19.0 trong manifest. | **Đã triển khai**; full gameplay chưa verify |
| Cinemachine | `PlayerCameraController.cs` dùng `Unity.Cinemachine` 3; manifest 3.1.7. Đây là dependency camera dùng chung C5. | **Đã triển khai**; camera route chưa verify |
| ScriptableObject | StoryCard, LoreDefinition, quiz/reward/boss data references trong C5, ví dụ `EndingController` gán StoryCard/LoreDefinition. | **Đã triển khai** |
| JSON Save/Load | `SaveService` dùng `JsonUtility.ToJson/FromJson`, snapshot và checkpoint. Schema/cold Continue hiện hành chưa kiểm. | **Đã triển khai**; acceptance một phần |
| Event system | `WorldStateStore.Changed`, `GameSession.StateChanged`, `HacSuongPhaseFlow.Changed` dùng C# event/Action; UI/presentation nghe event. | **Đã triển khai** |
| Unity ML-Agents / RL | Không tìm thấy `Agent`, `BehaviorParameters`, ML-Agents package/model ONNX/training loop. `com.unity.ai.inference` 2.6.1 có trong manifest nhưng không phải bằng chứng ML-Agents/RL được dùng. | **Chưa triển khai trong C5** |
| Supervised / Semi-supervised Learning | Không thấy dataset, training pipeline/checkpoint hoặc inference dùng trong C5. | **Chưa triển khai trong C5** |
| Computer Vision / OpenCV | Không thấy OpenCV, webcam/image inference hoặc CV pipeline. Unity raycast/camera gameplay không phải CV. | **Chưa triển khai trong C5** |
| Multiplayer TCP/UDP | Không thấy socket, Netcode/Transport hoặc đồng bộ mạng. `com.unity.multiplayer.center` chỉ là package Center, không chứng minh multiplayer runtime. | **Chưa triển khai trong C5** |

Package evidence: `Packages/manifest.json` có `com.unity.ai.inference` 2.6.1, `com.unity.ai.navigation` 2.0.12, Cinemachine 3.1.7, Input System 1.19.0, Test Framework 1.6.0, và Multiplayer Center 1.0.1. Search source không tìm thấy ML-Agents, ONNX model usage, OpenCV, socket, Unity Netcode hoặc inference call của C5. Không tính MCP Blender/Unity vì đó là authoring/QA tooling, không phải game runtime.

## 9. Việc bắt buộc trước 17/12 và build readiness

**Ưu tiên 1 — P0 / chốt dependency, không làm giả:**

1. Nhận/tích hợp module chính thức Earth, Water và Vỏ Đá từ C3/C4 theo đúng API/ID đã thống nhất. Nếu không có module chính thức trước hạn, phải chốt với nhóm/giảng viên phạm vi build; không có căn cứ để nghiệm thu route như thiết kế.
2. Nối 6 bước P2 và kiểm tra thứ tự, chống skip, save/restore ở từng bước.
3. Gắn đúng enemy Vỏ Đá vào `waveOne[2]`; chạy hai wave P3 tự nhiên, death/retry và progression/reward.
4. Bổ sung mechanic pha 3 Sơn Tinh và pha 4 Thủy Tinh theo contract hiện có; xác minh damage windows, chuyển pha và checkpoint.
5. Gắn Earth/Water proof cho P6; kiểm E1–E4, timeout/reset, death/retry và thoát trong 90 giây.

**Ưu tiên 2 — acceptance route:** chạy compile và Console; scene validation/missing refs; EditMode + PlayMode liên quan; playthrough sạch P1→P6; Ending 1; lấy ring, chết/reload, Ending 2; Continue/cold restart qua profile QA riêng; anti-skip và retry. Sau đó tạo Windows x64 build riêng, Boot→C5→save/exit/relaunch/Continue; ghi log/screenshot và hiệu năng. Không dùng save cá nhân.

Hiện trạng build readiness: **NO-GO** cho bản nộp được tuyên bố là hoàn tất C5. Có thể tạo build kỹ thuật để đánh giá các phần hiện có, nhưng route gameplay sẽ fail-closed ở các dependency nêu trên; chưa có bằng chứng Windows build hiện hành hoặc hai ending tự nhiên.

## 10. Những gì còn NOT VERIFIED

- Compile C# hiện tại và Console sạch sau các thay đổi gần nhất.
- Runtime/manual input, complete P1→P6, boss bốn pha, escape 90 giây, cả hai ending và replay tự nhiên.
- Save/Load/Continue sau cold process restart; không dùng profile save cá nhân trong audit.
- Windows x64 build hiện hành, khởi động/đóng, memory, FPS/frame time/draw calls.
- NavMesh bake và agent traversal hiện tại; collider tổng và giữ nguyên collider gameplay; respawn/grounding/camera trên toàn tuyến.
- Nội dung lịch sử và credits được đối chiếu nguồn cuối cùng theo yêu cầu KN01.
- Chất lượng art acceptance, âm thanh, accessibility/UI trên nhiều tỷ lệ màn hình.

**Trạng thái lượt 1:** Audit xong, không thay đổi production. Dừng ở đây theo quy trình; chờ duyệt báo cáo trước khi bước sang Lượt 2 – FIX ONLY.
