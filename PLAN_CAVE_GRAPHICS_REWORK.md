# Kế hoạch cải tạo đồ họa hang động — Chương 3 & Chương 4

Bắt đầu 16/12/2026. Nguồn: PDF "Hướng Dẫn Cải Tạo Đồ Họa Hang Động Cổ Kính – Sơn Đoòng" (4 trang, 3 hình). Scene: `04_ThanhDaSonTinh`, `05_SongNgamThuyTinh`.

## Hiện trạng cần bỏ

Ảnh trước khi sửa: `docs/qa/c34_cave_rework/before/` (22 góc nhìn người chơi, 10 phòng).

| Lỗi | Nơi gặp |
| --- | --- |
| Tường gạch lặp mô-đun 2 × 4 m, phẳng, góc 90° | Cả 10 phòng |
| Sàn lưới vuông 2 × 2 m, đường kẻ thẳng hết phòng | Cả 10 phòng |
| Khối hộp trơn (vách cầu thang, mép vực, hốc tránh, bệ, gờ) | C3 P2–P5, C4 P1–P5 |
| Rune dán phẳng, khối rune là hộp nhẵn | C3 P1–P5, C4 P2, P3 |
| Trần là vài tảng đá rời, thạch nhũ là khối tinh thể | Cả 10 phòng |
| Gần như không có rêu, dương xỉ, nước đọng | Cả 10 phòng |
| Ánh sáng đều một tông cam (C3) hoặc một tông lam (C4) | Cả 10 phòng |

## Cách làm

1. Giữ mọi collider, trigger, script, vị trí. Lớp hình cũ bị thay chỉ tắt `MeshRenderer`; hình mới nằm ở gốc riêng `C34_CaveRework`, không collider.
2. Vách + vòm hang: một trường khoảng cách 3D cho cả chương (Blender + numpy). Đá lấn tối đa khoảng 0,25 m trong tầm người, lấn mạnh phía trên đầu và ở góc.
3. Tường cổ: từng viên đá rời có cạnh sứt, chỉ hiện ở chỗ đá tự nhiên chưa nuốt.
4. Sàn: phiến đá đa giác không đều, khe đất, phiến mất, vũng nước nông; mặt trên không cao hơn collider.
5. Khối rune: mesh đẽo thô, rune khắc lõm thật, đáy rãnh phát sáng `#F28C28`.
6. Rêu `#224825` / `#4D7C38` là mesh có độ dày; dương xỉ, rêu treo, rễ cây, địa y.
7. Ánh sáng: khe vòm teal lạnh + lửa cam ấm, URP Fog, bụi hạt, reflection probe cho vũng nước.

Công cụ: `SourceAssets/C3C4/Rework/` (Blender, texture), `Assets/_Project/Editor/C34CaveRework.cs` (Unity), `Assets/_Project/Editor/C34ReworkAudit.cs` (ảnh trước/sau, so dấu vân tay gameplay). Bản sao lưu scene: `SourceAssets/SceneBackups/C34CaveRework/Before_2026-12-16/`.

Tài nguyên: tự dựng và tự sinh texture 1K. Thư viện tải ngoài trong Blender (Poly Haven, Sketchfab, Poly Pizza) đang tắt.

## Trạng thái từng phòng

Ảnh cùng góc nhìn: `docs/qa/c34_cave_rework/before/` và `after/`. Cả 10 phòng có cùng lớp hình: vách và vòm karst, đá xếp cổ, sàn phiến nứt, rêu, dương xỉ, rễ, nhũ đá, vũng nước, đá tảng. Cột giữa chỉ ghi phần riêng của phòng.

| Phòng | Phần riêng | Ảnh đã đối chiếu |
| --- | --- | --- |
| C3 P1 Cổng Thành Đá | 2 khối rune, 3 phiến rune, 1 khe trời | `c3_p1_a`, `c3_p1_b`, `rune_monolith` |
| C3 P2 Mỏ Cột Núi | 3 khối rune, 1 phiến rune, 4 bệ lửa có muội khói, vách vực đá xếp | `c3_p2_a`, `c3_p2_b` |
| C3 P3 Sân Dáng Núi | 4 khối rune, 3 bệ lửa, 5 phiến rune | `c3_p3_a`, `c3_p3_b` |
| C3 P4 Hầm Hộ Vệ | 6 khối rune, 1 phiến rune, 3 bệ lửa, hành lang đá lăn | `c3_p4_a`, `c3_p4_b`, `c3_p4_c` |
| C3 P5 Điện Sơn Tinh | 4 khối rune đấu trường, 4 bệ lửa; giữ vòng trống đồng và tượng | `c3_p5_a`, `c3_p5_b` |
| C4 P1 Bến Ngầm | Kè đá quanh hồ, đá ẩm | `c4_p1_a`, `c4_p1_b` |
| C4 P2 Cửa Van | 1 khối rune, nhũ chảy hai bên hồ | `c4_p2_a`, `c4_p2_b` |
| C4 P3 Đền Ngập | 2 khối rune, tường đền nhiều tầng | `c4_p3_a`, `c4_p3_b` |
| C4 P4 Thác Ngược | Vách dọc cầu; giữ thác ngược và đèn tím | `c4_p4_a`, `c4_p4_b` |
| C4 P5 Điện Thủy Tinh | Sàn vành khăn quanh hồ, vòm cao; giữ xích và tượng | `c4_p5_a`, `c4_p5_b`, `c4_p5_c` |

C4 không có bệ đuốc vì phòng gốc không có; nguồn ấm là lửa trại sẵn có.

## Kết quả kiểm

- [x] Góc vuông đã bo bằng đá tảng và karst ở 10 phòng
- [x] Vách, vòm, nhũ đá, rêu, dương xỉ, địa y, sàn nứt, vũng nước ở 10 phòng
- [x] Rune khắc lõm phát cam ở mọi ô đất cũ, không thêm ô mới
- [x] Ánh sáng lạnh và ấm; bệ lửa đá có muội khói ở C3
- [x] Collider không đổi: C3 176, C4 172
- [x] Bot Play Mode đạt: C3 108, C4 153 phép kiểm
- [ ] Chơi tay toàn chương
- [ ] Build Windows và đo FPS 1080p theo tuyến

## Dựng lại

1. Đổi hình: `sh SourceAssets/C3C4/Rework/run.sh build_rooms.py c3` (hoặc `c4`), `sh SourceAssets/C3C4/Rework/run.sh build_kit.py x`.
2. Mở scene 04 hoặc 05, chạy menu `Tools/Son Doong/C3-C4/Ap lop hinh hang dong co`, gọi `C34CaveRework.BakeProbes()`, rồi lưu scene.
3. Nếu dùng lệnh `Rebuild scene 04/05`, phải chạy lại bước 2, vì lệnh đó xóa mọi gốc `C34_*`.

4. Lối đi mở rộng và phiến mũi tên: `sh SourceAssets/C3C4/Arrow/run.sh arrow.py`, `python SourceAssets/C3C4/Rework/patch_passages.py`, dựng lại phòng như bước 1, rồi menu `Mui ten: 1. Dung prefab`. Trong scene gọi `C34PassageArrows.Widen()` trước bước 2 và menu `Mui ten: 2. Dat vao scene dang mo` sau bước 2. Đổi vị trí phiến ở `SourceAssets/C3C4/Arrow/placement.json`, sau đó dựng lại phòng để mặt lát được khoét theo. Nếu đổi collider (như `Widen`), bake lại NavMesh của scene vào asset `*_NavMesh.asset` hiện có.
