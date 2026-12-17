# C5 Art Batch 11 — Environment Detail & Visual Quality, 08/12/2026

**Trạng thái: PARTIAL. Đã triển khai trực tiếp bằng Blender MCP + Unity MCP; chưa nghiệm thu toàn bộ chất lượng mỹ thuật C5.** Cải thiện nhìn thấy rõ nhất ở cổng P1, bề mặt công sự P3, vách/vòm P6 và loại các marker debug che checkpoint/lore. P2 và góc chính P4 vẫn thay đổi ít. Camera/lòng bể P5 còn vấn đề được giữ nguyên để điều tra, không dùng art che lỗi grounding.

- Project `D:\Unity\DA_Game3D`, branch `2312757_NguyenNgocBaoThinh`, Unity `6000.4.8f1`, Unity MCP `10.3.0`; tiếp tục từ Batch 10, không dựng lại scene hay asset cũ.
- Đã đọc AGENTS, PROJECT_MEMORY/STATUS, ART_BIBLE, đặc tả C5 và hồ sơ Batch 10/các batch trước liên quan. Hoa văn tự dựng là fantasy lấy cảm hứng Việt cổ, không phải phục dựng khảo cổ.
- [14 cặp góc chính + 2 cặp bổ sung](reports/C5_Art_2026-12-08_B11/Review.html), [pose và đánh giá từng phòng](reports/C5_Art_2026-12-08_B11/VisualComparison.json), [kiểm tra Windows](reports/C5_Art_2026-12-08_B11/WindowsValidation.json).

## Vấn đề và thay đổi thực tế

| Khu vực | Vấn đề nhìn thấy trước | Đã triển khai | Chất lượng còn thiếu |
|---|---|---|---|
| P1 | Trần phẳng, hành lang lặp, thiếu điểm nhấn gần camera | 5 vòm đá hữu cơ, cổng tổ tiên có mặt trời/cánh chim, đá mòn và viền đồng; một đèn hắt cục bộ không shadow | Cổng đọc rõ hơn trong `P1_Main_AfterClosed`; tiền cảnh vẫn tối, hai vách còn lặp. Giữ vai trò lồng đèn. |
| P2 | Bể/phần vực phẳng, kiến trúc nén, bia lore còn marker màu | 6 khối đá đỡ vực phân tầng, diềm cầu, đèn hắt nhẹ; bia lore runtime thật được bọc đá | Góc chính vẫn bị mặt bể tối/phẳng chi phối; không visual PASS. Earth/Water chỉ là vị trí chờ, không thêm cơ chế. |
| P3 | Bệ quái ném là khối hộp, tường/cổng còn thô | Mặt công sự đá xây bị bào mòn, diềm cổng, ba mặt bọc bệ hiện có | Bề mặt bệ cải thiện rõ; khối cổng/tường lớn vẫn cần thiết kế thêm. Không thêm vật cản/AI/NavMesh. |
| P4 | Trần lặp, phần bao quanh đàn thiếu kiến trúc, primitive khi đặt di vật | Vòm, diềm cao, header dẫn xuất chỉ giữ phần trên; tín vật Sun/Mountain/Wave/Turtle dùng model kit dưới đúng child activation gốc | Góc chính thay đổi ít; đàn còn cảm giác vòng phẳng, màu đồng bão hòa. Không coi fixture giải đàn là gameplay hoàn thành. |
| P5 | Lớp đỏ checkpoint che đấu trường, bia lore thật còn màu vàng; background thiếu tầng | Chỉ ẩn Renderer checkpoint đã cô lập; bọc bia lore thật, 4 diềm kiến trúc cao và một đèn hắt không shadow | Có lợi rõ ở góc checkpoint/lore. Lòng bể, staging, khe sáng xa và camera cận còn chưa đạt. Không sửa boss shell, camera controller hay Diving hotfix. |
| P6 | Vách phẳng dạng thẻ, trần đều, thiếu khối sụp lở | Vòm gãy/nhũ đá, 6 khối đá phân tầng gần vách; bỏ đúng lớp visual phẳng che mesh mới; giữ tường kín phía sau và thêm backing trần không collider | Khối vách/vòm hiện rõ trong Game View và Windows khi di chuyển. Đá vẫn lặp, marker C3/C4 còn lộ, lối thoát chưa đủ chiều sâu. |

Các trường hợp cô lập có bằng chứng:

