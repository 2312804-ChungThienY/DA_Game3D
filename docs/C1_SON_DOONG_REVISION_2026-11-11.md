# C1 Hàng Linh Mạch — lượt bổ sung hang Sơn Đoòng và đồng bộ vật phẩm, Hắc Ảnh — 11/11/2026

## Bổ sung: đồng bộ đèn sen và nguyên liệu với C2 — 11/11/2026

Đã lưu riêng scene `02_HangLinhMach.unity`. Trước khi sửa, C1 sạch, Editor ở Edit Mode và không có Prefab Stage. Bản sao trước lượt đồng bộ ở `SourceAssets/SceneBackups/C1SonDoong/BeforeMatchC2Visuals_2026-11-11/02_HangLinhMach.unity`.

- Đèn cầm tay của An dùng cùng nhóm **sen A21** và quai đồng đang hiển thị ở C2, thay hình sen tạo bằng mesh cũ. Giữ `LanternController`, socket, đèn chiếu Focus, năng lượng, input và model/rig An. `LotusLanternVisual.actor` của bản C1 trỏ đúng về An C1. Ánh sáng cục bộ đi theo mẫu C2: trắng ngọc ấm, intensity 0,65/range 6. Đèn trên bệ nhận ở Trại Giếng Trời cũng dùng mẫu A21, căn theo bệ cũ; collider nhặt đèn giữ nguyên.
- **3 Lá cẩm** dùng cùng cây lá bản rộng A11, material xanh và cụm lá tím, cùng ánh sáng gợi ý như C2. **3 Linh chi** dùng cùng cụm ba thân/nón nấm và material của C2. Hình cũ được ẩn, không xóa asset nguồn. Vị trí, ID, trigger nhặt và số lượng giữ nguyên. Các bụi dương xỉ môi trường xung quanh cũng giữ nguyên.
- Chỉ tái sử dụng các asset đã có trong dự án dưới `Assets/_Project/Art/Chapter02Approved/Feedback/` và A11; không tải hay tạo model mới. Scene C2 được mở để đọc/copy visual rồi đóng khi vẫn sạch, không lưu lại.

[Audit Edit Mode](reports/C1_C2_VisualMatch_Audit_2026-11-11.txt) xác nhận A21 ở tay/bệ có kích thước thực và ref actor đúng; 3 Lá cẩm, 3 cụm Linh chi; 7 ID vật phẩm riêng, 7/7 điểm gần NavMesh, 4 checkpoint và 0 collider mới trên visual. Unity 6000.4.8f1 compile thành công; Console không phát sinh lỗi mới trong lượt đồng bộ. Ảnh Editor: [đèn trên tay An](images/c1-c2-match-den-tay-an-2026-11-11.png), [đèn trên bệ](images/c1-c2-match-den-tren-be-2026-11-11.png), [Lá cẩm](images/c1-c2-match-la-cam-2026-11-11.png), [Linh chi](images/c1-c2-match-linh-chi-2026-11-11.png). Chưa chạy Play Mode mới, chơi tay điểm nhặt hoặc Windows build.

## Phạm vi đã lưu

Scene đích: `Assets/_Project/Scenes/02_HangLinhMach.unity`. Trước khi sửa, Editor ở Edit Mode, scene C1 sạch, không có Prefab Stage; bản scene trước lượt sửa nằm tại `SourceAssets/SceneBackups/C1SonDoong/BeforeGameplayArt_2026-11-11/02_HangLinhMach.unity`. Scene C2 và các scene khác không được lưu trong lượt này.

- Vật phẩm hồi máu ở lối trước Hộ Vệ Đá dùng model **FirstAidKit** từ A16 Survival Pack thay cho hình chai. Giữ `Pickup_thuoc_mau_01`, `pickup_thuoc_mau_01`, `item_thuoc_mau`, collider và vị trí. Tên hiển thị Túi sơ cứu, công thức 1 Lá cẩm + 1 Linh chi và hồi 35 máu là cấu hình item đã có từ lượt C2; lượt này chỉ đổi hình trong C1. Mesh FBX nguồn có scale nhập gần 198,94, nên instance được chỉnh theo scale nguồn và đặt đáy cách mặt đường khoảng 1,5 cm; không sửa FBX gốc.
- Giữ **3 Lá cẩm** và **3 Linh chi** ở các điểm nhặt C1 hiện có. Lá cẩm được thêm lá tím từ model A11 hiện có và ánh sáng tím nhẹ; Linh chi thêm ánh sáng hổ phách nhẹ. Không đổi item/pickup ID hay vị trí.
- Hai Hắc Ảnh C1 dùng bản clip choáng lắc thân khoảng ±7° dẫn xuất từ C2 và Animator Override riêng cho C1. Giữ controller gốc và hoạt động AI/chiến đấu; Hộ Vệ Đá không đổi animation.
- Dùng mesh thạch nhũ và đá vôi URP Lit đã có của C1, thêm **40 thạch nhũ** có LOD: 8 ở Vườn Rêu, 8 Điện Trống, 8 Hành Lang Quang, 8 Đàn Kim Quy, 3/3/2 ở ba lối nối còn lại. Đặt theo mái hang bằng raycast, đáy cao hơn 4,8 m so với mặt quy chiếu, không thêm collider, không sửa NavMesh. Trại Giếng Trời và lối nối đầu đã có cụm thạch nhũ trước đó. Đây là cách điệu mỹ thuật lấy cảm hứng từ hang Sơn Đoòng, không phải phục dựng địa chất chính xác.

## Bằng chứng và giới hạn

[Audit Edit Mode](reports/C1_SonDoong_Audit_2026-11-11.txt) sau khi lưu: 7 điểm nhặt và 7 ID riêng; mỗi nguyên liệu 3 điểm; Túi sơ cứu có renderer và kích thước thực, chai cũ ẩn; 2 Hắc Ảnh dùng clip riêng không xoay root; 7 nhóm/40 thạch nhũ LOD, 0 collider mới; 4 checkpoint; 7/7 điểm nhặt gần NavMesh. Unity 6000.4.8f1 biên dịch thành công; Console hiện tại 0 lỗi mới. Hai lỗi lưu C2 trong lịch sử Console đã có từ trước lượt này.

Ảnh chụp bằng camera tạm trong Edit Mode: [Vườn Rêu](images/c1-son-doong-vuon-reu-2026-11-11.png), [Điện Trống](images/c1-son-doong-dien-trong-2026-11-11.png), [Hành Lang Quang](images/c1-son-doong-hanh-lang-quang-2026-11-11.png), [Đàn Kim Quy](images/c1-son-doong-dan-kim-quy-2026-11-11.png), [Túi sơ cứu](images/c1-son-doong-tui-so-cuu-2026-11-11.png), [Lá cẩm](images/c1-son-doong-la-cam-2026-11-11.png). Đây là ảnh kiểm hình từ Editor, chưa phải góc camera chơi thật.

Chưa chạy Play Mode mới, chơi tay toàn tuyến, Windows build hoặc benchmark trong lượt này. Vì không đổi collider, điểm nhặt, checkpoint, AI, ID hay NavMesh, kiểm tra Edit Mode xác nhận cấu trúc nhưng chưa chứng minh tương tác E/Q và độ đọc hình dưới camera runtime. C3 chưa có scene/runtime; nguồn Túi sơ cứu là mẫu đã dùng ở C2.
