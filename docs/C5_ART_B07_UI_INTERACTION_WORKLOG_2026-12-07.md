# C5 Art Batch07 — Gameplay UI, Interaction Polish & Performance Validation

Ngày **07/12/2026**, Unity **6000.4.8f1**, nhánh `2312757_NguyenNgocBaoThinh`. Scene duy nhất được author: `Assets/_Project/Scenes/06_TrucLinhMach.unity`. C5 vẫn **PARTIAL / BLOCKED_BY_C3_C4**. Báo cáo này phân biệt kiểm tra file, Editor Play Mode/API, NUnit, replay lịch sử, Windows fixture và chơi tay.

## 1. UI và presentation đã triển khai

Đã dùng **Unity MCP** trực tiếp tạo asset font, gắn presentation vào scene, mở UI native và chụp Game View. Blender MCP được kiểm tra chỉ đọc; Blender hiện mở scene riêng của người dùng, không sửa hoặc nạp lại source B01–06. Batch này không cần model mới.

- **Font riêng C5:** `F_C5_B07_NotoSans` dùng nguồn Noto Sans Regular đã có, atlas **1024²/236 ký tự**; `F_C5_B07_Symbols` atlas **256²**, dùng nguồn Liberation Sans có sẵn cho `→≤≥`. Tổng corpus239ký tự, atlas **Static**, không multi-atlas/runtime thêm glyph. Hai material TMP là subasset mới; không chỉnh atlas/material/font cũ. Giữ giấy phép SIL OFL của hai nguồn. [FontManifest](reports/C5_Art_2026-12-07_B07/FontManifest.json).
- **HUD:** nhóm máu/thể lực/đèn/túi sơ cứu trên nền đá xanh tối ở trái; mục tiêu native ở phải; điều khiển gọn ở đáy. Ẩn các TMP graphic số liệu trùng, giữ component presenter và dữ liệu gốc. Sửa offset presentation của LanternGroup để tránh chồng lên túi sơ cứu. Dòng hướng dẫn tĩnh gọi `Q: Túi sơ cứu`, giữ ID vật phẩm.
- **Quiz P1/P3/P4:** phân cấp header vàng, câu hỏi lớn, bốn nút hai cột, vùng giải thích cuộn và nút thử lại/đóng. Chỉ đổi font/màu/rect; không đổi question, option, correctIndex, điểm, callback hoặc rewards. Khi modal mở, HUD phụ dim để không cạnh tranh chữ.
- **StoryCard hai ending và Memory Ring:** tiêu đề vàng căn trái, body24px chữ ngà, nền đọc tối, khoảng dòng/đoạn và nút Tiếp tục rõ hơn. Giữ ScrollRect, pause owner, thứ tự thẻ, callback chuyển cảnh và checkpoint native. Danh đề dài của kết2 được stress bằng lịch sử có toàn bộ lore; chụp đầu và cuối vùng cuộn.
- **Boss P5:** sửa vùng TMP trạng thái vốn có rect0×0 trong Editor bằng layout runtime riêng C5; thêm thanh HP **chỉ đọc** `EnemyHealth.Current/Max`. Text pha, trợ lực và save retry vẫn do `Chapter05P5Arena` viết. Reticle đổi nhẹ theo `LanternController.IsFocusing`, không tạo Focus/progress giả.
- **P6:** giữ timer native, thêm nhãn nguy hiểm và dấu hiệu khẩn cấp khi còn≤20s; ngưỡng này chỉ đổi presentation. Ẩn renderer của start/exit volume debug, E1 position-only zone và marker cổng bắc P5 che camera vào P6. Collider, trigger, script, transform và cảnh báo đá rơi native giữ nguyên. Vật thể Earth/Water tĩnh vẫn là staging, không thêm provider hoặc highlight giả.
- **Hiệu ứng:** fade-in modal0,14s bằng unscaled time; backdrop prompt vào/ra nhẹ. Không trì hoãn việc đóng panel native để chạy animation, không thay điều kiện `IsOpen` hay raycast input.

Theme áp khi vào C5 và hoàn trả font/layout/style của toast persistent khi rời scene hoặc disable. Prefab UI dùng chung và prefab/rig/Animator An trên đĩa không sửa. NUnit PlayMode đã kiểm disable/re-enable và việc hoàn trả font toast.

