# C5 Batch 09 — P5 Camera Occlusion Fix & Targeted Regression

Ngày: **07/12/2026**. Unity **6000.4.8f1**, nhánh `2312757_NguyenNgocBaoThinh`. Phạm vi: cô lập lỗi B08-VIS-01 và sửa presentation riêng C5. Đã đọc AGENTS, đặc tả C5, Art Bible, worklog B06–08, acceptance/bug register B08 và kiểm tra code/scene hiện tại qua Unity MCP.

**Kết quả: đã cô lập và loại bỏ đúng hai mảng mặt sàn che Game View ở pha 2 trong ba lượt Windows độc lập. Camera P5 tổng thể vẫn PARTIAL, chưa nghiệm thu dứt điểm mọi góc nhìn.** Nhân vật/camera còn xuống dưới mặt sàn trong luồng native; một số staging và góc retry vẫn che view. Không sửa gameplay/camera chung để vượt qua kiểm thử. B08 được giữ nguyên như bằng chứng lịch sử.

[Ảnh trước/sau và các góc còn lỗi](reports/C5_Art_2026-12-07_B09/Review.html) · [RootCause.json](reports/C5_Art_2026-12-07_B09/RootCause.json) · [Windows summary](reports/C5_Art_2026-12-07_B09/WindowsTargetedSummary.json) · [VerificationSummary.json](reports/C5_Art_2026-12-07_B09/VerificationSummary.json).

## 1. Root cause đã xác minh

Renderer gây **hai mặt đá xanh xám khổng lồ** trong ảnh B08 thuộc:

`World_Geometry/P5_LoiHacSuong/Floor_P5_Annulus_R12_PoolR4/VisualRoot_Surface_B03`

- `MeshRenderer`, material **M_C5_B04_WetStone**, shader URP Lit opaque, render queue 2000.
- Mesh `Assets/_Project/Art/Chapter05/Environment_B03/DerivedMeshes/SM_C5_P5_Floor_P5_Annulus_R12_PoolR4_Surface_B03.asset`: 4.608 vertex/2.304 triangle, gồm 1.536 triangle mặt đứng, 384 mặt trên và 384 mặt dưới.
- Bounds world center `(0,5.75,118)`, size `(24,2.5,24)`: đỉnh y7, đáy y4.5. Mesh B03 dẫn xuất từ topology sàn gốc, có lòng bể/ramp; không phải vạt áo boss.
- Ở `Before02/P5_segment1_Camera.json`, camera `(4.62818,5.87006,122.96652)`, near 0,2/FOV40; An `(4.63315,4.52100,122.94237)`, boss `(0,15,118)`, pha2/Hover, An không hovering. Camera nằm trong thể tích sàn. Ray trên xuống tại x4.633/z122.942 chạm **MeshCollider sàn tại y7**.

Đã thử **từng renderer một**, lưu ảnh rồi hoàn trả flag sau hai frame: chỉ ẩn `An_Head` hoặc `An_Body` vẫn bị che; chỉ ẩn đúng `VisualRoot_Surface_B03` thì cả hai mặt đá biến mất. Bằng chứng ở `Before02/P5_segment1_HideOne_0/1/2.png` và `.txt`. [Mesh/raycast inspection](reports/C5_Art_2026-12-07_B09/FloorMeshInspection.json).

Kết luận cụ thể: **opaque mesh giao cắt camera**. Không có bằng chứng lỗi này do scale animation, rig, LOD, particle hay sorting material boss. Nguyên nhân khiến An/camera xuống dưới sàn **chưa cô lập**, được ghi riêng B09-CAM-01; không suy từ hình ảnh thành lỗi camera controller hay thay collider.

## 2. Surgical fix

Chỉ sửa production file [C5CameraVisualPresentation.cs](../Assets/_Project/Scripts/Presentation/Chapter05/C5CameraVisualPresentation.cs), adapter C5 có sẵn từ B06:

1. Cache đúng MeshCollider sàn và child renderer trong cùng scene; không thêm serialized field/ref hoặc sửa scene.
2. Tại LateUpdate sau camera, kiểm tra tâm near plane có nằm trong cột đặc thực tế của sàn không. Bounds chỉ dùng loại nhanh; **hai ray chỉ đọc trên collider sàn** tìm mặt trên/dưới, tránh nhầm lòng bể/ramp với khối đặc.
3. Khi ở trong khối đặc, chỉ đặt `forceRenderingOff` của renderer này. Giữ flag qua ranh giới frame; lưu và phục hồi giá trị gốc khi camera ra ngoài hoặc adapter tắt. Boss/rig/VFX không bị tắt hàng loạt.