1. Lớp đỏ là Renderer tại `Gameplay/P3/CP_C5_Bridge/Volume`, `Gameplay/P4/CP_C5_Altar/Volume`, `Gameplay/P5/CP_C5_Boss/Volume`. Chỉ tắt hiển thị của ba đối tượng này; BoxCollider trigger và thông báo checkpoint vẫn hoạt động. Cặp `BeforeMarkers → AfterMarkers` giữ lần thử chỉ gỡ checkpoint; `AfterFinalMarkers` thêm bản bọc bia/tín vật sau cùng. Không tắt boss/VFX hàng loạt.
2. Hai bia dùng thật là `Gameplay/P2/Lore_C5_P2_Runtime` và `Gameplay/P5/Lore_C5_P5_Runtime`, không phải anchor trang trí Batch 10. Bọc qua `VisualRoot_B11_RuntimeLore` dưới `Stele_Interactable`; giữ LoreStele, LanternRevealSurface, text, reveal point, BoxCollider, NavMeshObstacle và vị trí tương tác.
3. P4 header được cắt từ **mesh riêng B11** thành hai mesh dẫn xuất 2202/1069 triangle; bỏ jamb thấp để giữ chỗ bia ký ức và đặt hình thấp nhất ở Y≈13.059, trên mặt trần collider cũ Y13. Không cắt mesh gameplay hoặc thay source prefab cũ.
4. `P6_Main_AfterFinal.png` bị **loại** vì khe trắng giữa các khối vách. Sau đó bật lại đúng hai Renderer tường corridor cũ với material B11, điều chỉnh riêng đá mới và thêm `DeepRoofBacking` không collider. Ảnh bàn giao dùng **AfterClosed**, không dùng ảnh bị loại làm bằng chứng đạt.

Chi tiết authoring: [Changes_P1](reports/C5_Art_2026-12-08_B11/Changes_P1.json), [P2](reports/C5_Art_2026-12-08_B11/Changes_P2.json), [P3](reports/C5_Art_2026-12-08_B11/Changes_P3.json), [P4](reports/C5_Art_2026-12-08_B11/Changes_P4.json), [P5](reports/C5_Art_2026-12-08_B11/Changes_P5.json), [P6](reports/C5_Art_2026-12-08_B11/Changes_P6.json), [staging/lore](reports/C5_Art_2026-12-08_B11/VerifiedStagingPolish.json), [refine](reports/C5_Art_2026-12-08_B11/Refine_VisibleMass.json), [đóng khe P6](reports/C5_Art_2026-12-08_B11/RejectedSkyLeakCorrection.json).

## Asset và file

Model Blender có bevel, UV, silhouette và hai LOD xuất thật; không dùng primitive làm asset chủ đạo:

| Module `SM_C5_B11_*` / prefab `PF_C5_B11_*` | LOD0 / LOD1 triangle |
|---|---:|
| OrganicVault | 1828 / 840 |
| CollapsedVault | 3288 / 1512 |
| AncestorPortal | 4668 / 2146 |
| DeepRavineButtress | 3096 / 1424 |
| BatteredFortress | 5556 / 2554 |
| SovereignCornice | 4282 / 1968 |

- Nguồn: `SourceAssets/C5Art/Batch11/C5_Environment_Detail_B11.blend`, Python dựng model/surface và `KitManifest.json`. Giữ cả snapshot Blender đầu lượt và các recipe QA ngoài Assets để tái lập.
- Production mới: `Assets/_Project/Art/Chapter05/Environment_B11/` gồm 6 FBX, 3 map 1K Base/Normal/Packed, 4 URP Lit material Limestone/DarkStone/Calcite/WornBronze và 2 mesh dẫn xuất P4. Bronze tái sử dụng base map B10, không ghi đè file cũ.
- `Assets/_Project/Prefabs/Environment/Chapter05/Environment_B11/`: 6 prefab, hai LOD .12/.025, opaque/instancing, không collider/script. **38 instance kit mới**: P1=6, P2=7, P3=6, P4=4, P5=4, P6=11; thêm 2 bia và 4 tín vật tái sử dụng kit cũ qua child. Số lượng không phải thước đo nghiệm thu visual.
- Scene sửa: `Assets/_Project/Scenes/06_TrucLinhMach.unity`; root mới `VisualRoot_C5_B11` trong các room, cộng child visual tại lore/tín vật thật. 3 point light cục bộ mới, không shadow; không đổi URP/fog/cấu hình chung.
- Tài liệu sửa/thêm: worklog này, `docs/PROJECT_STATUS.md`, thư mục bằng chứng B11. Danh sách đầy đủ gồm `.meta`/GUID: [ChangedFiles](reports/C5_Art_2026-12-08_B11/ChangedFiles.json), [AssetQuality](reports/C5_Art_2026-12-08_B11/AssetQuality.json), [NewAssetReferences](reports/C5_Art_2026-12-08_B11/NewAssetReferences.json).
- Helper tạm `Assets/_Project/Editor/C5ArtB11QA` và `Assets/_Project/Scripts/Presentation/Chapter05/Diagnostics_B11_QA` đã gỡ qua AssetDatabase. Không để runtime QA, clone, camera hoặc fixture B11 trong scene/prefab production. Không thêm production C#.

