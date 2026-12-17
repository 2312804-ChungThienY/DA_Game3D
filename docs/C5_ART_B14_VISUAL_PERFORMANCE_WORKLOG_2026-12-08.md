# C5 Art Batch 14 — P2/P4 Visual Cleanup & Performance

**Trạng thái: PARTIAL.** Đã triển khai và kiểm chứng các chỉnh sửa presentation P2/P4; chưa nghiệm thu mỹ thuật toàn phòng. Không tái lập được mức tăng frame time lịch sử bằng phép đo hợp lệ hiện tại, nên nguyên nhân regression B13 vẫn **UNVERIFIED**. Không giảm AO, LOD, ánh sáng hoặc chất lượng toàn cảnh để đạt số đo.

Thực hiện **09/12/2026, Asia/Bangkok**; giữ tên tệp `2026-12-08` theo yêu cầu. Project `D:\Unity\DA_Game3D`, branch `2312757_NguyenNgocBaoThinh`, Unity `6000.4.8f1`. Đã đọc AGENTS, Project Memory/Status, Art Bible, đặc tả C5, worklog/gallery B12–13. Định hướng Mid Poly Stylized Việt Nam; hoa văn hiện hữu là diễn giải fantasy, không tuyên bố phục dựng khảo cổ.

## Thay đổi nhìn thấy được

| Khu/góc | Vấn đề và xử lý | Giới hạn nghiệm thu |
|---|---|---|
| P2 Overview/Approach | Hai tượng Turtle/Mountain phía sau trùng silhouette với cặp trước. Chỉ chỉnh hai root **visual không collider**: X ±6→±4,2; Y −1,4→−0,8; scale 1,18→1,10, Z giữ 60,3. Cặp Sun/Wave, đường cầu, marker và tương tác giữ nguyên. | Hai tượng sau đã xuất hiện tách lớp trong ảnh. Không khẳng định cả bốn tượng đều rõ từ mọi vị trí. |
| P2 Detail/StatuesReturn | Khung chuông gỗ phẳng, thanh ngang chiếm nhiều màn hình khi quay lại. Blender tách đúng connected component gỗ, giảm bề dày thanh ngang Y còn 55%, Z còn 65%, giữ nhịp X và tâm. Mesh dẫn xuất cho cả hai LOD; bổ sung wood UV, Base/Normal 1K. | Thanh chắn nhỏ hơn, chuông đồng giữ nguyên geometry/normal/UV. Góc quay lại vẫn có khung đi ngang phần thân dưới An: **PARTIAL**, chưa chứng nhận orbit sạch mọi góc. |
| P2/P4 bề mặt lát | Thay material trên **ba Renderer sẵn có**: nền vào P2, visual cap cuối P2 và nền P4. Paving 1K có 6×6 viên lệch hàng, biến thể từng viên, mòn cạnh, vệt ẩm và normal hạt đá; giữ UV/geometry/collider. Bản nháp đầu quá phẳng được giữ ngoài Assets và chỉnh lại trước build cuối. | Bề mặt runtime đọc rõ hơn, không loại hết texture repetition. Bệ giữa P2/cột gió và một số mối nối vẫn thô. |
| P4 cổng nền | Cả bốn slot cổng bị gán DarkStone. Đọc material của FBX gốc, gán riêng recess/bronze/jade/viền sáng đá; **thứ tự slot LOD0 và LOD1 khác nhau**, đã xử lý riêng. Jade không emissive; giữ native parent Barrier/activation. | Viền đồng và phù điêu rõ hơn. Mặt nền cổng vẫn là mảng lớn đơn giản; không xem là hoàn thiện kiến trúc. |

Không thêm kiến trúc, prop, GameObject, collider, light, particle, transparency hoặc cơ chế mới. Không sửa chữ/Focus target/quiz/vành/cổ vật. Chữ bia B13 vẫn anchored Y ≈1,9 sau reload.

## Asset và file

