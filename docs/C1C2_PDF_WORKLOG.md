# Nhật ký dựng C1–C2 theo hồ sơ PDF

Nguồn chuẩn: `Ho_So_Ky_Thuat_3D_Blender_Chuong_1_va_Chuong_2_Son_Doong.pdf` (32 trang, 34 hình; hình tách ở `SourceAssets/C1C2/ref/`).
Scene gốc trước khi sửa: `SourceAssets/SceneBackups/C1C2_PDF_20261217/`.

| Nhóm | Trạng thái | Nguồn | Unity |
|---|---|---|---|
| A. Bốn sinh vật + 38 clip | đã gắn vào scene | `SourceAssets/C1C2/Creatures/*.py`, `*_anim.blend` | `Editor/C12CreatureSetup.cs`, `Prefabs/Chapter01_02/Creatures` |
| B. Đạo cụ C1 | đã gắn, 107 vật | `SourceAssets/C1C2/Env/c1_props.py`, `kit12.py` → `C1_Kit.blend` | `Editor/C12CaveProps.cs` |
| B. Đạo cụ C2 | đã gắn, 75 vật | `c2_props.py`, `c2_statue.py` → `C2_Kit.blend` | `Editor/C12CaveProps2.cs` |
| C. Cảnh quan C1 Khu 1–5 | đã gắn, NavMesh nướng lại | `c1_cave.py`, `base12.py` | `Editor/C12CaveRework.cs` |
| C. Cảnh quan C2 P1–P5 | đã gắn, NavMesh nướng lại | `c2_cave.py` | `Editor/C12CaveRework.cs` |
| Texture | xong | `tex12.py` (tự sinh, không dùng ảnh ngoài) | `Art/Chapter01_02/Env/Textures` |

## Cách chạy lại

1. `sh SourceAssets/C1C2/Creatures/run.sh <hacanh|hove|nem|chimlac>.py all`, rồi `*_anim.py`, rồi `lod_manh.py` (LOD1 và mảnh vỡ).
2. Unity: `Tools/Chapter 1-2/Creatures/1. Build assets`, mở scene 02 hoặc 03, `2. Install in open C1-C2 scene`.
3. Môi trường: trong `SourceAssets/C1C2/Env` chạy `sh run.sh c1_cave.py`, `c2_cave.py`, `c1_props.py`, `c2_props.py`; đổi `Tag` trong `C12CaveRework.cs` để Unity nhập lại FBX; mở scene 02 hoặc 03, gọi `C12CaveRework.Apply()` rồi `C12CaveRework.BakeNav()`, lưu scene.
4. Đi hết tuyến: Play thẳng scene 02 gọi `PlaytestBot.Run("c1r")` (`"c1r5"` chỉ Khu 5), scene 03 gọi `"c2r"` (`"c2r5"` chỉ P5). Bot ghi đè save: sao lưu trước.
5. Đo khung hình: Development Build, chạy `SonDoong.exe -c12bench <tệp kết quả>`.
6. Kiểm sinh vật: Play scene 02/03 rồi gọi `C12CreatureProbe.Run()`; ảnh và số đo ở `docs/qa/c1c2_pdf/play/`.

## Quyết định

- Giữ FSM, ID, collider, NavMesh, checkpoint; chỉ thay lớp hình và chỉnh số theo bảng của PDF (máu, sát thương, thời điểm trúng).
- Địch C1–C2 dùng định nghĩa riêng ở `Data/Chapter01_02/` để không ảnh hưởng C3–C4.
- `StoneGuardian.slamAtFists`, `EnemyProjectile.arcGravity`, `BossChimLac.windCrescent` là trường mới, mặc định tắt: scene khác chạy như cũ.
- C2 giữ cao độ gameplay hiện có (0/5/9/13/18 m) vì save, cột gió và NavMesh phụ thuộc vào đó; PDF ghi 0/9/13/15/16/18 m.
- Cầu P4 rộng 4 m và cột đậu cao 6 m theo collider sẵn có (PDF: cột 4,2 m).
- Thềm thờ Khu 5 cao 1,8 m theo hình H10; bàn thờ, tượng và `CP_KimQuy` nâng theo, ID giữ nguyên.
- Collider mới nằm ở `World_Geometry/C12_Colliders`, lớp Environment để NavMesh tính đến.
- Chuông và bia Chùa Hiến người dùng từng đưa vào nay bị tắt hình, vẫn còn trong scene; thay bằng chuông Đông Sơn và bia không có chữ Hán theo PDF.

## Kiểm 15 điểm (17/12/2026)

| # | Điểm | Kết quả |
|---|---|---|
| 1 | Tỷ lệ 1 đơn vị = 1 m | Đạt; An 1,8 m đi lọt mọi cửa, cầu, thang trong lượt bot |
| 2 | Sàn C1 bằng phẳng | Đạt; thềm thờ Khu 5 lên bằng bậc, không cần nhảy |
| 3 | Không thang dựng đứng | Đạt; lên cao bằng cột gió, nhà sàn có bậc đá |
| 4 | Không chi tiết Hoa/Nhật, không chữ Hán | Đạt theo mắt nhìn; hoa văn Đông Sơn, bia Chùa Hiến đã tắt hình |
| 5 | Chất lượng hang | Đạt theo mắt nhìn, đối chiếu H04–H10, H17–H24 |
| 6 | Hộ Vệ đánh tay không | Đạt |
| 7 | Chim Lạc hai trạng thái | Đạt |
| 8 | Không vòng đỏ trên nền | Đạt, đo bằng `C12CreatureProbe` |
| 9 | 30 FPS, clip độc lập, có đòn cận của Hắc Ảnh Ném | Đạt |
| 10 | Đọc rõ khi tắt Bloom | Đạt theo mắt nhìn, tắt toàn bộ hậu kỳ: `unity/env/nb*.jpg`, `nc*.jpg` |
| 11 | URP Lit | Đạt cho bề mặt rắn; tia sáng, thác, hạt và chữ dùng Unlit |
| 12 | Giữ FSM | Đạt |
| 13 | HUD | Đạt |
| 14 | LOD và từ 60 FPS | Đạt; số đo dưới |
| 15 | Giấy phép | Mesh và texture mới tự dựng; không thêm nguồn ngoài |

Development Build Windows, 1920×1080, RTX 2050, i5-12450H, quay camera 360° ở 12 điểm (`build/fps.txt`): C1 trung vị 8,1 ms (124 FPS), P95 10,3 ms; C2 9,2 ms (109 FPS), P95 12,1 ms; nặng nhất P3 11,4 ms, P95 13,8 ms.
