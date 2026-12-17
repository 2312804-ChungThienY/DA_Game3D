# C5 Batch 09.1 — P5 Camera Final Cleanup

Ngày **07/12/2026**, Unity **6000.4.8f1**, nhánh `2312757_NguyenNgocBaoThinh`.

**Kết quả: PARTIAL / BLOCKED, không camera PASS.** Đã sửa hai renderer được cô lập: khối vàng position-only sát boss và bia ký ức chắn view khi retry. Ba lượt Windows độc lập xác nhận hết hai vật che này. Camera/An dưới mặt sàn và một số góc cận boss vẫn tái hiện; dừng sửa các phần đòi thay grounding/collider/hệ camera chung. Một assertion né thất bại trong lượt thứ ba được giữ nguyên, không loại khỏi báo cáo.

[Ảnh before/after và góc còn lỗi](reports/C5_Art_2026-12-07_B09_1/Review.html) · [RootCause.json](reports/C5_Art_2026-12-07_B09_1/RootCause.json) · [Windows raw summary](reports/C5_Art_2026-12-07_B09_1/WindowsTargetedSummary.json) · [VerificationSummary.json](reports/C5_Art_2026-12-07_B09_1/VerificationSummary.json).

## 1. Nguồn và trạng thái đầu lượt

Đã đọc AGENTS, PROJECT_MEMORY/STATUS, hợp đồng kiến trúc liên quan, Art Bible, báo cáo B08/B09, acceptance/bug register và Review B09. Kiểm tra source đang chạy và scene qua Unity MCP HTTP hiện có; pin đúng instance `DA_Game3D@20c142292867bca2`. Scene `06_TrucLinhMach` sạch, không Play Mode/Prefab Stage, 2.644GO/6root/246collider, NavMesh P3pathComplete, 0missing/broken reference. Console baseline 96warning cũ. Không sửa cấu hình MCP.

Baseline đầu B09.1: **11.700 file**, 84bản sao rủi ro trong Builds. Baseline này bao gồm toàn bộ thay đổi chưa commit và bản sửa sàn B09; không lấy Git HEAD để hoàn trả file. Dùng skill `unity-test-and-debug`, không cần Blender vì không sửa model.

## 2. Cô lập nguyên nhân bằng bằng chứng

### A. Khối vàng sát boss — FIXED trong phạm vi renderer

`Gameplay/P5/EndingShrine_PositionOnly/Marker`: MeshRenderer/Cube, material **M_BO_Interact**, layer2, transform world `(0,7.5,121)`, scale `(0.7,1,0.4)`. Root chỉ có Transform; child chỉ Transform/MeshFilter/MeshRenderer, **không collider hay component tương tác**. Đây là marker vị trí, khác checkpoint và đàn ending có chức năng thật.

Ảnh `Before01/P5_NearBoss_Runtime.png` có cube che thân dưới/bối cảnh; `..._HideOne_0.png` chỉ tạm ẩn đúng renderer này, cube biến mất. Mỗi thử nghiệm giữ flag vài frame cho renderer static đồng bộ, chụp rồi hoàn trả; không tắt cả boss/VFX. Bản sửa sau đó chỉ suppress renderer position-only trong presentation C5, phục hồi flag gốc khi adapter tắt.

### B. Slab khi retry — FIXED tại pose đã tái hiện

Renderer:

`Gameplay/P4/MemoryStele/VisualRoot_B02/UnmarkedMemoryStone/VisualMesh/SM_C5_P4_BlankStele_LOD0`

Material **M_C5_B04_Limestone**. Sau native retry, An `(0,7.02,105.5)`, camera x≈0.2/y≈8.38/z≈101.5; bia ở z103.5 chắn camera→An. Native BoxCollider bia ở **layer10**; `CinemachineThirdPersonFollow.AvoidObstacles.CollisionFilter=9` chỉ nhận layer0/3. Vì vậy cơ chế tránh vật cản hiện có không nhận bia này. Không đổi layer/mask/camera để sửa.

`Before01/P5_NativeRetry.png` bị slab che gần hết; `..._HideOne_0.png` chỉ ẩn mesh bia thì thấy lại An/đấu trường. Bản sửa kiểm **collider có sẵn** bằng ClosestPoint/ray camera→An; chỉ khi An ở phía P5, z105–130, và bia chắn đoạn này thì suppress đúng mesh bia. Khi đường nhìn thông, An ở P4 hoặc adapter tắt, trả đúng flag ban đầu. Không đổi collider, prompt, Focus, Memory Ring hoặc quiz. Bia không bị ẩn vĩnh viễn; PlayMode đã kiểm phục hồi view P4.

### C. Camera thấp/dưới sàn — BLOCKED, không che giấu bằng art

Hai tình huống được phân biệt:

