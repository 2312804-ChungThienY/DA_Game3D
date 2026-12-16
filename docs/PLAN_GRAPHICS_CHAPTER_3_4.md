# Kế hoạch đồ họa Chương 3 & Chương 4

Ngày lập: 15/12/2026. Nguồn: PDF "Hồ Sơ Kỹ Thuật Sản Xuất Đồ Họa 3D – Chương 3 & Chương 4 (Sơn Đoòng)" (30 trang), `spec/chapters/C3_Son_Tinh.md`, `spec/chapters/C4_Thuy_Tinh.md`, `docs/ART_BIBLE.md`.

Cập nhật trạng thái: 15/12/2026, sau lượt dựng và đối chiếu. Ảnh nghiệm thu ở `docs/qa/c3c4/`.

Trạng thái: `Chưa làm` · `Đang làm` · `Xong (Editor)` = đã có trên đĩa và kiểm trong Editor · `Bị chặn` = có lý do ghi rõ.

## 0. Kết quả đọc hồ sơ

- PDF có 21 chú thích hình, nhưng **chỉ 11 hình có ảnh thật**: Hình 1, 7, 13–21. Mười hình phối cảnh phòng (Hình 2–6, 8–12; các trang 4, 6, …, 22) là ảnh hỏng trong PDF: mỗi trang chỉ có biểu tượng ảnh lỗi 14×16 px và chú thích. Bố cục phòng vì vậy dựng theo chữ trong PDF, bản đồ toàn tuyến Hình 1/7 và bảng tọa độ trong spec C3/C4.
- Các mâu thuẫn và cách xử lý:

| Điểm | Hình | Chữ / ràng buộc | Chọn |
| --- | --- | --- | --- |
| Thuồng Luồng | Hình 7, 17, 20 vẽ sừng hươu, mặt rồng | §6.1: không sừng hươu, không 4 chân | Theo chữ: đầu rắn nước, mõm thuôn, vây mang tím lam, không sừng |
| Thanh máu trùm | Hình 21 có hai đầu rồng ở hai mép | Chống lai tạp văn hóa | Đổi sang khung đồng hoa văn Đông Sơn (răng cưa, vòng tròn tiếp tuyến) |
| Mái đền nước | Hình 15 có đầu đao cong vút | Mái cong thanh mảnh kiểu đình | Mái hai dốc võng nhẹ, đầu hồi hơi cong, không đầu đao |
| Nhân vật trong Hình 20/21 | Nhân vật nữ | Giữ An nam | Chỉ lấy bố cục HUD và hiệu ứng |
| Miệng hang P5 | — | Spec: 1 hang/tường (N/E/S/W); PDF: 2 hang Đông + 2 hang Tây | Theo PDF (ưu tiên hồ sơ kỹ thuật). Ghi lại để spec C3 cập nhật khi làm gameplay |
| Vực P2 | PDF: z = 7..13 (tọa độ trong phòng) | Spec: Z 17..23 (tọa độ tuyệt đối) | Theo spec; hai số cùng vị trí tương đối |
| Tổng chiều dài | PDF "khoảng 125 m" | Spec C3 Z −8..94, C4 Z −8..96 | Giữ tọa độ spec; kích thước từng phòng khớp PDF |
| Bảng màu | §2 và Hình 13 dùng hai bộ mã hơi khác nhau | — | §2 là màu chính; Hình 13 là màu phụ cho trim |

## 1. Hiện trạng dự án (đã kiểm 15/12/2026)

- Unity 6000.4.8f1, URP 17.4.0. MCP Unity (DA_Game3D@0ec78a6876d97ed9) và Blender 5.2.3 (addon 2.7) đã kết nối. Cảnh mở: C1 `02_HangLinhMach`, không dirty, không ở Play Mode.
- Lúc lập kế hoạch chưa có scene 04/05, script C3/C4 hay asset C3/C4. Nay đã có scene và asset; script gameplay vẫn chưa có.
- Tài nguyên dùng lại:
  - `Template_Chapter.unity`: GameSession, PrototypeRig + An, UI, Directional Light, Global Volume.
  - Prefab dùng chung: CheckpointAltar, LoreStele, QuizPedestal, ItemPickup, ChapterExit, KillZone.
  - Golem Kevin Iglesias (`GiantModel01_Flat`), A08 Ghost.
  - Texture A15 Ground037 và Shader Graph nước Phantom Studios AURW. A14/A09 đã cân nhắc nhưng không dùng.
  - Fog Particles (sương đáy vực P2 C3).
