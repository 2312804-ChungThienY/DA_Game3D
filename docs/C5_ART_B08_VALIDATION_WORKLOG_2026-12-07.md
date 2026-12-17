# C5 Batch08 — Gameplay Validation & Combat Stress Test

Ngày **07/12/2026**, Unity **6000.4.8f1**, branch `2312757_NguyenNgocBaoThinh`, HEAD `8b1f4cf6`. Kết luận **NOT READY FOR FINAL ACCEPTANCE**: đã nghiệm chứng các nhánh có thật; C5 còn dependency C3/C4 và một lỗi camera P5 tái hiện. Không full-route PASS.

## 1. Triển khai và phương pháp

Đã đọc AGENTS, memory/status, kiến trúc, đặc tả C5, Art Bible, worklog01–07 và evidence B07. Áp dụng skill `unity-test-and-debug`. Tool Unity MCP của client không handshake được trong sandbox, nhưng endpoint localhost hiện có hoạt động; dùng một HTTP MCP client riêng trong `SourceAssets/C5Art/Batch08`, pin đúng `DA_Game3D@20c142292867bca2`. Không sửa/restart/cấu hình lại MCP. Editor đầu lượt idle/clean C5, không Prefab Stage.

Tạo instrumentation QA mới, import/build/chạy qua Unity MCP. Windows chỉ build scene C5, Development/Mono/LZ4/DetailedReport/define `C5_B08_QA`; product tạm `SonDoong_C5_B08_Validation` để cách ly native save/PlayerPrefs, metadata/settings được trả snapshot đầu lượt. Không thêm package, model, prefab hoặc feature production. Source QA giữ ngoài Assets; helper tạm được gỡ trước bàn giao. Không sửa HP/damage/timing/AI, không bật bất tử, không sửa An/shared camera/gameplay/Save/schema/C1–C4/URP. Fixture có lịch sử prerequisite, pose/teleport và API vào arena; **không cấp Earth/Water hoặc dựng module giả**.

**AUTO INPUT:** virtual Keyboard/Mouse events trong `InputSystem.onBeforeUpdate` → action asset/InputReader/scanner/combat native, giữ guard `Application.isFocused`. **API FIXTURE:** history/pose/SetAngles/entry API, UI probe và replay. **MANUAL:** chưa thực hiện. Bot dùng SetAngles để ngắm, không phải kiểm mouse-look bằng người.

## 2. Input, combat và camera

- **Input02:25PASS/0FAIL/0runtimeerror.** WASD, Space nhảy≈1,2m, Ctrl né, RMB giữ/thả, LMB ngắt, release/repress, cạn năng lượng và latch không tự Focus lại, hồi sau thả; Esc pause/resume; E ngoài tầm/invalid/spam/modal guard; prompt đúng và mouse UI click sai→retry→đúng nhận reward native. [Raw](reports/C5_Art_2026-12-07_B08/Input02/ValidationRaw.json).
- **P1:**5enemy root active, quan sát tối đa2agent di chuyển/1attacker đồng thời; native damage và **2death/2reload**. Không gọi mật độ này là worst-case maximum. **P3:**hai enemy thật cùng attack, nhận damage qua đòn native rồi chết; thiếu armor nên `BlockedMissingEnemy/missing1`, không vào wave2.40s sau chỉ là chờ blocker, không được gộp làm combat stress.
- **P5:**hai lượt độc lập đều **RMB mở khiên→LMB cạn pha1→transition3s/save pha2 native**. Quan sát13pose: Glide, OrbCharge/Release, CleaveWindup/Strike, Idle, Hit, Transition, AirRise/Hover, SlamWindup/Dive/Land. Pha2 có hover/slam/landing/return và đòn native, nhưng chưa có bằng chứng positive Focus-stun qua input. Không gọi receiver API B07 là input PASS. Phase3–4/final defeated còn BLOCKED.
- **P6 Windows:**E1 đá rơi native hoạt động, **4death/4reload**,0runtimeerror. Vị trí khởi đầu/E1 là fixture; không nghiệm thu E2/E3/exit.
- **Camera P5 FAIL/OPEN:**cả hai lượt P5 đều có mesh chiếm gần trọn khung hình trong pha2, che An/boss và vùng giao chiến; HUD vẫn đọc. [Lượt1](reports/C5_Art_2026-12-07_B08/P5_01/P5_segment1.png), [lượt2](reports/C5_Art_2026-12-07_B08/P5_02/P5_segment1.png). Chưa cô lập renderer/pose gây lỗi; không suy nguyên nhân là shared camera/An từ ảnh. Không che mesh hàng loạt hoặc dời root/collider để vượt test.
- **Blockout/copy còn lộ:**P3 cổng khóa có mặt phẳng lớn; P5 có block vàng/plane staging; mục tiêu P1 còn gọi “Bình máu” trong khi HUD ghi “Túi sơ cứu”. Không giấu collider-bearing marker rồi để va chạm vô hình. Objective “Giữ Chiến Lũy” trong một số ảnh boss phản ánh history fixture chưa clear P3, không phải bằng chứng lỗi quest trên full-route.

