# C5 Art Batch06 — Boss Animation, Combat VFX & Camera Polish

Ngày hoàn tất kiểm tra: **07/12/2026, Asia/Bangkok**. Lượt bắt đầu 06/12 nên source/evidence vẫn nằm trong `SourceAssets/C5Art/Batch06` và `docs/reports/C5_Art_2026-12-06_B06`. Unity **6000.4.8f1**, branch `2312757_NguyenNgocBaoThinh`, HEAD `8b1f4cf6`. Không đổi nhánh/Git history. Phạm vi là trình diễn riêng C5; chương vẫn **PARTIAL/BLOCKED_BY_C3_C4**.

## Kết quả triển khai

Đã dùng Blender MCP tạo rig từ shell B05 và Unity MCP import, làm prefab/controller, gắn child presentation và kiểm trong scene thật. Không chỉnh prefab/rig/Animator An dùng chung, gameplay boss, damage timing, hitbox, AI, Focus, camera controller, Save/Load hoặc URP settings toàn project.

| Hạng mục | Đã triển khai | Bằng chứng / giới hạn |
|---|---|---|
| Boss rig | Generic **13 xương**, root motion tắt, tối đa **2 weight/vertex** chuẩn hóa trên cả hai LOD | LOD0 **3.276 tri**, LOD1 **1.800 tri**; avatar hợp lệ, normals/UV/bones/weights đã kiểm |
| Animation | **15 clip/15 state**, keyed skeleton, không AnimationEvent | **14 state chạy từ gameplay thật**; Defeated chạy bằng replay presentation riêng, chưa nghiệm thu thắng pha4 |
| Kim Quy | Giữ dome/filaments B05 theo native shield; thêm xoay filament chậm và bụi vỡ khi Focus thật mở shield | Focus2s, cone/range/LOS native và shield off đã kiểm; không sửa Focus API/damage gate |
| Chim Lạc | Native Orb/Slam/Stun chọn animation/VFX; giữ WindColumn/sigil thật | Phase2 đã có Wind C2 thật nâng An và Focus stun1,5s trong fixture lịch sử |
| Sơn Tinh/Thủy Tinh | Giữ anchor/huy hiệu staging B03–05 | **Không tạo provider/ability/mechanic Earth/Water**, không giả pha3–4 |
| Enemy | 8 child adapter: 5 enemy P1 +3 template P3; dust theo health delta/Aim/Sweep/Slam | Hit P3 và hit/charge quái ném P1 chạy native; Hộ vệ wave2 runtime còn UNVERIFIED do thiếu Vỏ Đá |
| Camera | C5 per-camera renderer visibility; tắt renderer marker cổng sau P5 che near plane | Camera pose/lens và renderer flags sau render giữ nguyên; không đổi controller/collider/An rig |

Animation đã quan sát từ native: **Idle, Glide, OrbCharge, OrbRelease, CleaveWindup, CleaveStrike, Hit, Transition, AirRise, AirHover, SlamWindup, SlamDive, SlamLand, Stun**. Mỗi lần đổi state ghi native flow/action/air, Animator hash và root-motion flag trong [RuntimeEvidence](reports/C5_Art_2026-12-06_B06/RuntimeEvidence.json). Chuyển pha do native flow quyết định; animation không phát damage hay điều kiện thắng. Hình windup/strike là pose trình diễn; vùng đánh và timing vẫn do code cũ.

**Defeated** có clip1,5s và pooled clone visual-only dưới director ổn định, để vẫn có hình khi root boss native deactivate. Hook nghe committed live defeat; Restore/victory đã lưu không replay. Đã kiểm clip deform mesh và replay clone trong RAM, đồng thời HP/flow không thành victory. **Native full defeat sau pha4 UNVERIFIED**, không tính QA gọi presentation riêng là thắng trận thật.

## Asset và file

