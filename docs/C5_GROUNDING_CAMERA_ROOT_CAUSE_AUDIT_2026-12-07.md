# C5 — Grounding & Camera Root Cause Audit, 07/12/2026

**Chỉ audit, chưa áp dụng bản sửa.** Đã đọc AGENTS và B08/09/09.1; dùng skill `unity-test-and-debug`. Windows Development Unity6000.4.8f1, cùng scene C5/nhánh `2312757_NguyenNgocBaoThinh`, save QA riêng. Input tự động qua InputSystem/guard native; history/pose/aim/entry là fixture, **không chơi tay**.

[Bằng chứng từng frame](reports/C5_GroundCamera_Audit_2026-12-07/CriticalDiveEvidence.json) · [Đối chứng và phương pháp](reports/C5_GroundCamera_Audit_2026-12-07/AuditRuns.json) · [Ảnh](reports/C5_GroundCamera_Audit_2026-12-07/Review.html) · [Kết luận máy đọc](reports/C5_GroundCamera_Audit_2026-12-07/AuditConclusions.json).

## Nguyên nhân đã xác minh

**Chuỗi lỗi chính thuộc cơ chế lao xuống của boss C5 và va chạm thân boss với An tại mép bể.** `HacSuongAirPhase.Run` lấy vị trí An làm điểm đáp; `HacSuongCombatPhase.FlyTo` Lerp trực tiếp transform boss, không sweep/tránh CharacterController An. Boss có **CapsuleCollider đặc**, radius1/height5/centerY2.5/layer7; An dùng CC radius0.3/height1.8/centerY0.9/layer6, không Rigidbody. Hai layer vẫn va chạm.

`Native04`, frame4045, trạng thái **Diving**:

| Trước/sau motor trong cùng frame | Bằng chứng |
|---|---|
| Trước | An `(2.51424,5.02000,120.68431)`, grounded=true; boss `(2.17072,6.39467,120.30325)`; **OverlapCapsule thực tế có collider boss**. |
| Sau | An y**4.75379**, vận tốc CC y**−47.6601m/s**, trong khi motor chỉ yêu cầu vertical≈**−2.1117m/s**; flags `Sides+Above+Below`, overlap cả boss và đáy bể. HP100, không né/crouch, root motion=false. |
| Frame4050 | An `(2.84884,4.58594,121.47132)` nằm dưới annulus có mặt collider **y7**; camera y**5.95884** đi theo pivot thấp. Floor vẫn enabled/active, không trigger, layer3, không ignore An. |

Cú dịch chuyển xảy ra **trước FireSlam/damage**, trước death/retry và rất lâu sau teleport khởi tạo. Chuỗi overlap→phản ứng CC→kẹt trong sàn đã được ghi; không gán đây là lỗi kernel PhysX đã được chứng minh vì chưa instrument solver hoặc đổi collider để thử A/B. Bốn lượt P5 native đều tái hiện vị trí dưới annulus. Đối chứng boss chưa khả dụng theo prerequisite: đi từ đáy bể vào mép ở bốn hướng vẫn đứng y5.02, không xuyên sàn.

**Camera thấp là hệ quả của target thấp; góc thấp trong lòng bể mở là trường hợp khác.** Camera raw của Cinemachine được ghi cùng tọa độ thực. P1/P3/vành ngoài P5 ở pitch−35° đều được collision giữ cao hơn mặt sàn khoảng0.2m; chưa thấy lỗi xuyên sàn tương ứng ở combat P1/P3. Follow distance4/arm0 và pitch âm có thể đưa camera xuống dưới *cao độ vành* khi nó ở khoảng bể trống; điều đó không đồng nghĩa xuyên khối sàn. Chưa có bằng chứng cần sửa controller camera chung.

## Các khả năng đã đối chiếu

