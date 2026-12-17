# C5 — Boss Diving Collision Fix

Thực hiện **08/12/2026**, Unity 6000.4.8f1, branch `2312757_NguyenNgocBaoThinh`. Giữ tên file ngày 07/12 theo yêu cầu. **Lỗi vật lý Diving: VERIFIED/PASS trong phạm vi kiểm thử; camera tổng thể: PARTIAL.**

## Nguyên nhân và bản sửa

`HacSuongAirPhase.Run` gọi `HacSuongCombatPhase.FlyTo`: boss được đưa xuống bằng `transform.position = Vector3.Lerp`, không có sweep. Collider thân boss là Capsule đặc, radius1/height5/centerY2.5, layer7, không Rigidbody; CC An radius0.3/height1.8/skin0.02, layer6, `detectCollisions` và `enableOverlapRecovery` bật. Collision6↔7 vẫn bật. Collider boss bị dịch chồng vào CC bên vách lòng bể; bước `CharacterController.Move` giải tiếp xúc/overlap và đẩy An xuống ngoài displacement motor yêu cầu. [Cấu hình đọc trực tiếp](reports/C5_DivingCollisionFix_2026-12-08/CollisionConfiguration.json).

Audit trước sửa chứng minh frame4045 An Y5.020→4.754, CC velocityY−47.66m/s trong khi motor yêu cầu≈−2.11m/s; sau đó An overlap phần sàn đặc. [Frame trước sửa](reports/C5_GroundCamera_Audit_2026-12-07/CriticalDiveEvidence.json). Không instrument native PhysX solver nội bộ; bằng chứng nhân quả là overlap trước Move, displacement sau Move, và đối chứng sau sửa chỉ loại đúng cặp phản lực này. Camera theo pivot thấp của An; không có bằng chứng cần sửa shared camera/grounding hoặc art adapter.

Thêm `HacSuongBodyCollisionGuard` trên boss tại runtime, bind đúng Capsule thân boss và CC An. Chỉ `Physics.IgnoreCollision(body, cc, true)` khi Diving hoặc FallingToStun bắt đầu. Kết thúc/hủy pha yêu cầu hoàn trả, nhưng chờ hai capsule tách an toàn bằng bounds bảo thủ từ transform hiện tại; giữ trạng thái ignore ban đầu và xử lý disable/re-enable. Component thuộc boss nên việc kết thúc phase coroutine không làm mất deferred release.

**Không tắt collider, không chuyển trigger/layer, không sửa collision matrix hoặc số collider.** Melee/Focus/Overlap queries vẫn tìm được collider; damage slam có overlap query riêng. Giữ nguyên FlyTo, damage25, telegraph1.2s, Diving0.4s, stun descent0.5s, cửa sổ damage/phase/animation. Không có production teleport An hoặc thủ thuật camera mới. Diff được so với file chưa commit đầu lượt, không so riêng Git HEAD: [ProductionDiff.patch](reports/C5_DivingCollisionFix_2026-12-08/ProductionDiff.patch).

## File thay đổi

- Sửa `Assets/_Project/Scripts/Chapters/C5/HacSuongAirPhase.cs`: bind guard ở Awake, begin/end tại hai đường hạ xuống, cleanup khi kết thúc/hủy pha; giữ serialized fields.
- Thêm `Assets/_Project/Scripts/Chapters/C5/HacSuongBodyCollisionGuard.cs` và `.meta` Unity tạo.
- Thêm `Assets/_Project/Tests/C5/PlayMode_DCF/Chapter05BodyCollisionPlayTests.cs`, asmdef và metadata: 8 ca physics/query/lifecycle; không đưa test vào build thường.
- Nguồn QA tái lập ở `SourceAssets/C5Art/DivingCollisionFix/`; dữ liệu chạy ở `Builds/C5_DivingCollisionFix_2026-12-08/` và bản bàn giao `docs/reports/C5_DivingCollisionFix_2026-12-08/`.
- Thêm worklog này, báo cáo và mục mới `docs/PROJECT_STATUS.md`. Hai thư mục helper tạm trong Assets đã xóa qua AssetDatabase; không sửa scene/prefab/model/material hoặc các batch art cũ.

## Kiểm chứng thực tế