## 3. UI, timer và hồi quy

**99/99 EditMode**,0fail/skip; **2/2 NUnit PlayMode**,0fail/skip. [EditMode](reports/C5_Art_2026-12-07_B08/EditModeTests.json), [PlayMode](reports/C5_Art_2026-12-07_B08/PlayModeTests.json). Hai PlayMode test có sẵn kiểm quiz/reward và theme lifecycle trong slot GUID Builds riêng; đây là API test, không manual play.

**33/33 UI native API smoke**,0runtimeerror,60GameView captures ở **1920×1080/1280×1024**:P1/P3 quiz/reward, P4 Đại Vấn Đáp/vành/Memory, StoryCard hai ending/credits/Continue, boss HUD/timer và camera cố định P1–P6. Ending là **replay lịch sử để kiểm UI/save**, không full ending qua thắng boss/exit. [UI raw](reports/C5_Art_2026-12-07_B08/UiSmoke_After.json).

**Timer thật:7/7**,0runtimeerror ở lượt cuối:trigger start, Pause native dừng countdown, resume→ngưỡng≤20s bằng thời gian thật, timeout90s→**1death/1reload** và giữ checkpoint escape/slot QA, proof thiếu vẫn không cho exit. Không gọi `Flow.Tick`, không đổi duration/direct timeScale hoặc HP. Historical victory chỉ để tiếp cận P6. [Timer raw](reports/C5_Art_2026-12-07_B08/UiSmoke_AfterTimer.json), [elapsed timestamps](reports/C5_Art_2026-12-07_B08/TimerElapsed.json).

## 4. Windows performance

Build cuối **0error/488warning**,47,72s,277.279.615byte. Warning giữ nguyên trong evidence; không sửa package/shader để che warning. Windows **Ryzen5 5600H / RTX3050Laptop / D3D12 level12.2**, qualityPC/1920×1080/vSync0/target−1, Editor mở idle.7run stress ×3segment20s =**420s**, **75.228unique Update frame**, cộng hai lượt input và startup/capture. P5 có một lượt lặp độc lập; ba segment cùng process không phải ba lượt độc lập.

| Run | Giây pool | FPS từ frame đo | Median / P95 / P99 (ms) | GPU median latest timing (ms) | Max spike (ms) |
|---|---:|---:|---:|---:|---:|
| P1_01 | 60.0 | 184.1 | 5.20 / 7.94 / 10.02 | 4.86 | 212.79 |
| P3_01 | 20.0 | 196.2 | 4.99 / 6.45 / 8.21 | 4.73 | 16.50 |
| P4_01 | 60.0 | 166.4 | 5.88 / 7.79 / 9.30 | 5.43 | 17.13 |
| P5_01 | 60.0 | 165.5 | 6.06 / 7.72 / 8.90 | 5.82 | 20.88 |
| P5_02 | 60.0 | 164.2 | 6.13 / 7.73 / 8.59 | 5.81 | 24.51 |
| P5phase2_01 | 60.0 | 150.7 | 6.62 / 8.19 / 9.19 | 6.41 | 20.01 |
| P6_01 | 60.0 | 228.3 | 4.47 / 5.36 / 6.01 | 4.29 | 196.75 |

P3 bảng chỉ pool20s đầu;40s chờ dependency vẫn có trong raw/CSV. Các spike gồm native death/reload, GC và overhead QA; không tự quy toàn bộ cho rendering. P5 bị occlusion nên workload render không đại diện quan sát toàn arena. **Không so nhanh/chậm với B07**:B07 là fixed pose/240frame/invulnerability; B08 timed input combat có death/reload và camera thay đổi. Không chứng nhận60FPS shipping/full-route từ các số này.

