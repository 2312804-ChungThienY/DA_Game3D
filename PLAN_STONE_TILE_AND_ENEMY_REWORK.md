# Kế hoạch thay khối đá nâng và quái vật nhỏ — Chương 3, Chương 4

Bắt đầu 16/12/2026. Nguồn: PDF "Kế Hoạch Thay Thế Khối Đá Nâng & Quái Vật Nhỏ Việt Nam" (5 trang, 3 hình). Hình gốc đã trích ra `docs/qa/c34_enemy_tile/ref/`.

## Danh sách thay thế

| Mẫu mới | Hình tham chiếu | Thay cho (tên thật trong scene) | Tên trong PDF |
| --- | --- | --- | --- |
| Khối đá nâng 2 × 2, mặt trống đồng | Hình 1 | `Tile_P1_1..2`, `Tile_P2_1..3`, `Tile_P3_S1..4`, và 3 ô của C4 | `Tile_Base` |
| Khối đá nâng 2 × 2, 3 × 2 có chỏm Ấn Núi | Hình 1, góc phải | `Tile_P4_W1..3`, `Tile_P4_L1..3`, các ô đấu trường P5 | `Tile_Base`, `Tile_P4_L*` |
| Nghê Đá Hộ Vệ, 1,1 m | Hình 2.1, 3.1 | `HoVeDaNho_C3_1..2` | `Enemy_SmallGolem` |
| Hổ Đá Sơn Thần, 1,2 m | Hình 2.2, 3.2 | `HacAnh_C3_1..2` | `Enemy_Shadow_C3` |
| Ma Trảo Thủy Ngầm, 1,6 m | Hình 2.3, 3.3 | `HacAnhNuoc_C4_1..3` | `Enemy_WaterShadow` |
| Ma Trảo Vỏ Đá (4 mảnh giáp rời) | Hình 2.3 | `HacAnhVoDa_C4_1..2` | `Enemy_RockShadow` |

Bốn prefab và `Tile_Base` nêu trong PDF không có trong dự án: quái và ô đất nằm thẳng trong scene. Vì vậy giữ nguyên các GameObject đó, chỉ thay lớp hình con.

## Phải giữ nguyên

Tên, ID, tọa độ, `BoxCollider`, `NavMeshObstacle`, `EarthTile`, `EnemyBrain`, `EnemyHealth`, `NavMeshAgent`, các `ED_*` (máu, sát thương, tốc độ, hồi đòn), điểm tuần tra, `WaterShadowAmbush`, `ArmorShellReceiver`, nhân vật An, Chương 1 và Chương 2.

## Giai đoạn

- [x] 1. Kiểm tra dự án, sao lưu scene vào `SourceAssets/SceneBackups/C34FolkRework/Before_2026-12-16/`
- [x] 2. Khối Đá Nâng Đông Sơn – Tản Viên: 19 ô ở C3, 3 ô ở C4
- [x] 3. Ba model quái và biến thể Vỏ Đá
- [x] 4. Rig, trọng số, hoạt ảnh 30 FPS
- [x] 5. Prefab, Animator, vùng đánh, VFX trong Unity, gắn vào hai scene
- [x] 6. Kiểm tra hình và gameplay trong Play Mode
- [ ] Chơi tay toàn tuyến, build Windows, đo FPS

## Số liệu

| Asset | Tam giác | Texture | Clip (khung hình, 30 FPS) |
| --- | --- | --- | --- |
| Khối đá (mỗi loại) | 12.400–12.600; LOD1 1.500–1.600; chỏm núi 1.150 | 1K | — |
| Nghê Đá | 4.100 | 1K | Move 24, Attack_Slam 42, Stun 30, Death 30 |
| Hổ Đá | 3.850 | 1K | Move 20, Attack_Slash 34, Stun 24, Death 28 |
| Ma Trảo | 2.970 gồm mặt nạ; giáp thêm 620 | 1K | Emerge 30, Move 30, Attack_Swipe 36, Death 30, ArmorBreak 12 |

Mỗi con có thêm clip `Idle` và `Hurt` không nằm trong PDF, vì AI có lúc đứng yên và lúc trúng đòn.

## Chỗ PDF khác với gameplay hiện có

| Điểm | Cách xử lý |
| --- | --- |
| Choáng của Nghê | PDF yêu cầu có. Trước đây tắt, nay bật, 4 giây |
| Choáng của Hổ | 4 giây giảm còn 3 giây theo PDF |
| Tầm đánh của Ma Trảo | Vùng đánh dài 2,5 m theo PDF. Máu, sát thương, hồi đòn giữ nguyên |
| Vùng đánh của Hổ | Hộp 1,8 × 1,2 m theo PDF |
| Thời gian báo đòn | Giữ mốc cũ của `ED_*` (Nghê 1,0 giây; Hổ và Ma Trảo 0,4 giây). Clip tự đổi tốc độ để khung va chạm rơi đúng mốc |
| Tốc độ đuổi | PDF ghi gấp 1,3 lần tuần tra. Game đang là 1,59, giữ nguyên |
| Choáng của Ma Trảo | PDF không nêu. Giữ như cũ là không choáng; clip `Stun` có sẵn nhưng chưa dùng |
| Ô đấu trường P5 | Kích thước thật 2,5 × 2 m nên dùng khối 3 × 2 thu còn 0,833 |
| Chỏm Ấn Núi trên ô đi được | Nhô lên ở mức 2 khi ô trống, rút xuống khi An đứng lên. Không có va chạm |

## Asset miễn phí

Không dùng asset ngoài. Model, texture, rig, clip và VFX đều tự dựng bằng script trong `SourceAssets/C3C4/Folk/`. Âm thanh dùng lại bảng `SoundCue` có sẵn.

## Dựng lại

1. Blender 5.2, trong `SourceAssets/C3C4/Folk/`: `sh run.sh tile.py`, `sh run.sh nghe.py` (tương tự `ho.py`, `matrao.py`), `sh run.sh anim.py nghe|ho|matrao`. Chỉ sửa mảnh vỡ: `sh run.sh manh.py nghe|ho`. Texture VFX: `python fx_tex.py`.
2. Unity: menu `Tools/Chapter 3-4/Folk/1. Build assets`, mở scene 04 hoặc 05, chạy lệnh cài đặt cùng menu, rồi lưu scene.

## Bằng chứng

- Ảnh so với PDF: `docs/qa/c34_enemy_tile/sosanh_*.jpg`. Ảnh gốc: `blender/`, `unity/`.
- Số đo trong Play Mode: `docs/qa/c34_enemy_tile/unity/probe_04_ThanhDaSonTinh.txt`, `probe_05_SongNgamThuyTinh.txt`. Đo lại bằng `FolkVisualProbe.Run()` khi Play thẳng scene.
