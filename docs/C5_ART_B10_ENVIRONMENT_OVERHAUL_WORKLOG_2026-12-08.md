# C5 Art Batch 10 — Environment Overhaul, 08/12/2026

**BATCH 10: PARTIAL.** Đã triển khai môi trường P1–P6 và hoàn tất cleanup/kết nối/LOD/hồi quy kỹ thuật; chưa nghiệm thu chất lượng visual cuối. Triển khai bằng Blender MCP + Unity MCP. Chất lượng từng phòng được đánh giá bằng ảnh Game View và giới hạn cụ thể bên dưới, không dùng số asset/test để kết luận đẹp. Branch `2312757_NguyenNgocBaoThinh`; Unity6000.4.8f1; không commit/push/đổi nhánh.

## Vấn đề và kết quả nhìn thấy

Ưu tiên ban đầu: (1) blockout/rèm đá lặp và nền trống; (2) P4/P5 thiếu khối kiến trúc chủ đạo; (3) vật liệu thiếu chi tiết/biến thể và marker staging lộ rõ; (4) P1/P6 thiếu trần/độ sâu. [Review ảnh trước/sau](reports/C5_Art_2026-12-08_B10/Review.html), [ma trận chất lượng](reports/C5_Art_2026-12-08_B10/VisualQualityAudit.json).

| Phòng | Ban đầu | Triển khai | Quality gate / còn lại |
|---|---|---|---|
| P1 | Vách kiểu rèm lặp, trần/sàn phẳng; điểm cuối hành lang vẫn là hộp/marker. | Vách karst có silhouette lệch, cụm calcite, vòm và đá trần, phù điêu Văn Lang–Âu Lạc; vật liệu khoáng tự nhiên, normal/AO/smoothness 1K; giữ độ tối và vai trò lồng đèn. | IMPROVED / PARTIAL — Hành lang vẫn hẹp và tối; silhouette/cấu trúc lớn còn đều. Không thể coi là đại hang Sơn Đoòng hoàn chỉnh. |
| P2 | Lòng bể/khối bệ thô, hình trụ xanh staging dễ bị hiểu là tương tác thật; thiếu điểm nhìn. | Mặt kiến trúc vòm cho bệ hiện có, cột calcite cao, tầng vách sâu, phù điêu chim–mặt trời và bốn biểu tượng tĩnh tái dùng kit B03; chỉ ẩn renderer hình trụ HoverVolume_NoMechanic và marker thô. Không thêm mặt cầu đi được. | IMPROVED / PARTIAL — Vực nước còn đơn giản; cầu/bè/path giữ nguyên; Earth/Water chưa có. Biểu tượng chỉ trang trí, không chứng minh bốn mechanic. |
| P3 | Cổng/tường hộp, nền trống và marker vàng; khu chiến đấu thiếu lớp kiến trúc. | Viền thành, trụ đá, mi cửa/phù điêu, lintel gãy và đá vụn sát biên; tái dùng bia/quiz prop; thêm đúng một đèn không bóng để đọc nền/cổng. Khoảng chiến đấu và ô ném đá giữ trống. | IMPROVED / PARTIAL — ThrowerPlatform vẫn là khối đơn giản; cần tinh chỉnh silhouette ngoại vi và đánh giá wave2 khi có Vỏ Đá chính thức. |
| P4 | Bốn vành/bệ tương đối phẳng, cổng thiếu nhận diện và vật liệu đơn sắc. | Bốn băng chạm nổi 3D dưới ring gameplay; trụ/vòm bao quanh; mặt cổng có phù điêu chim–mặt trời và đồng cũ. Child cổng theo đúng parent mở cổng; không đụng bia ký ức trống/reveal. | IMPROVED / PARTIAL — Mảng đá lớn còn đều, cần art review người phụ trách; không nghiệm thu puzzle/ending bằng ảnh staging. Windows gallery snapshot solved còn chỉ báo hình trụ/beam màu nguyên thủy; trạng thái khác ảnh Editor unsolved, chưa đạt final runtime polish. |
| P5 | Rèm đá nhọn lặp thành mạng, tường phẳng thiếu tầng kiến trúc; cột/background yếu. | Vách và trụ biên, phù điêu phía trên tường cong, corbel treo cao, hai vòm lớn và ánh sáng nền không bóng. Giữ nguyên mesh annulus đã vá camera, pool và mọi vị trí telegraph/boss. | IMPROVED / PARTIAL — Cận cảnh pool/staging và camera toàn thể vẫn cần QA; không coi bản nâng môi trường là sửa camera mới. Boss cũ, không thay rig/animation. Ảnh native retry còn slab lore vàng và dome đỏ; góc orbit0 nhìn sát tường/An. Không bỏ các ảnh bất lợi hoặc suy camera PASS từ physics PASS. |
| P6 | Hành lang hộp, trần trống và staging xanh còn lộ. | Vách nứt, cụm đá gãy sát biên, vòm/lintel vỡ trên cao, vật liệu khoáng phân biệt với đá kiến trúc. Giữ nguyên đường chạy/ramp/timer/điểm rơi. | IMPROVED / PARTIAL — P6 là khu còn sơ sài nhất: nhịp vòm còn đều, chưa đủ cảm giác sụp đổ/độ sâu; marker Earth/Water còn hiện hữu và chưa có proof. Không giấu dependency bằng mechanic giả. |

