# C5 Art Batch 04 — Lighting, Atmosphere & Visual Polish P1–P6

Ngày 06/12/2026, project `D:/Unity/DA_Game3D`, nhánh `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1 / URP 17.4**. Đã triển khai qua Unity MCP và Blender MCP trên scene `Assets/_Project/Scenes/06_TrucLinhMach.unity`. C5 vẫn **PARTIAL / BLOCKED_BY_C3_C4** về gameplay; batch này hoàn thành phần lighting/palette/atmosphere và polish an toàn.

## Audit và phạm vi

Đã đối chiếu AGENTS, PROJECT_MEMORY/STATUS, Art Bible, đặc tả C5 và worklog B01–03. Đầu lượt: C5 Edit Mode sạch, không Prefab Stage, **6 root / 2.403 GO / 246 collider / 0 missing script**. Baseline hash **10.694 file** và backup 67 file rủi ro dưới `Builds/C5_Art_2026-12-06_B04/Before`.

Trước polish: 34 Light component, 32 đang bật, trong đó 31 đèn môi trường và một đèn An; ba đèn P5 có Hard shadow. Ambient Flat rất thấp, fog tắt; phần art dùng 16 material C5. Có overlap giữa đèn blockout `Weak_*` và đèn art; một số mặt/cổng tối trong khi vài vùng bị màu cyan/amber phủ mạnh. [Inventory before](reports/C5_Art_2026-12-06_B04/LightingBefore.json).

Không sửa gameplay, collider/trigger/NavMesh/checkpoint, camera đã author, Save/Load/schema/API, C1–C4 hoặc module Earth/Water/Vỏ Đá. Không sửa URP settings/pipeline/quality toàn dự án. Không commit/push/merge/reset/clean/stash/đổi nhánh. Dùng lại transport HTTP Unity MCP đang có, pin đúng instance; không thay package hoặc addon.

## Thay đổi từng phòng

| Phòng | Polish | Đèn môi trường đang bật trước → sau |
| --- | --- | ---: |
| P1 | Đá xanh xám, nền ẩm bớt đen tuyệt đối; bốn vân calcite mảnh, hai đèn chỉ đường ở xa công suất0,55/range4m. Giữ nguyên đèn An intensity2/range6m và Focus | 0 → 2 |
| P2 | Tách warm entry/bell và teal ở bể, giảm fill trùng; thêm sconce và vân sát biên. Bè, mố/trụ, khoảng trống cần cơ chế thật giữ nguyên | 5 → 3 |
| P3 | Hai key/fill trung tính hơn giúp nền và silhouette địch đọc rõ; bỏ ba fill trùng; sconce ở mặt cổng, không đặt thêm vật trong sân wave | 5 → 2 |
| P4 | Warm key tại đàn, teal cove hai bên, warm fill chiều sâu cổng/bia; giảm bão hòa palette. Bốn mặt glyph thụ động ở trước bệ để đọc Sun/Mountain/Wave/Turtle, gắn dưới root ring cũ | 6 → 5 |
| P5 | Hai cove đối diện warm/teal phối với ba đèn native; bỏ ba shadow realtime và fill thừa, giữ đèn cao cho pha bay; không đổi boss/tile/hitbox/telegraph | 8 → 5 |
| P6 | Giữ tương phản cool corridor/warm exit, bớt fill trùng; vân nứt ở cao và sconce gờ thoát. Giữ đường chạy, điểm rơi, timer, tường/kênh/proof | 7 → 4 |

Sương dùng **RenderSettings riêng scene C5**, ExponentialSquared density **0,0092**, màu `(0,018; 0,040; 0,045)`; không thêm fog-card/particle phủ màn hình, không thêm post-process hoặc shader mới. Ambient Flat màu `(0,070; 0,105; 0,115)`, ambientIntensity0,25. Các thay đổi này nằm trong scene, không nằm ở URP asset chung.

Palette URP Lit mới được tạo dẫn xuất từ vật liệu B01/B02, giữ texture nguồn và GUID cũ. Đá xanh xám, patina ngọc, đồng/vàng ấm; giảm độ bóng và normal scale để mặt nền bớt nhiễu. Chỉ remap renderer thuộc VisualRoot của C5. Native actor, chữ reveal, marker dependency và material telegraph không bị remap.

## Asset/file

- Blender source riêng: [`C5_LightingAccents_B04.blend`](../SourceAssets/C5Art/Batch04/C5_LightingAccents_B04.blend), [preview](../SourceAssets/C5Art/Batch04/AccentsPreview.png), [manifest](../SourceAssets/C5Art/Batch04/KitManifest.json). Scene/source B01–03 giữ nguyên.
- **2 model / 2 prefab mới:** `SM/PF_C5_B04_WallSconce`, `SM/PF_C5_B04_CalciteSeam`. Sconce LOD0=1.360 triangle, LOD1=652; seam=216 triangle, không cần mesh giảm. Blender kiểm mét/unit1 và0face diện tích bằng0.
- Models/material mới: `Assets/_Project/Art/Chapter05/Lighting_B04/`; prefab mới: `Assets/_Project/Prefabs/Environment/Chapter05/Lighting_B04/`.
- **10 material dẫn xuất:** Limestone, Calcite, WetStone, P1_Floor, Basalt, Bronze, Patina, Jade, Ember, SeamDim. Không thêm texture. B01/B02/B03 source material/prefab/model không sửa.
- **28 prefab instance mới:** P1:4, P2:4, P3:4, P4:8, P5:2, P6:6. Gồm24accent instance và4huy hiệu B03 tái dùng ở mặt bệ P4. Bốn huy hiệu nằm dưới `Ring_*/VisualRoot_GlyphFace_B04`, không đổi root/transform/collider/tương tác cũ; không phải di vật Earth/Water.
- **108 GO mới**, 40 MeshRenderer tính cả LOD, hai Light mới, **0 collider/gameplay script mới**. Sconce/seam world đủ điều kiện static batching; glyph theo root trạng thái không gắn static.
- File hiện hữu sửa có chủ đích: scene C5, `docs/PROJECT_STATUS.md`, `docs/C5_ART_WORKLOG_2026-12-06.md`. Nguồn/recipe/QA ngoài Assets: `SourceAssets/C5Art/Batch04/`; evidence: `docs/reports/C5_Art_2026-12-06_B04/`.

## Before/after runtime

Ảnh từ **Editor Play Mode**, cùng vị trí/cấu hình camera review tạm trước/sau, dùng đèn scene thật, không đèn chụp hoặc chỉnh ảnh. Camera review không thay camera gameplay hoặc được lưu vào scene. [Review so sánh tương tác](reports/C5_Art_2026-12-06_B04/Review.html).

| Khu | Before | After |
| --- | --- | --- |
| P1 bật đèn | [Before](reports/C5_Art_2026-12-06_B04/P1_LanternOn_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P1_LanternOn_After.png) |
| P1 tắt đèn | [Before](reports/C5_Art_2026-12-06_B04/P1_LanternOff_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P1_LanternOff_After.png) |
| P2 | [Before](reports/C5_Art_2026-12-06_B04/P2_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P2_After.png) |
| P3 wave1 | [Before](reports/C5_Art_2026-12-06_B04/P3_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P3_After.png) |
| P4 solved fixture | [Before](reports/C5_Art_2026-12-06_B04/P4_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P4_After.png) |
| P5 staging | [Before](reports/C5_Art_2026-12-06_B04/P5_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P5_After.png) |
| P6 escape QA | [Before](reports/C5_Art_2026-12-06_B04/P6_Before.png) | [After](reports/C5_Art_2026-12-06_B04/P6_After.png) |

Ảnh bổ sung: [P4 bốn vành sẵn sàng](reports/C5_Art_2026-12-06_B04/P4_RingsReady_After.png), [P4 close](reports/C5_Art_2026-12-06_B04/P4_Close_After.png), [P5 telegraph pha1 thật](reports/C5_Art_2026-12-06_B04/P5_Telegraph_After.png), [P6 gờ thoát](reports/C5_Art_2026-12-06_B04/P6_Exit_After.png). Placeholder nguyên thủy vẫn còn do chưa có nguồn/module thật; không tính chúng là asset hero đã hoàn thiện.

P1: cùng ROI ảnh trung tâm phía dưới (có nền/vách và nhân vật), luma ảnh bật đèn khoảng **4,95 lần** ảnh tắt ở lượt kiểm sau polish. Đây là trung bình RGB mã hóa hiển thị, không phải lux hoặc chứng nhận readability người chơi. Đèn dẫn xa không thay vai trò nguồn sáng gần của lồng đèn. Chỉ trong fixture chụp P1, EnemyBrain/ThrowerBrain được dừng tạm để loại biến động telegraph; không lưu thay đổi AI. P3 dùng AI native đang chạy.

Lượt chụp P1 đầu sau đổi material/fog có frame render đầu không hiện world tin cậy. Đã thêm warmup và chờ trước ảnh On/Off, chụp lại cặp kiểm. `Warmup_NotEvidence` không dùng so sánh. Các lượt đầu lưu ở Builds/Before_FirstCapture và After_FirstCapture.

## Kiểm chứng và bảo toàn

Sau từng phòng: compile không bận,6root/246collider,0missing script,0broken reference,0shader không hỗ trợ; snapshot `P*_EditorSmoke.json`. Sau chỉnh bổ sung P4 có `P4_FinalEditorSmoke.json`.

**29/29 EditMode, 0 fail/skip**, gồm P1Content, Independent, P4Contract, P5Scene và P6Contract. [Kết quả](reports/C5_Art_2026-12-06_B04/EditModeTests.json). **20/20 Before, 21/21 After assertions Play Mode**,0failure/runtimeerror: [Before](reports/C5_Art_2026-12-06_B04/PlaySmoke_Before.json), [After](reports/C5_Art_2026-12-06_B04/PlaySmoke_After.json).

Smoke kiểm session/service thật, bật/tắt visual lồng đèn native, raycast bia P1, bè/thiếu key Earth/Water P2, hai enemy native và gate P3, giết enemy không bypass Vỏ Đá thiếu; P4 vẫn khóa với snapshot normal và giữ chữ bí mật chưa reveal, fixture lịch sử chiếu được trạng thái vành; P5 không tự thắng và có ảnh telegraph từ phase1 native; P6 trigger/timer/E1 witness hoạt động, Earth/Water/early Wind bị từ chối, reset90s.

P4/P5/P6 dùng historical prerequisites/victory và teleport **chỉ trong slot GUID mới dưới Builds**; không chứng nhận C3/C4 thật/full traversal/chơi tay. Off của lồng đèn qua cờ transient và `RefreshVisuals` native, giữ ownership; chưa là thử phím L vật lý.

Scene cuối: **6 root / 2.511 GO / 246 collider / 0 missing script / 0 broken serialized reference**, không object mới ngoài phạm vi hoặc script gameplay/collider mới. NavMesh P1/P3 data cũ giữ nguyên, đường thử P3 vẫn PathComplete. [EditorIntegration](reports/C5_Art_2026-12-06_B04/EditorIntegration.json).

Audit3.933document gốc không mất document; chỉ cho phép material override B04, field Light, RenderSettings C5 và append visual child. Camera drift/default field rỗng/ba URP light-data tự sinh được trả đúng baseline từng document; không giữ thay đổi camera/gameplay do serialization. [ScenePreservation](reports/C5_Art_2026-12-06_B04/ScenePreservation.json), [IncidentalRestoration](reports/C5_Art_2026-12-06_B04/IncidentalRestoration.json). Dirty flag sau compile được kiểm bằng bản SaveAsCopy trùng toàn bộ bytes hiện tại trước khi lưu đúng C5; không bỏ thay đổi người dùng.

Asset GUID audit:0unresolved/0duplicate mới. [AssetAudit](reports/C5_Art_2026-12-06_B04/AssetAudit.json). Font TMP và newline URP tự sinh được trả đúng byte backup đầu batch, giữ cả thay đổi chưa commit có trước; [FilePreservation](reports/C5_Art_2026-12-06_B04/FilePreservation.json). Helper QA gỡ khỏi Assets; compile cuối0Error, còn hai warning Editor C1 ngoài phạm vi và một warning transport MCP sau reconnect; không sửa C1 để dọn log. Không clear Console. [Console cuối](reports/C5_Art_2026-12-06_B04/Console.json).

## Chi phí và việc Batch 05

**Đèn môi trường đang bật 31 → 21; tổng đèn bật kể cả An32 → 22; shadow môi trường3 → 0.** Tổng Light component34 → 36 vì giữ component cũ đã tắt và thêm hai guide P1. Material dùng trong visual C5 **16 → 11**. Đây là giảm chi phí cấu trúc, không phải số draw call/GPU time đã đo.

439 mẫu vị trí trên tuyến có tối đa1/2/2/4/4/2sphere ảnh hưởng đèn môi trường lần lượt P1–P6. Không tính đèn An, không mô phỏng occlusion/URP selection/renderer bounds; không suy từ đây rằng mọi object luôn đạt giới hạn đèn. Không đổi per-object light limit. [LightingAfter](reports/C5_Art_2026-12-06_B04/LightingAfter.json).

Chưa benchmark Windows, median/P95 toàn tuyến, GPU time hoặc draw call thực tế; chưa kết luận đạt60FPS. Batch05 nên:

1. Review ánh sáng từ camera người chơi trên tuyến thật, đặc biệt P1 off/on, AI flank P3, đọc glyph/bia P4, telegraph trên ramp P5 và hazard P6.
2. Chốt hero visual/di vật/boss khi có nguồn thật; thay placeholder qua VisualRoot, không tạo Earth/Water/Vỏ Đá hoặc sửa mechanic để hợp art.
3. Duyệt LOD popping, ánh sáng khi Focus, số material slot và overlap đèn; profile Windows trên cấu hình/tuyến cố định trước tối ưu thêm.
4. Sau khi owner gameplay nối dependency C3/C4, fit art/VFX theo contract thật và chạy lại smoke/full-route; chưa khóa layout P2/P3/P5/P6 trong batch này.