## 2. Tương tác và technical art

`C5InteractionFeedbackB07` có **16binding** đến component tương tác native. Bracket chỉ hiện khi **prompt scanner native đang hiển thị trùng**, target còn active/CanInteract và nằm gần An; không quét raycast hoặc xử lý input thay scanner. Editor fixture kiểm empty prompt để xác nhận không tự dựng highlight khi unfocused. Ảnh Windows P4 bổ sung đã ghi được prompt scanner native `[E] Đọc lại lời Đại Vấn Đáp` và bracket; đây là quan sát tự động tại camera cố định, chưa phải kiểm E/RMB bằng tay.

**13LineRenderer** mới, bình thường tắt, dùng lại Jade URP Lit B04. Ring nhỏ tồn tại0,45s khi fact C5 mới thực sự được publish (lore/quiz/reward/đàn/vành/Memory Ring). Restore chỉ đồng bộ observed state, không replay FX. Sai quiz không bị tô thành thành công; feedback không tự trao thưởng/lưu trạng thái. Pulse phần thưởng P1 đã được quan sát từ commit native; có ảnh runtime riêng. Memory target không hiện hint trước reveal, không đưa bí mật lên nhiệm vụ/HUD.

Tối ưu an toàn trong code B07: không ghi lặp alpha/layout HP khi giá trị không đổi. Không giảm texture/LOD/chất lượng environment, không sửa material B01–06, không thêm Light/collider, không thay URP global. Rà overdraw/draw call phải dựa vào số đo; số lượng renderer không phải draw call thực tế.

## 3. File thêm/sửa và bằng chứng ảnh

| Nhóm | File |
|---|---|
| Runtime presentation mới | `Assets/_Project/Scripts/Presentation/Chapter05/C5UiPresentationB07.cs`, `C5InteractionFeedbackB07.cs` +meta |
| Font mới | `Assets/_Project/UI/Chapter05/B07/F_C5_B07_NotoSans.asset`, `F_C5_B07_Symbols.asset` +meta; material/atlas là subasset |
| Scene | `Assets/_Project/Scenes/06_TrucLinhMach.unity`: thêm `UI/VisualRoot_UI_B07` và13pulse child; ref native giữ |
| EditMode mới | `Assets/_Project/Tests/C5/Editor/B07/` — font contract test và asmdef riêng, không sửa assembly/test cũ |
| PlayMode mới | `Assets/_Project/Tests/C5/PlayMode_B07/` — hai test UI native/lifecycle và asmdef riêng |
| Nguồn/recipe mới | `SourceAssets/C5Art/Batch07/`: import font, integration, QA, benchmark, audit và review; không phải công cụ rebuild scene an toàn để chạy tùy ý |
| Tài liệu | Worklog này, mục mới trong `docs/PROJECT_STATUS.md`, JSON/ảnh/HTML tại `docs/reports/C5_Art_2026-12-07_B07/` |

Script Editor/benchmark opt-in chỉ phục vụ QA đã được gỡ khỏi Assets sau đo bằng Unity MCP, giữ source ngoài Assets. Build Development QA là artifact riêng trong Builds, không phát hành.

[Review HTML — đổi resolution, xem Before/After và camera từng phòng](reports/C5_Art_2026-12-07_B07/Review.html).

- [HUD Before](reports/C5_Art_2026-12-07_B07/P1_HUD_1920x1080_Before.png) / [After](reports/C5_Art_2026-12-07_B07/P1_HUD_1920x1080_After.png).
- [Quiz sai Before](reports/C5_Art_2026-12-07_B07/P1_QuizWrong_1920x1080_Before.png) / [After](reports/C5_Art_2026-12-07_B07/P1_QuizWrong_1920x1080_After.png).
- [Kết1 Before](reports/C5_Art_2026-12-07_B07/Ending1_Card1_1920x1080_Before.png) / [After](reports/C5_Art_2026-12-07_B07/Ending1_Card1_1920x1080_After.png).
- [Kết2 After](reports/C5_Art_2026-12-07_B07/Ending2_Card1_1920x1080_After.png), [danh đề dài](reports/C5_Art_2026-12-07_B07/Ending2_KnowledgeCredits_1920x1080_After.png), [cuối vùng cuộn](reports/C5_Art_2026-12-07_B07/Ending2_KnowledgeCredits_Bottom_1280x1024_After.png).
- [P5 HUD](reports/C5_Art_2026-12-07_B07/P5_BossHUD_1920x1080_After.png), [P6 timer Before](reports/C5_Art_2026-12-07_B07/P6_Timer_1920x1080_Before.png) / [After](reports/C5_Art_2026-12-07_B07/P6_Timer_1920x1080_After.png), [P6 khẩn cấp](reports/C5_Art_2026-12-07_B07/P6_TimerUrgent_1920x1080_After.png).

