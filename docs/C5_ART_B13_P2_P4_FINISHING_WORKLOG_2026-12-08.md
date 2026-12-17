# C5 Batch 13 — P2/P4 Art Finishing & Material Quality

**08/12/2026 — PARTIAL.** Đã triển khai surface/staging bằng Blender MCP + Unity MCP, có khác biệt nhìn thấy từ camera An. Chưa visual PASS toàn phòng: vực/cầu P2, gỗ/biên module và ngoại vi P4 còn thô; góc quay lại sát chuông vẫn bị khung chuông cũ che. Mẫu rendering P4 tăng frame time nên hiệu năng cuối cũng chưa nghiệm thu. Không mở rộng kiến trúc hoặc tạo lại model B12.

Project `D:\Unity\DA_Game3D`, branch `2312757_NguyenNgocBaoThinh`, Unity **6000.4.8f1**, Unity MCP **10.3.0**. Đã đọc AGENTS.md, Project Memory/Status, Art Bible, đặc tả C5, báo cáo/ảnh B11–12. Quy trình theo các skill environment Việt, Blender asset, Unity scene, test/debug. Motif cũ giữ là fantasy Việt cổ cách điệu, không nhận là phục dựng khảo cổ.

**Bằng chứng:** [25 cặp ảnh và ảnh Windows cuối](reports/C5_Art_2026-12-08_B13/Review.html), [metadata camera](reports/C5_Art_2026-12-08_B13/VisualComparison.json), [Windows/input/performance](reports/C5_Art_2026-12-08_B13/WindowsValidation.json), [LOD](reports/C5_Art_2026-12-08_B13/WindowsLOD.json), [verification](reports/C5_Art_2026-12-08_B13/VerificationSummary.json), [file/hash](reports/C5_Art_2026-12-08_B13/ChangedFiles.json).

## 1. Vấn đề và thay đổi đã triển khai

| Mặt đánh giá | Trước B13 | Đã triển khai | Chưa đạt |
|---|---|---|---|
| P2 staging/silhouette | Tượng chim/sóng gần cửa lớn và bị cắt nhiều khỏi khung nhìn | Chỉ dịch/scale bốn visual tượng B12, không đổi marker/collider. Tượng gần vào khung hơn, có khoảng trống phân biệt chim và sóng | Không phải cả bốn tượng đều rõ ở một góc vào; hai tượng xa, khối bệ và vực cần bố cục tốt hơn |
| Đá/texture repetition | Vân xoáy lớn giống nhau trên nhiều khối, màu vàng phủ đều | Map khoáng mới, nứt mảnh thưa, normal/smoothness nhỏ; UV theo mét thay cho pattern kéo giãn/lặp từng mặt | Vẫn có lặp ở khoảng rộng và một số mặt thiếu chi tiết cạnh; không coi texture procedural là đã đạt chất lượng cuối |
| P2 staging tĩnh | Mặt cyan prototype còn lộ ở bè/marker | Chỉ ẩn Renderer root bè đã được deck B03 phủ đúng bounds; đổi mặt marker tĩnh sang đá mờ | Không biến marker thành EarthTile hoặc tạo WaterBody hoạt động |
| Chiều sâu P2 | Tối/phẳng ở vùng xa | Tách sắc độ đá sâu/rêu trên các vách cũ, một lớp haze mỏng phía sau vùng tương tác | Không thay hình dáng vực hoặc nhịp cầu; cảm giác quy mô vẫn PARTIAL |
| P4 material | Đá xoáy, đồng tương đối đồng màu | Đá lạnh hơn, đồng patina cục bộ, lát nền yên hơn; giữ hoa văn/glyph và bốn bệ B12 | Thân/gờ còn đều, gỗ/ngoại vi và một số cổng/biên vẫn như staging |
| Chữ/vành thưởng | Chữ dễ bị silhouette An che; cần kiểm vành từ nhiều góc | Nâng đúng leaf chữ0,60m sau thử A/B; giữ hướng B12/font/Focus target. Windows cuối thấy chữ và vành trên đàn sau thưởng native | Góc thẳng vẫn có thể chạm một phần đầu An; không bảo đảm mọi pose đều không che |

