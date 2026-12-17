# Trùm C1, C2 với ML-Agents — nhật ký làm việc

Cập nhật 17/12/2026. Tệp này ghi tiến độ, quyết định và bằng chứng cho lượt "ML-Agents, animation và đấu trường trùm Chương 1, 2". Nguồn ưu tiên: hồ sơ PDF (số liệu) → bản đề xuất Word → ảnh.

## Quyết định

| Việc | Cách làm | Lý do |
|---|---|---|
| Phạm vi ML | Chỉ `StoneGuardian` và `BossChimLac` | Yêu cầu người dùng; quái thường vẫn FSM/NavMesh |
| Vai trò của ML | Chọn chiến thuật; đòn, sát thương, choáng, miễn choáng do lớp điều khiển trùm giữ | Giữ `BossBase`, `FilterDamage`, `BeginStunWindow`, vòng đời trùm |
| Dự phòng | `BossHybridBrain` chuyển sang FSM khi thiếu ONNX, sai đầu vào/ra, lỗi suy luận hoặc NaN | Trận đấu không được dừng vì mô hình |
| Hộ Vệ Đá | 12 quan sát + 7 tia 140°/15 m; 2 trục liên tục + 3 lựa chọn rời rạc; 1.000.000 bước, 2 giai đoạn | Hồ sơ PDF |
| Chim Lạc | 15 quan sát, 5 hành động, 200 máu, giai đoạn 2 khi còn ≤ 100; 800.000 bước | Hồ sơ PDF |
| Báo đòn | Bằng tư thế, vết nứt sáng và âm thanh; không vẽ vòng đỏ trên nền | Yêu cầu người dùng |

## Cách chạy lại

1. Dựng cảnh huấn luyện và bản headless: menu `Tools/Chapter 1-2/Boss ML`.
2. Huấn luyện: `SourceAssets/C1C2/ML/README.md`.
3. Dựng prefab sinh vật: `Tools/Chapter 1-2/Creatures/1`. Dựng bia, linh quang: `Tools/Chapter 1-2/Guides/1`.
4. Mở scene 02 hoặc 03: chạy `Boss ML/3. Install boss arena`, rồi `Guides/2. Place in open scene`. Scene 04, 05 chỉ chạy mục Guides.
5. Nướng lại NavMesh: `C12CaveRework.BakeNav`.

Nếu chạy lại `Environment/Apply cave art to open scene` thì phải chạy lại bước 4, vì lệnh đó dựng lại toàn bộ đạo cụ.

## Kết quả huấn luyện

| Lượt | Bước | Ghi chú |
|---|---|---|
| `StoneGuardianElite_v1` | 1.000.040 | Bản đang dùng |
| `ChimLacElite_v1` | 800.003 | Bỏ: khoảng 13–22% cú lao trong cảnh tập bị chính cột đậu của chim chặn |
| `ChimLacElite_v2` | 800.002 | Bỏ: gần như chỉ lao, không dùng gió và chém cánh |
| `ChimLacElite_v3` | 800.002 | Bản đang dùng; tập với luật tối đa 2 cú lao liên tiếp |

CSV ở `SourceAssets/C1C2/ML/results/`.

## PPO so với FSM

Mỗi dòng 120 trận trong Editor, người chơi là bot theo kịch bản. Trận PPO không có quyết định nào của FSM.

| | Hộ Vệ PPO | Hộ Vệ FSM | Chim PPO v3 | Chim FSM |
|---|---|---|---|---|
| An thắng | 97,5% | 97,5% | 96,7% | 100% |
| Thời lượng trung bình | 24,4 s | 23,6 s | 43,3 s | 43,6 s |
| Số đòn | 957 | 868 | 394 | 277 |
| Tỷ lệ trúng | 34,1% | 34,7% | 29,9% | 30,3% |
| Né rọi đèn | 0 / khoảng 273 | 0 / khoảng 273 | 75/81 | 128/128 |
| Số lần choáng | 164 | 174 | 246 | 311 |