## Bằng chứng góc camera và camera/grounding

14 góc chính dùng actual Editor Play Mode Game View 1920×1080, cùng player pose, yaw/pitch danh nghĩa và world-history fixture trước/sau. Camera damping để lại sai số nhỏ, ghi số đo trong `VisualComparison.json`; không tuyên bố ảnh khớp pixel tuyệt đối. Ảnh được giữ nguyên, không hậu kỳ. Có thêm P1 lantern-off fixture, hai cặp checkpoint/tín vật và Scene View 1246×321 để kiểm tra hình học; Scene View không thay bằng chứng camera người chơi.

Windows `VisualLOD01`: cả P1–P6 nhận input qua virtual keyboard của Input System, native input guard bật và focus thật. Khoảng di chuyển đo được lần lượt **3.207 / 1.508 / 4.135 / 4.134 / 4.134 / 6.933m**. Có 8 góc sát vách mỗi phòng P1/P3/P4/P5/P6 bằng SetAngles/pose fixture, giữ camera collision nguyên bản. Đây không phải chơi tay hoặc full-route.

Probe mép bể P5 tại XZ lịch sử (−0.7982,114.3641): **211 mẫu**, Y6.838–7.197, vertical yêu cầu xuống tới −53.001; **200 mẫu Motor.IsGrounded=false nhưng CharacterController.isGrounded=true**, toàn bộ có focus. Đã tái hiện lệch trạng thái grounding độc lập lỗi mất focus automation. Chưa chứng minh nguyên nhân cuối thuộc probe/CC tại mép hay trình tự vận động; không sửa motor/collider để che. Ảnh cận boss vẫn cho thấy An ở thấp trong lòng bể; camera chung theo pivot, không có kết luận camera controller sai. **Camera/grounding tổng thể UNVERIFIED/PARTIAL**, historical dodge 1/12 không được đánh dấu đã sửa.

Native P5 mới: **4/4 né orbit** hợp lệ đều PASS, không có reject ở bốn input edge; không phủ định lỗi mép bể hoặc các FAIL cũ. Focus/melee qua Input System đưa boss từ pha1→2; 2 slam quan sát được, 48 post-frame Diving đều có cặp collider được hotfix bảo vệ, **0 frame dưới ground hợp lệ / 0 downward spike** theo tiêu chí audit cũ. Hai death và hai scene load, retry giữ pha2. Camera 360°, near-boss, LOD boss và retry có ảnh, nhưng không nghiệm thu camera sạch mọi góc. Presentation observer ghi **0 thay đổi root position**. Không sửa hotfix hoặc damage/AI/timing.

[WindowsValidation](reports/C5_Art_2026-12-08_B11/WindowsValidation.json) giữ check/method/status; ảnh Windows tại `reports/C5_Art_2026-12-08_B11/Windows/`. Raw đầy đủ ở `Builds/C5_Art_2026-12-08_B11/Runs/{VisualLOD01,NativeP5_01,LOD02}`; có log, JSON và trace, không ghi đè dữ liệu B10. P6 chỉ review chuyển động môi trường với victory prerequisite fixture, **không chứng nhận timer/đá rơi/full escape**. P3 không chứng nhận wave2 hoặc Vỏ Đá; pha3–4/ending/full-route vẫn BLOCKED dependency C3/C4.

## Windows LOD

61 cliff B10 có hai mức hợp lệ trong Windows; không thay mesh/GUID/prefab B10. Lần đo đầu `Renderer.isVisible` trả true ở cả hai mức, kể cả ForceLOD, và góc nhìn cạnh quá nhỏ: **loại phép suy luận này**, giữ raw evidence. Chỉ chỉnh QA harness ngoài production, rebuild gia tăng và chạy `LOD02` riêng (~vài giây), không lặp benchmark dài.

Clone QA ở lane riêng, camera render offscreen/light riêng, gán high màu hồng và low xanh chỉ trên clone; không sửa 61 instance hoặc camera An. Tự động: khoảng48.15/86.68m có 4893/1512 pixel hồng và 0 xanh; khoảng105.94/192.61m có 998/320 pixel xanh và 0 hồng. Forced0/1 cùng pose có diện tích1216 pixel bằng nhau. Ảnh cận dùng material thật, mask IoU≈**0.98468**, sai khác RGB trung bình≈6.88/255 trên vùng union. **Chuyển LOD đại diện đã chứng minh; chưa nghiệm thu popping mọi instance/góc nhìn**. [WindowsLOD](reports/C5_Art_2026-12-08_B11/WindowsLOD.json) và ảnh `Windows/LOD_*` giữ phương pháp và giới hạn; camera/clone QA được hủy trước các mẫu hiệu năng.

## Compile, test và hiệu năng