### P2

- `World_Geometry/P2_CauTuLinh/VisualRoot_C5_B12/StaticGuardian_*`: Sun/Wave từ X±5,35,Z50,scale1,15 → **X±4,4,Z53,2,scale1,03**; Turtle/Mountain từ X±5,35,Z58,2,scale1,5 → **X±6,Z60,3,scale1,18**. Y−1,4 và hướng cũ giữ. Các root này chỉ là visual không collider; không phải node tương tác.
- Vách, bệ, tượng, vòm cũ dùng material/UV dẫn xuất riêng scene. Không sửa FBX, prefab nguồn hoặc đường đi/chuông/bè/cột gió. Hai đèn local B12 chỉ đổi màu sang `(1,0.92,0.80)`, giữ vị trí/intensity/range/shadow; không thêm light.
- `Gameplay/P2/Raft_C5`: Renderer cyan root bị ẩn sau khi đối chiếu deck B03 có bounds trùng, sai khác đỉnh khoảng **0,01m**. BoxCollider/root/transform/deck giữ nguyên. `Tile_C5_P2/Static_Level0_NoEarthLogic` đổi Renderer sang đá mờ, UV-only, không glow/prompt/activation/cơ chế mới.
- `World_Geometry/P2_CauTuLinh/VisualRoot_C5_B13/DistantRavineHaze_VisualOnly`: một quad **2 triangle**, tâm `(0,−1,61.8)`,14×3,6m, alpha0,07, không shadow/collider/script/particle emitter. Haze ở vùng xa, không đổi fog hoặc URP toàn project.

Chi tiết: [SurfaceChanges](reports/C5_Art_2026-12-08_B13/SurfaceChanges.json), [static staging](reports/C5_Art_2026-12-08_B13/StaticStagingFinish.json), [haze](reports/C5_Art_2026-12-08_B13/DistantHaze.json), [whitelist](reports/C5_Art_2026-12-08_B13/PresentationWhitelist.json).

### P4 và Memory readability

Đàn trống/bốn RingDais, khung bia, arcade/cổng B12 giữ hình học. Đổi surface qua material/mesh UV riêng instance; không đổi thứ tự **Sun → Mountain → Wave → Turtle**, điều kiện đặt cổ vật, quiz, Memory Ring hoặc activation cổng.

Ảnh `TextTrial` giữ cùng pose và dùng history/API fixture để cô lập: chữ ở Y8,3 trùng silhouette An, nâng0,60m làm dòng chữ xuất hiện rõ hơn. Thử này không được tính là input tay hoặc native RMB. Sau đó chỉ sửa **RectTransform `Gameplay/P4/MemoryStele/RevealedLetters`, ID155280006**: `m_AnchoredPosition.y` **1,3000002 → 1,9000002**, world Y8,3→8,9. X/Z, rotation, scale, font, text, parent và mọi serialized field gameplay giữ nguyên; `AimPoint`, `standRadius`, `requiredFocusTime` không đổi.

**Lần áp đầu chưa persist:** setter world position trong Editor cho kết quả đúng trong bộ nhớ nhưng YAML vẫn giữ anchored Y1,3. Windows After02 vẫn cho thấy chữ thấp, nên không nghiệm thu lần đó. Đã dùng SerializedObject cho đúng `m_AnchoredPosition`, SetDirty, SaveScene và đọc YAML xác nhận1,9 **trước** build lại. After03 native RMB rồi đổi góc camera chứng minh chữ ở vị trí mới; reward/quiz/save vẫn đạt. Không sửa controller hay thêm adapter production để che lỗi.