| Hạng mục | Kết quả / bằng chứng |
|---|---|
| Kịch bản Diving độc lập | **10/10**, Pilot01 + D02–D10; **20** descents ở đoạn native32s, **195** post-frame có overlap thân boss thật. [DivingTrials](reports/C5_DivingCollisionFix_2026-12-08/DivingTrials.json) |
| Xuyên sàn / vận tốc bất thường | **0 / 0**; Y thấp nhất toàn đoạn≈5.019066, khi Diving≈5.020000; min CC velocityY trong Diving≈-0.000105m/s; min pre/post Y delta≈-0.00000048m. [Same-frame after](reports/C5_DivingCollisionFix_2026-12-08/CriticalDiveAfter.json) |
| Sau Diving và camera fixtures | 3712 live Diving post-frames, body vẫn enabled và pair ignored; không floor fault/cú tụt bất thường; pair được hoàn trả khi tách trong cả10run |
| Native pha1→2 / Focus / melee | Cả10run có shield break và transition qua InputSystem; không gọi damage/phase API để ép kết quả |
| Focus pha2 / FallingToStun | Focus01 **10 assertion PASS**; real WindColumn hover, RMB gây1stun, 33 frame hạ stun giữ pair ignore, cửa sổ damage gốc mở. Snapshot pha2/pose/aim là fixture |
| Damage / telegraph | Slam thực tế trừ25HP; nguồn timing không đổi. Trace sample telegraph≈1.16–1.21s/descent≈0.40–0.43s do lấy mẫu và yield frame, không phải đồng hồ chính xác subframe |
| Death / retry / reload | Cả10run pass native KillZone retry giữ pha2/full boss HP; ngoài ra có chết combat thật. Vị trí vào KillZone là QA fixture, không chỉnh HP |
| Camera / né / LOD / rig | 40/40 native dodge tại4pose/boss; rig B06, forced LOD0/1 restore, ảnh cận/retry/sweep. Focus01 sweep24góc15° khi boss pha2/An còn sống. Không nghiệm thu mọi góc camera |
| P1 / P3 | Mỗi phòng combat60s, tối đa5/7 enemy active, 0runtimeerror/0floorfault; boss-body pair/global layer matrix không đổi. Mỗi phòng6/6 standing dodge. P3 fullwave2 **BLOCKED** |
| Input | Input01 **25 assertion PASS**, gồm WASD/jump/dodge; RMB giữ/thả/ngắt/cạn/hồi; E range/spam/quiz/reward; pause |
| EditMode / PlayMode | **110/110 + 14/14**, gồm8ca mới; [EditModeResult](reports/C5_DivingCollisionFix_2026-12-08/EditModeResult.json), [PlayModeResult](reports/C5_DivingCollisionFix_2026-12-08/PlayModeResult.json) |
| Editor cuối | Compile0error; 246collider, 2644GO/6root, missing script0/broken ref0; NavMesh128vertex/192index, P3pathComplete. Scene clean, idle; helper QA đã gỡ. [FinalEditor](reports/C5_DivingCollisionFix_2026-12-08/FinalEditor.json) |

**Input tự động, không MANUAL PASS.** Virtual Keyboard/Mouse đi qua Input System và focus/input guards gốc. History prerequisite, pose/aim/entry và camera/retry poses là fixture; không thêm Earth/Water/Vỏ Đá, không sửa HP/damage/AI. Metrics floor chính chỉ lấy đoạn native32s, loại pose/death fixture; báo cáo còn kiểm riêng Diving ở đoạn camera. Phân loại chi tiết: [AcceptanceMatrix](reports/C5_DivingCollisionFix_2026-12-08/AcceptanceMatrix.json), [SupplementalRegression](reports/C5_DivingCollisionFix_2026-12-08/SupplementalRegression.json).

## Ảnh, build và giới hạn hiệu năng

[Review ảnh before/after và các góc còn khó nhìn](reports/C5_DivingCollisionFix_2026-12-08/Review.html). Ảnh từ camera runtime thật, giữ nguyên file; before/after là các thời điểm khác nhau, không phải screenshot cùng pose để khẳng định camera đẹp hơn. Sau sửa An đứng đúng pool bed Y5, thấp hơn annulus Y7 là hình học hợp lệ; một số view hướng lên/clip nhân vật/staging vẫn xấu. **Không camera overall PASS** và không đổi controller/adapter camera cũ trong lượt này.

Windows x64 Development/Mono, C5-only, product QA riêng `SonDoong_C5_DCF_Validation`, 1920×1080, quality `PC`, vSync0/target−1; AMD Ryzen 5 5600H with Radeon Graphics , NVIDIA GeForce RTX 3050 Laptop GPU. Build1 **0error/495warning** (486shader +9API cũ ngoài file fix); build bổ sung **0error/2warning**. [Build1](reports/C5_DivingCollisionFix_2026-12-08/Build1Job.json), [Build2](reports/C5_DivingCollisionFix_2026-12-08/BuildJob.json), [warnings](reports/C5_DivingCollisionFix_2026-12-08/FirstBuildWarnings.json).

Đo smoke có observer/allocations/capture: đoạn32s mỗi run, median 5.22–5.79ms, P95 6.37–7.64ms; raw trong DivingTrials/Validation. **Không benchmark shipping, không so B07/B08**: workload/damage/visibility/instrumentation khác, máy có tải nền; không kết luận nhanh/chậm từ các số này. Không lặp benchmark420s.

## Rủi ro, bảo toàn và phần còn lại

- Pair có thể tiếp tục ignore ở Landed/cancel cho tới khi tách; đây là thay đổi phản lực có chủ đích để tránh ép lần nữa, không ngăn hit/damage query. Bounds bảo thủ có thể trì hoãn hoàn trả hơn capsule thực; nếu sau này đổi shape/rig cần chạy lại regression. Không dùng guard này như API chung.
- **Lần né thất bại1/12 cũ UNVERIFIED**. Hiện40/40orbit +12/12standing pass; combat30edges gồm8accepted/22stamina reject hợp lệ. Thiếu gate trace lịch sử nên không gọi là đã sửa DodgeController.
- Camera tổng thể PARTIAL; góc cực cận/lòng bể/staging cần review riêng. Phase3–4/full victory/route và P3wave2 còn dependency chính thức C3/C4; không nghiệm thu thay.
- Settings/build metadata/font/TestRunner side effects đã hoàn trả về **baseline chưa commit đầu lượt**; không dùng checkout/reset. [SettingsRestoration](reports/C5_DivingCollisionFix_2026-12-08/SettingsRestoration.json), [TestSideEffectsRestoration](reports/C5_DivingCollisionFix_2026-12-08/TestSideEffectsRestoration.json), [FilePreservation](reports/C5_DivingCollisionFix_2026-12-08/FilePreservation.json). Collider/scene/meta/save cũ và code ngoài AirPhase phải giữ hash; không commit/push/merge/reset/clean/stash, không sửa MCP/URP/camera/An/Save schema.
- Có gián đoạn MCP ping/WebSocket khi máy tải cao; người dùng reconnect, sau đó mới dọn helper và xác minh Editor cuối. Không restart server hoặc đổi cấu hình để vượt qua bước này.
