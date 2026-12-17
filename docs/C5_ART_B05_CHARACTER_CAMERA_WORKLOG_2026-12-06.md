# C5 Art Batch 05 — Camera An, Enemy & Boss Visuals

Ngày 06/12/2026, `D:/Unity/DA_Game3D`, nhánh `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1 / URP17.4**. Đã trực tiếp tạo source/model qua **Blender MCP**, import/tích hợp/chạy kiểm chứng qua **Unity MCP**. Hoàn thành camera review sáu phòng, shell boss modular, biến thể material enemy C5 và VFX nhẹ. **Chưa hoàn thiện rig/animation boss hoặc nghiệm thu mỹ thuật/toàn tuyến**; những giới hạn camera còn lại được ghi bên dưới. C5 vẫn **PARTIAL / BLOCKED_BY_C3_C4**.

## Baseline và phạm vi

Đã đọc AGENTS, PROJECT_MEMORY/STATUS, Art Bible, đặc tả C5, hợp đồng camera/save liên quan và worklog B01–04. Đầu lượt: C5 Edit Mode sạch, không Prefab Stage,6root/2.511GO/246collider/0missing. Blender kết nối localhost9876; scene mặc định chưa lưu được giữ nguyên khi tạo scene/source B05 riêng. Baseline hash **10.828file**, backup67file rủi ro tại `Builds/C5_Art_2026-12-06_B05/Before`.

Không sửa gameplay, SaveService/SaveLoad/schema/API, C1–C4, prefab/model/rig An, checkpoint, collider/trigger/hitbox/NavMesh hoặc URP project settings. Không tạo Earth/Water/Vỏ Đá hay phase adapter/proof thay thế. Không thao tác Git lịch sử; HEAD giữ `8b1f4cf6`. Visual gắn child/VisualRoot; chỉ đổi material/renderer/light thuộc C5.

## Asset và tích hợp

**5FBX /5prefab mới,7material URP Lit mới,0texture mới.** Tái dùng texture/palette B01–04. Nguồn hình tự dựng, cách điệu fantasy lấy cảm hứng Việt Nam; không phải phục dựng khảo cổ.

| Model/prefab hậu tố `C5_B05_*` | LOD0 triangle | Sử dụng |
| --- | ---: | --- |
| SovereignBody |3.204|Thân áo sương, tay/móng, mặt nạ, mắt ngọc; shell tĩnh |
| LacCrown |72|Mào tách rời, motif chim mỏ dài cách điệu |
| ShieldFilaments |1.164|Ba đường sương xoắn mảnh, để thoáng tâm ngắm và sàn |
| KimQuySigil |660|Bốn phù hiệu ở vùng dome native |
| ChimLacSigil |688|Hai phù hiệu chân cột gió và một huy hiệu trên cao |

Tổng thư viện LOD0 **5.788triangle**; bốn model có LOD1, filament một mức. UV/normals được kiểm, không face diện tích0 ở source; normals outward và concave n-gon đã triangulate trước import. Body/crown kết hợp cao khoảng4,93m, collider boss gốc cao5m giữ nguyên. Không xuất armature/animation; boss trước và sau đều **0Animator**, các animation hook/controller hiện hữu không đổi.

- Source: [`SourceAssets/C5Art/Batch05/C5_SovereignVisual_B05.blend`](../SourceAssets/C5Art/Batch05/C5_SovereignVisual_B05.blend), [manifest](../SourceAssets/C5Art/Batch05/KitManifest.json), [recipe/giới hạn](../SourceAssets/C5Art/Batch05/README.txt).
- Models/material: `Assets/_Project/Art/Chapter05/Characters_B05/`.
- Prefab: `Assets/_Project/Prefabs/Characters/Chapter05/B05/PF_C5_B05_*.prefab`.
- Material mới: `M_C5_B05_Shroud`, `AntiqueGold`, `ShadowMelee`, `ShadowThrower`, `Guardian`, `DomeVeil`, `WindVeil`. Shroud/AntiqueGold có emission nền rất nhẹ để đọc thân/mặt khi boss bay, không thêm đèn hoặc sửa palette nguồn.
- Scene sửa: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, GUID giữ `cb0f2673ea0309d448bbcce55663667b`.
- Tài liệu hiện hữu cập nhật: `docs/PROJECT_STATUS.md`, `docs/C5_ART_WORKLOG_2026-12-06.md`; source/recipe/evidence mới trong Batch05 và thư mục report tương ứng.

**57GO mới**: P2:7, P3:4, P5:46; gồm **10prefab instance** và9closure mesh instance tái dùng mesh B03. Có9LODGroup mới,0collider/0gameplay script/0Light mới. Boss `VisualRoot_C5_Boss_B05` đi theo transform native. Khiên mới nằm dưới `FogShield_Visual/VisualRoot_Shield_B05`, nên tắt/bật theo mechanic cũ. Chỉ tắt renderer capsule và khiên blockout, giữ object/ref/hook. ParticleSystem native thưa:6hạt/s, lifetime1,2s, size0,035m, tối đa12, mesh particle, không shadow. Sơn Tinh/Thủy Tinh chỉ có hai anchor rỗng, không hình di vật/ability giả.

Kim Quy/Chim Lạc gắn dưới dome/cột gió thật, không thêm logic kích hoạt. DomeVeil alpha0,035; WindVeil alpha0,045 chỉ ở renderer cột gió boss/escape, không thay collider hoặc script WindColumn C2. Marker P2 chưa được nối cơ chế giữ nguyên.

## Camera và nhân vật theo phòng

| Khu | Quan sát bằng camera An và thay đổi an toàn | Còn lại |
| --- | --- | --- |
|P1|Giữ vai trò đèn native; material Hắc Ảnh riêng C5. Tắt riêng renderer marker Vỏ Đá thiếu, giữ root/slot. Khe trắng xa được xử lý ở shell P2|Chưa chơi tay toàn combat/Focus/phím bật đèn |
|P2|Camera thấy hai khe sáng trắng ngoài hang. Thêm6box visual outer wall/return/ceiling bằng mesh B03,0collider|Marker Wind/Earth/Water/đền vẫn staging, không coi là cơ chế đã hoạt động |
|P3|Thêm3return/ceiling closure, tăng hai fill có sẵn9→11; palette melee/thrower/guardian riêng C5. Tắt renderer marker Vỏ Đá thiếu ở giữa sân|Cổng sau đóng làm camera rút vào khoảng1,1m tại Z71,5; góc trong sân trở về khoảng4m. Không sửa cổng/camera để né giới hạn. Hai wave chưa nghiệm thu vì armor thiếu |
|P4|Review vành/tia/bia bằng camera An, không sửa art P4 trong batch. Secret không tự reveal|Di vật primitive cũ còn chờ nguồn/module thật |
|P5|Shell mặt nạ/áo/mào, khiên thoáng, phù hiệu dome/Wind và veil; giữ Focus/BossAim/HP/phase/telegraph|Shell chưa rig/animation. Camera sát boss dễ cắt đầu; góc từ nền nhìn pha bay bị giới hạn pitch native−35°. Đã kiểm góc An được cột gió thật nâng. Viền sáng mảnh giáp sàn/vách và gate blockout còn chờ polish |
|P6|Tăng fill corridor5,6→7,2 và giảm cột visual opaque qua material riêng scene; không đổi route/timer/hazard|Gờ thoát còn blockout wall/staging; Earth/Water proof thiếu |

An hiện dùng Humanoid Avatar `Art/AnArchaeologist/Models/An_Archaeologist_Male.fbx`, controller `Animations/AC_An.controller`, root motion=false. Hắc Ảnh/ném đã có skinned model Ghost; Hộ vệ có Body/Head/Jaw. **8enemy root** nhận material override chỉ trong scene C5:5P1 và3templateP3. Prefab nguồn, rig/bone/Animator không đổi. Guardian/thrower wave2 chỉ kiểm Editor/reference; không giả lập hoàn tất wave1 để tuyên bố đã chơi wave2. [Actor/mesh validation](reports/C5_Art_2026-12-06_B05/ActorAndMeshValidation.json).

## Ảnh runtime

[Review before/after P1–P6](reports/C5_Art_2026-12-06_B05/Review.html) · [camera findings](reports/C5_Art_2026-12-06_B05/CameraReviewFindings.json) · [pose/counter từng ảnh](reports/C5_Art_2026-12-06_B05/CameraShots_After.json).

Ảnh chính là **MainCamera_C5 + Cinemachine thật**, RenderTexture1280×720, không camera review thay thế. QA dùng `PlayerMotor.Teleport`/`PlayerCameraController.SetAngles` public trong RAM; không author/lưu camera. Ảnh MainCamera không bao gồm HUD Screen Space Overlay. Cặp boss bên dưới chụp đồng bộ cùng frame: bật lại đúng hai renderer blockout và tắt đúng hai VisualRoot mới để lấy Before, sau đó phục hồi; dome/ánh sáng/pose giữ nguyên. Các cặp phòng có thể khác nhịp AI/VFX giữa hai lượt, không phải phép đo pixel chính xác.

| Khu | Before | After |
| --- | --- | --- |
|P1 đèn bật|[Before](reports/C5_Art_2026-12-06_B05/P1_LanternOn_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P1_LanternOn_After.png)|
|P1 đèn tắt|[Before](reports/C5_Art_2026-12-06_B05/P1_LanternOff_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P1_LanternOff_After.png)|
|P2|[Before](reports/C5_Art_2026-12-06_B05/P2_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P2_After.png)|
|P3 sát cổng|[Before](reports/C5_Art_2026-12-06_B05/P3_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P3_After.png)|
|P4|[Before](reports/C5_Art_2026-12-06_B05/P4_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P4_After.png)|
|P5 shell cùng frame|[Before](reports/C5_Art_2026-12-06_B05/P5_BossShell_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P5_BossShell_After.png)|
|P6|[Before](reports/C5_Art_2026-12-06_B05/P6_Before.png)|[After](reports/C5_Art_2026-12-06_B05/P6_After.png)|

Bổ sung: [cleave pha1 native](reports/C5_Art_2026-12-06_B05/P5_CleaveTelegraph_After.png), [khiên mở](reports/C5_Art_2026-12-06_B05/P5_ShieldOpen_After.png), [camera An trên cột gió pha2](reports/C5_Art_2026-12-06_B05/P5_Phase2_After.png), [GameView có HUD pha2](reports/C5_Art_2026-12-06_B05/P5_GameView_Phase2_After.png), [gờ thoát](reports/C5_Art_2026-12-06_B05/P6_Exit_After.png). ScreenCapture GameView hoàn tất sau chuyển pha; không dùng ảnh queued đó làm bằng chứng timing cleave. Ảnh cleave đồng bộ và assertion native mới là bằng chứng báo đòn.

## Kiểm chứng

- **29/29 EditMode,0fail/skip**: P1Content, Independent, P4Contract, P5Scene, P6Contract; job `dd6b98f6945c4fbfa3e21d40423b7ffc`. [Kết quả](reports/C5_Art_2026-12-06_B05/EditModeTests.json).
- **26/26 assertion Play Mode,0runtimeerror** sau thay đổi cuối: service thật, đèn on/off, raycast bia P1, bè/thiếu key P2, wave1/gate P3 và không bypass armor, P4 normal/solved/secret, phase1 orb/cleave, `BreakShield` và child tắt theo, phase2 thật/An hover bằng WindColumn, native P6 timer/E1/thiếu proof/reset. [After](reports/C5_Art_2026-12-06_B05/PlaySmoke_After.json); baseline Before21/21 sau sửa fixture trigger.
- Historical prerequisite/victory và **ability Wind thật C2** chỉ trong slot GUID mới dưới Builds để vào nhánh QA. Không cấp Earth/Water, không tạo module thay thế hoặc ghi save cá nhân. P1 AI dừng tạm cho ảnh on/off; P3 entry AI chạy thật, EnemyBrain dừng tạm riêng ảnh reverse/material. Không phải chơi tay/full traversal/thắng boss thật.
- Lượt QA đầu từng đặt An qua trigger P6 và thiếu ability Wind trong fixture; đã sửa fixture, không sửa production. Helper ban đầu dùng `UnityStats.batches` không có trong API hiện tại, đã bỏ và compile lại trước kiểm chính. Các lần thử lưu dưới Builds, không tính PASS.
- Scene cuối mở lại sạch **6root/2.568GO/246collider/0missing script/0broken reference**,0shader không hỗ trợ,0collider/script gameplay/Light mới. NavMesh P1/P3 giữ nguyên data,128vertex; đường P3 PathComplete.9Animator hiện hữu giữ controller/avatar/root-motion. [Editor integration](reports/C5_Art_2026-12-06_B05/EditorIntegration.json), [final editor](reports/C5_Art_2026-12-06_B05/FinalEditor.json).
- Compile cuối **0C#error**; hai warning Editor C1 cũ CS0618/CS0252 ngoài phạm vi, không clear Console. Helper QA đã xóa qua Unity MCP; không còn trong Assets hoặc assembly.
- Audit **4.017document gốc**:0removed,24document thay đổi đúng material/renderer/light hoặc append child, **0unexpected**. Camera serialization/default field và ba URP light-data tự sinh được trả đúng baseline từng document; fonts/URP newline trả đúng bytes đầu lượt, giữ thay đổi chưa commit có trước. [Scene preservation](reports/C5_Art_2026-12-06_B05/ScenePreservation.json), [incidental restoration](reports/C5_Art_2026-12-06_B05/IncidentalRestoration.json), [file/save preservation](reports/C5_Art_2026-12-06_B05/FilePreservation.json), [GUID audit](reports/C5_Art_2026-12-06_B05/AssetAudit.json).

## Hiệu năng và Batch 06

Đã lấy **120frame duy nhất sau20frame warmup**, Editor Play Mode ở pha2/Wind, GameView1194×672, Ryzen5 5600H/RTX3050 Laptop, Editor không focus. `Time.unscaledDeltaTime`: **median5,34ms/P957,75ms**. ProfilerRecorder Render BRG Draw Calls Count median416, Triangles Count median318.220. **Đây là counter tổng Editor/Game+Scene view**, BRG không phải tổng draw call; có pacing/MCP overhead, không có GPU time đáng tin. Không suy thành FPS Windows/60FPS/toàn tuyến. [Raw profile và cấu hình](reports/C5_Art_2026-12-06_B05/EditorPerformance_After.json). Thêm57GO/10prefab/9closure, không thêm light hoặc shadow; tổng mesh instance mới gồm mọi LOD19.872triangle, không phải triangle/frame.

Batch06 còn:

1. Rig/animation boss và duyệt silhouette/LOD popping thực tế; shell hiện tại thay modular được, chưa coi là nhân vật hoàn thiện.
2. Owner camera/gameplay đánh giá cổng P3/cận chiến và pitch nhìn boss bay nếu cần sửa camera/collider. Batch05 chỉ ghi nhận, không vượt giới hạn. Review tay Focus/prompt/di chuyển/telegraph ở Low/Medium.
3. Khi có Vỏ Đá/module thật: kiểm wave2 Hộ vệ/ném, phase3–4 và proof Earth/Water; fit visual theo hợp đồng thật, không fake tiến trình.
4. Polish các marker/blockout còn lại, di vật P4, cổng/exit/P2 sau integration; P4 giữ trọng tâm mỹ thuật.
5. Profile Windows theo cấu hình/tuyến cố định và median/P95, GPU/overdraw/LOD/draw call thực tế trước tối ưu thêm. Chưa build/publish hoặc nghiệm thu art cuối.