Bằng chứng: [thử vị trí](reports/C5_Art_2026-12-08_B13/VisualReview_TextTrial.json), [readability](reports/C5_Art_2026-12-08_B13/MemoryReadabilityFix.json), [persistence/correction](reports/C5_Art_2026-12-08_B13/MemoryReadabilityPersistence.json), [chữ native góc chéo](reports/C5_Art_2026-12-08_B13/Windows/After03/P4_LettersOblique.png), [vành thưởng](reports/C5_Art_2026-12-08_B13/Windows/After03/P4_MemoryRingClaimed.png), [reload cuối](reports/C5_Art_2026-12-08_B13/FinalTextAndCleanup.json).

## 2. Asset/file và lựa chọn kỹ thuật

- **Không có model kiến trúc/FBX hoặc prefab production mới**, không ghi đè model/prefab B01–12. Nguồn Blender mới `SourceAssets/C5Art/Batch13/C5_B13_SurfaceLookdev.blend`, có copy scene Blender đầu lượt và các phiên bản của chính B13.
- `Assets/_Project/Art/Chapter05/Environment_B13/Textures/`: **11 map1K**. Karst, Bronze, Flagstone mỗi bộ Base/Normal/Packed; Moss Base dùng chung normal/packed đá; thêm alpha DistantHaze. Packed **R metallic/G occlusion/A smoothness**; Base sRGB, normal/packed linear, mipmaps, các surface map repeat/aniso4.
- **6 URP Lit material dùng chung:** Limestone, DarkStone, Calcite, MossStone, WornBronze, Flagstone, bật instancing; thêm **1 URP Unlit transparent** chỉ cho haze. Dưới ánh sáng runtime đã giảm bump của chính B13 từ bản đầu quá sần xuống stone0,38/bronze0,25. Không thay URP global hoặc shader dùng chung.
- `Meshes/`: **231 dẫn xuất chỉ UV/tangent** của các mesh đang dùng, thêm một mesh haze2tri. [AssetQuality](reports/C5_Art_2026-12-08_B13/AssetQuality.json) so với mesh của snapshot scene đầu batch: **231/231 giữ chính xác vertices, indices, normals và bounds**. Không tăng polygon của model, không gán mesh mới cho collider.
- UV surface theo khoảng cách thực, floor density0,125, các mặt khác0,30. Không sinh texture riêng cho từng instance. Tuy vậy, mesh UV riêng theo instance có thể giảm cơ hội GPU instancing so với mesh nguồn dùng chung; không quảng cáo là đã tối ưu draw call. Cần profiler để tách chi phí này khỏi bandwidth/dao động máy.
- Map tạo trực tiếp trong Blender qua `blender_bridge(run_python)`. Bản đầu bị loại vì nứt dạng đường đồng mức quá rõ và patina quá rộng; giữ trong `SourceAssets/C5Art/Batch13/RejectedSurfaceDraft01/`, refine bằng Python Blender. Không tải texture/asset ngoài, không phát sinh giấy phép mới. Không dùng Blender viewport làm bằng chứng nghiệm thu runtime.
- Source/recipe: `build_surfaces.py`, `refine_surfaces_v2.py`, `create_distant_haze.py`, `C5B13SurfaceAuthor.cs` và các `.cs.txt`/QA ngoài Assets. File nguồn giữ để truy vết, không tự chạy lại recipe có guard hoặc áp lại vào scene đã hoàn thành.

Scene duy nhất sửa: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, GUID **cb0f2673ea0309d448bbcce55663667b**. Tài liệu mới là worklog này, report B13 và mục trạng thái mới trong PROJECT_STATUS. [ChangedFiles](reports/C5_Art_2026-12-08_B13/ChangedFiles.json) liệt kê đường dẫn/hash đầy đủ; số file UV không phải thước đo chất lượng.

## 3. Ảnh/camera và LOD

[Review.html](reports/C5_Art_2026-12-08_B13/Review.html) có **25 cặp**:6 Editor historical before/final,17 Windows gồm tổng thể–tiếp cận–cận, góc quay lại, movement và trạng thái P4;2 cặp thử độ cao chữ trong Play Mode. Mỗi phòng có ít nhất3 cặp góc chính ở cả Editor và Windows. PNG giữ nguyên, không hậu kỳ.