- Scene sửa: `Assets/_Project/Scenes/06_TrucLinhMach.unity`; GUID giữ `cb0f2673ea0309d448bbcce55663667b`.
- Tạo trong `Assets/_Project/Art/Chapter05/Environment_B14/`: hai mesh `SM_C5_B14_BellYoke_LOD0/LOD1.asset`; ba material URP Lit `M_C5_B14_AgedTimber`, `M_C5_B14_WornPaving`, `M_C5_B14_JadeInlay`; năm texture 1024² AgedTimber Base/Normal, WornPaving Base/Normal/Packed. Có mipmaps; Normal/Packed linear, Base sRGB. Giữ `.meta`/GUID cũ; Unity tạo GUID mới cho asset mới.
- Chuông LOD0: 3.428 vertex/3.516 triangle, chỉ 216 vertex thanh gỗ đổi vị trí. LOD1: 1.852 vertex/1.686 triangle, chỉ 200 vertex đổi. Topology/index giữ nguyên; không Collider nào dùng mesh dẫn xuất. Cả 158 LODGroup P2/P4 giữ nguyên cấu hình.
- Nguồn Blender, JSON chuyển mesh theo world-space mét, recipe/import và QA source giữ tại `SourceAssets/C5Art/Batch14/`. `BlenderSessionBefore.blend` bảo vệ scene Blender ban đầu; `BellCleanup.blend`, `PavingLookdev.blend` giữ nguồn. Không ghi đè FBX/prefab/bản nguồn B01–13; không nguồn texture ngoài hoặc vấn đề giấy phép mới.
- Cập nhật `docs/PROJECT_STATUS.md`; thêm worklog và evidence riêng B14. 15 JSON fixture mới do bộ EditMode C5 hiện hữu tạo được giữ lại, có timestamp/hash; không sửa fixture cũ.
- [Manifest file](reports/C5_Art_2026-12-09_B14/ChangedFiles.json), [asset/GUID](reports/C5_Art_2026-12-09_B14/NewAssetReferences.json), [kiểm mesh/UV/LOD](reports/C5_Art_2026-12-09_B14/AssetQuality.json), [chỉnh scene](reports/C5_Art_2026-12-09_B14/ArtIntegration.json), [staging/surface](reports/C5_Art_2026-12-09_B14/SurfaceCleanup.json).

## Ảnh và chất lượng

[Gallery before/after](reports/C5_Art_2026-12-09_B14/Review.html) có **17 cặp**: sáu cặp Game View Editor và sáu cặp Windows tại Overview/Approach/Detail mỗi phòng; thêm góc quay lại và bốn cặp di chuyển Windows. Pose gốc, camera thực tế, delta vị trí/góc được lưu trong [VisualComparison](reports/C5_Art_2026-12-09_B14/VisualComparison.json). Cùng ánh sáng production; camera native có sai số follow nhỏ, không gọi là pixel-identical. Ảnh di chuyển là bằng chứng bổ sung, không tính như pose tĩnh giống tuyệt đối. Ảnh sau quiz không ghép thành cặp so sánh art khi trạng thái baseline khác.

Before Windows là **scene B13 thật trong build đầu B14**, After là scene B14 thật trong build cuối. Không dùng mesh reconstruction runtime làm bằng chứng hình ảnh. Các góc đã được xem trực tiếp, không đánh giá chỉ bằng số asset/test. Silhouette hai tượng sau, khung chuông và floor/gate có cải thiện; ngoại vi, bệ giữa P2, cột lớn và vài mối nối vẫn **OPEN/PARTIAL**. Không nghiệm thu toàn P2/P4.

## Điều tra P4 Approach

Máy Ryzen 5 5600H, RTX 3050 Laptop, Windows x64 Development/Mono, PC quality, D3D12, 1920×1080; Editor vẫn mở. Không thay MCP/URP settings.

**Diagnostic01 bị loại khỏi kết luận:** QA ban đầu hoán đổi source mesh lên MeshFilter đã static-batch trong build. Signature đối chứng khác nhau, geometry không tương đương. Đã sửa **QA harness**, giữ raw và đánh dấu invalid; không sửa production để hợp phép đo. Không dùng các delta/noise estimate lượt này làm bằng chứng nguyên nhân. [Raw và lý do loại](reports/C5_Art_2026-12-09_B14/Performance_Diagnostic01.json).

**Diagnostic02 hợp lệ cho material:** cùng process/build/camera P4 Approach, lighting và geometry/static batching/LOD runtime giữ nguyên; chỉ hoán đổi material. Prewarm mỗi điều kiện 2 giây, ba block đảo thứ tự, mỗi mẫu warmup 1 giây + đo 2,5 giây; simulation tạm dừng, uncapped/vSync0, không chụp PNG trong khoảng đo. Duplicate Control có signature giống Current cả 3/3 block. [Phương pháp, raw frame/CPU/GPU/counter](reports/C5_Art_2026-12-09_B14/Performance_Diagnostic02.json).