- Tốc độ An: prefab 3,5/5,5; scene C2 override 5/7,5. Hồ sơ yêu cầu 5/7,5, nên scene 04/05 dùng override như C2. **Không sửa prefab.**

## 2. Quy ước sản xuất

- Blender: mét, Apply All Transforms, xuất FBX Forward −Z / Up Y, Apply Unit + Apply Transform, lưới 1/2/4 m, vát 0,04–0,08 m. Mesh tĩnh và mesh động/rời xuất riêng. Vật lớn có `_LOD0` (100%) và `_LOD1` (40–50%) để Unity tự tạo LODGroup.
- Nguồn Blender: `SourceAssets/C3C4/Tools/c34_kit.py` (script dựng toàn bộ kit) và `SourceAssets/C3C4/Blender/C34_Kit.blend`.
- Unity:
  - FBX: `Assets/_Project/Art/Chapter03_04/Models/`
  - Material: `Assets/_Project/Materials/Chapter03_04/`
  - Prefab: `Assets/_Project/Prefabs/Environment/Chapter03_04/`
  - Công cụ dựng: `Assets/_Project/Editor/C34ArtLibrary.cs`, `C34SceneBuilder.cs` (C3), `C34SceneBuilderC4.cs` (C4), `C34Hud.cs`, `C34QaCapture.cs`. Menu `Tools/Son Doong/C3-C4 Graphics`. Lệnh dựng **ghi đè** scene 04/05, nên chỉnh tay trong scene sẽ mất nếu chạy lại.
- Material dùng URP Lit; nước dùng Shader Graph AURW với material riêng. Đá ướt dùng Specular workflow để giữ smoothness 0,75–0,85 mà không chói. Texture đá, đồng, vảy, gỗ, tinh thể và rêu tự tạo bằng `SourceAssets/C3C4/Tools/make_textures.py` (1K; 2K cho trùm, tượng).
- Không sửa asset C1/C2, prefab An hoặc prefab dùng chung. Scene 04/05 **chưa thêm vào Build Settings**: `EditorBuildSettings.asset` đang có thay đổi của người dùng, và gameplay C3/C4 chưa có.
- Phạm vi gameplay: đây là lượt đồ họa. Ô đất, đền nước, bè, cần gạt, cửa van, trùm và quái được dựng hình, đặt đúng tọa độ và tách mesh động, nhưng **chưa có script cơ chế C3/C4** (RuneTile, WaterBody, boss AI…). Những phần đó thuộc spec C3/C4 và cần lượt lập trình riêng.

## 3. Danh mục và trạng thái

### Giai đoạn 1 — Kiểm tra
| # | Hạng mục | Trạng thái |
| --- | --- | --- |
| 1.1 | Đọc 30 trang PDF + 11 hình có ảnh | Xong |
| 1.2 | Kiểm tra Unity/Blender/git, template, asset tái dùng | Xong |

### Giai đoạn 2 — Bộ mô-đun và đạo cụ dùng chung (Blender → FBX)
| # | Model (ID) | Kích thước / yêu cầu | Trạng thái |
| --- | --- | --- | --- |
| 2.1 | Wall_Straight_2x4 (C3, trim núi) / Wall_Flooded_2x4 (C4, trim sóng) | 2 × 4 × 0,6 m | Xong (Editor) |
| 2.2 | Wall_Corner_90 | 0,6 × 4 m | Xong (Editor) |
| 2.3 | Arch_Gateway_4m (C3) / Arch_Water_Sluice (C4) | cửa ≥ 2,5 m | Xong (Editor) |
| 2.4 | Column_Pillar_Stone / Column_Water_Pillar | 0,8 × 4 m | Xong (Editor) |
| 2.5 | Stairs_Stone_2m / Canal_Stairs | bậc ≤ 0,3 m | Xong (Editor) |
| 2.6 | Floor_Tile_2x2 (thường / rune) | 2 × 2 m | Xong (Editor) |
| 2.7 | Bridge_Stone_Walkway | rộng 3,5 m | Xong (Editor) |
| 2.8 | RuneTile 2×2 và 3×2 (P4) và 2,5×2 (P5) | cao 2,5, chìm 2,2, vát 0,08, 2 slot | Xong (Editor) |
| 2.9 | BoulderChute_P4 + Boulder (Icosphere sub 2, rãnh núi) + 7 mảnh vỡ | máng 3,2×3,2×1,5; đá R 1,2 | Xong (Editor) |
| 2.10 | Ấn Núi, Ấn Núi Lớn, 3 mảnh Vành Núi, Vành Núi phục dựng | Hình 14 | Xong (Editor) |
| 2.11 | Gate_P3 (cổng đá 2 cánh) | Hình 14 | Xong (Editor) |
| 2.12 | Relief 2 trạng thái 6×3,5×0,3 (núi C3, đền C4) | nét sáng tách 0,02 m | Xong (Editor) |
| 2.13 | Ngọc Nước, Ngọc Triều, 3 mảnh Vành Sóng, Vành Sóng phục dựng | Hình 15 | Xong (Editor) |
| 2.14 | WaterShrine 1,4×2,2×1,4 + 6 cánh sen rời | mái cong Việt Nam đơn giản | Xong (Editor) |
| 2.15 | Raft 3×0,4×3 (8 khúc gỗ + phiến đá) | pivot mặt nước | Xong (Editor) |
| 2.16 | Cửa Van 6×5×0,8 (khung + tấm trượt Y) | Hình 15 | Xong (Editor) |
| 2.17 | Cần gạt A/B (thân + tay xoay trục X rời) | Hình 15 | Xong (Editor) |
| 2.18 | Key_DenNgap + ổ khóa | Hình 15 | Xong (Editor) |
| 2.19 | Thuyền độc mộc cổ mắc cạn | Hình 15 | Xong (Editor) |
| 2.20 | Xích đồng cổ (mắt xích lặp) | P5 C4 | Xong (Editor) |
| 2.21 | Chậu lửa đá, thạch nhũ, cụm tinh thể tím hồng | — | Xong (Editor) |

