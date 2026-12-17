# C5 Art — Batch 02: Đàn Đồng Tế, 06/12/2026

Project `D:/Unity/DA_Game3D`, branch `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1**, Blender **5.2.3 LTS**. Scope: tạo/tích hợp art P4, giữ gameplay, transform/ID/ref, collider/trigger/NavMesh và toàn bộ Batch 01. C5 vẫn PARTIAL/BLOCKED_BY_C3_C4 về tuyến chơi thật.

## Kết quả

P4 có đàn đá khảm đồng với mặt trống hướng tâm và bốn hốc trưng bày rỗng, bốn vành có hình Sun/Mountain/Wave/Turtle, bục Đại Vấn Đáp, bia trơn, cổng nghi lễ, vòng Ký Ức, inlay nền và phù điêu ghép. Vách hang/cột/nhũ/đèn sen tận dụng kit Batch 01; nền đá có grid chia để ánh sáng cục bộ hiển thị đều. Palette đá cũ/đồng/patina với ngọc xanh ở biên và vàng ấm tại đàn/cổng. Có **5 Light mới**, không shadow; không thay ambient.05, fog, quality hoặc pipeline, không thêm VFX che tương tác.

**13 model FBX +13 prefab,7material URP Lit,3texture2048²**, 72 instance prefab được đặt trong P4. Tổng LOD0 thư viện mới **46.644triangle**, không phải triangle/frame hoặc benchmark scene. AltarHeart/CorbelGate/GateSeal có mesh giảm và một LODGroup mỗi prefab, tránh lỗi nhóm trùng Batch 01. Ngưỡng LOD .12/.025 là điểm khởi đầu kế thừa kit, chưa tối ưu/chốt bằng build.

| Model, tiền tố SM_C5_P4_ | Vai trò |
| --- | --- |
| AltarHeart | Đàn đá bát giác, thân đồng, mặt trời/vành khảm và bốn hốc di vật rỗng |
| RingSun | Mặt trời nhiều tia |
| RingMountain | Dãy đỉnh núi |
| RingWave | Ba hàng sóng |
| RingTurtle | Mai/lưng/chân/đầu rùa cách điệu |
| CorbelGate | Khung cổng giật cấp, viền đồng và phù điêu mặt trời |
| GateSeal | Tấm cổng khép, đi theo barrier gốc |
| BlankStele | Bia không chữ; không rune hoặc emissive mới |
| QuizLectern | Bục vấn đáp, mặt đỡ hai tấm bia/phiến |
| FloorMandala | Vòng khảm đồng/patina phẳng; không phải puzzle node |
| MemoryRing | Mesh vòng mới theo root reward gốc |
| Frieze | Hoa văn hình học ghép ở biên phòng |
| FloorPanel | Panel4×4m, chia lưới, không collider |

Model/texture được tạo bằng Blender MCP và Python trong Blender, không tải/mua asset mới. Các motif là **hư cấu cách điệu lấy cảm hứng Việt cổ**, không phải phục dựng khảo cổ. Không tạo cổ vật C3/C4 hoặc module Earth/Water/Vỏ Đá thay thế. Hình đại diện di vật blockout có điều kiện từ gameplay cũ được giữ nguyên, còn chờ nguồn thật; các mặt vành mới là signage P4.

## File và tổ chức

- Nguồn: `SourceAssets/C5Art/Batch02/C5_P4_Ritual_B02.blend`, `KitManifest.json`, Python dựng model/texture và preview. Scene Blender đang có ban đầu được giữ; không ghi đè .blend Batch 01.
- Model/texture/material: `Assets/_Project/Art/Chapter05/P4_B02/{Models,Textures,Materials}`.
- Prefab: `Assets/_Project/Prefabs/Environment/Chapter05/P4_B02/PF_C5_P4_*.prefab`.
- Scene đã sửa: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, GUID giữ `cb0f2673ea0309d448bbcce55663667b`.
- Root môi trường: `World_Geometry/P4_DanDongTe/VisualRoot_C5_P4_B02`; các object đàn/vành/quiz/bia/cổng/reward/lore có `VisualRoot_B02` riêng.
- Source recipe/check/QA ở `SourceAssets/C5Art/Batch02`; snapshot file và các save QA mới chỉ ở `Builds/C5_Art_2026-12-06_B02`.
- Tài liệu cập nhật: worklog này, phần Batch 02 trong `C5_ART_WORKLOG_2026-12-06.md` và `PROJECT_STATUS.md`. Không sửa PROJECT_MEMORY vì hướng/phạm vi art đã được ghi ở Batch 01, không có quyết định thiết kế mới.

B01 dùng lại 7 loại prefab: WallFlow_A/B, KarstColumn, Stalactite, CaveLining, LoreStele, LotusLamp. Không sửa model, prefab, material hoặc source cũ của Batch 01. [AssetAudit](reports/C5_Art_2026-12-06_B02/AssetAudit.json) ghi đường dẫn chính xác và độ phân giải.

## Giữ hợp đồng gameplay

Đầu batch: Edit Mode sạch, không Prefab Stage,6root/1.543GO/246collider/0missing, Console0Error/Warning. Đọc AGENTS, đặc tả C5, bộ nhớ/trạng thái, Art Bible, worklog P4 và Batch 01, kiến trúc và contract test liên quan.

Chỉ **13 renderer blockout** được tắt: các Marker trong P4, Altar_Platform, MemoryRing_Blockout và Barrier_P4_Boss. Component renderer vẫn tồn tại. Không sửa active state, mesh ref, material ref, transform hay collider của chúng; collider của bệ/cổng vẫn nguyên. Các child thêm qua13transform gốc; không sửa vị trí/rotation/scale/parent của gameplay.

GateSeal nằm dưới **Barrier_P4_Boss** mà Chapter05AltarState đang bật/tắt; khung cổng nằm dưới root art riêng, nên giữ lại khi giải. Mesh vòng Ký Ức nằm dưới **MemoryRing_Blockout** để xuất hiện theo reward gốc. Chữ bia/reveal/quiz/collider/radius.8m/focus3s/grace.25s giữ nguyên. Không thêm hint, prompt, điều kiện hoặc cờ. Bia mới không có rune/emissive; MemoryPoint marker blockout chỉ tắt renderer, không đổi tọa độ hay radius. Bốn tia native giữ ref/transform/material và điểm hội tụ cũ.

Không sửa C1–C4, source gameplay C5, SaveService, ID/schema, input/An/rig, BuildSettings, NavMesh data hoặc package. Không commit/push/merge/reset/clean/stash/đổi nhánh.

## Ảnh Unity

- [P4 runtime normal, chưa đủ di vật](reports/C5_Art_2026-12-06_B02/P4_Runtime_Normal.png).
- [P4 solved — chỉ QA historical prerequisite fixture](reports/C5_Art_2026-12-06_B02/P4_Runtime_Solved_QAFixture.png).
- [Góc vào Editor](reports/C5_Art_2026-12-06_B02/P4_Entrance_Editor.png), [cận đàn Editor](reports/C5_Art_2026-12-06_B02/P4_Altar_Close_Editor.png).

Các ảnh dùng lighting P4 sản xuất, không thêm đèn review hoặc chỉnh pixel. Camera chụp tạm đã gỡ. Ảnh solved cho thấy cả primitive di vật/P5 staging có sẵn; không coi đây là model cổ vật hoặc art P5 hoàn chỉnh. Hai góc ảnh khác nhau phục vụ composition/readability, không phải phép so sánh hiệu năng.

## Kiểm chứng

- **Compile:** đã request compile/domain reload cho QA và sau gỡ helper. Editor cuối không compiling, Console0Error; còn1Warning transport MCP. Có warning C1 Editor CS0618/CS0252 và lỗi đăng nhập Package Manager ở các thời điểm trước, không sửa hoặc clear Console để che log.
- **Unity Test Runner EditMode 12/12**,0fail/skip, filter Chapter05P4ContractTests, job `5961ab9d117642739d29a2a53e679288`. Kiểm mốc Journal, đúng bốn prerequisite, ref scene và không fixture production. [Kết quả ghi nhận trước restart](reports/C5_Art_2026-12-06_B02/EditMode.json).
- **Editor Play Mode smoke 39/39 assertions**,0failure/runtimeerror. [Report đầy đủ](reports/C5_Art_2026-12-06_B02/PlaySmoke.json). Native entry trigger bật service; thiếu di vật vẫn khóa; native altar/quiz UI (5+2 câu), cancel, Wave-first sai/reset, Sun→Mountain→Wave→Turtle đúng,4tia/cổng, MemoryPoint/raycast/focus/reveal, reward và Restore đều giữ contract. Mesh cổng/reward đi theo root active gốc.
- Phép thử gọi native interaction methods/UI button callbacks/raycast, **không phải chơi tay E/full playthrough**. Nhánh dương dùng lịch sử prerequisite QA giống probe P4 có sẵn, chỉ trong RAM và save mới dưới Builds; không triển khai hay cấp module thật C3/C4 cho production. Phép focus là API probe, không chứng nhận thao tác chuột giữ3s.
- **Editor cuối sau mở lại:** scene sạch,6root/**1.791GO**/246collider/0missing; NavMesh data P1/P3 nguyên đường dẫn;0GUID không resolve/0shader không hỗ trợ; P4 services inactive,0collider mới/5Light mới, ambient.05. [FinalEditor](reports/C5_Art_2026-12-06_B02/FinalEditor.json).
- **Preservation:** baseline10.425file. Audit3.301document scene gốc:0removed,26document thay đổi đúng13renderer+13transform thêm child;0delta ngoài dự kiến. [ScenePreservation](reports/C5_Art_2026-12-06_B02/ScenePreservation.json), [FilePreservation](reports/C5_Art_2026-12-06_B02/FilePreservation.json).
- Unity tự ghi lại6document serialization (camera/default field/URP LightData) và newline URPProjectSettings; đã xem diff, trả đúng phần baseline, giữ mọi nội dung khác. Có snapshot sau khi người dùng hoàn tất chỉnh scene và assert bytes chưa đổi trước ghi. [IncidentalRestoration](reports/C5_Art_2026-12-06_B02/IncidentalRestoration.json). Không khôi phục cả scene từ backup.
- Trong lúc làm, người dùng restart Editor/chỉnh scene rồi Connect lại. Server được chạy bằng đúng bản10.3.0 đã cache, không cài/update package. Sau reconnect dùng MCP HTTP trực tiếp ởlocalhost8080 để kiểm final do binding tool của phiên chat mất kết nối. Helper QA/kết nối tạm đã gỡ khỏi Assets; nguồn lưu ngoài Assets để truy vết.

## Giới hạn và Batch 03

Batch 02 hoàn tất art/integration P4 ở mức đã kiểm. Chưa duyệt art cuối bằng chơi tay, benchmark Windows/median/P95 hoặc full route C5; không tuyên bố FPS. Phần di vật C3/C4 và primitive biểu trưng cũ chưa thay bằng asset thật. Không tự bù dependency bằng gameplay hoặc cổ vật giả.

**Batch 03:** shell modular cho P2 Cầu Tứ Linh/P3 Chiến Lũy và staging biên arena P5/tuyến P6. Tái dùng kit đá/cột/cổng, thêm props và mood light phù hợp; giữ khoảng trống, gate, checkpoint, spawn và các vị trí Earth/Water/Vỏ Đá/phase3–4/proof. Không khóa final layout cơ chế hoặc tạo module thay thế; kiểm readability tia/đòn đánh/đường thoát, compile/ref/smoke theo từng cụm. Chờ phê duyệt/handoff module thật để nghiệm thu tuyến gameplay.