## Asset và tích hợp

Nguồn Blender: `SourceAssets/C5Art/Batch10/C5_Environment_Overhaul_B10.blend`; snapshot phiên Blender trước lượt và recipe tái tạo lưu cùng thư mục. Chín model gốc: KarstCliff, FlowColumn, VaultSpan, RitualPier, CorbelPier, CarvedRing, LacRelief, FractureCluster, BrokenLintel; có bevel/UV/normal, LOD0+LOD1. Chi tiết chim Lạc, mặt trời, sóng và đồng là diễn giải fantasy Việt, không khẳng định phục dựng khảo cổ.

Asset mới tại `Assets/_Project/Art/Chapter05/Environment_B10/`; prefab tại `Assets/_Project/Prefabs/Environment/Chapter05/Environment_B10/`. 7 map1K gốc (hai bộ đá natural/carved Base–Normal–Packed và BronzeBase); 6 material URP Lit opaque, instancing enabled. Packed G=AO/A=smoothness; kim loại đồng/patina dùng base riêng. Không thêm shader/postprocess/URP settings/particle/transparency. 168 instance prefab B10, không tính là quality gate. [Danh sách chính xác mesh/LOD/material/texture/instance/light](reports/C5_Art_2026-12-08_B10/AssetQuality.json).

Mỗi phòng có `VisualRoot_C5_B10`; ring/gate/lore/quiz dùng child của root hiện có. Sửa renderer/material/UV mesh dẫn xuất trong scene C5, không đổi collider mesh: vertex/index mesh dẫn xuất bằng bản gốc. Camera annulus P5 được loại khỏi thay mesh. Tắt đúng renderer rèm WallFlow cũ/marker/debug đã khảo sát, giữ GameObject và toàn bộ component gameplay. Không xóa/ghi đè asset B01–09, không thêm sàn bắc qua cơ chế chưa có. Chỉ hai point light mới ở P3/P5, không shadow; P1 không tăng đèn.

Đã chỉnh qua GameView: giảm cliff từ3100 xuống1304tri LOD0; sửa hướng mặt FBX bằng cách xoay visual child (không gameplay transform); bù scale parent gate; nâng frieze/corbel P5 sau khi ảnh đầu bị tường che; tách natural mineral map khỏi mạng nứt masonry bị lặp. Các lượt ảnh/recipe cũ giữ làm lịch sử.

## Bằng chứng trước/sau

14 cặp ảnh1920×1080 `*Before02.png` ↔ `*AfterNatural.png`, cùng Teleport/SetAngles, native camera; lệch camera thực tối đa 0.0096m / 0.547°. Native AI/damping/ground settling còn chạy nên HP/pose không đồng nhất pixel. [Metadata](reports/C5_Art_2026-12-08_B10/BeforeAfterPoses.json). Thêm P1_LanternOff là presentation fixture, không gắn nhãn input tay. Ảnh gốc không chỉnh màu/cắt ghép. Runtime scene có history prerequisite/phase/victory fixtures để khảo sát khu bị dependency chặn; đây không phải chứng cứ fullroute/ending. Attempt đầu chờ services đã archive, không tính đạt.

