# C5 art — Batch 01, 06/12/2026

## Cập nhật Batch 06 — hoàn tất kiểm tra 07/12/2026

Đã triển khai rig13bone/15clip boss bằng Blender MCP, tích hợp Unity MCP với4prefab, adapter presentation riêng C5,8enemy FX child và camera render visibility.14animation state chạy từ hai pha native; defeated chỉ replay presentation, chưa native thắng pha4.34/34EditMode,38/38assertion Play Mode; compile0error,0runtimeerror, collider/NavMesh/root/ref/GUID và source B01–05 giữ. Không giả Earth/Water/Vỏ Đá hoặc sửa gameplay. [Worklog đầy đủ, file, ảnh, performance có giới hạn và Batch07](C5_ART_B06_ANIMATION_VFX_WORKLOG_2026-12-07.md). Các phần bên dưới giữ làm lịch sử các batch trước.

> [Batch 04 — Lighting, Atmosphere & Visual Polish P1–P6](C5_ART_B04_LIGHTING_WORKLOG_2026-12-06.md) đã triển khai: palette mới, sương riêng C5, giảm đèn/shadow, ảnh runtime before/after và P1 On/Off;29/29EditMode,21/21After assertion Play Mode. Không đổi gameplay/camera/URP settings toàn dự án; vẫn chờ dependency C3/C4 thật.

> Tiếp nối 06/12: [Batch 02 — P4](C5_ART_B02_P4_WORKLOG_2026-12-06.md); [Batch 03 — modular P2/P3, staging P5/P6](C5_ART_B03_MODULAR_WORKLOG_2026-12-06.md). B03 đã triển khai cả bốn khu với11FBX/11prefab/1material/12mesh dẫn xuất,146prefab instance;15/15 EditMode và28/28 assertion Play Mode. Nội dung B01 bên dưới giữ làm bằng chứng của batch đầu, không phải trạng thái công việc còn lại hiện nay. C5 vẫn chờ module C3/C4 thật.

