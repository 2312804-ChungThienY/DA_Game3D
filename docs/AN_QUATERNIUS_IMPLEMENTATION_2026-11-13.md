# An dạng người Quaternius — 13/11/2026

Người dùng chọn **Quaternius Universal Base Characters + Modular Character Outfits Fantasy**, diện mạo **nam, tóc đen ngắn**. Đây là mẫu có thể chơi để duyệt hình; gương mặt và chi tiết trang phục khảo cổ Việt Nam vẫn cần nhận xét mỹ thuật.

## Nguồn và bản dẫn xuất

| Nguồn miễn phí | Bản tải thực tế | SHA-256 ZIP | Giấy phép trong ZIP |
|---|---|---|---|
| [Universal Base Characters](https://quaternius.itch.io/universal-base-characters) | `Universal Base Characters[Standard].zip`, 128.968.391 byte | `FDBF1804C90DFC1EA03E992BFF7DA2DFD1A79318E13270A660180F9308455F40` | CC0 1.0, `License_Base_Standard.txt` |
| [Modular Character Outfits Fantasy](https://quaternius.itch.io/modular-character-outfits-fantasy) | `Modular Character Outfits - Fantasy[Standard].zip`, 294.347.394 byte | `C3468B18871CC8C8F05AB14DF7712BAF22CB9F389CBD870BABF130E595187F70` | CC0 1.0, `License_Outfits_Standard.txt` |

Hai ZIP còn ở `SourceAssets/Models/Quaternius/` để dùng cục bộ và được `.gitignore` loại khỏi Git vì mỗi ZIP vượt giới hạn kích thước tệp thông thường. FBX, texture được chọn, hai tệp giấy phép và bản Blender dẫn xuất là phần dự án. `An_Archaeologist_Male_Source.blend` lưu mô hình gốc và mô hình ghép; [FBX dẫn xuất](../Assets/_Project/Art/AnArchaeologist/Models/An_Archaeologist_Male.fbx) có 65 xương, 8 SkinnedMeshRenderer, khoảng 9.498 mặt trước triangulation. Từ Base nam, chỉ lấy đầu/da quanh cổ; ghép với áo, quần, giày `Male_Peasant` và `Hair_SimpleParted`. Bản Base đầy đủ không nằm chồng trong áo. Model nguồn được giữ riêng.

## Tích hợp

- Năm material URP Lit gán da, tay, mắt, tóc đen và đồ vải tông đất; giới hạn texture nhân vật ở 2K. Không sửa texture gốc trong ZIP.
- [PF_An_Prototype](../Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab) giữ root, `CharacterController`, `PlayerMotor`, camera, input, chiến đấu, HP, save và controller `AC_An`. Chỉ đổi `Skeleton` con sang FBX Humanoid; Avatar import báo `isHuman=True`, `isValid=True`. Dao và `BladeTrail` giữ tham chiếu, `KnifeGrip` chuyển vào xương `hand_r`; `LanternSocket` và các Light giữ nguyên.
- Gắn `Bag.fbx` **đã có** trong A17 tại hông làm túi dụng cụ. Sau ảnh Play Mode C2 ngày 14/11 cho thấy túi quá lớn và chắn thân, đã chỉnh về kích thước khoảng 0,30 × 0,18 × 0,30 m, đặt sau hông. Chỉ dùng hình, không thêm inventory/collider hoặc cơ chế mới.
- C1 có override cũ đẩy `KnifeGrip` khỏi bàn tay do xương mới có tỉ lệ nội bộ 100. Đã bỏ đúng ba giá trị override `m_LocalPosition`, lưu riêng scene C1. So với [bản sao lưu scene](../SourceAssets/AnHumanBackups/2026-11-13/02_HangLinhMach.unity), diff chỉ xóa 12 dòng YAML của ba override. C2 không có override này nên không lưu lại scene C2. Checkpoint/NavMeshSurface còn 4/1 ở C1, 3/1 ở C2.

## Kiểm chứng và giới hạn

- Unity 6000.4.8f1: Avatar Humanoid hợp lệ, prefab có 8 renderer nhân vật; [báo cáo rig](reports/An_Quaternius_Rig_2026-11-12.txt), [scene C1/C2](reports/An_Quaternius_Scene_Overrides_Final_2026-11-13.txt).
- Play Mode C1: Animator khởi tạo và trạng thái Idle tiến thời gian; 8 SkinnedMeshRenderer của An hiện đúng, `KnifeGrip` và xương bàn tay phải cùng tọa độ sau sửa. [Báo cáo](reports/An_Quaternius_C1_Play_2026-11-13.txt), [ảnh Game View](images/an-quaternius-c1-play-2026-11-13.png). Trong Play C1, Console báo 0 error/0 warning. Khi dừng và đóng C1 ở phiên Editor trước, Editor báo một lỗi dọn `WorldAudio_Door` của hệ âm thanh cảnh; một lỗi cũ khác về RenderTexture do script chụp thử, không phải runtime An.
- Kiểm tiếp 14/11 trên C2 sau khi chỉnh túi: Avatar hợp lệ, Animator Idle tiến thời gian, `KnifeGrip` trùng bàn tay phải, túi A17 hiện sau hông với bounds khoảng 0,30 × 0,18 × 0,30 m. [Báo cáo Play C2](reports/An_Quaternius_C2_Play_2026-11-14.txt), [ảnh Game View cuối](images/an-quaternius-c2-play-fitted-2026-11-14.png). Console trong và sau Play C2: 0 error/0 warning, compile không lỗi; Editor trở về Boot clean.
- Kiểm retarget Edit Mode trong preview scene riêng: lấy mẫu 7 clip `Idle`, `Walk_N`, `Run_N`, `JumpStart`, `AN_Slash1`, `AN_Roll`, `AN_LanternHold` lên Avatar mới đều thành công và tìm được xương tay/chân. Năm clip đầu làm thay đổi góc xương tay/chân; `AN_Roll` và `AN_LanternHold` đổi vị trí bàn tay nhưng không đổi góc local của hai xương đo tại thời điểm lấy mẫu, nên vẫn cần xem chuyển động thực bằng Game View. [Số đo từng clip](reports/An_Quaternius_Retarget_2026-11-14.txt). Sau phép thử, Boot clean, Play tắt, không ở Prefab Stage; Console 0 error/0 warning, compile không lỗi.
- Chưa chơi tay đủ đi/nhảy/né/đánh trên C1–C2, kiểm xuyên mesh ở mọi clip, kiểm từ camera sau lưng trong build Windows hoặc lấy duyệt mỹ thuật cuối. Mẫu nam này còn nét trang phục fantasy; không gọi là phục dựng khảo cổ lịch sử.