## Compile và hồi quy thực chạy

- EditMode110/110, PlayMode14/14: UI/font, C5 state/save contracts, camera floor/entrance, boss skin/clip và Diving collision guard; [EditMode](reports/C5_Art_2026-12-08_B10/EditMode_Resume.json), [PlayMode](reports/C5_Art_2026-12-08_B10/PlayMode_Resume.json). Đã chạy lại sau resume và sau khi nối LOD cliff, helper đã gỡ trước lượt test cuối. Các test hợp đồng/physics này không phải kiểm thử chuyển LOD bằng mắt.
- Windows Development build: Succeeded, 0error, 495warning, 445.6s. QA define `C5_B10_QA` chỉ build này, product tách biệt `SonDoong_C5_B10Stress_Validation`; một scene C5,1920×1080. [Build log](reports/C5_Art_2026-12-08_B10/BuildJob.json). Warning không bị che bằng tuyên bố Console hoàn toàn sạch.
- 6process Windows: gallery6pose, native P5×3, P3/P1combat. InputSystem virtual keyboard/mouse qua input guards gốc; history/pose/aim/entry và camera sweep là fixture. Không HP/damage/timing/AI override, không chơi tay.
- P5 targeted Diving regression 3/3 đạt theo tiêu chí telemetry; 6native descents, 0below-floor frames, 0abnormal-downward frames trong các đoạn native; 0runtime errors. Có kiểm tra Focus→shield break→melee→phase2, orbit/dodge, native kill/retry/reload trong checks từngrun. Không dùng pose/death fixtures để tính floor pass.
- FAIL checks thực tế: P5_02: Native dodge at boss orbit 0; P5_02: Native dodge at boss orbit 1; P5_02: Native dodge at boss orbit 2; P5_02: Native dodge at boss orbit 3; P5_03: Native dodge at boss orbit 3. Camera/readability vẫn theo ảnh thực và giới hạn, không suy PASS từ chỉ số physics. [WindowsValidation](reports/C5_Art_2026-12-08_B10/WindowsValidation.json).

## Hiệu năng Windows — đo được và giới hạn

Máy: AMD Ryzen 5 5600H with Radeon Graphics ; NVIDIA GeForce RTX 3050 Laptop GPU; Direct3D 12 [level 12.2]; quality PC; 1920×1080. Gallery render-only:30frame warmup+2s/pose, uncapped/vSync0, TimeScale0 chỉ trong đoạn lấy mẫu, trả1 sau mỗi pose. Không tắt AI/đổi HP; sample tĩnh ngừng simulation, không phải combat hay benchmark shipping. CPU/GPU FrameTiming -1 khi unavailable; raw draws/batches/SetPass/GC/memory trong JSON.

| Phòng | Frames | Median ms | P95 ms | P99 ms | Median draws | Median triangles |
|---|---:|---:|---:|---:|---:|---:|
| P1 | 378 | 5.25 | 6.21 | 7.44 | N/A | 1018622.0 |
| P2 | 377 | 5.24 | 6.38 | 6.97 | N/A | 831638 |
| P3 | 406 | 4.82 | 6.21 | 7.68 | N/A | 597942.0 |
| P4 | 367 | 5.37 | 6.32 | 6.99 | N/A | 541832 |
| P5 | 331 | 5.91 | 7.54 | 8.53 | N/A | 143152 |
| P6 | 454 | 4.43 | 5.22 | 5.96 | N/A | 153070.0 |

Native combat capped60 để tránh quá tải máy; có tracing QA per-frame, không so với B07/DCF uncapped hoặc mẫu gallery tĩnh. Chưa có build trước B10 cùng điều kiện: **chưa xác minh mức tăng/giảm hiệu năng**; không kết luận60FPS. Mẫu2s ngắn chịu shader/warmup/background load, cần benchmark tuyến dài không tracing trước nghiệm thu.

