# C5 Batch 12 — P2 & P4 Visual Redesign, 08/12/2026

**PARTIAL — đã triển khai thiết kế lại nhìn thấy trong Game View và Windows; chưa nghiệm thu chất lượng mỹ thuật cuối.** P2 có cụm trụ–vòm đá, bốn tượng khác silhouette và nhiều lớp vách vực; P4 có đàn trống, bốn bệ nhiều tầng, kiến trúc bao quanh và cổng mặt trời. Ảnh cho thấy thay đổi hình khối thực, nhưng P2 vẫn có staging cơ chế thô, P4 còn bề mặt lặp và bố cục ngoại vi chưa đạt mức hoàn thiện. Không coi số model hoặc test đạt là visual PASS.

Project `D:\Unity\DA_Game3D`, branch `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1**. Scene duy nhất sửa: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, GUID `cb0f2673ea0309d448bbcce55663667b`. Phạm vi P2/P4; không sửa gameplay hoặc các phòng khác.

**Bằng chứng chính:** [15 cặp ảnh và trạng thái thưởng](reports/C5_Art_2026-12-08_B12/Review.html), [metadata camera](reports/C5_Art_2026-12-08_B12/VisualComparison.json), [Windows](reports/C5_Art_2026-12-08_B12/WindowsValidation.json), [verification](reports/C5_Art_2026-12-08_B12/VerificationSummary.json), [file thay đổi](reports/C5_Art_2026-12-08_B12/ChangedFiles.json).

## 1. Audit và thay đổi thực tế

Đã đọc AGENTS.md, Project Memory/Status, Art Bible, đặc tả C5 và worklog/ảnh B10–B11. Các batch trước là baseline chưa hoàn thiện. Dùng Blender MCP tạo mesh, lưu nguồn/export FBX; Unity MCP import, tạo prefab/material, bố trí child visual và kiểm chứng runtime. Không thay cấu hình MCP/URP. `blender_bridge` status/scene đọc được; object_info gặp lệch keyword API của addon, nên dùng lệnh đọc trực tiếp Blender MCP, không cập nhật addon.

| Khu vực | Vấn đề trước | Thay đổi đã ghi vào scene | Đánh giá từ ảnh thực |
|---|---|---|---|
| P2 | Vách phẳng, relief/cột lặp, bệ giống blockout, thiếu chiều sâu | GrandBridgeArcade; ốp bệ chuông; khối đá chống gờ ra; bốn tượng Sun/Mountain/Wave/Turtle; vách vực lùi và mái hang phân lớp | Khác rõ silhouette, có lớp tiền–trung–hậu cảnh. Chưa thành một nhịp cầu hoàn thiện; module cơ chế và bề mặt nước vẫn thô |
| P4 | Các vòng/bệ thấp, công trình chưa có trọng tâm, token sau giải puzzle quá lớn | Đàn trống Đông Sơn cách điệu, bốn RingDais nhiều tầng, hai RitualArcade, SolarGable và khung bia | Tăng thể tích, gờ/chạm nổi và trọng tâm trung tâm. Ngoại vi và texture vẫn lặp, một phần kiến trúc cao nằm ngoài khung camera gốc |

### P2 — Cầu Tứ Linh

- Thêm `World_Geometry/P2_CauTuLinh/VisualRoot_C5_B12`. Trụ–vòm lớn đặt hai bên trục tương tác; không tạo một mặt cầu walkable mới hoặc thay đường tới bè/bệ/chuông/cột gió.
- Bốn tượng dùng hình mặt trời/chim, núi, sóng, rùa để phân biệt bằng khối thật. Đây là diễn giải fantasy theo ngôn ngữ C5, không khẳng định là hiện vật khảo cổ hoặc hoạt động Earth/Water.
- Tái sử dụng vách/vòm B11 để tạo chiều sâu. Thay cách bọc bệ cuối bằng khối đá xói mòn và nắp visual, giữ collider gốc. Instance `ExitPlatformAbutment` ban đầu được giữ nhưng Renderer của chính visual thử này đã tắt; không xóa asset hay root gameplay.
- Tắt chính xác các Renderer tường/relief/crown cũ bị thay, không tắt hàng loạt gameplay object. Đóng khe trắng ở gờ thoát bằng `NorthRavineClosure_AtFloorUnderside` và hai vách bên; đỉnh visual ở **Y=7**, sát mặt dưới sàn kế tiếp, không thêm collider hoặc che đường đi.
- Material mặt nước chỉ đổi presentation, không tạo mức nước hoặc provider giả. Hai đèn local không shadow, không chỉnh thiết lập pipeline.

Chi tiết các lượt chỉnh: [Changes_P2](reports/C5_Art_2026-12-08_B12/Changes_P2.json), [Refine02](reports/C5_Art_2026-12-08_B12/Refine02.json), [Refine03](reports/C5_Art_2026-12-08_B12/Refine03.json), [đóng khe cuối](reports/C5_Art_2026-12-08_B12/RefineFinalClosure.json).

### P4 — Đàn Đồng Tế

- Thêm `World_Geometry/P4_DanDongTe/VisualRoot_C5_B12`; hai arcade ở trục Z91,7/100,2, giảm chiều cao theo Game View, cột hai bên và vách lùi. Giữ tường gốc làm nền tối sau khi ảnh thử đầu bị hở sáng.
- `Gameplay/P4/RelicPlacementAltar/VisualRoot_B12_Altar`: đàn trống có chân, thân, gờ nhiều tầng, mặt đồng và hoa văn nổi. Bốn RingDais ở đúng vị trí bốn node; không đổi thứ tự **Sun → Mountain → Wave → Turtle**, controller, quiz hoặc điều kiện mở cổng.
- SolarGable thay khung/diềm tĩnh cũ. Cánh cổng native vẫn tồn tại và mở bằng state thật; không thêm một cổng tĩnh chắn cửa khi puzzle hoàn thành.
- Bốn token B11 dùng mesh mỏng nhưng fit theo chiều cao khiến rộng khoảng **5,5–7,6m** sau khi đặt cổ vật. Chỉ ẩn Renderer token cũ và thêm token nhỏ, kích thước lớn nhất khoảng **0,46m**, dưới chính `RelicSymbol_*_Blockout`; activation/ref cũ giữ nguyên. Windows trạng thái giải puzzle chứng minh token không còn lấn khu trung tâm.
- Khung bia là child của MemoryStele. Sửa riêng hướng hiển thị `MemoryStele/RevealedLetters`, RectTransform ID **155280006**: quay text từ mặt ngược sang phía tiếp cận. Không đổi position/scale/parent, nội dung, Focus target hoặc MonoBehaviour. Đây là ngoại lệ transform **leaf presentation** được whitelist rõ trong scene audit; mọi transform gameplay cũ vẫn nguyên.
- Mặt đàn mới cao **Y8,59** che chiếc Vành Ký Ức cũ vốn chỉ cao tới Y8,065. Ẩn đúng Renderer cũ và tái dùng prefab MemoryRing B02 làm child dưới **cùng object native `MemoryRing_Blockout`**. Đáy visual mới Y8,625, đỉnh Y8,67006. Không sửa reward, flag, save, thời điểm xuất hiện hoặc root. Lượt Windows After04 đi qua quiz/Memory thật trong slot QA đã nhận thưởng và chụp vành trên mặt đàn.

Bằng chứng: [Changes_P4](reports/C5_Art_2026-12-08_B12/Changes_P4.json), [sửa hướng chữ](reports/C5_Art_2026-12-08_B12/MemoryTextFacingFix.json), [clearance của vành](reports/C5_Art_2026-12-08_B12/ClaimedRingClearanceFix.json), [ảnh sau thưởng](reports/C5_Art_2026-12-08_B12/Windows/After04/P4_MemoryRingClaimed.png).

## 2. Asset, material và nguồn

**11 FBX + 11 prefab**, mỗi prefab một LODGroup/hai mức mesh, UV/normal có dữ liệu, không Collider/MonoBehaviour. Hai mức thông thường chuyển tại screen height **0,12/0,025**; SolarGable dùng **0,25/0,01**. Không tuyên bố đã nghiệm thu popping mọi khoảng cách chỉ từ cấu hình này.

| Model/prefab B12 | Triangle LOD0 / LOD1 |
|---|---:|
| BridgeArcade | 3620 / 1736 |
| BridgeAbutment | 1684 / 808 |
| GuardianSun | 738 / 354 |
| GuardianMountain | 556 / 266 |
| GuardianWave | 2100 / 1008 |
| GuardianTurtle | 1746 / 837 |
| RitualArcade | 5444 / 2612 |
| DongSonAltar | 8210 / 3940 |
| RingDais | 4876 / 2340 |
| MemoryFrame | 388 / 186 |
| SolarGable | 3024 / 1450 |

- Models/materials: `Assets/_Project/Art/Chapter05/Environment_B12/`.
- Prefabs: `Assets/_Project/Prefabs/Environment/Chapter05/Environment_B12/`.
- **5 material ngoài FBX**, URP Lit: Limestone, DarkStone, Calcite, WornBronze, StaticWater. Bốn opaque material bật instancing; nước tĩnh transparent giữ settings kế thừa. Không suy số draw call từ instancing hoặc số instance.
- Không sinh bitmap mới: dùng lại Mineral Base/Normal/Packed 1K B11 và Bronze Base 1K B10, giữ nguyên file/GUID. Điều chỉnh tint, smoothness/biến thể đá–đồng ở material mới. Chất lượng texture và rêu vẫn chưa đạt mọi góc cận.
- **39 linked prefab instance** gồm asset mới và prefab cũ tái sử dụng; có visual thử bị ẩn và child theo activation thưởng/cổ vật, không phải 39 object luôn render. Bốn đèn local mới đều `shadows=None`: P2 intensity6/range11,5 và3,5/9,5; P4 4,5/7,2 và2,5/4,4.
- Nguồn: `SourceAssets/C5Art/Batch12/C5_Ritual_Redesign_B12.blend`, `build_redesign.py`, `build_solar_gable.py`, `KitManifest.json` và các recipe chỉnh Unity. Metre, Blender Z-up → Unity Y-up. Nguồn/mesh cũ không bị ghi đè; không tải asset bên ngoài có vấn đề giấy phép.

[AssetQuality](reports/C5_Art_2026-12-08_B12/AssetQuality.json) chứa mesh, GUID, material, LOD, instance/light thực; [ChangedFiles](reports/C5_Art_2026-12-08_B12/ChangedFiles.json) chứa đường dẫn/hash đầy đủ. File `.cs` QA/author còn ở SourceAssets để truy vết, không nằm trong Assets và không chạy trong game production.

## 3. Ảnh và phương pháp so sánh

**15 cặp before/after** trong [Review.html](reports/C5_Art_2026-12-08_B12/Review.html):

1. Editor Game View: Overview/Approach/Detail, ba cặp mỗi phòng, before lịch sử chụp trước khi sửa và after `AfterClosed`.
2. Windows: cùng ba nhóm góc mỗi phòng, `Before01`/`After01`.
3. Windows P4: quiz, rings solved, Memory revealed, `Before02`/`After04`; thêm ảnh cuối vành sau nhận thưởng.

Các cặp giữ cùng pose/yaw/pitch danh nghĩa; camera native có damping, delta tối đa đo được **khoảng 1,48mm**, metadata công khai. Editor P2 Overview cũ sát cột vào làm camera zoom/occlude; ảnh vẫn giữ. Windows chọn pose tổng thể ở giữa lối vào cho **cả before và after**, không giả là cùng pose với Editor. Không dùng Scene View thay bằng chứng Game View, không hậu kỳ ảnh.

**Windows BEFORE là tái dựng presentation trong binary B12**, đọc **373 Renderer enabled/material** từ snapshot B11 và tắt riêng visual root B12; không phải build lịch sử độc lập. Collider/root/camera/gameplay không đổi. Before/after benchmark cùng binary; các lần build sau chỉ sửa harness hoặc hai chi tiết presentation P4 có bằng chứng. Editor before là ảnh lịch sử thật.

Giữ cả ảnh thử không đạt: P4 After01 hở sáng; P2 AfterFinal còn khe trắng ở gờ ra, đã đóng trong AfterClosed. Không chọn chúng làm ảnh cuối. Ảnh tĩnh unsolved không có chữ/vành thưởng; hai sửa cuối được kiểm bằng Windows trạng thái native riêng.

## 4. Kiểm thử thực sự đã chạy

| Hạng mục | Kết quả và giới hạn |
|---|---|
| Compile/build | 0 lỗi C# / bốn Windows Development build thành công; Console cuối 0 error, 96 warning. Không gọi trạng thái warning là sạch hoàn toàn |
| EditMode | **110/110**; [raw](reports/C5_Art_2026-12-08_B12/EditMode.json) |
| PlayMode đầu | **13/14**, fail `Chapter05BodyCollisionPlayTests.SuppressesOnlyBodyPairAndKeepsQueryColliders`: overlap query không thấy CC fixture. Giữ [raw thất bại](reports/C5_Art_2026-12-08_B12/PlayMode.json) |
| PlayMode kiểm lại | Đúng ca đó **1/1**, rồi toàn bộ **14/14**; không sửa gameplay/hotfix/test source/physics. Nguyên nhân query thoáng qua **UNVERIFIED**, không tuyên bố đã sửa. [isolated](reports/C5_Art_2026-12-08_B12/PlayMode_QueryRetry01.json), [full retry](reports/C5_Art_2026-12-08_B12/PlayMode_RetryFull.json) |
| Windows | **6 process** Before01/After01/Before02/After02/After03/After04, đều kết thúc, **0 runtime error**, collider/NavMesh khớp. Lượt cuối **17 PASS / 1 BLOCKED dependency** |
| Di chuyển | InputSystem tự động D, P2 đi3,675m/P4 đi3,733m, focus/grounded true; không phải chơi tay |
| E/quiz/rings | E qua InteractionScanner native; 5 quiz qua button.onClick thật; bốn node qua Interact API đúng thứ tự và chờ readiness thật. Không thay progression |
| Memory/Focus/thưởng | RMB tự động qua LanternController/FocusScanner, sau fixture pose/aim/history. Hai câu origin quiz qua API; reward/flag/save native trong slot QA; ảnh vành hiện đúng trên mặt đàn |
| Full route/P2 chuỗi cơ chế | **BLOCKED** dependency chính thức C3/C4. History/prerequisite fixture để kiểm presentation không chứng minh đã có module thật |
| Camera/LOD | Kiểm các pose Game View, Windows, chuyển động ngắn và framing tương tác. Chưa nghiệm thu mọi góc orbit/cận tường hoặc popping toàn tuyến; không sửa shared camera |

**Lỗi harness đã chứng minh:** Before01/After01 gọi bốn node cách nhau một frame trong khi `SequencePuzzle` còn inputDelay/CanAcceptInput=false, làm FAIL rings và kéo theo Memory. Chỉ sửa QA chờ CanAcceptInput/IsSolved, kiểm progress từng node; Before02/After02/After03/After04 đạt. Không đổi timing production. Raw FAIL vẫn giữ; xem [QAHarnessCorrection](reports/C5_Art_2026-12-08_B12/QAHarnessCorrection.json).

Phân loại input: **không MANUAL PASS**. E/RMB/movement dùng input tự động native; vị trí/history/aim là fixture; node/quiz là API/button-event. Không tuyên bố đã đi toàn tuyến hoặc đánh boss bằng tay. Bộ EditMode/PlayMode chạy sau phần art chính, trước hai sửa text/reward visual cuối; sau hai sửa cuối có targeted Windows native smoke và preservation/compile check, không ghi sai thứ tự thành full suite chạy sau mọi bước.

## 5. Windows performance và warning

Windows x64 Development Mono, 1920×1080, PC, D3D12; Ryzen 5 5600H, RTX 3050 Laptop; Editor vẫn mở. Mỗi pose warm0,8s + sample2,5s, uncapped/vSync0. **Render-only, timeScale0 chỉ trong cửa sổ đo**, sau đó trả1; không đo throughput gameplay/AI, không thay HP/damage/timing. Không chụp ảnh giữa cửa sổ sample.

| Pose | Median trước → sau (ms) | P95 trước → sau (ms) |
|---|---:|---:|
| P2 Overview | 5,475 → 5,983 | 6,435 → 7,201 |
| P2 Approach | 5,575 → 6,137 | 6,676 → 7,319 |
| P2 Detail | 4,962 → 5,366 | 5,669 → 6,084 |
| P4 Overview | 5,514 → 5,381 | 6,368 → 6,437 |
| P4 Approach | 6,525 → 6,144 | 7,544 → 7,109 |
| P4 Detail | 6,189 → 5,724 | 6,999 → 6,592 |

P2 median trong mẫu này tăng khoảng8–10%; P4 biến động−2,4 tới−7,5%. Chỉ một cặp ngắn/pose: chưa đủ kết luận thống kê nhanh/chậm hoặc nghiệm thu FPS shipping. P99/max/CPU/GPU có trong [WindowsValidation](reports/C5_Art_2026-12-08_B12/WindowsValidation.json); draw calls, GC/RAM dài hạn chưa đo. Không so trực tiếp B10/B11 khác phương pháp. Benchmark có trước sửa hướng chữ và child thưởng cuối; các pose benchmark không có vành đã nhận, các mesh/light/material khác giữ nguyên.

Bốn build lần lượt **495 / 489 / 626 / 489 warning**, đều 0 build error. [WarningClassification](reports/C5_Art_2026-12-08_B12/WarningClassification.json): build đầu7 MCP deprecated+2 camera deprecated+1 Core debug+25 Sentis pixel+460 ConvGeneric; build cuối1 advisory uncompiled editor/importer changes+2 camera deprecated+1 Core debug+25 Sentis pixel+460 ConvGeneric. Lượt text-facing có600 ConvGeneric+25 pixel+1 debug. Xác minh ConvGeneric thuộc package inference từ đường dẫn source đọc được; số variant warning không chứng minh game dùng ML.

Giữ advisory build và raw message, không suppress. BuildReport thành công và executable cuối kiểm được text/vành thật; không suy mọi importer Editor không liên quan đều được rebuild. Không sửa package hoặc camera chung để làm đẹp Console. Console cuối96 warning là snapshot riêng, không đồng nhất với tổng BuildReport.

## 6. Bảo toàn và dọn helper

- So **14.253 file đầu batch**, bao gồm thay đổi chưa commit trước đó; chỉ hai file cũ được phép đổi là scene C5 và PROJECT_STATUS. Kết quả/hash cuối: [FilePreservation](reports/C5_Art_2026-12-08_B12/FilePreservation.json). **16 file save LocalLow cũ** giữ hash; product/slot QA riêng, không dùng save cá nhân làm stress test.
- [ScenePreservation](reports/C5_Art_2026-12-08_B12/ScenePreservation.json): 4.745 serialized document cũ không bị xóa; 90 document đổi thuộc presentation/child. Ngoại lệ leaf text ID155280006 được ghi cụ thể. Không đổi collider/MonoBehaviour/ID/ref/transform gameplay cũ; không thêm collider.
- [OutsideRoomPreservation](reports/C5_Art_2026-12-08_B12/OutsideRoomPreservation.json): **2.605 object ngoài P2/P4** giữ local pose/active/layer/renderer/material/light. Camera serialization được so/khôi phục riêng đúng snapshot.
- [FinalEditor](reports/C5_Art_2026-12-08_B12/FinalEditor.json): **3.652 GameObject,6 root,246 collider,NavMesh128 vertex/192 index,P3 path complete,0 missing script/0 broken ref**, 11 Animator/controller/rootMotion giữ nguyên; idle Edit Mode, clean scene, không Prefab Stage/build/compile đang chạy.
- [NewAssetReferences](reports/C5_Art_2026-12-08_B12/NewAssetReferences.json):27 model/prefab/material mới resolve GUID,0 missing prefab instance. Asset/meta/GUID B01–B11, hotfix Diving, code gameplay/shared controller/An/Save/C1–C4 giữ hash.
- Gỡ qua AssetDatabase cả `Assets/_Project/Editor/C5ArtB12QA`, `Assets/_Project/Scripts/Presentation/Chapter05/Diagnostics_B12_QA` và folder audit tạm `Assets/_Project/Editor/C5B12ScopeAudit`. Giữ source/log ở SourceAssets và report; không còn component QA trong scene.
- Những side effect serialization font/EditorSettings/PlayerSettings/build/ProBuilder/camera/URP light metadata được trả **đúng byte snapshot đầu batch sau khi review diff**, không dùng Git HEAD để ghi đè thay đổi cũ. Không lưu scene lại sau bước restore/reload cuối. Có các JSON Restoration tương ứng để truy vết.
- Không commit/push/merge/reset/clean/stash hoặc đổi branch; HEAD giữ `8b1f4cf6d83efdafeaaa55890ee96807f2434f5c`.

## 7. Chưa nghiệm thu và bước tiếp theo

| Hạng mục | Trạng thái |
|---|---|
| Thay đổi silhouette/đàn nhiều tầng nhìn thấy | IMPLEMENTED, có ảnh Editor/Windows |
| Chất lượng mỹ thuật cuối P2/P4 | **PARTIAL**: staging phẳng, texture lặp, tông đá một số góc quá vàng; vực sâu còn thiếu cảm giác tự nhiên, ngoại vi P4 chưa cân xứng độ chi tiết trung tâm |
| Tương tác P4 trong điều kiện prerequisite fixture | VERIFIED có giới hạn phương pháp; không thay cho full-route |
| Full route/Earth/Water/Vỏ Đá | BLOCKED dependency chính thức; không tạo module giả |
| Mép bể/grounding P5, historical né lỗi | Ngoài scope; không sửa hoặc tuyên bố đã hết |
| Query PlayMode lỗi lần đầu | UNVERIFIED nguyên nhân; retry đạt, giữ raw fail |
| Manual camera/combat toàn tuyến, LOD mọi khoảng cách, perf gameplay dài hạn | UNVERIFIED trong B12 |

Đề xuất lần sau nếu được giao: duyệt trước hai góc hero P2/P4 với người đánh giá, tập trung silhouette cầu và đường chân trời vực; làm vật liệu/erosion ít lặp và ngoại vi nghi lễ, kiểm orbit/LOD động. Không tự mở rộng sang phòng khác hoặc tạo batch mới. Cần dependency C3/C4 chính thức trước nghiệm thu chuỗi cơ chế/toàn tuyến.