1. Native luồng pha2 ở `Before01/P5_segment1_Probe.json`: An y**4.41168**, không grounded; pivot y5.78668, camera y**5.76129**; ray vào collider sàn tại cùng x/z cho mặt trên y**7**. Sau sửa presentation, cả ba lượt vẫn tái hiện. Camera theo pivot đang thấp; chưa cô lập đầy đủ nguyên nhân grounding/collision khiến actor xuống dưới annulus. Adapter chỉ viết renderer flags, không viết transform actor/camera. Sửa actor/collider/gameplay nằm ngoài giới hạn batch.
2. B09 Orbit0 có An y7.020 nhưng camera y6.098 trong lòng bể mở. Controller chung cho pitch−35°; Cinemachine tính `camPos = hand - targetForward * CameraDistance`, distance4/pivot≈An+1.375. Khi nhìn lên, nhánh chưa hiệu chỉnh collision cho cao độ xấp xỉ `7.02 + 1.375 − 4×sin(35°) ≈ 6.10`. Camera có thể xuống thấp trong khoảng bể trống. Source `PlayerCameraController.SetAngles/Update/LateUpdate` và `CinemachineThirdPersonFollow.PositionCamera/ResolveCollisions` giải thích góc này; damping/collision/noise vẫn tác động từng frame, không coi công thức là dự đoán mọi pose.

Không đổi PlayerCameraController, Cinemachine, lens/distance/clamp, collision mask, PlayerMotor hay collider sàn. **Dừng phần camera/grounding liên quan, BLOCKED_BY_SCOPE**. Chưa gán toàn bộ nguyên nhân actor dưới sàn cho camera controller.

### D. Mảng xanh và các góc staging khác — còn mở

Thử chỉ ẩn `WaterBody_C5_Boss/Surface_Static_Middle` không làm mảng xanh biến mất: **loại giả thuyết mặt nước**, không sửa Water. Query triangle theo pose đã lưu tìm `Gate_C5_Back/Barrier_P5_Back` (material M_BO_P4_ring_turtle, tia sample0 khoảng18.139m), `LightDome_KimQuy/PhaseSupport_KimQuy_PositionOnly` (sample3 khoảng16.129m) và wind veil ở sample6/7. Xem `GreenMeshIntersections.json`, metadata runtime `surfaceStates` và ảnh. Query Editor gồm cả mesh inactive; không suy rendered LOD/visibility chỉ từ giao cắt triangle.

Góc dưới sàn làm thấy các mặt staging/cổng này. Không tắt cả cổng/trợ lực để làm sạch một pose camera chưa hợp lệ. Sweep còn ghi nhận `Gameplay/P5/Shrine_C5_Boss/Marker` — **checkpoint thật**, khác ending position-only marker đã sửa — và body boss cắt khung ở cự ly gần. Chỉ có bounds/ảnh cho trường hợp bổ sung này, chưa có phép cô lập renderer đầy đủ để sửa; không tắt checkpoint hoặc boss hàng loạt. Camera tổng thể chưa đạt.

## 3. File đã sửa và cơ chế hoàn trả

Production chỉ sửa [C5CameraVisualPresentation.cs](../Assets/_Project/Scripts/Presentation/Chapter05/C5CameraVisualPresentation.cs): cache hai renderer cụ thể; `MemoryBlocksP5View`, `SetSurfaceHidden`, `RestoreAdditionalSurfaces`; flag tồn tại qua frame cho static renderer rồi hoàn trả. Không thêm serialized field/ref hoặc ghi scene. Cách xử lý body boss/An và guard sàn B09 giữ nguyên.

Không tạo mesh/material/VFX/model mới. Scene, prefab, rig, Animator/LOD/animation timing, mesh/material, hitbox, collider, NavMesh, gameplay/Save/API/C1–C4/An/URP/MCP giữ nguyên. Trong Play, Scene View/camera khác có thể thấy cùng trạng thái renderer tạm thời; không có camera/hệ camera mới.

Test mới: `Assets/_Project/Tests/C5/Editor/B09_1/` (6case/asmdef/meta) và `Assets/_Project/Tests/C5/PlayMode_B09_1/` (2case/asmdef/meta). Source tái hiện/build/đo/audit tại `SourceAssets/C5Art/Batch09_1/`; helper opt-in build/runtime đã gỡ khỏi Assets. [Danh sách/hash file](reports/C5_Art_2026-12-07_B09_1/DeliveryManifest.json).

## 4. Kiểm chứng thực tế

Windows x64 Development Mono, một scene C5, define QA riêng; product `SonDoong_C5_B09_1_Validation`/save riêng, không save cá nhân. Ryzen5600H/RTX3050Laptop/D3D12/qualityPC,1920×1080,VSync0/uncapped. Raw JSON/PNG/Player.log được giữ cho Before01 và cả ba lượt sau sửa.