## Bảo toàn / cleanup

Cuối: 246collider, 6root, 3292GO, NavMesh128v/192indices; P3pathComplete=True, missingScripts=0, brokenRef=0. 11Animator cấu hình giữ theo scene; không sửa model/rig An. Helper Editor/runtime B10 đã gỡ bằng AssetDatabase, nguồn QA lưu ngoài Assets. 246 collider gameplay giữ nguyên serialized docs, mọi gameplay MonoBehaviour/root transform/ref/ID cũ giữ; 0scene delta ngoài presentation.

Hash baseline đầu lượt: 13073file; file cũ thay đổi: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, `docs/PROJECT_STATUS.md`; ngoài allowlist=0. Bản vá HacSuongAirPhase/HacSuongBodyCollisionGuard/camera adapter, C1–C4, package/URP/physics settings/meta GUID và save cá nhân cũ không đổi. Font động, TestRunner settings, serialization metadata và camera pose Editor do test ghi lại được đối chiếu/restored đúng snapshot đầu lượt, không Git HEAD; [restoration](reports/C5_Art_2026-12-08_B10/IncidentalSceneRestoration.json), [file audit](reports/C5_Art_2026-12-08_B10/FilePreservation.json), [scene audit](reports/C5_Art_2026-12-08_B10/ScenePreservation.json).


## Hoàn tất từ trạng thái bị gián đoạn

- Unity MCP **10.3.0**, instance `DA_Game3D@20c142292867bca2`, HTTP `http://127.0.0.1:8080/mcp`; Editor trả lời bình thường. Listener PID27920 được quan sát tại resume. Không restart, không chỉnh MCP/config, không đóng Editor. [Connection record](reports/C5_Art_2026-12-08_B10/ResumeConnection.json).
- Lệnh bị ngắt **chưa lưu**: cliff khi resume chỉ có renderer cao1304tri, không có LODGroup/mesh thấp trong FBX. Không có bằng chứng hai mức LOD cùng render. `build_overhaul.py` đã ẩn LOD1 sau export đầu; `refine_cliff.py` giữ cờ ẩn khi export selected-only nên bỏ sót low. File .blend vẫn giữ mesh thấp560tri.
- Dùng Blender MCP đọc đúng nguồn và export **chỉ mesh thấp có sẵn** sang `SM_C5_B10_KarstCliff_LOD1.fbx`; không tạo lại model hay export đè FBX cao. Scene Blender hiện hành được giữ nguyên bằng cách append vào scene tạm rồi gỡ. Prefab cliff giữ GUID `26c8731d1db5df342b1a3595450b1b17`, thêm một child low + LODGroup root với ngưỡng0.12/0.025. Mesh/transform cao giữ nguyên; bounds cao/thấp đối chiếu trong [repair](reports/C5_Art_2026-12-08_B10/CliffLODRepair.json), [source recovery](reports/C5_Art_2026-12-08_B10/CliffLODSourceRecovery.json).
- Helper `Assets/_Project/Editor/C5ArtB10QA` và `Assets/_Project/Scripts/Presentation/Chapter05/Diagnostics_B10_QA` đã xóa qua AssetDatabase. Nguồn/bằng chứng giữ ngoài Assets; scene không có component B10 QA, fixture ngoài ý muốn hoặc missing script.
- **Giới hạn revision:** Windows build/sáu process và14cặpảnh được chụp trước khi nối LOD cliff cuối. High mesh/placement/material không đổi ở bước này, nhưng ảnh và benchmark đó không chứng minh LOD1/pop/render-cost của bản cuối. Không chạy lại benchmark dài. Bản cuối được kiểm cấu hình/ref/bounds/LOD0–LOD1 trong Editor và hồi quy EditMode/PlayMode; chuyển LOD trực quan/Windows sau sửa vẫn **UNVERIFIED**.

## Phân loại 5 assertion né — giữ nguyên dữ liệu FAIL

