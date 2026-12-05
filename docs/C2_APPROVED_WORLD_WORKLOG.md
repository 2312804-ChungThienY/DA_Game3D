# Dựng C2 theo concept đã duyệt — 08/11/2026

## Phạm vi

Người dùng duyệt bộ hình C2, loại ba mẫu chim cũ, rồi giao tiếp tục dựng **toàn map theo từng khu**, ưu tiên địa hình, item và đạo cụ có sẵn; model thiếu ghi để bổ sung sau. Bối cảnh hang Sơn Đoòng giả tưởng/huyền bí Việt Nam, đá vôi khối lớn và thạch nhũ tự nhiên; chuẩn Mid Poly Stylized Việt Nam, URP Lit, nguồn texture 1K, LOD cho khối lớn. [Concept](C2_VISUAL_DESIGN_2026-11-07.md), [model thiếu](C2_MISSING_MODELS.md).

Scene đích: `Assets/_Project/Scenes/03_GiengTroiChimLac.unity`. Công cụ mới `Assets/_Project/Editor/Chapter02ApprovedWorld.cs` ghi baseline, chuyển bố cục và dựng riêng từng khu; không gọi lại builder chương cũ. Unity MCP không có trong phiên, dùng Unity CLI/Pipeline kết nối đúng Editor 6000.4.8f1, PID 37364. C1 lúc khảo sát sạch, đã nạp riêng C2 trước thao tác; không lưu C1.

## Năm khu và tọa độ thực thi

Phép chuyển cứng trên mặt XZ giữ cao độ, khoảng nhảy và quan hệ các mốc trong từng khu. Ba đoạn nối thêm có nền/collider/lan can, không tạo đường tắt nhiệm vụ.

| Khu | Phép chuyển từ scene trước | Phần đã dựng |
| --- | --- | --- |
| P1 Đáy Giếng Gió | Quay +90° quanh gốc; spawn từ `(0,.2,-6)` sang `(-6,.2,0)` | Đá lớn quanh giếng, rêu/cây ở rìa, thạch măng, Lông Chim Lạc và hình xem trước mảnh 1 trên bệ; nối sang P2 ở y=5. |
| P2 Vách Gió | Gốc cũ `(5,0,16)` → `(22,0,-5)`, quay +90° | Vách đá/đá dòng chảy đứng, giữ hai bệ y=9/13 và hai cột gió; hình xem trước mảnh 2; hành lang men vách phía đông nối P3 ở y=13. |
| P3 Nhà Sàn Đá Treo | Gốc `(5,0,31)` → `(37.75,0,18)` | Giữ ba nhà/chuông, phù điêu 2–3–1, mốc giữa, gờ y=18; cụm đá lớn/thạch măng và hình xem trước mảnh 3. Có đoạn rẽ phía bắc sang cầu. |
| P4 Cầu Mây Gãy | Gốc `(5,0,38)` → `(37.75,0,29)`, quay −90° | Cầu chạy về tây, giữ hai khe 1,5m, hai gờ quái ném, hai quái tuần tra, trụ đá tự nhiên dưới cầu, công cụ trên bệ, checkpoint và cửa. |
| P5 Đỉnh Tổ Chim | Cùng phép chuyển P4; tâm arena mới `(-6.25,18,29)` | Giữ sàn tròn/ba cột đậu/cột gió/trùm/bệ/Linh Thần/lối kết; đá dựng bao ngoài và nhịp sáng đỉnh tổ. Model boss cuối vẫn chờ bổ sung. |

`World_Geometry/ENV_C2_ApprovedWorld` chia `P1_DayGiengGio` tới `P5_DinhToChim`, `Connections`, vỏ hang và trần hang. Ba mặt vách phía vực được hạ thành lan can đá để mở tầm nhìn; KillZone mở rộng phủ tuyến mới. NavMesh được bake lại vào **cùng asset/GUID C2**, thu collider trong World_Geometry; các cụm trang trí không thêm collider hoạt động.

Trần đá liên tục bao lỗ giếng trời; 54 cụm thạch nhũ bám trần, 38 cụm trong lỗ mở được tắt. Khối đá lớn tái dùng A09, silhouette LOD dùng A11; thạch nhũ dùng mesh High/Low C1 đã có. Có 497 mesh dẫn xuất UV theo mét và 2 mesh trần riêng C2, tổng khoảng 16,42MiB; không thay mesh/material nguồn C1. Ngưỡng LOD trong công cụ là cấu hình cho bản dựng này, chưa phải tiêu chuẩn hiệu năng chung của dự án.