Hộ Vệ PPO chỉ khác FSM ở cách di chuyển (đi vòng 38,1% so với 24,0%). Chim PPO ra đòn nhiều hơn khoảng 42%, nhưng tỷ lệ trúng không hơn FSM.

## Luật thêm sau khi đo

- Hộ Vệ: An đứng ngoài tầm quá 2,5 giây thì trùm phải tiến lại.
- Chim Lạc: tối đa 2 cú lao liền khi gió đã hồi; lùi 2,3 m sau khi đáp để không chồng lên An; cột đậu của chính nó không tính là vật cản.
- Tường chặn cổng trùm không tham gia NavMesh. Năm bia gợi ý C4 dời khỏi lối đi.

## Đã kiểm

- Play Mode Editor, Console 0 lỗi: `c1r`, `c2r5` trọn chương; `c3`, `c4` trọn chương (`c4` 160/160); dự phòng FSM khi thiếu ONNX và khi gỡ ONNX giữa trận; An chết rồi vào lại; An đứng yên. Một lượt `c2r` hỏng ở bước bàn thờ, chạy lại đạt. Quái thường tắt trong `c1r`, `c2r`; chúng được đo riêng bằng `C12CreatureProbe`.
- Windows Development Build, 1920×1080, RTX 2050, i5-12450H, DirectX 12:

| Cảnh | Trung vị | P95 |
|---|---|---|
| C1, 6 điểm | 8,3 ms (120 FPS) | 10,6 ms |
| C1, trận trùm ONNX (87 quyết định, FSM 0) | 7,6 ms (131 FPS) | 8,4 ms |
| C2, 6 điểm | 9,3 ms (107 FPS) | 12,3 ms |
| C2, trận trùm ONNX (7 quyết định, FSM 0) | 9,3 ms (108 FPS) | 10,3 ms |
| C3, đầu chương | 7,5 ms (133 FPS) | 15,0 ms |
| C4, đầu chương | 8,5 ms (117 FPS) | 18,1 ms |

Suy luận lâu nhất từng đo: 11 ms, ở lần đầu của một lượt; hai lượt sau 2,2–3,1 ms.

## Lỗi còn lại: sập lúc đóng game

Sau khi đã nạp scene 02, đóng bản build Windows thì tiến trình kết thúc với mã 0xC0000005 trong `D3D12Core.dll`, kể cả khi đã về menu. Lỗi đến sau khi Unity tắt xong các hệ thống, không xảy ra lúc chơi.

- Bản scene 02 trong Git thoát sạch (2/2); bản trước lượt ML này đã sập (2/2). Lỗi có từ đợt dựng lại môi trường C1 ngày 17/12/2026.
- Scene 03, 04, 05 và menu thoát sạch. Trên scene 02, bỏ `C12_Env` hoặc bỏ nhóm `Lighting` thì hết; bỏ riêng trùm, bia và phiến đá, câu đố, Global Volume hoặc địa hình cũ thì vẫn sập.
- Tắt GPU Resident Drawer hoặc tắt graphics jobs không có tác dụng. `-force-d3d11` và `-force-gfx-direct` thoát sạch (mỗi cách thử 1 lần).
- Thử lại: chạy bản Development Build với `-c12bench <tệp> -c12quit 02_HangLinhMach`.

Đã đo trọn tuyến bằng `-force-d3d11`: thoát mã 0, không exception, trùm vẫn chạy ONNX. C1 6,3 ms (158 FPS), C2 7,3 ms (136 FPS), trận trùm 6,1 và 7,5 ms, đầu C3 5,9 ms, đầu C4 6,7 ms; đều nhanh hơn DirectX 12 trên máy này. Chưa đổi cấu hình dự án vì cần người dùng quyết định.

## Chưa làm

- Chưa có người chơi tay. Chưa chơi trọn chương nào trong bản build.
- Hộ Vệ Đá chưa học né rọi đèn.