| Điều kiện cùng geometry/UV hiện tại | Median của ba block median (ms) | GPU median tương ứng (ms) | SetPass median |
|---|---:|---:|---:|
| Current B14 | 4,933 | 4,530 | 28 |
| Control giống hệt | 4,961 | 4,524 | 28 |
| Material trước B14 | 5,066 | 4,649 | 28 |
| Material trước B13 | 5,445 | 5,014 | 29 |
| Bronze bỏ AO, clone QA | 4,963 | 4,560 | 29 |

Current block median 4,905–4,974 ms; chênh đối chứng trùng lớn nhất 1,76%. Chênh Current so material B13 khoảng −1,87/−3,18/−1,98% chỉ là quan sát ngắn, **không chứng minh speedup ổn định**. Bỏ AO không cho lợi ích nhất quán và đổi shader grouping/SetPass; không áp dụng vào production. So material B12 không tái hiện toàn build B12 hoặc hình học/UV cũ.

Theo dõi 251 MeshRenderer P4; các material slot đang hoạt động trong tập này không transparent, toàn bộ light đang hoạt động của scene trong mẫu không có shadow. Đây không phải phép đo toàn bộ particle overdraw hoặc số light thực sự ảnh hưởng từng pixel P4. Profiler triangle median toàn frame 530.912 giữ nguyên ở cả năm điều kiện. Không dùng tổng mesh của các static batch làm triangle được vẽ. **Draw calls/Batches UNAVAILABLE**, không diễn giải thành 0; chưa có GPU overdraw capture/RenderDoc, bottleneck main/render thread riêng hoặc long-run memory/GC.

Sáu pose Windows actual-before/after dùng cùng protocol warmup 0,8 giây + sample 2,5 giây. P4 Approach median **5,746→4,971 ms**, P95 **7,466→6,005 ms**. **So sánh hiệu năng hai process này UNVERIFIED**: baseline chạy sandbox, lượt cuối chạy nâng quyền để ghi save QA; log còn có số network retry khác nhau. Giữ số liệu mô tả, không dùng để chứng minh speedup/regression. Ảnh trước/sau vẫn dùng được cho visual theo pose/lighting đã ghi. Phép đo material Diagnostic02 ở trên mới giữ điều kiện trong cùng process/build. [Toàn bộ median/P95/P99/CPU/GPU và giới hạn](reports/C5_Art_2026-12-09_B14/WindowsValidation.json).

**Kết luận:** chưa có bằng chứng material/AO B13 gây mức tăng lịch sử; nguyên nhân vẫn **UNVERIFIED**. Không hạ LOD/tắt renderer/đèn hàng loạt hoặc giảm chất lượng. Chi phí P4 ổn định trong các mẫu hiện tại; chưa chứng nhận hiệu năng combat hoặc FPS phát hành. Giả thuyết tải nền/thermal/GPU clocks khác nhau và ảnh hưởng mesh identity lên batching chưa được chứng minh. Không chạy lại benchmark dài.

## Kiểm thử và bảo toàn