### Giai đoạn 3 — Môi trường C3 `04_ThanhDaSonTinh`
| # | Phòng | Trạng thái |
| --- | --- | --- |
| 3.1 | P1 Cổng Thành Đá 16×16, y 0, tường 8 m, khe sáng, cổng vòm bắc | Xong (Editor) |
| 3.2 | P2 Mỏ Cột Núi 12×20, vực 6 m, sương đáy vực, 4 chậu lửa, 3 ô cầu | Xong (Editor) |
| 3.3 | P3 Sân Dáng Núi 14×14, y −2, bậc hạ, phù điêu, 4 ô 2-0-1-2, Gate_P3 | Xong (Editor) |
| 3.4 | P4 Hầm Hộ Vệ + Hành Lang Đá Lăn + sân cuối | Xong (Editor) |
| 3.5 | P5 Điện Sơn Tinh 18×18, y −4, sàn trống đồng R 6, 4 hang + 4 ô, khu thờ bậc 1,2 m | Xong (Editor) |
| 3.6 | Vỏ hang, trần, khe sáng, KillZone, Lá cẩm ×3, Linh chi ×3 | Xong (Editor) |

### Giai đoạn 4 — Môi trường C4 `05_SongNgamThuyTinh`
| # | Phòng | Trạng thái |
| --- | --- | --- |
| 4.1 | P1 Bến Ngầm: hồ 2,5 m, thuyền, bến, đảo, bè, 3 vạch ngấn nước | Xong (Editor) |
| 4.2 | P2 Hồ Cửa Van: cửa van 6×5, bậc đá, đáy cuội bùn, cần gạt A/B, bè 2 | Xong (Editor) |
| 4.3 | P3 Đền Ngập: 2 tầng, hố 3 m, 2 cống lưới, lan can, mái cong, gian dưới/trên | Xong (Editor) |
| 4.4 | P4 Thác Ngược: cầu 24×3,5, kênh phát quang, 4 cột nước ngược | Xong (Editor) |
| 4.5 | P5 Vực Thuồng Luồng: hồ R 7, lối vòng 3 m, 4 xích, đảo đền, cầu lên điện thờ | Xong (Editor) |
| 4.6 | Vỏ hang, thạch nhũ, tinh thể, rêu phát quang, Lá cẩm ×3, Linh chi ×3 | Xong (Editor) |

### Giai đoạn 5 — Trùm, quái, tượng
| # | Hạng mục | Trạng thái |
| --- | --- | --- |
| 5.1 | Boss_RetDa: Head 1,2×1,0×1,4 (2 càng), BodySegment ×8 (1,0×0,9×1,0, 1 cặp chân), Tail; khe cam phát sáng; thực tế 3.790 tris cho 3 mẫu, 10.020 khi ghép đủ | Xong (Editor) |
| 5.2 | Boss_ThuongLuong: Head 1,4×1,1×1,8 (không sừng), 10 đốt 1,1→0,4 m vây lưng, TailFin; thực tế 2.940 tris cho 3 mẫu, 10.032 khi ghép đủ | Xong (Editor) |
| 5.3 | Tượng Sơn Tinh / Thủy Tinh 1,6×3,8×1,6, đế 0,9 m 2 cấp, LOD 6k/2,5k | Xong (Editor) |
| 5.4 | Hộ Vệ Đá Nhỏ = Golem C1 ×0,6, material đá nâu cam rêu (prefab variant/material riêng) | Xong (Editor) |
| 5.5 | Hắc Ảnh Nước = A08 Ghost, material bóng ướt 0,85 + phát sáng lam | Xong (Editor) |
| 5.6 | Hắc Ảnh Vỏ Đá = A08 Ghost + 4 mảnh giáp đá rời (giáp là object cạnh Ghost, chưa gắn vào xương) | Xong (Editor) |

