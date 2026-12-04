# C2 — bia, Túi sơ cứu, cổng và đàn cuối — 08/11/2026

## Phạm vi người dùng đã giao

Dùng `bia-a-chua-hien.zip` cho bia; giữ cơ chế chế của C1; rải khoảng 2–3 nguyên liệu mỗi khu; dùng FirstAidKit của Survival Pack, tên **Túi sơ cứu** theo xác nhận; cửa cuối hai cánh mở chậm; đàn cuối dùng bệ như C1. Cột gió **tìm nguồn trước, chờ duyệt hình**, không mặc định được thay bằng pack mới.

## Các thay đổi trong scene C2

- Năm root `Lore_C2_P1..P5` dùng mesh bia Chùa Hiến dẫn xuất; giữ ID, LoreDefinition, reveal/light và panel đọc. Không biến nội dung văn bia lịch sử thành lời kể C2.
- Nguồn quét GLB: 185.963 mặt, các đỉnh bị tách theo tam giác. Bản dẫn xuất nối đỉnh trùng trước khi giảm lưới: LOD0 **22.256 mặt**, LOD1 **7.790 mặt**, cao khoảng 2,4 m. Atlas **nhúng trong GLB** được chuyển thành nguồn ảnh 1K, material URP Lit hai mặt. JPEG rời trong ZIP có atlas khác, không gắn vào UV của GLB. Nguồn đầy đủ giữ ở `SourceAssets/Models/ChuaHienStele/`.
- Túi I có nút chế, số lượng nguyên liệu và 12 ô có icon. **1 Lá cẩm + 1 Linh chi → 1 Túi sơ cứu**, dùng Q hồi **35 máu**, giữ cooldown và `item_thuoc_mau`. Tên hiển thị/icon đổi; schema save vẫn 4. Checkpoint C2 dùng E để lưu/hồi phục, không mở bảng chế cũ; chế trong túi không tự ghi save.
- Giữ ba pickup cũ, thêm chín pickup có ID riêng vào catalog `WorldIds`: P1/P2/P3/P4/P5 tổng **3/2/2/3/2** nguyên liệu, gồm **6 Lá cẩm + 6 Linh chi**. Vị trí mới lấy trên NavMesh hiện hành; các cây/nấm dùng visual cũ.
- Cổng `c2_door_arena` giữ điều kiện ba mảnh + Lông Gió Lớn và checkpoint trước trùm. Hai cánh dẫn xuất từ **A10 `Doors_RoundArch_Covered.fbx`** trượt sang hai bên trong **2,8 giây**; collider chặn đến khi mở xong. Continue khôi phục tư thế mở ngay, không chạy lại hoạt cảnh. C1 không gắn component mới nên giữ hành vi cửa cũ.
- `RelicAltar_C2` giữ cơ chế trùm → phục dựng → Vấn Đáp; bệ visual dùng **A24 `Pedestal_A24.fbx`** của C1. Không tự bỏ ba câu hỏi cuối hoặc mở C3.

## Nguồn cột gió để duyệt

**Đã duyệt sau lượt này:** người dùng chọn “Vefects, gió trắng ngọc xoắn nhẹ”; xem [triển khai và kiểm chứng mới](C2_WIND_VEFECTS_WORKLOG.md). Bảng dưới giữ kết quả tìm nguồn tại thời điểm trước duyệt, không còn là yêu cầu chờ nhập Vefects.

