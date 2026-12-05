# Bộ mẫu duyệt giao diện C1–C2 — 19/11/2026

## Đã duyệt và áp dụng — 26/11/2026

Người dùng đã duyệt cả ba mẫu. Giao diện thực tế đã được áp lên `PF_AppRootUI.prefab`, menu chính và scene C1/C2; các hình bên dưới vẫn là **bản concept**, còn ảnh Play Mode sau đây là kết quả đã chạy trong Unity 6000.4.8f1 ở 1920×1080:

| Màn | Ảnh áp dụng |
| --- | --- |
| Menu chính | [Bản vẽ đã duyệt](images/main-menu-proposal-2026-11-26.png) · [Trong Unity](images/main-menu-applied-title-2026-11-26.png) |
| HUD C1 | [Xem ảnh](images/ui-applied-02_HangLinhMach-hud-2026-11-26.png) |
| HUD C2 | [Xem ảnh](images/ui-applied-03_GiengTroiChimLac-hud-2026-11-26.png) |
| Túi đồ C2 | [Xem ảnh](images/ui-applied-03_GiengTroiChimLac-inventory-2026-11-26.png) |
| Cài đặt C1 | [Xem ảnh](images/ui-applied-02_HangLinhMach-settings-2026-11-26.png) |

Mã UI đổi ở `HudBars.cs` và `InventoryPanel.cs`; sprite có `.meta` ở `Assets/_Project/UI/Approved/`; cách áp scene/prefab nằm ở `SourceAssets/Tools/ApplyApprovedUI.cs`. Hai [probe C1](reports/UI_Approved_Runtime_02_HangLinhMach_2026-11-26.txt) và [C2](reports/UI_Approved_Runtime_03_GiengTroiChimLac_2026-11-26.txt) xác nhận túi 12 ô, mở/đóng Túi đồ và Cài đặt, icon Túi sơ cứu, Focus ring và các slider Master/Music/SFX. Đã kiểm bằng Play Mode, chưa kiểm Windows build hoặc tỷ lệ màn hình khác 16:9. Những câu “chưa áp” bên dưới mô tả trạng thái lúc vẽ concept ngày 19/11.

## HUD trong game

![Mẫu HUD trong cảnh C1](images/c1c2-hud-proposal-2026-11-19.png)

Đây là **ảnh đề xuất**, chưa áp vào Canvas Unity. Ảnh nền lấy từ lượt kiểm hình An ở C1 **trước bản sửa hướng model ngày 19/11**; góc nhìn nhân vật trong ảnh không đại diện cho camera chơi hiện tại. Dòng mục tiêu “Vườn Rêu” chỉ minh họa trạng thái nhiệm vụ, không khẳng định đó là mục tiêu đang hoạt động tại vị trí chụp.

## Bố cục đề xuất

| Vị trí | Nội dung | Dữ liệu hiện có |
|---|---|---|
| Trái trên | Ba thanh Máu, Thể lực, Đèn Sen; icon và trị số tách rõ | `HudBars` đọc `PlayerVitals`, `PlayerStamina`, `LanternController` |
| Phải trên | Tên khu, mục tiêu ngắn, tiến độ mảnh | `ChapterAreaBanner` và quest tracker theo scene |
| Tâm màn | Tâm ngắm mảnh màu vàng ngọc; vòng Focus chỉ sáng khi đang chiếu | `LanternController.IsFocusing`, scanner hiện hành |
| Trái dưới | Ô nhanh Túi sơ cứu, số lượng, phím Q; gợi ý I mở túi | `HudBars`/`InventoryService`; giữ ID `item_thuoc_mau` |
| Phải dưới | Gợi ý chuột phải Focus và E tương tác, tự ẩn khi không phù hợp | Gợi ý hiện hành của đèn và `InteractionScanner` |

Hình dùng nền đá xanh tối bán trong suốt, viền đồng khắc tiết chế và chữ màu ngà để đọc trên hang sáng/tối. Khi duyệt, bước triển khai sẽ chỉnh từng nhóm uGUI hiện có theo anchor/resolution của C1–C2, giữ các ref, ID, logic nhiệm vụ và túi đồ. Mẫu này chưa chứng nhận độ đọc ở mọi tỷ lệ màn hình hay trạng thái combat.

## Túi đồ

![Mẫu Túi đồ](images/c1c2-inventory-proposal-2026-11-19.png)

Lưới 12 ô và vùng mô tả/chế đặt cạnh nhau để thấy rõ Lá cẩm, Linh chi, Túi sơ cứu và mảnh cổ vật. Số lượng 3/3/2/1 trong ảnh chỉ là ví dụ bố cục; runtime phải lấy `InventoryService` và điều kiện chế hiện có, không phát sinh vật phẩm. Nút Chế tạo dùng cơ chế túi đang có theo từng chương.

## Cài đặt khi tạm dừng

![Mẫu Cài đặt](images/c1c2-settings-proposal-2026-11-19.png)

Giữ đúng ba thanh âm lượng Tổng/Nhạc/Hiệu ứng, độ nhạy chuột, chất lượng, toàn màn hình và Trở lại. Mức 60%/30%/70% và 0,15 trong ảnh là ví dụ hiển thị; giá trị thật lấy từ `SettingsService`.

Ba ảnh dùng cùng một ngôn ngữ màu và nét viền để duyệt trước khi triển khai. Sau khi được xác nhận, áp phong cách cho HUD, túi, nhật ký, tạm dừng/cài đặt và menu hiện có; kiểm kích thước 16:9 cùng các tỷ lệ màn hình khác. Chưa có thay đổi runtime UI trong lượt này.
