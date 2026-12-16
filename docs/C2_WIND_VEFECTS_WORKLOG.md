# C2 — cột gió Vefects trắng ngọc — 08/11/2026

> **Đã thay ngày 15/12/2026** bằng hiệu ứng tự làm `PF_C2_JadeWind` (xem PROJECT_STATUS). Tài liệu này chỉ còn giá trị lịch sử; không cài lại Vefects.

Người dùng duyệt **“Vefects, gió trắng ngọc xoắn nhẹ”** và yêu cầu tiếp tục thực hiện. Phạm vi là hình ảnh bảy cột gió C2; giữ cơ chế nâng, collider, ID, năng lực, điều kiện puzzle/công cụ trùm và save.

## Nguồn đã lấy

- [Wind VFX Unity URP — Vefects](https://vefects.itch.io/wind-vfx-unity-urp).
- Bản lấy thực tế từ [GitHub chính thức, release v1.0.0](https://github.com/vefects/Free-Unity-VFX/releases/tag/v1.0.0). Bộ tổng 771.687.002 byte; công cụ đọc HTTP ranges để chỉ lấy `URP/Vefects_Wind_VFX_6000_URP.unitypackage`, **55.331.283 byte**, SHA256 `3ff2f1f94c439d400db68c332347d6a0d751ca916df060fafa8747c1f69dd178`. Trang itch.io trả429 ở lượt tải tự động; không thanh toán/gửi thông tin cá nhân.
- Chỉ phần `Assets/Vefects/Wind VFX URP/VFX/`: 97 asset/folder entries, 87 tệp nội dung, giữ metadata/GUID. Không có GUID xung đột theo AssetDatabase khi nhập. Không nhập scene, script demo, UPM hoặc ProjectSettings. Gói lọc nén khoảng2,5MiB; không phải số đo build/runtime.
- [Giấy phép nguồn](https://raw.githubusercontent.com/vefects/Free-Unity-VFX/v1.0.0/LICENSE.txt), lưu cùng gói tại `SourceAssets/Vendor/VefectsWind/LICENSE.txt` và trong thư mục vendor đã nhập. Cho dùng/chỉnh trong game cá nhân/thương mại; không cho mirror nguồn editable/unitypackage lên kho công khai. `.gitignore` loại đúng thư mục vendor và bản dẫn xuất WindVefects; mã dựng, metadata nguồn và credit vẫn được lưu. Không suy license này thành CC0 hoặc Asset Store EULA.

## Bản C2

Mã authoring: `Assets/_Project/Editor/Chapter02WindVefectsSetup.cs`. Dùng bốn prefab nguồn `VFX_Wind_Flows_01`, `VFX_Wind_Flows_Trails_01`, `VFX_Wind_Debris_Tree_Leaves_01`, `VFX_Wind_Dust_Specs_01`. Tạo material/prefab riêng dưới `_Project/Art/Chapter02Approved/WindVefects`, giữ nguồn. Shader Vefects URP được giữ cho transparency/flow; không ép các hạt sang URP Lit của vật thể đặc.

Prefab gốc phát gió ngang trên box100m; bản C2 đổi sang phát trong tiết diện cột, mô phỏng local, chuyển động đi lên và xoay quanh Y. Dải trắng ngọc mỏng, trail xoắn nhẹ; lá và bụi có vòng đời ngắn ở chân. Hiệu ứng nằm dưới `WindColumn.visual` hiện hữu, bù scale của cylinder cũ; cylinder/particle cũ chỉ tắt visual, không xóa root/collider. Không thêm script runtime hoặc collider vào hiệu ứng.

## Tái tạo trên máy khác

Nguồn vendor và derivative là tệp local theo license. Khi chuyển dự án riêng sang máy khác, cần sao chép riêng cả thư mục vendor và `WindVefects` dẫn xuất cùng `.meta`/LICENSE để giữ các GUID mà scene đang tham chiếu; chỉ clone Git sẽ chưa có các tệp này. Có thể lấy lại gói chính thức bằng `SourceAssets/Tools/fetch_vefects_release.py`, kiểm LICENSE, kiểm GUID bằng `C2WindGuidCheck.cs`, rồi `extract_vefects_wind.py` và refresh AssetDatabase. Các helper C# ngoài Assets chạy qua Unity CLI `script eval_file` trong đúng Editor của project. Mã authoring tạo material/prefab dẫn xuất khi dựng từ bản scene trước lượt thay gió. Lệnh Apply chỉ dành cho scene C2 sạch **chưa có** visual Vefects; không chạy lại lên cảnh đã dựng và không chạy builder chương cũ để khảo sát.

## Kiểm chứng

- [Dựng và đối chiếu trước/sau](reports/C2_WindVefects_2026-11-08.json): **9 kiểm tra, 0 lỗi**; bảy root visual/world refs, ID, transform, collider nguyên cấu hình, liftSpeed/hoverTopY và điều kiện mở đều giữ nguyên. Chỉ lưu scene03. Bản trước lượt thay gió ở `SourceAssets/SceneBackups/C2Approved/BeforeVefectsWind/`.
- [Editor Play Mode](reports/C2_WindVefects_PlayMode_2026-11-08.json): **49 kiểm tra đạt, 0 lỗi kiểm tra, 0 lỗi runtime**. Kiểm cả bảy nguồn/renderer; puzzle và công cụ bật/tắt visual đúng; trigger P1 thật nâng An; frame/time thật tiến lên và cùng hạt còn sống dịch chuyển lên cao; giới hạn hạt hoạt động; restore trạng thái chưa giải/chưa có công cụ tắt visual. Save cá nhân chính/bak/tmp không bị ghi. Có fixture world/ability và cô lập AI, không giả lập phím nhảy/đáp hoặc chiến đấu toàn chương.
- [Ảnh camera Editor 0](images/c2-wind-vefects-0-2026-11-08.png), [ảnh 1](images/c2-wind-vefects-1-2026-11-08.png) ở hai mốc mô phỏng khác nhau; [Game View khi An được nâng](images/c2-wind-vefects-game-2026-11-08.png). Tăng vừa alpha/số vệt và góc xoắn sau ảnh đầu để đọc trên nền đá sáng; không tăng độ đục thành ống kín.
- Compile hoàn tất không lỗi; Console hiện hành không có error/warning sau lượt Play. Không chạy build Windows mới, đo frame time hoặc nghiệm thu toàn tuyến trong lượt này; không tuyên bố FPS/dung lượng build từ ảnh.