Thử nghiệm đầu đặt/trả flag trong begin/endCameraRendering có telemetry “hidden” nhưng ảnh vẫn bị che. Giữ flag hai frame khi cô lập lại có hiệu quả; bản cuối giữ flag trong LateUpdate đến khi camera ra khỏi sàn, và ảnh Windows xác nhận hiệu quả. Đây là yêu cầu đồng bộ quan sát được với static/GPU-driven renderer hiện tại; chưa instrument nội bộ cache engine. Không đổi URP/GPU Resident Drawer settings.

Đây là visibility điều khiển bởi camera game C5 cho **một renderer static qua nhiều frame**, không phải flag sàn chỉ tồn tại trong một callback render. Scene View hoặc camera khác trong Play có thể thấy cùng trạng thái tạm; sau khi ra ngoài/tắt component được phục hồi. C5 không thêm camera/hệ camera song song. Cách xử lý body An/boss vốn có vẫn giữ theo từng render.

Không đổi scene/prefab/mesh/material/animation/LOD asset; không di chuyển root, camera hoặc An. Collider, hitbox, AI, phase controller, damage/timing và Save/Load không sửa.

## 3. Tái hiện và targeted regression

Windows x64 **Development Mono**, một scene C5, LZ4, define QA riêng `C5_B09_QA`; build thành công **0 error/2 warning**, 64,60s, 277.294.214 byte. QA product riêng `SonDoong_C5_B09_Validation`, slot NUnit riêng trong Builds; không dùng save cá nhân. Máy Ryzen 5 5600H/RTX3050 Laptop, D3D12, quality PC, 1920×1080, VSync0/uncapped.

**Không có MANUAL PASS.** Virtual Keyboard/Mouse → InputSystem → InputReader và guard native. Khởi tạo lịch sử prerequisite, pose ban đầu, SetAngles/entry là API fixture. Không đặt HP/damage/AI/invulnerability; không Flow.Tick hoặc ép phase. Ba segment20s trong một process không được tính thành ba lượt độc lập.

| Kiểm tra | Kết quả và bằng chứng |
|---|---|
| Trước sửa native Focus/shield/melee→pha2 | Before02: 1shield break/1transition, ảnh bị hai mặt sàn che, 0runtime error. |
| Sau sửa, ba process độc lập | **After03/After04/After05**: mỗi lượt 1shield break/1native transition, 13assertion PASS/0FAIL/0runtime error. Cả 35.910 frame mẫu có focus. Hai mặt sàn không còn ở cả ba ảnh segment1. |
| Boss idle/di chuyển/tấn công/trúng đòn/chuyển pha | Cả ba lượt quan sát 13 trạng thái: Idle, Glide, Hit, CleaveWindup/Strike, OrbCharge/Release, Transition, AirRise/Hover, SlamWindup/Dive/Land. Native HP pha1 cạn và chuyển pha, không damage API. Không phải nghiệm thu thắng boss4pha. |
| Né/di chuyển quanh boss | 4pose khởi tạo quanh boss + native D/Ctrl mỗi lượt, **12/12 dodge assertion PASS**. Pose là fixture, không phải đi vòng bằng tay liên tục. Ảnh có staging che view: camera readability không PASS. |
| Rig/Animator/LOD | B06 Generic avatar/controller hợp lệ, root motion off. Có ảnh forced LOD0/1 rồi trả automatic; chưa nghiệm thu popping toàn tuyến tự nhiên. |
| Death/retry | Mỗi lượt đưa actor vào **KillZone có sẵn** bằng pose fixture, sau đó native death/reload: 1death/1reload, giữ pha2 và native HP reset. Ảnh điểm hồi sinh còn slab che view; **retry state PASS, retry camera FAIL/OPEN**. |
| Camera sát boss | Có ảnh thực tế từ camera người chơi; vẫn thấy staging và boss cắt khung. Không gắn nhãn camera toàn diện PASS. |
| Cổng P3 | Một process auto-input60s: 0runtime error, không kích hoạt ẩn sàn P5. Locked gate vẫn là mặt phẳng lớn như B08; readability cổng chưa nghiệm thu. Fullwave2 BLOCKED/missing armor. |
| Focus pha2 positive stun/input người thật | **UNVERIFIED**; không nâng assertion Focus receiver/API cũ thành bằng chứng RMB người thật. |
| Pha3–4/full victory/full route | **BLOCKED** vì module Earth/Water/Vỏ Đá chính thức chưa đủ; không thay bằng giả. |