Ảnh UI là **Game View thật có Screen Space Overlay**,1920×1080 và1280×1024. Không dùng ảnh MainCamera RT thiếu HUD làm bằng chứng UI. Mỗi frame có text/rect/font/overflow/session/camera metadata. Lượt After chính có60ảnh; pulse và timer recheck có bằng chứng bổ sung. Không có TMP visible overflow trong metadata After; body dài dùng vùng cuộn native, không bị cắt mất nội dung để đạt kết quả.

## 4. Kiểm thử và mức bằng chứng

| Kiểm tra | Kết quả |
|---|---|
| Compile C# | Không lỗi sau triển khai; trạng thái Console cuối ghi riêng khi bàn giao |
| EditMode | **99/99**,0fail/skip:96contract C5 hiện có +3case font/coverage mới. [JSON](reports/C5_Art_2026-12-07_B07/EditModeTests.json) |
| NUnit PlayMode | **2/2**,0fail/skip: P1 wrong→retry button→correct/reward; theme disable/re-enable trả font toast và giữ secret hidden. [JSON](reports/C5_Art_2026-12-07_B07/PlayModeTests.json) |
| UI native API smoke | **33/33**,0runtimeerror; P1/P3 rewards2/3, P4 năm câu/vành/Memory, hai ending đóng đủ thẻ, save altar/Continue, boss UI, timer/pause/proof còn thiếu. [JSON](reports/C5_Art_2026-12-07_B07/UiSmoke_After.json) |
| Timer/camera recheck | **2/2**,0error; ảnh trước/sau tại trigger đúng và marker cổng bắc đã loại khỏi view. [AfterTimer](reports/C5_Art_2026-12-07_B07/UiSmoke_AfterTimer.json) |
| P3/P5 regression | **38/38**,0runtimeerror; Focus receiver2s, cone/range/LOS, cleave/orb, transition/savephase2, Wind hover/Focus stun1,5s, native death/retry, renderer visibility, thrower VFX. [JSON](reports/C5_Art_2026-12-07_B07/BossRegression/PlaySmoke.json) |
| Input thật / chơi tay | **UNVERIFIED**. Không ép OS focus hoặc đổi MCP config. Scanner/lantern có guard `Application.isFocused`; API receiver và gọi nút native không được gọi là physical RMB/manual play |
| Wave2 / phase3–4 / exit đầy đủ | **UNVERIFIED/BLOCKED_BY_C3_C4**; không thay Vỏ Đá hoặc proof bằng bản giả |

Trước/After dùng slot GUID riêng dưới `Builds/C5_Art_2026-12-07_B07/SaveSlots`, NUnit có `NUnitSaveSlots`. Historical prerequisite và ending replay chỉ để kiểm phần native độc lập, không chứng nhận C3/C4 đã cung cấp ability/relic thật. P6 urgent screenshot dùng `EscapeRunState.Tick` để đẩy thời gian trong fixture, không giả đã chơi70giây. Defeated trong boss regression vẫn là **presentation-only replay**, chưa native full victory.

Các lỗi fixture/đo ban đầu được giữ trong Builds: nguồn QA cập nhật nhưng chưa reimport khi Editor unfocused; lịch sử phase1 khi chưa solve P4 bị validator native từ chối; tên object GrandQuiz không trùng tên sequenceId; điểm timer ngoài start volume; assertion font tạo message từ `missing=null` dù font đã cover. Đã sửa riêng fixture/test, không sửa gameplay để vượt test. Lượt Before chính30pass/1fixture failure timer; timer Before recheck2pass/0error. Các con số Before này không gộp thành nghiệm thu gameplay toàn tuyến.