| Nguồn | Quyền/tương thích theo tác giả | Đề xuất |
| --- | --- | --- |
| [Wind VFX – Unity URP — Vefects](https://vefects.itch.io/wind-vfx-unity-urp), [Asset Store](https://assetstore.unity.com/packages/vfx/wind-vfx-urp-398182) | Miễn phí; Unity6/URP; bản Store theo Standard Unity Asset Store EULA. Trang có ảnh/video xem trước | **Ưu tiên.** Dải gió trắng ngọc xoắn nhẹ hướng lên, chân có lá/bụi mỏng; giới hạn độ đục để thấy An, bệ đáp và tín hiệu quạt gió trùm. Chưa kiểm prefab/clip thực tế hoặc thử trong project |
| [Tornado VFX 3D — soygus](https://soygus.itch.io/tornado-vfx-godot) | Miễn phí dùng cá nhân/thương mại, được chỉnh; không phân phối lại asset. Gói dành cho **Godot**, không phải prefab Unity | Dự phòng tham khảo kiểu xoáy 3D. Cần chuyển shader/hiệu ứng, chưa chọn nhập |
| [Storm & Wind 3D Free — heyheythere](https://heyheythere.itch.io/storm-wind-3d-free) | CC BY4.0, **Godot4**; bản free có gust/strike, không xác nhận có tornado của bản đầy đủ | Tham khảo vệt gió/lá; cần viết lại shader khi chuyển engine, chưa chọn nhập |

Đã loại phương án mua: [Seru Tornado and Portal](https://seruprojects.itch.io/tornado-and-portal-stylized-3d-vfx) có phí; [Limes Nature & Weather](https://limes730.itch.io/stylized-nature-weather-vfx) có mẫu free nhưng chưa xác nhận mẫu free chứa cột gió/tornado. Không gọi các gói đầy đủ này là miễn phí. Bảy `WindColumn` hiện có giữ nguyên collider/ID/hover height trong thời gian chờ duyệt.

## Nguồn, giới hạn và bằng chứng

ZIP do người dùng cung cấp và yêu cầu sử dụng; SHA256 `de93f6efd4e985cf5f2c98bb65b0fc748753bec6157bb265e06325e1f5fdaf8a`. Gói không kèm tên tác giả/URL/LICENSE; hồ sơ nguồn vẫn cần bổ sung, không suy rằng quyền sử dụng là CC0/CC BY. A10/A16 tái dùng theo credit của pack đã nhập; A24 giữ khoảng thiếu nguồn như hồ sơ C1.

Đã lưu bản scene trước lượt sửa tại `SourceAssets/SceneBackups/C2Approved/BeforeUserRevision/`. [Báo cáo dựng và kiểm cấu hình](reports/C2_Approved_user_revision_2026-11-08.json). Hình từ camera Editor: [bia](images/c2-revision-stele-back-2026-11-08.png), [cổng đóng](images/c2-revision-gate-closed-2026-11-08.png), [bệ](images/c2-revision-altar-2026-11-08.png). Ảnh camera Editor không chứng minh tương tác Play Mode, build hoặc hiệu năng.

[Play Mode](reports/C2_UserRevision_PlayMode_2026-11-08.json): **19 kiểm tra đạt, 0 lỗi kiểm tra, 0 lỗi runtime, 1 nhóm bỏ qua**. Đã gọi nút chế thật của UI, nhặt nguyên liệu qua component, kiểm không ghi save khi chế, mở cửa chậm/nhả collider, đọc save gốc và Continue, khôi phục pickup/Túi sơ cứu/cửa mở, chặn bệ khi chưa hạ chim và mở phục dựng với fixture boss đã hạ. Save cá nhân chính/bak/tmp được khôi phục nguyên byte. Có C1 progression fixture và cô lập AI; không phải chơi tay, phím Q/E hay toàn tuyến.

Bỏ qua phép thử hồi35/cooldown dùng đồ do Editor không nhận OS focus; đã xác nhận guard focus ngăn dùng và không trừ đồ, giữ nguyên `PlayerActionState`. Hai lượt thử trước dừng ở khóa trúng đòn/focus được lưu riêng trong report `HurtLockAttempt` và `FocusAttempt`, không gọi các lượt đó là pass. [Ảnh túi từ Play Mode](images/c2-revision-inventory-2026-11-08.png). Compile hoàn tất không lỗi; chưa chạy build Windows mới hoặc đo hiệu năng.