Raw `Validation.json`, metadata camera, screenshot và Player.log của năm lượt hợp lệ được chép vào thư mục report tương ứng. Các attempt không hợp lệ vẫn giữ trong Builds và [AttemptRegister.json](reports/C5_Art_2026-12-07_B09/AttemptRegister.json): opt-in harness sai, probe QA sai API LOD, fixture test phụ thuộc active scene, bản fix render-callback chưa hiệu quả và lượt mất focus. Chúng không được tính vào ba lượt cuối.

## 4. Compile, test và bảo toàn

- **104/104 EditMode** (99case hiện có +5case hình học guard). Fixture preview scene kiểm inside/above/below/outside và lòng bể; không sửa collider gameplay.
- **4/4 PlayMode** (2case B07 +2case B09): flag tồn tại qua endCamera cho static synchronization, phục hồi khi ra ngoài/tắt component, collider/sharedMesh không đổi. Test pose/API lifecycle, không phải human input.
- Editor cuối: **0error/96warning có sẵn**, idle/clean, 6root/2.644GO/**246collider**, 0missing script/0broken reference. NavMesh128vertex/192index và P3pathComplete; 11Animator cùng controller/rootMotion như trước.
- Scene, `.meta`, mesh/material/rig/animation, C1–C4, gameplay C5/API/SaveService và mọi file cũ ngoài adapter/status giữ hash baseline đầu batch. ProjectSettings/font bị Unity build/test tự serialize được kiểm delta rồi trả đúng byte baseline đầu lượt, không lấy Git HEAD. Helper build/runtime QA đã gỡ qua Unity AssetDatabase; source giữ ngoài Assets.
- Không commit/push/merge/reset/clean/stash, không đổi branch/HEAD, MCP hoặc URP settings. [File audit](reports/C5_Art_2026-12-07_B09/FilePreservation.json), [Editor cuối](reports/C5_Art_2026-12-07_B09/FinalEditor.json), [EditMode](reports/C5_Art_2026-12-07_B09/EditModeTests.json), [PlayMode](reports/C5_Art_2026-12-07_B09/PlayModeTests.json).

## 5. Hiệu năng có đo

| Lượt P5 cuối | Frame mẫu/60s | Median/P95/P99 ms |
|---|---:|---:|
| After03 | 12.026 | 4,96 / 6,52 / 7,35 |
| After04 | 12.044 | 4,90 / 6,74 / 7,69 |
| After05 | 11.840 | 5,04 / 6,59 / 7,53 |

Đây là smoke Windows có instrumentation và frame dưới sàn, không benchmark combat toàn đấu trường. Không so nhanh/chậm với B07/B08 hoặc Before02 vì visibility/isolation/workload khác. Không lặp benchmark420s; chưa có bằng chứng để chứng nhận không regression mọi tình huống hoặc FPS shipping. Raw CPU/GPU latest FrameTiming và counter khả dụng nằm trong Windows summary; giá trị không khả dụng giữ null. Guard ngoài bounds chỉ loại nhanh, trong bounds tối đa hai ray vào một collider; chưa profile riêng chi phí micro của guard.

## 6. File bàn giao và blocker

- Production sửa: `Assets/_Project/Scripts/Presentation/Chapter05/C5CameraVisualPresentation.cs`.
- Test mới: `Assets/_Project/Tests/C5/Editor/B09/` (5case/asmdef/meta) và `Assets/_Project/Tests/C5/PlayMode_B09/` (2case/asmdef/meta).
- Source tái hiện/build/probe/restore/report: `SourceAssets/C5Art/Batch09/`; helper QA không còn trong Assets.
- Báo cáo/ảnh/log: `docs/reports/C5_Art_2026-12-07_B09/`; worklog này và status mới. [DeliveryManifest.json](reports/C5_Art_2026-12-07_B09/DeliveryManifest.json) liệt kê/hash file thực tế.

**Còn mở trước khi nghiệm thu camera:** cô lập nguyên nhân An/camera xuống dưới sàn bằng gameplay/grounding audit được giao riêng; xử lý slab/staging ở orbit/retry bằng bằng chứng renderer cụ thể; kiểm chứng RMB pha2/input người thật và camera P3 khi gate có trạng thái gameplay đầy đủ. Không sửa mò các mục này, không đóng B08-VIS-01 theo nghĩa “mọi camera P5 đã tốt”: phần renderer xác định đã fixed, acceptance tổng thể còn mở. Dependency C3/C4/fullroute giữ BLOCKED. Không mở thêm batch art.