Rà tiếp xúc nền hai lượt: còn 101 cụm cây/rêu/đá mép được căn nền; tổng 36 cụm cũ không còn nền đỡ được tắt. Tường kín phía trên P1/P2/P3 hạ đến cao độ 10/18/23m, giữ phần trên lối ra và khoảng cao hơn bệ đáp; các mặt nhìn vào vực thấp hơn như mô tả trên. Thạch nhũ được nới chân theo chiều dài để tránh hình kim mảnh.

## Item, đạo cụ và runtime

Tái dùng bệ/cổng A24/A22, chuông/mái cong C2, texture/material/mesh lông chim của dự án, lá/nấm/chai thuốc đã có. Hình xem trước thưởng nằm dưới `closedVisual` của từng bệ nên theo trạng thái đã nhận, không sinh pickup/ID/reward mới. Ba mảnh tạm phân biệt bằng dấu khảm; bản chạm khắc đồng khớp concept cuối ở danh sách thiếu.

`Chapter02Atmosphere` nhận vùng XZ/tâm năm khu thay phép chia theo Z của map thẳng; chỉ đổi tên khu/âm thanh trình bày, không ghi state hoặc điều khiển actor. An, SaveService/schema 4, puzzle, combat/FSM, 7 cột gió, 4 bệ, 5 bia, 3 chuông và ID/ref cũ được giữ. Hoa văn/nhà sàn/thần điểu là hư cấu cách điệu, không mô tả là phục dựng khảo cổ.

## Kiểm chứng

- Baseline gồm ID, ref object, checkpoint, NavMesh trước khi chuyển: `reports/C2_Approved_baseline_2026-11-08.json`.
- Báo cáo từng bước layout/P1–P5/refine ở `reports/C2_Approved_*_2026-11-08.json`.
- Lượt Editor đầu: **364 checks, 0 failures** gồm ref/ID cũ, missing scripts/materials, nền/khoảng đứng checkpoint và đoạn nối, quái trên NavMesh. Sau rà ảnh đã bổ sung trần/bám thạch nhũ và UV; phải dùng báo cáo validate cuối để kết luận bản cuối.
- [Editor cuối](reports/C2_Approved_validate_2026-11-08.json) sau sửa lan can và polish vật liệu: **368 checks, 0 failures**. Lưu riêng C2; không lưu C1. Atlas TMP tự cập nhật trong quá trình kiểm tra được trả về dữ liệu đầu lượt, không giữ thay đổi font ngoài phạm vi.
- [Bàn giao file/meta](reports/C2_Approved_Delivery_2026-11-08.json): 16 tệp được bảo vệ giữ nội dung (chuẩn hóa CRLF/LF khi so), 0 thiếu `.meta` và 0 trùng GUID trong art mới; 11 ảnh Editor/Game View. [Editor cuối](reports/C2_Approved_EditorState_2026-11-08.json) dừng Play; C2 active/sạch. Kiểm `git diff --check` cho source/docs đạt; YAML scene do Unity ghi vẫn có khoảng trắng cuối dòng ở các trường rỗng, không sửa tay dữ liệu scene để chuẩn hóa định dạng.
- `Chapter02ApprovedWorldProbe` là probe opt-in riêng cho tọa độ mới: gió/Space P1, đi vật lý các đoạn nối qua InputReader, tên khu, ảnh Game View và native Save/menu/Continue cả ba mốc. Có fixture năng lực và cô lập AI, bảo vệ/khôi phục save chính/bak/tmp; không thay bài chơi tay toàn tuyến hoặc thử Windows.

Khi nạp lại scene/compile, Editor từng báo lỗi GPU Resident Drawer `invalid Batch/Mesh/Material ID`; ghi nhận trước thay đổi art mới. Kết nối Pipeline tạm mất trong domain reload. Lệnh refine vượt timeout CLI 30s nhưng Unity tiếp tục import và đã hoàn tất/lưu, xác nhận qua report; không chạy lặp lệnh. Scene dirty sau layout được lưu bản diagnostic để so với đĩa: chỉ TMP tự đồng bộ màu/style và RectTransform của bảng chữ đã chuyển, không có thay đổi gameplay lạ.

Lượt Play đầu không nhận focus Game View; lưu riêng report `FocusAttempt`. Sau khi phóng Game View, input hoạt động và đã đi qua P1 cùng các đoạn nối P1–P2/P2–P3. Controller phát hiện lan can gần của cầu chắn lối rẽ ở `(37.75,18,26.70)`; lưu report `BridgeEntryAttempt`. Sửa riêng `Rail_L_1`: chừa 2m đầu cầu trùng với sàn rẽ từ P3, giữ lan can còn lại/hai khe/hai gờ. Thêm hai điểm kiểm capsule ở đúng đoạn từng vướng và bake lại cùng NavMesh. Báo cáo Play cuối xác định kết quả sau sửa.