Windows BEFORE là **reconstruction presentation B12 trong cùng binary**:447 Renderer/material/mesh ref cũ,4 pose visual tượng và2 màu light, tắt riêng haze B13. Không phải build lịch sử độc lập. Các state screenshot dùng bản cuối After03 nếu có; các góc benchmark/di chuyển giữ After01 vì vật liệu/geometry không đổi sau đó. Chữ inactive trong sáu pose benchmark, nên việc nâng chữ sau này không thay các góc đó.

Các góc tĩnh cùng pose/yaw/pitch yêu cầu; camera native có damping, sai số ghi trong VisualComparison. Endpoint movement là input thực qua InputSystem, **không tuyên bố trùng tuyệt đối**. Góc P2 quay lại sát chuông cho thấy khung cũ che thân/camera; giữ ảnh và đánh dấu còn tồn tại, không đổi camera/collider hoặc tắt hàng loạt Renderer.

**Natural LOD đại diện:** clone QA của Sun P2 và altar P4 dùng chính mesh UV/material trong scene, lane offscreen riêng, camera/light/layer31 tạm. Hai khoảng gần thực render LOD0, hai khoảng xa render LOD1; xác minh bằng pixel màu, không suy từ `Renderer.isVisible`. Sun high1889/586pixel, low396/123; altar high4320/1380, low928/276. Có ảnh close forced0/1 để xem silhouette/material, tách rõ khỏi chứng cứ chuyển tự động. Không chỉnh LOD/ForceLOD production; clone/camera QA bị hủy. **Chưa nghiệm thu popping/clipping mọi instance hoặc mọi góc**.

## 4. Regression và giới hạn phương pháp

| Kiểm tra | Kết quả |
|---|---|
| Compile/build | Ba Windows Development build **0 lỗi**,104,06s/66,70s/15,51s. Build cuối sau khi anchored Y đã được xác minh trên disk |
| EditMode C5 | **110/110 unique**, gồm96 test assembly chính và14 test UI/camera. [TestSummary](reports/C5_Art_2026-12-08_B13/TestSummary.json) |
| PlayMode | **14/14**; bao gồm `SuppressesOnlyBodyPairAndKeepsQueryColliders` từng fail B12. Không tái hiện trong lượt B13, chưa kết luận đã sửa nguyên nhân historical; không sửa test/physics/hotfix |
| Windows Before01/After01 | Mỗi lượt **19 PASS/1 dependency BLOCKED**, có movement P2/P4, E,5 quiz, bốn node, native RMB,2 quiz cội nguồn và reward/save |
| Windows After02/After03 | Mỗi lượt **17 PASS/1 dependency BLOCKED**, smoke-only, không lặp benchmark. After02 gameplay đạt nhưng **visual text-height chưa persist**; After03 mới là bằng chứng sửa chữ |
| Runtime errors | **0** ở4 process; không dùng exit code0 thay cho kiểm tra assertions/ảnh |
| Full route/P2 chain | **BLOCKED** official C3/C4, không tạo provider Earth/Water/Vỏ Đá hoặc coi history fixture là module thật |
| Manual play | **Chưa thực hiện** |

E/RMB/movement là virtual keyboard/mouse → InputSystem → input/Focus/interaction native, chỉ chạy khi guard focus/input cho phép. Teleport/SetAngles/history là fixture rõ ràng; quiz dùng button.onClick, node dùng Interact API và chờ CanAcceptInput thật. Không Flow.Tick, cấp reward flag trực tiếp hoặc chỉnh HP/damage/AI/timing để đạt test.