| Nhóm | Đường dẫn / số lượng |
|---|---|
| Nguồn Blender mới | `SourceAssets/C5Art/Batch06/C5_BossAnimation_B06.blend`, scene `C5_BossAnimation_B06`; scene B05 giữ trong file mới, file `.blend` B05 gốc không đổi |
| Export | `SourceAssets/C5Art/Batch06/Exports/SM_C5_B06_HacSuongRig.fbx`, `SM_C5_B06_SpiritMote.fbx` |
| Unity model | `Assets/_Project/Art/Chapter05/Animation_B06/Models/` — 2FBX + meta |
| Controller | `Assets/_Project/Art/Chapter05/Animation_B06/Animations/AC_C5_B06_HacSuong.controller` — 15state; clip là subasset FBX |
| Derived mesh | `Animation_B06/Models/SM_C5_B06_SpiritMote_Unit.asset` — 20tri, chuẩn hóa raw mesh để ParticleRenderer không dùng kích thước0,01 |
| Prefab | `Assets/_Project/Prefabs/Characters/Chapter05/B06/` — `PF_C5_B06_HacSuongRig`, `PF_C5_B06_SpiritBurst`, `PF_C5_B06_GoldDust`, `PF_C5_B06_WindBurst` |
| Presentation | `Assets/_Project/Scripts/Presentation/Chapter05/C5BossVisualPresentation.cs`, `C5EnemyCombatPresentation.cs`, `C5CameraVisualPresentation.cs` +meta |
| Regression mới | `Assets/_Project/Tests/C5/Editor/Chapter05BossVisualContractTests.cs` +meta — 5ca; kiểm mesh deform thật, không chỉ tên clip |
| Scene duy nhất sửa | `Assets/_Project/Scenes/06_TrucLinhMach.unity`; meta/GUID giữ nguyên |
| Tài liệu | Worklog này, mục mới `PROJECT_STATUS.md`, pointer trong `C5_ART_WORKLOG_2026-12-06.md`, báo cáo JSON/ảnh/Review.html mới |

**0 material/texture/Light/collider mới**; dùng lại URP Lit Shroud/AntiqueGold B05 và Basalt/Jade/Ember B04. Tất cả nguồn/model/prefab/material B01–05 giữ. Rig prefab gồm LODGroup duy nhất trên imported AnimatedVisual, thresholds0,12/0,025, Bone2, không thêm motor/collider/script combat.

Scene thêm **62GO**: P1:10, P3:6, P5:45, camera presentation root:1; P2/P4/P6 không author thêm. Có 2Animator mới (live và pooled defeated inactive), 10component presentation, 14ParticleSystem (6boss +8enemy). Hai prefab body/crown tĩnh B05 được giữ nhưng inactive; rig mới là child riêng. Director ở `Gameplay/P5/VisualRoot_BossPresentation_B06` giữ proxy và FX, không thay root boss.

Particle dùng mesh20tri, cap24/system, lifetime tối đa0,42s, tự phát tắt/manual burst; không collision/trigger/light/shadow. Tổng cap cấu hình336 không có nghĩa336 luôn sống. Burst thực tế5–18, size nhỏ và co về0. Không tạo fog phủ màn hình hoặc thay telegraph native.

## Camera và ảnh

[Review before/after và selector pose](reports/C5_Art_2026-12-06_B06/Review.html). Ảnh là **MainCamera_C5/Cinemachine thật** trong Editor Play Mode, RT1280×720, không overlay HUD. QA dùng Teleport/SetAngles public trong RAM, không author camera mới, không yêu cầu Editor giành OS focus.