## 5. Performance validation

Windows64 module và Mono backend đã có. Build opt-in chỉ gồm scene C5, `Development | CompressWithLz4 | DetailedBuildReport`, define `C5_B07_BENCH` riêng cho build. Product metadata tạm là `SonDoong_C5_B07_Validation` để SaveService/PlayerPrefs của executable nằm trong vùng QA khác save cá nhân; metadata Editor được hoàn trả sau build. Không đổi code SaveService/schema hoặc URP settings.

Phương pháp fixture: camera/teleport cố định từng P1–P6, native AI, P5phase1 và P6timer; nhân vật QA bất tử, lịch sử prerequisite, seed ngẫu nhiên cố định. Bốn pass **ABBA**,240frame Update duy nhất sau90warmup mỗi sample. A/B so UI B06/debug meshes với B07 trong cùng scene; thêm cặp P5 static shell B05/rig B06 khi UI B07 giữ nguyên. Counter render là Draw Calls/Batches/SetPass/Triangles nếu available; không dùng BRG làm tổng draw call. CPU/GPU/quality/resolution/vsync/background/window state và raw frame time phải nằm trong report.

**Windows Development Build thành công**,0error/2warning,61,23s khi shader cache đã ấm,277.284.902byte. Lượt build đầu cache lạnh mất1.152,83s,0error/495warning (phần lớn compute shader của package có sẵn và deprecated API MCP); log giữ nguyên, không sửa package/URP để che cảnh báo. Lượt player đầu lỗi riêng probe do tìm component pha trên boss thay vì GameObject pha riêng; đã sửa instrumentation, lưu lượt lỗi và chạy lại đủ. [BuildJob](reports/C5_Art_2026-12-07_B07/BuildJob.json), [PerformanceSummary](reports/C5_Art_2026-12-07_B07/PerformanceSummary.json), [CSV/raw](reports/C5_Art_2026-12-07_B07/PerformanceSamples.csv).

Máy đo: **Ryzen5 5600H, RTX3050 Laptop, Direct3D12 level12.2**, quality `PC`,1920×1080,vsync0,targetFrameRate−1; Unity Editor vẫn mở idle. Player được launch với Hidden/runInBackground, nhưng `Application.isFocused=true` tại thời điểm report cuối; không suy ra cửa sổ luôn mất focus. Không gửi OS input hay sửa cấu hình MCP. Ảnh ScreenCapture Windows xác nhận có render thật. **28sample ×240 =6.720frame đo**, cộng90warmup/sample; mỗi ô dưới pool hai pass/480frame.0runtimeerror, player tự thoát sau đo.

| Phòng | B06 median / P95 (ms) | B07 median / P95 (ms) | Δ median (ms) |
|---|---:|---:|---:|
| P1 | 5,60 /7,98 | 5,44 /6,59 | −0,16 |
| P2 | 5,96 /7,65 | 5,81 /7,10 | −0,14 |
| P3 | 5,40 /6,91 | 5,43 /6,60 | +0,03 |
| P4 | 5,94 /6,97 | 6,16 /7,49 | +0,23 |
| P5 | 5,78 /6,56 | 6,07 /7,11 | +0,29 |
| P6 | 4,34 /5,47 | 4,52 /6,94 | +0,18 |

Cặp P5 static B05→rig B06 có median5,91→6,17ms, P957,24→7,54ms. Đây là quan sát của fixture ngắn, không quy kết nguyên nhân P95 Editor Batch06 hoặc chứng nhận không tăng chi phí trong combat nặng. Boss trong sample P5 ở `Active/Chase`; chuỗi cleave/orb/phase transition được kiểm riêng bằng regression API, chưa profile toàn combat. Nhánh baseline chỉ disable presentation B07 trong cùng executable/scene, **không phải executable B06 lịch sử**.

**Draw Calls, Batches, SetPass không khả dụng (−1)**; Triangles counter có dữ liệu (median B07 P1→P6 lần lượt849.690/593.234/487.826/393.434/162.198/68.424), không dùng số này như số tam giác mesh duy nhất. Chưa đo GPU time/pixel overdraw/CPU profiler hay tuyến chạy dài. Authored inventory:22light active/0shadow,15ParticleSystem kể cả template inactive,239LODGroup,9transparent material asset,13line B07 mặc định tắt/không shadow; không thêm Light hoặc đổi budget URP. [RenderInventory](reports/C5_Art_2026-12-07_B07/RenderInventory.json). Các material trong inventory là cấu trúc authoring, không phải draw call runtime.