Đã thu latest CPU/GPU FrameTiming, MainThread profiler ns→ms, GC Allocated In Frame, Total Used Memory, triangle và **SetPass** counter. Draw Calls/Batches/RenderThread counter không khả dụng. Latest FrameTiming có latency, không đảm bảo mỗi giá trị GPU là một GPU frame duy nhất. GC median gồm harness/bot/input observer allocations, không được gán toàn bộ cho production. Median Unity used memory từng segment≈465–472,5MiB, không phải process RAM. Mono WorkingSet trả0 nên loại khỏi số đo; Windows sampling1Hz ở P5_02 quan sát peak working set **801.67MiB**, private bytes **1190.84MiB**, kể startup/teardown. Không kết luận memory leak từ một lượt ngắn. Chưa GPU overdraw capture, long soak, LOD route profile hoặc VFX flood cực đại.

[Windows summary/raw links](reports/C5_Art_2026-12-07_B08/WindowsValidationSummary.json), [CSV](reports/C5_Art_2026-12-07_B08/WindowsPerformance.csv), [external RAM](reports/C5_Art_2026-12-07_B08/P5_02/ExternalProcess.csv).

## 5. Lỗi, nghiệm thu và bằng chứng

[Ma trận đầy đủ](reports/C5_Art_2026-12-07_B08/AcceptanceMatrix.json) dùng PASS/FAIL/BLOCKED/UNVERIFIED theo phạm vi từng hàng. PASS nhánh độc lập không nâng cả phòng/full-route thành PASS. [Bug register](reports/C5_Art_2026-12-07_B08/BugRegister.json), [review ảnh/runtime](reports/C5_Art_2026-12-07_B08/Review.html), [dependency code/scene audit](reports/C5_Art_2026-12-07_B08/DependencyAudit.json).

Không sửa production/presentation trong batch này vì chưa cô lập renderer gây occlusion để sửa an toàn. Đã sửa riêng harness:class/method name collision, quiz assertion dùng đúng native flag, input fixture bị enemy giết khi chờ energy, callback timer cấu hình lại writer đã ready. Input01 có3assertion cuối không hợp lệ sau native death; giữ raw, loại khỏi verdict gameplay. Lượt timer đầu7assertion qua nhưng callback QA có1exception; giữ trong `Builds/C5_Art_2026-12-07_B08/TimerAttempt_RedundantSlotGuard`. Chỉ lượt cuối0error được dùng nghiệm thu timer. Không clear Console hoặc chỉnh gameplay để làm đẹp kết quả.

## 6. File, bảo toàn và trước nghiệm thu cuối

File thêm:`SourceAssets/C5Art/Batch08/` (MCP client/session caller, build/runtime/UI QA sources, launch/measurement/audit/report recipes), worklog này và `docs/reports/C5_Art_2026-12-07_B08/`. File cũ sửa có chủ đích:`docs/PROJECT_STATUS.md`. Helper QA tạm trong Assets chỉ để import/build/test, gỡ trước bàn giao; Windows artifact ở Builds. Không asset/model/prefab/material production mới.

Baseline11.294file/83backup theo bytes đầu lượt. Đối chiếu cuối trong [FilePreservation](reports/C5_Art_2026-12-07_B08/FilePreservation.json), [Editor cuối](reports/C5_Art_2026-12-07_B08/FinalEditor.json) và [VerificationSummary](reports/C5_Art_2026-12-07_B08/VerificationSummary.json). Cần giữ246collider/NavMesh,scene/GUID/code/asset B01–07/save cũ, không Git history/MCP/URP change. Kết quả hash/compile cuối được chốt riêng, không suy từ test trước cleanup.

Trước nghiệm thu cuối: (1)cô lập renderer và pose ở lỗi camera P5, sửa riêng C5 rồi regression/benchmark cùng phương pháp; (2)human input Focus pha2/RMB/E/né/camera và tuyến thực; (3)owner C3/C4 bàn giao armor/Earth/Water chính thức, kiểm full P2/P3/pha3–4/P6 và hai ending qua exit; (4)profile CPU/GPU/overdraw/LOD bằng tuyến dài và nhiều lượt; (5)duyệt blockout/copy còn lộ. Không tự mở rộng feature hoặc thay dependency bằng substitute.

**Đối chiếu chốt:**11.294file cũ chỉ khác `docs/PROJECT_STATUS.md`;0unexpected. Scene C5 và mọi asset/code/settings/save B01–07 giữ đúng bytes đầu lượt. Scene mở lại clean6root/2.644GO/246collider,0missing/broken ref,NavMesh P3pathComplete; helper QA đã gỡ. Console cuối0error/96warning trong code có sẵn,0entry B08; không gọi Console sạch warning. Font TMP sinh glyph và option TestRunner tự ghi được trả snapshot đầu lượt; không dùng HEAD để ghi đè thay đổi chưa commit.
