# Nguồn và giấy phép asset — Chương 3 và Chương 4

Lập 15/12/2026. Áp dụng cho `04_ThanhDaSonTinh.unity` và `05_SongNgamThuyTinh.unity`. Lượt này **không tải asset ngoài nào mới**.

## Tự tạo trong dự án

| Asset | Nguồn | Ghi chú |
| --- | --- | --- |
| 61 model FBX, gồm Rết Đá, Thuồng Luồng, tượng Sơn Tinh, tượng Thủy Tinh | `SourceAssets/C3C4/Tools/c34_kit.py`, bản Blender `SourceAssets/C3C4/Blender/C34_Kit.blend` | Dựng bằng script, theo hình và kích thước trong hồ sơ PDF |
| Texture `T_C34_*` (đá, đồng, vảy, gỗ, tinh thể, rêu) | `SourceAssets/C3C4/Tools/make_textures.py` | Nhiễu thủ tục, không dùng ảnh ngoài |
| Hạt, tia sáng, caustics, HUD C3/C4 | `Assets/_Project/Editor/C34ArtLibrary.cs`, `C34Hud.cs` | HUD dùng lại vài sprite đã có trong bộ UI của dự án |

## Dùng lại từ Chương 1 và Chương 2 (không sửa nguồn)

| Asset | Tác giả / nguồn | Giấy phép theo hồ sơ dự án | Dùng ở |
| --- | --- | --- | --- |
| Ground037 (A15) | ambientCG, https://ambientcg.com/view?id=Ground037 | CC0 | Đáy hồ, bùn C4 |
| Ghost (A08 Ultimate Monsters) | Quaternius, https://quaternius.com/packs/ultimatemonsters.html | CC0 | Hắc Ảnh, Hắc Ảnh Nước, Hắc Ảnh Vỏ Đá |
| Giant Monster Model Golem | Kevin Iglesias, Unity Asset Store 278960 | Unity Asset Store EULA, không phải CC0 | Hộ Vệ Đá Nhỏ (tỷ lệ 0,6, material riêng) |
| Gỗ lửa trại (A16 Survival Pack), cây Lá cẩm (A11 Nature Pack) | Quaternius | CC0 | Checkpoint, điểm nhặt Lá cẩm |
| Cụm nấm Linh chi | Bản đang dùng trong C2 | Theo hồ sơ C1/C2 | Điểm nhặt Linh chi |
| Noto Sans | Google / Noto | SIL OFL | Chữ HUD |

## Lớp hình hang động 16/12/2026

Mesh `Models/Rework/R_*.fbx`, texture `T_C34R_*` và material `M34R_*` do dự án tự sinh bằng Blender và Python trong `SourceAssets/C3C4/Rework/`. Không dùng asset ngoài.

## Hồ sơ giấy phép còn thiếu

Cần bổ sung trước khi phát hành bản game. Không suy đoán giấy phép cho các mục này.

| Asset | Còn thiếu | Dùng ở |
| --- | --- | --- |
| Shader nước AURW (Phantom Studios) | Chưa tìm thấy URL và giấy phép trong tài liệu dự án hoặc thư mục gói | Toàn bộ mặt nước C4 |
| Fog Particles | URL và giấy phép của gói | Sương đáy vực P2 C3 |
| Bệ A24 `pillar_04` | Tải từ mục miễn phí của Sketchfab; thiếu URL, tác giả, giấy phép | Chân bệ vấn đáp |
| Bia Chùa Hiến | Gói ZIP không có tác giả, URL, giấy phép | Bia đá ở các phòng |