Lượt chọn test tên `Chapter05` ban đầu chạy0 test, đã loại khỏi nghiệm thu và chuyển sang đúng assembly; giữ [TestSelectionCorrection](reports/C5_Art_2026-12-08_B13/TestSelectionCorrection.json). Helper mesh audit đầu gặp path trùng ở P5 ngoài scope, chưa thực hiện mutation; đã giới hạn đúng P2/P4. Không đổi tên object P5 để làm helper chạy.

Test suite chạy sau surface chính; matte marker/haze/text hoàn thiện sau đó có targeted Windows smoke và final geometry/collider/ref audit. Không ghi sai thành full suite đã chạy sau từng sửa leaf. Không chạy thêm stress boss/toàn tuyến và không đánh dấu các lỗi grounding/né historical là đã hết.

## 5. Windows performance

Windows x64 Development/Mono, PC quality,1920×1080,D3D12, Ryzen5 5600H/RTX3050 Laptop; Editor vẫn mở. Cùng binary,0,8s warm +2,5s sample mỗi pose, uncapped/vSync0. **TimeScale0 chỉ khi đo rendering**, trả1 cho movement/input. Không chụp PNG trong cửa sổ sample. Đây không phải combat throughput hoặc chứng nhận FPS shipping.

| Pose | Median trước→sau ms | P95 trước→sau ms |
|---|---:|---:|
| P2 Overview | 6,566→6,051 | 8,622→7,510 |
| P2 Approach | 6,137→6,140 | 7,751→8,006 |
| P2 Detail | 5,966→6,150 | 8,409→7,300 |
| P4 Overview | 5,139→5,501 | 5,916→7,930 |
| P4 Approach | 5,992→7,233 | 7,068→10,128 |
| P4 Detail | 5,689→6,633 | 6,326→8,940 |

P4 Approach/Detail median trong cặp này tăng khoảng**20,7%/16,6%**. Không đủ mẫu để quy nguyên nhân hoặc kết luận thống kê, nhưng **không performance PASS**. P4 Approach CPU median6,000→7,239ms, GPU5,587→6,594ms; P99/max/raw có trong WindowsValidation. SetPass median29→28 ở cùng góc, **không đồng nghĩa draw calls giảm**. Draw/batch recorder không có mẫu dương hợp lệ: **UNAVAILABLE**, không phải0 draw call. GC/RAM dài hạn chưa đo. Không so nhanh/chậm với B11–12 khác binary/instrumentation hoặc giảm chất lượng tùy tiện để che số liệu.

Không lặp benchmark sau sửa chữ: chữ inactive ở các pose đo, surface/UV/light giữ nguyên. LOD diagnostic chạy ngoài cửa sổ benchmark. Chưa có đo dài hoặc repeat có kiểm soát nhiệt/clock/background để nghiệm thu hiệu năng cuối.

## 6. Warning, cleanup và bảo toàn