**AUTO_INPUT, không MANUAL PASS.** Keyboard/Mouse ảo → InputSystem → InputReader/guard native. History/pose/entry/SetAngles là fixture. Focus/shield/melee/damage/phase transition đi qua hệ thống native; không HP/damage/AI/timing/invulnerability override. Orbit360 là24bước SetAngles cách15°,8ảnh mỗi lượt; không gọi đó là input chuột người thật. Bốn pose né là fixture + native D/Ctrl. Đặt actor vào KillZone có sẵn bằng fixture, sau đó death/reload/restore native; không Kill/damage/Save API để giả kết quả.

| Hạng mục | Kết quả |
|---|---|
| Before01 | Native pha1→2,0runtimeerror; ảnh và thử từng renderer đã lưu. |
| After01 | 1shield break/1transition/1death/1reload;13assertion PASS,0FAIL,0runtimeerror. |
| After02 | 1shield break/1transition/1death/1reload;13PASS,0FAIL,0runtimeerror. |
| After03 | 1shield break/1transition/1death/1reload;12PASS/**1FAIL**,0runtimeerror. Fail là **Native dodge at boss orbit2**, focus=true/sessionPlaying/HP100; chưa rõ nguyên nhân, không sửa gameplay. |
| Marker và bia retry | Ba ảnh cận boss không còn ending position-only cube; cả ba ảnh retry thấy An/đấu trường, memoryHidden=true/stagingHidden=true/floorHidden=false. |
| Boss/animation | Native hai pha/attack/hit/transition và rig B06 vẫn hoạt động, ảnh pha1 và pha2 có boss. **Không nghiệm thu rõ hình mọi góc** do cận boss/camera thấp còn lỗi. |
| Orbit360 và mặt sàn | Cả24ảnh sweep bình thường giữ floorHidden=false; mesh/collider/scene không đổi, không tạo lỗ sàn mới. Một số góc vẫn có staging/boss cắt khung: camera PARTIAL. |
| Né/retry | **11/12 dodge assertion PASS,1FAIL**.3death/3reload giữ pha2 và native HP reset; không cherry-pick run. |
| EditMode | **110/110 PASS**, gồm104case cũ +6case ranh giới P5/P4/LOS/lifecycle. |
| PlayMode | **6/6 PASS**, gồm4case cũ +2case mới; XML chính thức Unity lưu ngay sau test. |
| Bảo toàn cuối | Compile/Console0error; scene clean6root/2.644GO/**246collider**,0missing/broken ref; NavMesh128vertex192index/P3pathComplete và11Animator giữ nguyên. Xác nhận bằng final inspection/hash audit. |

[EditMode JSON/XML](reports/C5_Art_2026-12-07_B09_1/EditModeTests.json), [PlayMode XML](reports/C5_Art_2026-12-07_B09_1/PlayModeTests.xml), [Editor cuối](reports/C5_Art_2026-12-07_B09_1/FinalEditor.json), [file preservation](reports/C5_Art_2026-12-07_B09_1/FilePreservation.json).

Một fixture EditMode ban đầu giả định callback disable tự chạy trong preview scene; sửa fixture gọi lifecycle trực tiếp, PlayMode kiểm callback thật. Một job EditMode mất detail qua domain reload, đã chạy lại và lưu110/110. Response HTTP PlayMode bị treo dù Unity đã hoàn tất6/6; lấy XML TestResults chính thức, kết thúc duy nhất Python client QA, không dừng server/Editor hay đổi MCP. Các attempt giữ ở Builds và `AttemptRegister.json`.

Không chạy benchmark dài mới. Có raw frame-time60s mỗi lượt để chẩn đoán, không so FPS/speedup B08/B09 do visibility/camera/workload khác. Không chứng nhận hiệu năng shipping hoặc mọi góc camera từ bộ test này.

## 5. Kết luận và điểm dừng

**PASS phạm vi hẹp:** hai renderer được xác định đã sửa và phục hồi đúng trạng thái; compile/EditMode/PlayMode, bảo toàn collider/NavMesh/ref/scene/save. **PARTIAL:** camera P5 tổng thể, orbit/cận chiến. **BLOCKED:** sửa camera thấp/actor dưới sàn cần đụng hợp đồng grounding/collision hoặc hệ camera chung bị cấm; không tiếp tục phần đó. **FAIL/UNVERIFIED:** một dodge assertion tự động và nguyên nhân chính xác của nó chưa xác minh; không biến thành pass bằng chỉnh gameplay. Focus pha2 positive-stun người thật/fullroute/dependency C3/C4 không được nâng trạng thái trong batch camera này.

Bàn giao đúng phạm vi, không mở batch art mới. Giữ nguyên báo cáo B08/B09, mọi thay đổi chưa commit/save cũ/GUID; không commit/push/merge/reset/clean/stash, không đổi branch/HEAD. Settings/font tự serialize được trả đúng bytes baseline B09.1 sau kiểm delta, không dùng Git để ghi đè.