- P3 sát cổng: adapter C5 ẩn12renderer thân/trang bị của An trong lần render khi eye–camera <1,6m; giữ rig/Animator/shared prefab và trả `forceRenderingOff` ngay sau camera render. Không tắt lantern Light, Focus hay tương tác. Cặp [Before](reports/C5_Art_2026-12-06_B06/P3_Close_Before.png) / [After](reports/C5_Art_2026-12-06_B06/P3_Close_After.png) cùng frame/pose/lens; enemy sát camera có thể vẫn xuất hiện ở mép hình.
- P5 cận boss: khi near-plane probe nằm trong capsule boss gốc, chỉ ẩn skin boss mới cho camera đó, đọc collider mà không sửa. Assertion đã kiểm; cặp ảnh gần như giống vì backface culling đã loại nhiều mặt, không tuyên bố cải thiện lớn từ cặp này.
- Retry P5: `Gameplay/P5/Gate_C5_Back/Marker` là box mesh không collider/script, cách near plane đủ gần để che kín màn hình ở góc retry. Tắt **duy nhất MeshRenderer** marker, giữ root/gate/barrier. [Before bị che](reports/C5_Art_2026-12-06_B06/P5_Retry_MarkerBlocked_Before.png) / [After](reports/C5_Art_2026-12-06_B06/P5_Retry_Runtime.png) ở hai lượt QA cùng điểm teleport.
- Boss action: [Cleave windup + telegraph native](reports/C5_Art_2026-12-06_B06/P5_CleaveWindup_Runtime.png), [Transition](reports/C5_Art_2026-12-06_B06/P5_Transition_Runtime.png), [AirHover](reports/C5_Art_2026-12-06_B06/P5_AirHover_Runtime.png), [Stun](reports/C5_Art_2026-12-06_B06/P5_Stun_Runtime.png), [Defeated presentation-only](reports/C5_Art_2026-12-06_B06/P5_Defeated_PresentationOnly.png). Không phải mọi state đều có ảnh riêng; metadata ghi14state đã chạy. Ở ảnh defeated, An che một phần thân boss gục.

Ngẩng nhìn boss quá sát vẫn có thể cắt đầu do FOV40/pitch clamp và tỉ lệ boss native. Chưa đổi framing hệ camera dùng chung. P5 còn seam nền/vách sáng và marker staging; không coi art camera đã final.

## Kiểm chứng và an toàn

- **Unity compile0 lỗi C#**. Console cuối có2warning Editor C1 có từ trước (`Chapter01RevisionArt.cs` CS0618, `Chapter01EnvironmentSetup.cs` CS0252), không sửa ngoài phạm vi. Không clear log để che lỗi.
- **34/34 EditMode**,0fail/skip: 5ca rig/animation mới +29contract hiện có P1/independent/P4/P5/P6. [Kết quả/job/chi tiết](reports/C5_Art_2026-12-06_B06/EditModeTests.json). Lượt đầu phát hiện LOD1 còn hơn2weight; đã clamp/re-normalize cả hai LOD trong Blender và export lại đúng asset/GUID trước khi đạt.
- **38/38 assertion Editor Play Mode**,0fail/runtimeerror. Native P3 wave1 vẫn `BlockedMissingEnemy`, không thưởng clear khi thiếu Vỏ Đá; damage Hắc Ảnh kích hit dust. P5 native encounter, cleave/orb, Focus2s mở khiên, native damage→Hit, transition3s→phase2 save, Wind nâng An, Focus1,5s→Stun, `PlayerVitals.Kill`→native scene reload/retry→savedphase2/120HP/resetFocus đã chạy. Victory Restore không phát lại defeated; không có Earth/Water ability. [PlaySmoke](reports/C5_Art_2026-12-06_B06/PlaySmoke.json).
- Focus test gọi **native receiver API**, kiểm cone/range/LOS thật; **chưa chơi tay RMB** khi Editor không focused. Fixture cấp lịch sử prerequisite đã hoàn thành và Wind C2 để test phần độc lập, chỉ trong slot mới `Builds/C5_Art_2026-12-06_B06/SaveSlots/`; không tạo provider C3/C4 hoặc sửa save cá nhân. Không tính đây là full playthrough.
- Helper `C5B06VisualSmoke.cs` chỉ cài tạm để QA, đã gỡ khỏi Assets sau kiểm; source giữ ngoài Assets. Các lượt fixture lỗi ban đầu (capture trước Awake, reference cũ sau native scene reload) được lưu trong Builds; đã sửa helper rebind trước lượt đạt. Không đổi kỳ vọng gameplay để vượt test.
- Scene mở lại sạch: **6root/2.630GO/246collider**,0missing script/0broken serialized ref/0shader lỗi, **0new gameplay script/collider/Light**; 10script mới chỉ presentation. 9Animator cũ giữ, 2GenericAnimator mới hợp lệ/rootmotion off. [EditorIntegration](reports/C5_Art_2026-12-06_B06/EditorIntegration.json), [PresentationAudit](reports/C5_Art_2026-12-06_B06/PresentationAudit.json), [FinalEditor](reports/C5_Art_2026-12-06_B06/FinalEditor.json).
- Hai NavMesh asset P1/P3 giữ, triangulation128vertex; P3 path `(-5,7,73)→(5,7,83)` PathComplete. Không bake NavMesh hoặc đổi collider/trigger/transform gameplay.
- Audit **4.093 YAML document gốc**:0removed,14delta được phép (3transform thêm child,8prefab thêm visual child,2visual B05 inactive,1marker renderer off), **0unexpected**. Mọi component/ref/transform/collider khác giữ baseline. [ScenePreservation](reports/C5_Art_2026-12-06_B06/ScenePreservation.json).
- So hash **10.952file baseline** bảo toàn code/source B01–05, settings, An/C1–C4, save cá nhân và `.meta` cũ; chỉ scene C5 và2tài liệu chỉ mục được sửa có chủ đích. [FilePreservation](reports/C5_Art_2026-12-06_B06/FilePreservation.json). Field mặc định/camera drift/URP LightData và TMP font tự sinh đã trả đúng bytes baseline lượt này, không dùng HEAD đè thay đổi người dùng. [IncidentalRestoration](reports/C5_Art_2026-12-06_B06/IncidentalRestoration.json). Shroud B05 bị URP bỏ một keyword `_EMISSION`; khôi phục dòng duy nhất cho **SHA-256 khớp chính xác baseline**, không đổi màu/texture/GUID. [MaterialRestoration](reports/C5_Art_2026-12-06_B06/MaterialRestoration.json).
- [AssetAudit](reports/C5_Art_2026-12-06_B06/AssetAudit.json):0GUID không resolve,0GUID mới trùng. Không commit/push/merge/reset/clean/stash; không sửa package/API/gameplay C5 hoặc module C3/C4.

