# Hướng An khi Focus và mẫu HUD — 19/11/2026

**Cập nhật 26/11:** người dùng đã thử trong Game View và xác nhận W + Focus không còn làm An đi ngược ở C1/C2. Cả ba mẫu UI cũng đã được duyệt và [áp dụng vào Unity](UI_HUD_PROPOSAL_2026-11-19.md). Các giới hạn và câu chờ xác nhận bên dưới là ảnh chụp kết quả tự động ngày 19/11, trước phản hồi người dùng.

## Sửa hình nhân vật

Người dùng thấy An đi ngược khi giữ Focus ở cả C1 và C2. Trong Play Mode C1, gương mặt An đang quay ngược hướng tiến của actor dù `An_HumanVisual` trong prefab có yaw 180°: tích vô hướng từ tâm đầu tới mắt với `actor.forward` là **−0,862**. Chỉnh thử yaw visual về 0° trong Play Mode cho giá trị **+0,866**, dao vẫn ở xương tay phải; khoảng cách tay trái–`LanternSocket` giảm từ **0,661 m** xuống **0,246 m** ở pose được đo.

Đã sao lưu prefab/meta vào `SourceAssets/AnHumanBackups/2026-11-19/`, sau đó đổi đúng `An_HumanVisual.m_LocalRotation` về identity trong `PF_An_Prototype.prefab` bằng Unity Editor. Diff so với backup là **một dòng quaternion**; không sửa hoặc lưu scene C1/C2. Play Mode sau sửa: C1 faceDot **+0,864** ở frame 587, C2 faceDot **+0,864** ở frame 616; cả hai vẫn ở trạng thái Idle và giữ Avatar Humanoid. Trong Edit Mode bind pose của FBX có thể nhìn ngược, vì phép sửa này căn hướng **khi Animator chạy**; cần duyệt model bằng Game View.

## Chuyển động thực và giới hạn kiểm

Input asset gán W vào nhánh `up` của `Move`, S vào `down`, RMB vào `Focus`. `PlayerMotor.Move()` dùng hướng camera cho di chuyển và chỉ đổi tốc độ từ 3,5 m/s xuống 2 m/s khi Focus; tại spawn C1, camera forward và yaw forward trùng nhau (dot **1,000**). Không có nhánh đảo hướng do Focus trong mã hiện tại. C2 có luồng gió boss đẩy 4 m/s trong đòn Gust, lớn hơn tốc độ Focus 2 m/s, nhưng đây không giải thích phản hồi người dùng ở C1.

Đã thử đưa Game View lên focus và gửi W qua bàn phím ảo; phiên Editor tự động hiện `Application.isFocused=false`, nên `InputReader.GameplayActive=false` và phép thử này **không thể đo quãng đường W + RMB**. Vì vậy chưa xác nhận phần *tọa độ di chuyển* đã hết ngược qua thao tác thật; cần người dùng thử trong Game View đang có focus hoặc gửi một clip ngắn nếu còn xảy ra. Không đổi điều khiển, camera, gió boss hoặc save khi chưa có bằng chứng của nhánh lỗi này.

Sau thử nghiệm, Editor trở về `00_Boot.unity` sạch, Play tắt, ngoài Prefab Stage; compile không lỗi và Console hiện thời 0 lỗi/0 cảnh báo. Lịch sử Console có lỗi cũ khi đóng C1: bốn `WorldAudio_Door` chưa được dọn, cũng đã ghi ở các lượt trước; không liên quan quaternion prefab.

## HUD chờ duyệt

[Bộ ba ảnh mẫu HUD/Túi đồ/Cài đặt](UI_HUD_PROPOSAL_2026-11-19.md) đã có để người dùng xem. Chưa chỉnh Canvas hay code UI; sẽ triển khai vào uGUI C1/C2 sau khi người dùng xác nhận hình.