| Hạng mục | Kết quả thực tế |
|---|---|
| Windows build cuối | Succeeded, 0 error, 491 warning, 46,203 giây. Build đầu 0 error/498 warning. |
| Compile/Console cuối | 0 error, 0 warning sau gỡ QA và reload. |
| EditMode | **110/110**, 0 fail/skip. Một request sớm bị từ chối vì Editor còn capture Play Mode, 0 test chạy; giữ raw riêng, sau đó chạy thành công khi Edit Mode sạch. |
| PlayMode | **14/14**, 0 fail/skip; có test BodyCollisionGuard/Diving. Query từng lỗi 13/14 không tái hiện; không tự kết luận đã sửa nguyên nhân cũ. |
| Windows sau sửa | 19 PASS, 1 dependency BLOCKED, 0 runtime error. E và di chuyển P2/P4, RMB reveal bia dùng **InputSystem tự động**; chọn quiz, click vành, history/pose/aim là **API/fixture** có nhãn. Quiz→vành→bia→Memory Ring/reward qua controller thật. Không MANUAL PASS/full-route. |
| Windows baseline smoke | Không nghiệm thu: sandbox từ chối ghi save product QA riêng, làm chuỗi sau quiz thất bại. Giữ raw; ảnh/timing sáu pose hoàn thành trước lỗi vẫn tách biệt. Lượt cuối chạy với quyền cần thiết và chỉ ghi product QA riêng, không save cá nhân. |
| LOD Windows | Hai visual đại diện Sun/Altar chuyển tự nhiên high→low có pixel-mask ở 4 khoảng cách. Kiểm material/silhouette riêng; **không** chứng nhận mọi instance/góc không popping. Bell natural switch Windows **UNVERIFIED**, nhưng cả hai mesh đã chỉnh cùng nguyên tắc và cấu hình nhóm giữ nguyên. |
| Scene | 3.654 GO, 6 root, **246 collider**, NavMesh 128 vertex/192 index, path P3 complete, 11 Animator; 0 missing script/reference. |
| Scope/GUID/hotfix/save | Scene chỉ còn 7 document presentation khác baseline; 2.605 object ngoài P2/P4 không đổi. Hotfix Diving, An, C1–C4, gameplay, Save/schema, asset/meta cũ và save cũ đối chiếu hash. Các serialization phụ URP/default-field/camera/font/settings được khôi phục exact snapshot đầu lượt, không Git HEAD. |
| Helper | Gỡ ba folder QA qua AssetDatabase/Unity MCP; source/bằng chứng giữ ngoài Assets. Edit Mode sạch, không QA component/fixture trong scene production, không process Windows QA còn chạy. |

[EditMode](reports/C5_Art_2026-12-09_B14/EditMode.json), [PlayMode](reports/C5_Art_2026-12-09_B14/PlayMode.json), [Windows/giới hạn input](reports/C5_Art_2026-12-09_B14/WindowsValidation.json), [LOD](reports/C5_Art_2026-12-09_B14/WindowsLOD.json), [scene preservation](reports/C5_Art_2026-12-09_B14/ScenePreservation.json), [ngoài phòng](reports/C5_Art_2026-12-09_B14/OutsideRoomPreservation.json), [hash file/save](reports/C5_Art_2026-12-09_B14/FilePreservation.json), [final Editor](reports/C5_Art_2026-12-09_B14/FinalEditor.json), [verification](reports/C5_Art_2026-12-09_B14/VerificationSummary.json).

491 build warning gồm 460 ConvGeneric compute variants, 25 Inference/Sentis pixel-shader messages, 1 URP DebugOccluder, 2 API deprecated của camera chung và 3 API deprecated trong helper chữ ký QA B14 đã gỡ. Build đầu thêm 7 MCP API warnings. Không sửa package/cache/camera hoặc tắt cảnh báo; không coi package inference là công nghệ gameplay C5. [Phân loại/raw](reports/C5_Art_2026-12-09_B14/WarningClassification.json).

Counter `newSceneObjects` trong raw asset audit ban đầu đếm nhầm 16 path trùng sẵn có của toàn scene sau `GroupBy`. Đã sửa recipe đếm theo số Transform thật; report chuẩn hóa số thêm mới về 0 dựa trên YAML exact (không document mới/xóa) và 3.654 object cuối. Raw giữ riêng cùng [ghi chú phương pháp QA](reports/C5_Art_2026-12-09_B14/QAMethodAudit.json); không phải 16 GameObject mới trong production.

## OPEN / BLOCKED / UNVERIFIED

- **OPEN/PARTIAL:** mảng cột gió/bệ giữa P2, khung chuông trong một số góc quay lại, bề mặt/mối nối và ngoại vi cổng P4 vẫn còn đơn giản. Gallery chỉ nghiệm chứng những cải thiện đã thấy; chưa duyệt thẩm mỹ toàn phòng.
- **UNVERIFIED:** nguyên nhân regression P4 B13, draw/batch counts, GPU overdraw, mọi góc camera/LOD và hiệu năng combat dài. Không suy hiệu năng Windows từ Editor hoặc so trực tiếp số khác protocol.
- **BLOCKED:** tuyến P2/bell đầy đủ và full route còn dependency Earth/Water/Vỏ Đá C3/C4 chính thức; không dựng provider/mechanic thay thế.
- Không tự mở batch mới. Nếu tiếp tục duyệt art, dùng các góc còn OPEN trong gallery làm mục tiêu cụ thể; nếu cần kết luận regression lịch sử, cần build B13 gốc và điều kiện máy/tải/GPU clocks có thể tái lập. Không commit/push/merge/reset/clean/stash hoặc đổi nhánh.