## Hiệu năng và Batch07

[EditorPerformance](reports/C5_Art_2026-12-06_B06/EditorPerformance.json) lưu raw120frame/mode sau20warmup, cùng scene/camera/native AirHover, Ryzen5 5600H/RTX3050Laptop, GameView1194×672. Chế độ before chỉ swap visual B05 trong RAM; đây không phải build cũ nguyên vẹn.

| Editor diagnostic cuối | B05 static shell trong scene B06 | B06 rig/presentation |
|---|---:|---:|
| Median frame time | 4,709ms | 4,572ms |
| P95 frame time | 6,076ms | 8,356ms |
| Median BRG draw counter, không phải tổng draw call | 396 | 390 |
| Median triangle counter, gồm Editor/Scene/Game overhead | 304.276 | 309.124 |

Median giảm0,137ms nhưng P95 **tăng2,280ms** ở mẫu cuối; **chưa chứng minh chi phí rendering không tăng đáng kể**. Các lượt QA trước cho phân bố khác, nên không dùng một lượt để tuyên bố cải thiện. Không suy ra FPS, tổng draw call, GPU hoặc Windows benchmark; cần AB/BA nhiều lượt và build theo tuyến để tách noise/editor scheduling/nhịp VFX. Cap skin/particle/Light được giữ thấp, nhưng điều đó không thay kết quả đo thực tế.

Batch07 còn:

1. Chơi tay P3/P5, Focus RMB/né telegraph, sát góc/cổng/boss; duyệt animation silhouette và trọng lượng động tác. Không tự đổi camera chung nếu chưa có scope.
2. Tinh chỉnh pose chuyển động vai/áo/crown và defeated từ góc ít bị An che; cân nhắc ngưỡng LOD sau đo Windows. Đây là rig procedural modular, chưa phải animation nhân vật final.
3. Khi owner tích hợp Vỏ Đá/phase3–4/Earth/Water thật: kiểm Hộ vệ wave2 attackFX, native final defeated/victory và resume đủ pha; chỉ nối presentation theo API thật. Không đánh dấu các mục đó đã đạt.
4. Xử lý seam/marker staging/độ sáng cận chiến trong C5 sau review tay, không xâm phạm path/collider/AI/telegraph.
5. Windows x64 full-route benchmark với cấu hình/tuyến/counter rõ ràng, median/P95/GPU/overdraw/drawcall thật; chưa thực hiện trong Batch06.