- Build lần lượt **495/488/626 warning**,0 lỗi. [WarningClassification](reports/C5_Art_2026-12-08_B13/WarningClassification.json) và raw đầu/cuối giữ nguyên: build đầu7 MCP deprecated+2 camera deprecated+460 ConvGeneric+25 Sentis pixel+1 Core debug; cuối600 ConvGeneric+25 pixel+1 Core debug. Build giữa giữ tổng trong BuildJob_TextAttempt. Không sửa package/shared camera để giấu warning.
- Console cuối **0 error/97 warning**:96 C# warning từ nguồn đang có và1 MCP WebSocket “not initialised” khi reconnect. Không clear Console. Source unchanged được đối chiếu hash; warning package không chứng minh gameplay dùng ML.
- Cuối Editor idle, clean scene **3654GO/6root/246collider/Nav128vertex192index/P3pathComplete/0missing script/0broken reference**;11 Animator/controller/root motion giữ. [FinalEditor](reports/C5_Art_2026-12-08_B13/FinalEditor.json).
- [ScenePreservation](reports/C5_Art_2026-12-08_B13/ScenePreservation.json):4873 document cũ không bị xóa;165 đổi thuộc presentation, không unexpected/new collider. Whitelist đúng4 root tượng/two light colors và anchored Y của leaf text155280006. Gameplay transforms/collider/Mono/ID/ref và hướng chữ B12 giữ.
- [OutsideRoomPreservation](reports/C5_Art_2026-12-08_B13/OutsideRoomPreservation.json):**2605 object ngoài P2/P4 không đổi** pose/active/layer/renderer/material/light. Camera kiểm/restore riêng exact baseline. [NewAssetReferences](reports/C5_Art_2026-12-08_B13/NewAssetReferences.json):250 asset mới resolve GUID,0 missing prefab.
- Gỡ cả ba helper folder qua dedicated `manage_asset(delete)`: `Assets/_Project/Editor/C5ArtB13QA`, `Assets/_Project/Scripts/Presentation/Chapter05/Diagnostics_B13_QA`, `Assets/_Project/Editor/C5B13ScopeAudit`. Batch delete bằng execute_code bị tool guard chặn và không chạy; không tắt guard. Source/log giữ ngoài Assets; [cleanup](reports/C5_Art_2026-12-08_B13/HelperCleanup.json) và FinalTextAndCleanup xác minh không còn folder/component/fixture ngoài ý muốn.
- Camera serialization drift, default-field/auto URP metadata, build settings, ProBuilder/font/TestRunner side effects đã review rồi trả **đúng snapshot đầu batch**, không Git HEAD. Reload C5 sạch và xác minh anchored Y1,9; không SaveScene lại sau restore cuối.
- [FilePreservation](reports/C5_Art_2026-12-08_B13/FilePreservation.json) so **14.507 file baseline**, gồm thay đổi chưa commit cũ và**18 file save LocalLow đã có** (gồm cả slot QA các lượt trước). Chỉ scene C5/PROJECT_STATUS là file cũ được phép đổi. Code, prefab An, C1–C4, hotfix Diving, Save/schema, asset/GUID B01–12, MCP/URP settings bảo toàn. Product/slot QA riêng, không stress save cá nhân.
- Các compatibility test C5 sẵn có tạo15 JSON mới dưới `SourceAssets/TestSaves/C5_P4/`, không nằm trong runtime build. Đã đối chiếu tên GUID với hai method nguồn và thời gian ghi nằm trong lượt EditMode; giữ làm QA evidence, kể cả payload cố ý không hợp lệ. [GeneratedTestSaves](reports/C5_Art_2026-12-08_B13/GeneratedTestSaves.json) liệt kê path/hash; không xóa hoặc ghi đè fixture/save cũ.
- Không commit/push/merge/reset/clean/stash hoặc đổi branch; HEAD giữ `8b1f4cf6d83efdafeaaa55890ee96807f2434f5c`.

## 7. Chưa nghiệm thu

**PARTIAL** cho staging tổng thể P2, silhouette các tượng xa, chiều sâu vực, gỗ/mối nối, bề mặt và ngoại vi P4. Có cải thiện surface rõ nhưng không đủ để gọi toàn P2/P4 hoàn thiện. Chữ nâng lên đọc tốt hơn trong hai góc có ảnh, không bảo đảm mọi vị trí An không che; khung chuông cũ và view tràn sang staging/khe sáng P5 còn tồn tại. Không mở rộng sang sửa P5 hoặc controller.

Hiệu năng P4 cần repeat/profiler đúng tuyến để tách chi phí texture/UV/instancing và dao động máy, không cắt visual theo suy đoán. Popping/clipping toàn tuyến và chơi tay còn UNVERIFIED. Query PlayMode historical B12 không tái hiện, nguyên nhân chưa được chứng minh. Full route/dependency C3/C4 vẫn BLOCKED.

Bước tiếp theo nếu được giao: duyệt trực tiếp các góc hero/return P2 và ngoại vi P4, xử lý cạnh/gỗ/chuyển tiếp bằng asset hiện có, profiling P4 có kiểm soát. Không tự mở batch mới hoặc bổ sung cơ chế.