- [EditMode](reports/C5_Art_2026-12-08_B11/EditMode.json): **110/110**; [PlayMode](reports/C5_Art_2026-12-08_B11/PlayMode.json): **14/14**, gồm các test body-pair Diving. Test chạy sau art chính, trước bước đóng khe P6 cuối (chỉ renderer/visual geometry). Sau bước cuối đã có Windows motion/camera/physics smoke và kiểm tra bảo toàn, không ngụ ý test đã chạy lại sau từng thao tác.
- Windows64 Development, Mono/D3D12, Ryzen5 5600H, RTX3050 Laptop, PC quality, 1920×1080, target60/vSync0, Editor vẫn mở. Build đầu **0 lỗi/495 warning**,118.95s; build đo LOD gia tăng **0 lỗi/3 warning**,35.88s. Ba warning cuối:2 obsolete API camera dùng chung,1 cảnh báo Editor còn thay đổi code chưa recompile khi queue build. Code QA Windows mới đã thực sự compile (bằng chứng LOD02); không có thay đổi Editor postprocess. Không sửa package/camera để giấu warning. Tổng warning đầu giữ summary, không gán bảng phân loại B10 thành kết quả B11. Cuối Console0error/96warning (chủ yếu API/test/Editor cũ), không clear Console; [warning](reports/C5_Art_2026-12-08_B11/WarningClassification.json).
- Ba process Windows hoàn tất, **0 runtime error**. Mỗi phòng lấy 2.1s active simulation,122–126 frame; P5 native lấy32.008s/1920frame. Chỉ smoke có cap60, không kết luận dư địa GPU/60FPS ổn định hoặc nhanh/chậm hơn B10 vì điều kiện khác.

| Mẫu | Median/P95 frame ms | Median/P95 GPU ms |
|---|---:|---:|
| P1 | 16.667 / 16.717 | 6.245 / 7.887 |
| P2 | 16.667 / 16.671 | 5.664 / 6.274 |
| P3 | 16.667 / 16.673 | 4.869 / 5.614 |
| P4 | 16.667 / 16.672 | 5.361 / 6.358 |
| P5 | 16.667 / 16.671 | 5.882 / 6.856 |
| P6 | 16.666 / 16.670 | 4.628 / 5.276 |
| P5 native32s | 16.667 / 16.673 | 5.762 / 7.530 |

FrameTiming có mẫu trễ/spike CPU/GPU khoảng100–151ms quanh instrumentation/screenshot; không xóa mẫu, không gán ngay thành lỗi rendering production. CPU median xấp xỉ16.667ms có ảnh hưởng cap. Draw/batch/triangle counters không trả mẫu hợp lệ nên **chưa đo được draw calls**. GC P5 native median2110B/frame, P958330B/frame gồm allocation observer QA; không quy thành GC production. P99/max và memory giữ trong JSON; không có benchmark dài/build phát hành để chứng nhận hiệu năng cuối.

## Bảo toàn và bàn giao

Cuối Edit Mode sạch: **3478 GameObject/6 root, 246 collider, NavMesh128 vertex/192 index, đường P3 complete, 0 missing script/reference/prefab/asset GUID**. [FinalEditor](reports/C5_Art_2026-12-08_B11/FinalEditor.json), [ScenePreservation](reports/C5_Art_2026-12-08_B11/ScenePreservation.json). 4617 YAML document cũ được đối chiếu: không xóa document gốc, không đổi collider/Mono/ID/root gameplay; delta chỉ visual children, renderer/material/mesh visual. Các field rỗng/URP data và drift pose Editor camera do test đã trả đúng snapshot đầu lượt, không Git HEAD. Settings/font/test serialization cũng được trả đúng byte baseline.

[FilePreservation](reports/C5_Art_2026-12-08_B11/FilePreservation.json) và [ChangedFiles](reports/C5_Art_2026-12-08_B11/ChangedFiles.json) đối chiếu 13968 file đầu lượt, GUID/asset/source/report các batch trước, code hotfix và save cũ. Không commit/push/reset/clean/stash/đổi nhánh; không thay cấu hình MCP/URP, shared An/camera/player, gameplay hoặc Save schema. Snapshot và save QA có đường riêng, không ghi vào save cá nhân.

Phần cần tiếp trước nghiệm thu: thiết kế lại silhouette/chiều sâu nhìn từ camera P2; nâng cấu trúc nghi lễ P4 thay vì thêm vòng/props; thống nhất mặt đá và giảm lặp P1/P6; xử lý lòng bể/staging và khe sáng P5 trong phạm vi presentation sau khi tách rõ grounding. Review thủ công native input và mọi góc LOD còn thiếu. Không tự mở batch mới, không coi bằng chứng kỹ thuật ở đây là toàn C5 đã hoàn thiện.
