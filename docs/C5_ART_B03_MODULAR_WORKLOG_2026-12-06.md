# C5 Art Batch 03 — Modular P2/P3, staging P5/P6 — 06/12/2026

Đã trực tiếp tạo bằng **Blender MCP** và tích hợp bằng **Unity MCP**, trên `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1 / URP17.4**. Phạm vi modular shell/staging đã triển khai ở cả P2, P3, P5 và P6. Chưa nghiệm thu art cuối hoặc tuyến gameplay đầy đủ; C5 vẫn **PARTIAL / BLOCKED_BY_C3_C4**.

## Audit và bảo toàn

Đã đọc AGENTS, PROJECT_MEMORY, PROJECT_STATUS mới nhất, Art Bible, đặc tả C5 qua SPEC_INDEX, worklog B01–02 và [checklist C3/C4](reports/C5_C3_C4_Integration_Checklist_2026-12-06.csv). Ghi baseline scene/Prefab Stage/Play/dirty/Console trước khi sửa; không chạy công cụ dựng lại scene. Blender giữ Scene ban đầu và tạo scene riêng `C5_ModularEnvironment_B03`. Unity MCP dùng transport HTTP MCP cục bộ hiện có, pin instance `DA_Game3D@20c142292867bca2`, không thay package/Editor.

Baseline **10.548 file**; backup scene và file rủi ro dưới `Builds/C5_Art_2026-12-06_B03/Before`. Không commit/push/merge/reset/clean/stash/đổi nhánh; giữ mọi thay đổi có sẵn của người dùng và B01/B02. Font TMP tự sinh khi Play được trả đúng byte baseline đầu batch, gồm cả thay đổi chưa commit trước đó; không lấy bản từ Git.

## Kết quả từng khu

| Khu | Prefab instance mới | Mesh surface dẫn xuất | Đèn mới không shadow | Nội dung |
| --- | ---: | ---: | ---: | --- |
| P2 | 30 | 4 | 4 | Vách karst, nhũ trần, mặt mố/trụ cầu, lòng bể, bệ đá, bè gỗ visual, chuông đồng, bia, đèn sen |
| P3 | 43 | 2 | 4 | Tường chiến lũy, mặt cổng, trụ/frieze, nhũ trần, nền/bệ thrower và cánh chắn theo barrier gốc |
| P5 | 42 | 2 | 4 | Vách vòng, nền giữ ramp/lỗ bể, trụ/cổng, bốn huy hiệu pha và bốn anchor VFX trống |
| P6 | 31 | 4 | 5 | Vách nứt corridor/shaft, đá treo tĩnh ở mép cao, nền/ledge và ánh sáng dẫn hướng |
| **Tổng** | **146** | **12** | **17** | **612 GameObject mới**, gồm root, prefab con, LOD mesh, đèn và anchor |

Visual dưới `World_Geometry/<room>/VisualRoot_C5_P*_B03`; bè/chuông/cánh chắn nhận child riêng. Cánh chắn là child của chính `Barrier_Environment`/`Barrier_P5_*`, đóng/mở theo trạng thái gốc. Không gắn static batching vào bè hoặc child gameplay thay đổi trạng thái.

P2 chỉ bọc mố/trụ và bè sẵn có, giữ khoảng trống qua bể; chưa dựng nhịp đi bộ qua vùng cần Earth/Water. Chuông chỉ có model, chưa có tương tác/seal/Wind orchestration. P3 giữ nguyên spawn, vị trí Vỏ Đá, bệ thrower và sân hai wave. P5 giữ boss/hitbox/telegraph, tile/water/shrine/phase anchor gốc; huy hiệu ở vành ngoài chỉ là hoa văn, không cung cấp ability/proof. P6 giữ đường chạy, bậc E2/channel E3, điểm rơi đá, timer/proof; đá treo mới không chuyển động hoặc collider.

## Asset và file

Nguồn Blender: [`C5_ModularEnvironment_B03.blend`](../SourceAssets/C5Art/Batch03/C5_ModularEnvironment_B03.blend), [manifest](../SourceAssets/C5Art/Batch03/KitManifest.json), [preview](../SourceAssets/C5Art/Batch03/KitPreview.png). **11 FBX / 11 prefab** gốc:

- `BellYoke`, `RaftDeck`, `BridgePierSkin`.
- `WarWallPanel`, `WarGateLeaf`, `CrackedWall`, `HangingCluster`.
- `PhaseTurtle`, `PhaseSun`, `PhaseMountain`, `PhaseWave`.

Naming `SM_C5_B03_<name>.fbx` → `PF_C5_B03_<name>.prefab`. Tổng thư viện **16.804 triangle LOD0**; 7 model có LOD0/LOD1, 4 huy hiệu nhỏ không cần mesh giảm. Prefab không có collider/Light/gameplay script, layer Ignore Raycast. Giữ LODGroup importer, không thêm group trùng.

File mới:

- `Assets/_Project/Art/Chapter05/Environment_B03/Models/`: 11 FBX và meta Unity.
- `Assets/_Project/Prefabs/Environment/Chapter05/Environment_B03/`: 11 prefab và meta.
- `Assets/_Project/Art/Chapter05/Environment_B03/Materials/M_C5_B03_Wood.mat`: **1 material URP Lit mới**, không texture mới.
- `Assets/_Project/Art/Chapter05/Environment_B03/DerivedMeshes/`: **12 mesh visual** lấy hình học nền/bệ gốc, giữ ramp/lỗ bể/biên. 10 mesh hộp được chia tam giác tuyến tính để bắt vertex light, không đổi hình bề mặt.
- `SourceAssets/C5Art/Batch03/`: nguồn/recipe Blender, request authoring/QA/audit và preview. Helper QA chỉ còn bản nguồn ngoài Assets sau khi gỡ.
- `docs/reports/C5_Art_2026-12-06_B03/`: ảnh và bằng chứng kiểm thử/bảo toàn.

File hiện hữu sửa có chủ đích: **`Assets/_Project/Scenes/06_TrucLinhMach.unity`**, `docs/PROJECT_STATUS.md`, `docs/C5_ART_WORKLOG_2026-12-06.md`. Không sửa source B01/B02, C1–C4, SaveService/schema/API chung hoặc gameplay C5.

Tái dùng B01 WallFlow_A/B, KarstColumn, Stalactite, RitualPillar, LotusLamp, LoreStele, CaveLining; B02 Frieze và palette đá/đồng/patina/jade. Phần mới dùng14 shared material, chỉ Wood mới; không clone material theo instance.

12 renderer blockout **chỉ đổi enabled true → false**, có mesh child mới thay hình để tránh mặt đứng trùng nhau. MeshFilter/material reference/collider/transform gốc giữ nguyên. [Danh sách renderer](reports/C5_Art_2026-12-06_B03/VisualOverrides.json). Không tắt marker Earth/Water/Vỏ Đá, volume Water/Wind/hazard; hình khối placeholder còn thấy là dữ liệu gốc chờ module thật.

## Kiểm chứng

**15/15 Unity Test Runner EditMode, 0 fail/skip**: `Chapter05IndependentContractTests`, `Chapter05P5SceneContractTests`, `Chapter05P6ContractTests`. [Từng test](reports/C5_Art_2026-12-06_B03/EditModeTests.json).

**28/28 assertion Editor Play Mode, 0 fail/runtime error**:

- [P2/P3 13/13](reports/C5_Art_2026-12-06_B03/PlaySmoke_P23.json): session/services thật; giữ vị trí/collider bè; không tạo catalog Earth/Water/seal/Wind; wave1 spawn hai enemy native và đếm thiếu armor; giết hai enemy vẫn BlockedMissingEnemy, không clear/reward; barrier và visual cùng khóa/mở khi Restore. Chạy lại sau chỉnh ánh sáng/surface, ảnh cuối từ lần mới.
- [P5/P6 15/15](reports/C5_Art_2026-12-06_B03/PlaySmoke_P56.json): phase3/4 vẫn120HP, thiếu mechanic và từ chối damage/save bypass; P6 từ trigger thật chạy timer/E1 witness; từ chối Earth/Water/early Wind/ending sớm; reset90s và xóa proof tạm.

Smoke dùng teleport/native API và historical prerequisite/victory **chỉ trong slot GUID mới dưới Builds**, không chứng nhận C3/C4 hay chơi tay qua tuyến. Chưa kiểm wave2 với Vỏ Đá thật, boss phase3/4 thật hoặc full escape Earth/Water. Không cài mechanic/proof thay thế.

Sau từng khu có snapshot integration. Scene cuối đã mở lại Edit Mode sạch: **6 root / 2.403 GO / 246 collider / 0 missing script / 0 broken serialized reference / 0 null material / 0 shader không hỗ trợ**; 0 collider/script gameplay/object mới ngoài phạm vi. [EditorIntegration](reports/C5_Art_2026-12-06_B03/EditorIntegration.json). Compile xong, **0 Error, 2 Warning ở Editor C1 ngoài phạm vi**: CS0618 `Chapter01RevisionArt.cs:140` và CS0252 `Chapter01EnvironmentSetup.cs:745`; không sửa các file này. Helper QA đã gỡ. Có warning transport thoáng qua lúc reload đầu lượt; không xóa Console. [Console cuối](reports/C5_Art_2026-12-06_B03/Console.json).

NavMesh P1/P3 vẫn dùng hai data asset cũ, triangulation128vertex. `CalculatePath((-5,7,73),(5,7,83))` trong P3 trả **PathComplete**; không bake lại. AI sight/spawn/collider/trigger/checkpoint giữ nguyên.

Audit **3.497 document YAML gốc: 0 removed, 0 delta ngoài 12 renderer + 22 transform thêm child**. Camera drift, hai field mặc định rỗng và ba URP light-data tự sinh khi Unity lưu được trả baseline riêng từng document, giữ toàn bộ art mới. [ScenePreservation](reports/C5_Art_2026-12-06_B03/ScenePreservation.json), [IncidentalRestoration](reports/C5_Art_2026-12-06_B03/IncidentalRestoration.json). Asset/prefab/scene: **0 GUID unresolved / 0 duplicate mới**, [AssetAudit](reports/C5_Art_2026-12-06_B03/AssetAudit.json). [Hash file gốc và save cá nhân](reports/C5_Art_2026-12-06_B03/FilePreservation.json).

## Ảnh Unity runtime

Camera kiểm tra tạm trong **Editor Play Mode**, ánh sáng scene thật, không đèn chụp/sửa ảnh. Đây không phải camera người chơi; camera QA không lưu vào scene.

| Khu | Ảnh | Trạng thái |
| --- | --- | --- |
| P2 | [P2_Runtime.png](reports/C5_Art_2026-12-06_B03/P2_Runtime.png) | Staging, teleport tới bệ; không chứng nhận vượt cầu |
| P3 | [P3_Runtime_Wave1.png](reports/C5_Art_2026-12-06_B03/P3_Runtime_Wave1.png) | Hai enemy native, armor còn thiếu, barrier khóa |
| P5 | [P5_Runtime_Staging.png](reports/C5_Art_2026-12-06_B03/P5_Runtime_Staging.png) | Shell/marker gốc trước khi vào pha QA |
| P6 | [P6_Runtime_Corridor.png](reports/C5_Art_2026-12-06_B03/P6_Runtime_Corridor.png) | Escape QA đang chạy; vùng đỏ là warning E1 gốc |

`P6_Runtime_Shaft.png` chỉ là ảnh chẩn đoán: camera thấp bị visual Wind gốc che, không dùng review art. Chưa thay visual Wind gốc vì ngoài phạm vi module thật.

## Tối ưu, rủi ro và phần tiếp

138 LODGroup trong instance mới; ngưỡng .12/.025 khởi điểm, chưa duyệt popping ở camera gameplay. **260 MeshRenderer đủ điều kiện static batching** ở shell world; bè/barrier không gắn cờ này. Giữ pipeline/quality/ambient/material chung.

Chi phí cấu trúc Editor: **292 MeshRenderer** tính cả hai LOD,14 shared material,17 point light mới không shadow, **284.552 triangle tổng mọi mesh instance bao gồm cả LOD0 và LOD1**. Đây không phải triangles/frame, batch hoặc GPU time. **Chưa đo FPS/P95/draw call/Windows build**, không kết luận hiệu năng đạt mục tiêu. Cần đo overlap đèn/batch count trên tuyến thật.

Batch tiếp theo:

1. Owner gameplay nối module thật theo checklist: P2 Earth/Water/bell/seal/Wind, P3 Vỏ Đá/hai wave, P5 phase3/4, P6 proof Earth/Water. Art chỉ fit VisualRoot theo contract đã chốt.
2. Review camera người chơi với cơ chế thật: tương tác, telegraph, AI sight, mép cầu, LOD và ánh sáng combat. Shell hiện tại tháo/đổi riêng từng khu được.
3. Polish sau staging: giảm lặp vách, biến thể relief, VFX thật tại anchor, thay placeholder khi có nguồn thật. P4 giữ vai trò điểm nhấn; chưa khóa layout P2/P3/P5/P6.
4. Profile Windows trên tuyến/cấu hình cố định rồi chỉnh LOD/material slot/overlap đèn. Chưa build/publish trong batch này.