### Giai đoạn 6 — Material, ánh sáng, VFX, HUD
| # | Hạng mục | Trạng thái |
| --- | --- | --- |
| 6.1 | Material C3: đá vôi #4B4E4B, đất cổ #665544 (R 0.75), rêu #54683B, rune #F28C28, cảnh báo #D94A26 | Xong (Editor) |
| 6.2 | Material C4: đá ướt #1F2D33, #333A3A (S 0.75–0.85), rêu #27A89E, tinh thể #B82E7A, ngọc #3CE3E6, đồng #C99D52, nước | Xong (Editor) |
| 6.3 | C3: Ambient #383A36, Linear Fog #2B2E2C 22–70 m, đèn lửa cam, bụi đá | Xong (Editor) |
| 6.4 | C4: Ambient #16202C, Exp Fog #111E28 0,022, caustics | Xong (Editor) |
| 6.5 | VFX: rune sáng, bụi nâng ô đất, máng lóe đỏ, đá vỡ, sóng nước, thác ngược, giọt nước, hòa giải lửa–nước | Xong (Editor) |
| 6.6 | HUD C3/C4: lời nhắc ô đất 0/1/2, thanh máu trùm + cảnh báo hang rung, mực nước + "Nước sắp dâng" | Xong (Editor) |

### Giai đoạn 7 — Đối chiếu
| # | Hạng mục | Trạng thái |
| --- | --- | --- |
| 7.1 | Ảnh chụp từng phòng đặt cạnh Hình 1/7 (không có Hình 2–6, 8–12) | Xong (Editor) |
| 7.2 | Kiểm Console, collider, kích thước An, rơi xuyên sàn | Xong (Editor) |
| 7.3 | Danh sách asset và giấy phép | Xong (Editor) |

## 4. Trở ngại đã biết

- Mười hình phòng trong PDF bị hỏng (xem §0).
- Không có tài khoản Asset Store trong phiên này. Các gói mục 8.1/8.2 của PDF (Viking Village, Altar Ruins, P&W Temple, Ancient Pots, Wooden Row Boat, Simple Stylized Water, Cartoon FX Remaster, Quaternius Dungeon/Medieval, Kenney Castle Kit, ambientCG/Poly Haven) **không được tải**. Các đối tượng tương ứng được dựng mới trong Blender hoặc dùng asset có sẵn trong dự án.
- Không có texture vẽ tay: bề mặt dùng texture thủ tục tự tạo, cộng hoa văn dựng nổi trong mesh.
- Benchmark hiệu năng trên bản build chưa nằm trong lượt này.

## 5. Kết quả kiểm (15/12/2026, Unity 6000.4.8f1, Editor)

| Phép kiểm | Kết quả |
| --- | --- |
| Biên dịch, Console | 0 lỗi C# khi dựng và trong Play Mode hai scene; chỉ có thông báo ngắt kết nối của MCP |
| Material/script thiếu | 0 / 0 ở cả hai scene |
| An | Không sửa prefab; trong Play Mode C3: 1,8 m; đi 5, chạy 7,5, nhảy 1,2 |
| Tuyến C3 | Di chuyển CharacterController của An bằng script qua P1→P2, P3, P4→P5 tới điện thờ: không kẹt, không rơi. Đoạn vực P2 cần ô đất nên không đi |
| Tuyến C4 | Tương tự trong từng phòng; dừng đúng ở Cửa Van P2 và cổng P3 vì hai cửa đang đóng. Phía sau cửa đi thông tới điện Thủy Tinh. Đoạn bè P1 và P2 không đi |
| Tải cảnh C3 | 1.172 renderer, khoảng 622 nghìn tam giác LOD0 toàn cảnh, 53 đèn (3 có bóng), 10 LODGroup |
| Tải cảnh C4 | 1.317 renderer, khoảng 860 nghìn tam giác LOD0 toàn cảnh, 92 đèn (1 có bóng), 18 LODGroup |

Chưa kiểm: bản Windows build, khung hình trung vị/P95, chơi tay bằng bàn phím và chuột, NavMesh.