Project `D:/Unity/DA_Game3D`, branch `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1**, Blender **5.2.3 LTS**. Batch gồm Phase 0, kit cơ bản và art pass P1 lần đầu. P4 và shell P2/P3/P5/P6 còn ở các batch sau. Gameplay C5 vẫn **PARTIAL / BLOCKED_BY_C3_C4**.

## Phase 0 — audit và quyết định

Đã đọc AGENTS, PROJECT_MEMORY/STATUS, ART_BIBLE, GAME_DESIGN, SPEC_INDEX, đặc tả C5, catalog asset free; đối chiếu worklog blockout/P1/content/P3/P4/P5A/P5B/P6A, independent/stability và báo cáo readiness 06/12. Yêu cầu mới stylized semi-realistic/fantasy-mythic áp dụng riêng C5, giữ modular low-to-mid poly, URP Lit, texture 1K và LOD cho module lớn.

Đầu lượt C5 Edit Mode sạch, không Prefab Stage, Console0 Error/Warning; **6 root / 1.289 GameObject / 246 collider**, NavMesh P1/P3 có data. Branch đúng; giữ toàn bộ thay đổi Git có trước. Baseline SHA-256 **9.399 file**, scene nguyên bytes và inventory ở [evidence](reports/C5_Art_2026-12-06_B01).

| Root dưới World_Geometry | Vùng/hợp đồng cần bảo vệ | Batch này |
| --- | --- | --- |
| P1_CuaLinhMach | X±3/Z0–40, sànY0/trầnY5; gờ đông X3–5/Z30–33/Y2; camp/lore/quiz,5enemy; Vỏ Đá thiếu | Shell/visual child, giữ combat và góc bắn gờ |
| P2_CauTuLinh | Bể, bệ giữa/gờ ra; orchestration Earth/Water/seal/bell/Wind thiếu | Audit, chưa đặt art |
| P3_ChienLuy | Wave/cổng/checkpoint/content và NavMesh; thiếu Vỏ Đá thật | Audit, không thay template |
| P4_DanDongTe | Đàn/bốn vành/quiz/tia/MemoryPoint/Bia Câm/gate; cổ vật C3/C4 thiếu | Chuẩn bị kit, art pass batch sau |
| P5_LoiHacSuong | Arena/hồ/dốc/boss2pha, thiếu adapter pha3–4 | Không khóa layout/sửa actor |
| P6_LoiLenMatDat | E1–E4/timer/ending, thiếu proof Earth/Water | Không tạo cơ chế/proof giả |

Giữ sáu root World_Geometry/Gameplay/Lighting/Cameras/UI/ChapterContext, link giữa phòng, checkpoint, player/An, collider/trigger/NavMesh, ID/save/schema và API chung. Không chạy công cụ dựng lại scene.

## Folder, naming và nguồn

- Nguồn: `SourceAssets/C5Art/Batch01/C5_EnvironmentKit_B01.blend`, recipe Python/C# ngoài Assets, manifest và preview. Scene Blender ban đầu vẫn được giữ.
- FBX: `Assets/_Project/Art/Chapter05/Models/Kit_B01/SM_C5_*.fbx`.
- Texture/material: `Assets/_Project/Art/Chapter05/Textures/T_C5_*`, `Materials/M_C5_*`.
- Prefab: `Assets/_Project/Prefabs/Environment/Chapter05/Kit_B01/PF_C5_*.prefab`.
- Visual scene: `World_Geometry/P1_CuaLinhMach/VisualRoot_C5_P1_B01`; camp/lore/quiz có child `VisualRoot_C5_B01`. Kit không có collider/script/Light/state gameplay, layer Ignore Raycast.

**Tự làm bằng Blender MCP:** 20 module gốc: WallFlow_A/B, Boulder_A/B, KarstColumn, Stalactite, Stalagmite, FloorSlab, AltarPlinth, RitualPillar, StoneGate, LoreStele, QuizPedestal, RuneStone, SpiritCluster, LotusLamp, CampRing, ScreeCluster, RitualInlay, CaveLining. Mỗi module có FBX/prefab. Manifest tổng LOD0 **20.628 triangle** cho cả thư viện, không phải triangle/frame. Có mesh giảm cho11module; ngưỡng .12/.025 là khởi điểm chưa benchmark. CaveLining12triangle không cần mesh giảm.

**Đã tái sử dụng:** An, enemy/presentation, than checkpoint, bia/text reveal, reward/state và tương tác có sẵn; không sửa source/prefab chung.

**Pack đã khảo sát cho batch sau:** A10 Ultimate Modular Ruins và A11 Ultimate Stylized Nature; đọc license cục bộ CC0 1.0, có thể dùng đá/rubble/cột trung tính nếu hợp phong cách. Không nhập đền phương Tây rồi gọi là kiến trúc Việt. A09/A14/A24 trong catalog chỉ tham khảo, chưa tải/mua/thêm dependency trong batch này. Kit và texture hiện dùng tạo riêng, không phát sinh credit bên thứ ba mới; hoa sen/vòng đồng/rune là cách điệu hư cấu.

## Kit và art P1 lần đầu

**20 FBX +20 prefab /10 material URP Lit /3 texture1024²**. Palette đá lạnh/đá ẩm/calcite/basalt, đồng/patina/inlay teal/rune tối/ember; M_C5_P1_Floor là biến thể nền. Texture base, normal, metallic/smoothness tạo bằng Blender Python; alpha map cuối là smoothness. Chưa làm công trình hero2K P4.

P1 nhận vách flowstone, trần với nhũ biên, nền ẩm liên tục, cột hang mảnh/rubble sát biên và shell camp/bia/bệ quiz. Không trang trí placeholder Vỏ Đá. Chỉ tắt7renderer blockout: Spawn marker và marker/body camp/lore/quiz; object, collider, NavMeshObstacle, ref và chữ reveal giữ nguyên. **Không thêm đèn**, ambient.05 và đèn sen native giữ vai trò nguồn sáng chính. Chưa thêm sương dày/VFX che combat.

Ảnh **runtime**: [bật đèn](reports/C5_Art_2026-12-06_B01/P1_Runtime_LanternOn.png), [tắt đèn](reports/C5_Art_2026-12-06_B01/P1_Runtime_LanternOff.png). Ảnh ReviewLight là ảnh chẩn đoán với đèn tạm, không phải lighting sản xuất; một ảnh còn thể hiện relief sàn trung gian trước khi đổi sang nền liên tục. Ảnh runtime phản ánh art sau chỉnh nền. Đèn/camera review đã gỡ.

Kiểm ảnh phát hiện và sửa scale sai trục ở module quay90°; VisualBounds.json ghi phép kiểm bounds. Bỏ LODGroup wrapper trùng nhóm Unity tự nhập từ FBX. Recipe lưu để truy vết, không phải công cụ rerun an toàn trên scene đã author.

## Smoke và preservation

- Request compile/domain reload Unity: **0 lỗi C#**; helper Editor QA tạm đã gỡ khỏi Assets. Không sửa script gameplay/test hiện có.
- Unity Test Runner **2/2 EditMode** Chapter05P1ContentContractTests,0fail/skip; job `20bf65dc1c1c4673bf741bfe09efb407`. Kiểm lore/quiz, spawn/checkpoint/ref/reward, năm enemy và slot Vỏ Đá.
- **11/11 assertions Editor Play Mode**,0runtimeerror: native session/service/SaveAt vào slot Builds mới,5enemy, Vỏ Đá vẫn thiếu,7đích centreline NavMesh có path complete, raycast đúng collider bia, collider quiz/camp enabled, bật/tắt đèn native. [PlaySmoke](reports/C5_Art_2026-12-06_B01/PlaySmoke.json). Chỉ fixture vị trí player/camera và đường ghi QA; không cấp Earth/Water/cổ vật/tiến trình hoặc proof giả. Không phải full combat/playthrough.
- Snapshot Editor trước Play: original component/transform không đổi ngoài7renderer,246collider/0missing script, không component gameplay/collider/Light mới hoặc object mới ngoài P1. EditorIntegration.json là snapshot trước tinh chỉnh sàn cuối; số object/LOD trong đó không phải số cuối.
- Audit **3.151document YAML gốc** sau lưu/khôi phục:0removed, chỉ7renderer disabled+4transform thêm visual children, **0delta ngoài dự kiến**. [ScenePreservation](reports/C5_Art_2026-12-06_B01/ScenePreservation.json). Giữ field/ref/GUID/NavMesh/checkpoint/actor gốc.
- Font TMP/URP settings và camera/default-field/light-data serialization tự sinh được trả đúng baseline; nguồn bytes chỉ dùng khi SHA-256 khớp. [IncidentalRestoration](reports/C5_Art_2026-12-06_B01/IncidentalRestoration.json). Không reset/stash, lấy HEAD đè thay đổi người dùng, ghi save cá nhân/backup cũ hoặc commit/push/merge.
- Unity MCP mất transport tạm thời rồi kết nối lại. **Đã mở lại thành công scene cuối sau khôi phục serialization**: Edit Mode sạch,6root/1.543GameObject/246collider/0missing script, hai NavMesh data P1/P3 nguyên đường dẫn,0GUID scene không resolve/0shader không hỗ trợ. Visual có50LODGroup,0collider/Light mới; helper QA đã gỡ, không compiling. [FinalEditor](reports/C5_Art_2026-12-06_B01/FinalEditor.json), [31file scene/prefab/material kiểm GUID](reports/C5_Art_2026-12-06_B01/FinalAssetAudit.json). Console cuối0Error/1Warning transport; warning LOD trung gian đã sửa, không clear log. Chưa Windows build/chơi tay toàn tuyến/benchmark median/P95/duyệt art cuối.

## Batch sau / rủi ro

1. Giữ baseline và VisualRoot khi tiếp tục; không SaveAll kéo serialization ngoài phạm vi vào scene. Scene cuối đã mở lại và kiểm ref sau khi MCP kết nối lại.
2. P4: đàn/cổng/cột/đồng-patina và hero motif riêng; giữ activation bốn vành/tia/MemoryPoint/Bia Câm. Không giả cổ vật C3/C4 hoặc lộ bí mật bằng emissive.
3. P2/P3/P5/P6: chỉ shell/staging sau khảo sát module thật, giữ arena/hồ/tuyến thoát. Boss art/UI/StoryCard/audio/VFX chưa làm trong batch này.
4. LOD/texture/overdraw cần đo build theo cấu hình rõ ràng; không tuyên bố FPS. P1 cần người dùng duyệt nhịp hình/độ tối combat và gờ ném; đây là art pass đầu, chưa là final art toàn chương.

## Batch 02 — Art Pass P4, 06/12/2026

Đã thực hiện lượt Đàn Đồng Tế bằng Blender MCP + Unity MCP; B01 giữ nguyên. Thêm13model/prefab,7material URP Lit,3texture2K,72instance và5đèn cục bộ P4; visual cổng/Memory Ring theo root active gốc. 12/12EditMode và39/39assertions Play Mode đạt; scene cuối mở lại sạch,246collider/0missing/ref/GUID lỗi. Nhánh đủ prerequisite chỉ là QA trong Builds, không nghiệm thu C3/C4 thật. [Worklog/file/ảnh/giới hạn và Batch03](C5_ART_B02_P4_WORKLOG_2026-12-06.md). Hàng đợi P4 của phần Batch01 phía trên là lịch sử trước lượt này; phần còn lại chuyển sang shell P2/P3 và staging P5/P6.


## Batch 05 — Camera An, Enemy & Boss Visuals, 06/12/2026

Đã tạo/tích hợp5model/5prefab/7material bằng Blender MCP + Unity MCP; boss shell tĩnh modular, khiên/12mote tối đa, Kim Quy/Chim Lạc theo native state;8enemy root material riêng C5, giữ An/rig/Animator shared. Camera thật An P1–P6 và before/after,9closure visual/veil/fill trong C5.29/29EditMode,26/26assertion Play Mode;scene cuối2.568GO/246collider/0missing/ref lỗi,NavMesh giữ. Còn hạn chế camera cổng P3/cận chiến/ngẩng boss, rig/animation và dependency C3/C4; không đánh dấu hoàn thiện toàn tuyến. [Chi tiết, ảnh, diagnostic Editor và Batch06](C5_ART_B05_CHARACTER_CAMERA_WORKLOG_2026-12-06.md).