## Rà cơ chế theo bố cục mới

- P1–P3 vẫn đi lên các cao độ 5/9/13/18m bằng cùng cột gió, không thêm năng lực hoặc bậc cho phép bỏ qua thử thách. Ba mảnh vẫn ở ba bệ sau thử thách; chuông P3 giữ 2–3–1 và cột cuối bị khóa tới khi giải.
- P4 vẫn có hai khe 1,5m và hai bên quái ném; patrol/cột gió/quái/telegraph cùng quay với cầu, tránh lỗi đổi hướng hình nhưng giữ tọa độ AI cũ. Cửa vẫn yêu cầu ba mảnh và công cụ; checkpoint trước trùm giữ ID cũ. Lối rẽ mới cần mở đầu lan can như lỗi controller đã phát hiện ở trên.
- P5 giữ tâm/cột đậu/điểm báo lao cùng phép chuyển. Không đổi HP200, Focus1,5s trong khi An hover/chim đậu, choáng4s/trần60 sát thương hoặc pha2 ở HP≤100. Thắng mới phục dựng rồi ba câu Linh Thần; chưa có C3 để chuyển giả sang.
- SaveService dùng checkpoint ID để tìm `SpawnPoint` hiện tại, không dùng một tọa độ cũ cố định trong file save. Bài native Continue kiểm lại cả ba mốc trong không gian mới.
- Các hành lang men vách và góc rẽ làm tuyến đi dài hơn; chưa dùng khoảng cách để kết luận thời lượng. Cần chơi tay toàn tuyến để đo 10–15 phút, LOS/báo đòn ở khe cầu, camera khi hover và nhịp boss. Những ca combat/chuông/kết của ngày06/11 chưa được chạy lại đầy đủ trên map vòng.

Sau sửa đầu lan can: [Play Mode cuối](reports/C2_Approved_PlayMode_2026-11-08.json) **44 checks, 0 failures, 0 runtime errors, 0 skipped**. Đã dùng InputReader/Space thật để bay–nhảy P1 và đi qua bốn đoạn nối, chụp năm Game View, Save→menu→Continue cả ba checkpoint; save cá nhân chính/bak/tmp khôi phục nguyên byte. Fixture C1 hoàn tất/năng lực và AI cô lập; không phải chơi tay toàn tuyến. Hai report attempt giữ riêng để giải thích lỗi focus và va lan can đã sửa.

Lượt cuối chỉ vật liệu/đạo cụ: texture đá painted 1K dẫn xuất ít nhiễu hơn, material đường/đá cầu dịu màu, lát sàn ba nhà bằng A10 và mặt phù điêu dùng vật liệu đá. Không đổi collider/NavMesh/ID/gameplay sau 44 checks. **Ảnh Editor cuối phản ánh màu mới; ảnh Game View bên dưới thuộc lượt 44 checks trước chỉnh palette**, giữ riêng để không gọi ảnh cũ là kết quả hình mới.

## Ảnh Game View của lượt kiểm controller và Continue

![P1 trong Play Mode](images/c2-approved-game-p1-2026-11-08.png)
![P2 trong Play Mode](images/c2-approved-game-p2-2026-11-08.png)
![P3 trong Play Mode](images/c2-approved-game-p3-2026-11-08.png)
![P4 trong Play Mode](images/c2-approved-game-p4-2026-11-08.png)
![P5 trong Play Mode](images/c2-approved-game-p5-2026-11-08.png)

## Ảnh Editor

Ảnh Editor diễn tả hình học, có thể hiện visual chờ runtime ẩn. Ảnh tổng là **cutaway**, tạm ẩn vỏ/trần ngoài khi chụp để nhìn tuyến. Chỉ ảnh `c2-approved-game-*` mới là Game View trong Play Mode.

![P1](images/c2-approved-p1-2026-11-08.png)
![P2](images/c2-approved-p2-2026-11-08.png)
![P3](images/c2-approved-p3-2026-11-08.png)
![P4](images/c2-approved-p4-2026-11-08.png)
![P5](images/c2-approved-p5-2026-11-08.png)
![Tổng tuyến dạng cutaway](images/c2-approved-overview-2026-11-08.png)

## Còn lại để nghiệm thu chương đầy đủ

Hoàn thiện các model cuối trong danh sách thiếu; chơi tay liên tục để đánh giá hình/camera, chuông, né hai khe, giao chiến, boss 200HP/Focus 1,5s/choáng 4s/trần 60 damage, phục dựng/ba câu Linh Thần và nhịp 10–15 phút. Chưa có bản Windows hoặc benchmark toàn tuyến cho bố cục mới. Các báo cáo/build ngày 06/11 thuộc bản map trước, không dùng làm chứng cứ nghiệm thu map vòng.