| Raw case | Bằng chứng tại cửa sổ nhấn | Kết luận |
|---|---|---|
| P5_02 orbit0–3 (4 FAIL) | `Application.isFocused=False`, input/actions inactive, không có raw dodge edge ở các cửa sổ nhấn; grounded/stamina vẫn đủ | **AUTOMATION_BLOCKED_FOCUS**. Guard input gốc chặn đúng; không phải bằng chứng DodgeController hỏng. Không đổi raw FAIL thành PASS. |
| P5_03 orbit3 (1 FAIL), frame2906/time53.0153 | raw edge thật, motor grounded=False nhưng CC grounded=True, rejected=`notGrounded`; stamina100, probe không trúng. An(-0.7982,6.8383,114.3641), tâm nằm trong radius4 của miệng bể; vertical≈−53.00. Grounded=True trong assertion là trạng thái muộn hơn cạnh nhấn. | **PRECONDITION_TIMEOUT_NOT_GROUNDED**: harness đợi3s rồi vẫn nhấn dù chưa sẵn sàng; `DodgeController.TryStartRoll` dòng110 chặn đúng điều kiện hiện có. Bất đồng motor/CC ở mép bể vẫn là ứng viên lỗi grounding, **UNVERIFIED**, không kết luận toàn bộ là chuyển động hợp lệ hoặc đã sửa gameplay. |

[DodgeAssertionAudit](reports/C5_Art_2026-12-08_B10/DodgeAssertionAudit.json) chứa frame witness/cửa sổ ready và đường dẫn guard. Chỉ sửa QA recipe `SourceAssets/C5Art/Batch10/C5B10StressValidation.cs` ngoài Assets: đòi focus/input/ground/stamina trước khi nhấn, timeout/mất focus ghi BLOCKED thay vì kỳ vọng né thành công. Không bypass guard, không sửa PlayerController. Recipe sửa chưa được compile/chạy lại Windows; không có PASS mới cho5case. [Source change](reports/C5_Art_2026-12-08_B10/QAHarnessSourceChange.json). Historical1/12 vẫn UNVERIFIED.

## Phân loại đủ 495 build warning

| Nhóm | Số lượng | Phạm vi / xử lý |
|---|---:|---|
| MCP Runtime compatibility CS0618 | 7 | UnityObjectIdCompat/UnityFindObjectsCompat; API Unity deprecated, không sửa package. |
| Shared PlayerCameraController CS0618 | 2 | FindObjectsByType/FindObjectsSortMode tại dòng55, controller giữ nguyên hash; không sửa ngoài scope. |
| Sentis compute shader | 485 | ConvGeneric/Hidden-Sentis kernels: tổ hợp variant không hỗ trợ, signedness/loop/divide warnings. Nguồn `com.unity.ai.inference/.../Sentis/ComputeShaders`; không phải bằng chứng C5 dùng ML. |
| URP Core DebugOccluder shader | 1 | Implicit vector truncation của package Core GPU debug; không đổi URP. |
| Tổng | **495** | Không có error hoặc warning URP Lit B10 trong danh sách build. Không suppression/xóa log. |

[Classification](reports/C5_Art_2026-12-08_B10/WarningClassification.json), [toàn bộ raw messages](reports/C5_Art_2026-12-08_B10/FirstBuildWarnings.json). Console cuối0error/0warning sau Editor reconnect không thay thế số warning của build lịch sử.

## Dependency, giới hạn và đề xuất Batch11

Earth/Water/Vỏ Đá chính thức, P3wave2, P5phase3–4, P6proof và fullroute/ending còn BLOCKED. Không tạo provider/ability/enemy thay thế; lịch sử fixture không phải nghiệm thu dependency. Historical dodge1/12 và camera tổng thể không được tuyên bố sửa trong batch môi trường.

Batch11 chỉ nên ưu tiên art review các cặp ảnh để chọn hero shot đạt yêu cầu; tiếp tục silhouette bất đối xứng/đá tự nhiên và tiết chế nhịp vòm P1/P6, fascia ThrowerPlatform P3, vực nước P2 và material chống lặp. Giữ thay đổi presentation, không mở rộng gameplay; cần benchmark Windows không QA tracing và người chơi thật kiểm tra các góc cận chiến sau khi có dependency. Không dùng test PASS để thay đánh giá thẩm mỹ.