- **Collider C5 không mất/tắt/sai layer tại lỗi.** Visual và collider annulus có buffer vertex/index bằng nhau;15mẫu ray visual/physics khớp. [Mesh comparison](reports/C5_GroundCamera_Audit_2026-12-07/NativeVsVisualFloorMesh.json), [physics/binding](reports/C5_GroundCamera_Audit_2026-12-07/PhysicsAndBindings.json). Chưa kiểm mọi seam/solver contact có thể có.
- **Chưa thấy adapter art đổi transform gameplay.**109.156cửa sổ trước/sau presentation:0đổi vị trí/góc An, boss hoặc camera; review source/ref cho thấy các lệnh move chỉ nhắm FX/visual child, không alias root gameplay. An root motion=false/Rigidbody0. Không suy kết quả này thành bằng chứng cho mọi nhánh chưa chạy.
- **Lần né trượt 1/12 của B09.1 vẫn UNVERIFIED.** Audit mới:16/16né orbit P5 và18/18né đối chứng đứng ổn đều được nhận.30cạnh Ctrl trong combat P1/P3:10lần bắt đầu né,20lần thiếu stamina và bị chặn đúng guard. Log B09.1 thiếu trạng thái tại cạnh nhấn nên không thể gán nguyên nhân hồi tố.
- **QA cũ có khoảng thiếu đã xác minh:** hết3s chờ readiness vẫn gửi Ctrl rồi gắn FAIL, không ghi đủ guard. Lượt đối chứng đầu audit chọn nhầm điểm ngoài sàn P1, chết và sinh6assertion không hợp lệ; đã giữ log, loại khỏi verdict và chạy lại từng phòng từ điểm raycast xác nhận. Không dùng nó làm bằng chứng lỗi né.

## File/component cần cân nhắc sửa — chưa sửa

| Phạm vi | Đề xuất tối thiểu và rủi ro |
|---|---|
| **C5: `HacSuongAirPhase.cs:44`, `HacSuongCombatPhase.cs:52`, CapsuleCollider boss** | Ngăn thân boss ép/chồng CC An trong Dive. Ứng viên nhỏ: ignore **cặp collider cụ thể** trong đoạn Dive, vẫn giữ collider cho query damage/Focus, chỉ hoàn trả khi hết overlap; hoặc sweep/tránh va chạm cho FlyTo. **Rủi ro vừa**, thay body blocking; cần duyệt gameplay và kiểm Focus/melee/landing/tái bật collision. Không đổi matrix layer toàn dự án. |
| **C5: rig `Cameras/PlayerFollowCamera_C5` trong scene06** | Sửa vật lý trước. Nếu vẫn không muốn góc thấp trong bể, thử arm/shoulder riêng rig C5; chưa có thông số sửa được nghiệm chứng. Rủi ro composition/ceiling/camera gần boss. Không có căn cứ viết lại camera chung. |
| **QA: `SourceAssets/C5Art/Batch09_1/C5B09_1Validation.cs`, ExtraCameraRegression/Check** | Ghi guard/cạnh input; timeout chưa ready phải BLOCKED. Chưa đủ bằng chứng sửa `DodgeController` hoặc nới grounded để vượt test. Rủi ro thấp, chỉ QA. |

Hồi quy cần cho bản sửa tương lai: Dive ép mép bể/ramp/tường ở nhiều frame rate; CC không rơi dưới floor; giữ telegraph/damage timing/Focus/melee/animation; jump/dodge, death/retry/Continue bằng slot riêng; P1/P3 và layer pair giữ nguyên. Bắt lại cạnh Ctrl của lỗi cũ trước khi tuyên bố đã sửa1/12.

**Bảo toàn:** helper QA tạm đã gỡ khỏi Assets, source/log giữ ngoài runtime. Không sửa production code/scene/collider/An/Save/C1–C4/MCP/URP hoặc Git. Compile/Console cuối0error; scene clean,246collider/NavMesh/reference giữ; đối chiếu baseline **12.089file** chỉ cho phép cập nhật PROJECT_STATUS. [Final audit](reports/C5_GroundCamera_Audit_2026-12-07/VerificationSummary.json), [hash](reports/C5_GroundCamera_Audit_2026-12-07/FilePreservation.json). Không nghiệm thu camera/fullroute PASS; không lặp NUnit vì không đổi production, kiểm chứng bằng build/telemetry Windows và inspection cuối.