[Ảnh Windows P1](reports/C5_Art_2026-12-07_B07/P1_WindowsDev.png), [P2](reports/C5_Art_2026-12-07_B07/P2_WindowsDev.png), [P3](reports/C5_Art_2026-12-07_B07/P3_WindowsDev.png), [P4/prompt native](reports/C5_Art_2026-12-07_B07/P4_WindowsDev.png), [P5](reports/C5_Art_2026-12-07_B07/P5_WindowsDev.png), [P6](reports/C5_Art_2026-12-07_B07/P6_WindowsDev.png). Windows UI/native camera đã render, nhưng chưa chứng minh manual input, wave2, hai ending qua exit thật hoặc phase3–4. Fixture đứng góc cố định không thay benchmark toàn tuyến hoặc trải nghiệm máy khác; không suy FPS Windows từ số Editor.

## 6. Bảo toàn và việc còn lại

Baseline **11.044file**,66file rủi ro được backup đúng bytes đầu lượt; giữ mọi thay đổi chưa commit. Scene cuối sạch **6root/2.644GO**, thêm14GO trong `UI/VisualRoot_UI_B07`; **246collider**,0collider/Light/gameplay script mới,0missing script/0broken reference, P3NavMesh pathComplete. **4.188YAMLdocument gốc giữ**, chỉ một Transform UI được thêm child;43document mới/0removed/0unexpected. Các field rỗng và ba URP LightData tự serialize đã trả đúng baseline; font cũ, ProjectSettings product metadata và URP settings hoàn trả bytes từ snapshot đầu lượt, không dùng Git HEAD. [EditorIntegration](reports/C5_Art_2026-12-07_B07/EditorIntegration.json), [scene preservation](reports/C5_Art_2026-12-07_B07/ScenePreservation.json), [incidental restoration](reports/C5_Art_2026-12-07_B07/IncidentalRestoration.json), [file hash](reports/C5_Art_2026-12-07_B07/FilePreservation.json).

Compile cuối0error; Console có94warning deprecated API/reference comparison trong code có sẵn,0warning có đường dẫn B07. Không gọi Console sạch warning. Helper QA đã gỡ, scene idle/clean, không PrefabStage; metadata product Editor là `Doan_Game3D`. [FinalEditor](reports/C5_Art_2026-12-07_B07/FinalEditor.json), [Console](reports/C5_Art_2026-12-07_B07/ConsoleFinal.json). Không commit/push/merge/reset/clean/stash, không đổi branch hoặc MCP config. **549file test save đã tồn tại giữ hash**; không có `save_v1.json*` trong namespace mặc định ở baseline, QA Windows chỉ viết namespace product riêng. Kiểm hash toàn11.044file: chỉ scene C5 và `PROJECT_STATUS.md` khác,0unexpected. Build hook ProBuilder thêm default strip option và ba file settings đổi newline cũng được trả đúng hash đầu lượt; không chỉnh cấu hình URP về giá trị mới.

Batch08 đề xuất theo hiện trạng:

1. Người dùng chơi tay Focus RMB, né telegraph, cận cổng/boss và tương tác trong UI ở các máy/tỉ lệ khác; có log input thật trước khi đóng mục manual.
2. Khi owner C3/C4 cung cấp module chính thức: kiểm P2 thật, wave2/Hộ vệ/Vỏ Đá, phase3–4/final defeated, proof Earth/Water và hai ending qua exit thật. Chỉ nối presentation vào API thật, không dựng substitute.
3. Profile Windows theo tuyến và phiên chơi dài, tách CPU/GPU/overdraw, kiểm P95 nhiều lượt và LOD chuyển từ camera chạy thật trước khi thay ngân sách visual.
4. Duyệt camera cận chiến còn cắt đầu boss ở FOV/pitch native, marker staging ngoài vùng đã xử lý và seam môi trường; không tự đổi camera chung hoặc gameplay layout.
