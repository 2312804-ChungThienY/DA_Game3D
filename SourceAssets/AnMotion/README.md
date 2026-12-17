# Nguồn chuyển động của An

Clip `AN_Slash1`, `AN_Slash2`, `AN_Lunge`, `AN_Roll`, `AN_Death`, `AN_Interact`, `AN_Hit`, `AN_LanternHold` trong `Assets/_Project/Animations/` được dựng từ hai gói của Quaternius, giấy phép CC0 1.0 (`License.txt`):

| Gói | Trang tải | SHA-256 của file zip |
|---|---|---|
| Universal Animation Library [Standard] | https://quaternius.itch.io/universal-animation-library | `cc73fc4e495b82958207316596317a3f40b9fa38065bde1027937452da537724` |
| Universal Animation Library 2 [Standard] | https://quaternius.itch.io/universal-animation-library-2 | `4008ea208a604773a2b2177d965f0f5d3195498b5bf838c3f5785d68e95f2a68` |

Game không cần hai gói này để chạy; chúng chỉ cần khi muốn dựng lại clip. Bản zip để ở `SourceAssets/Models/Quaternius/` trên máy đã dựng và không đưa lên Git vì dung lượng.

## Dựng lại

1. Giải nén `Unity/UAL1_Standard.fbx` và `Unity/UAL2_Standard.fbx` vào `Assets/_Project/Animations/UALImport/`.
2. Chép hai file `*.fbx.meta.txt` ở đây vào cùng thư mục, bỏ đuôi `.txt` (thiết lập Humanoid, Hips = `pelvis`).
3. Trong Unity chọn `Tools > Son Doong > Rebuild An Motion (UAL)`. Nhịp và nguồn từng clip nằm trong `Assets/_Project/Editor/AnMotionSetup.cs`.
4. Xóa thư mục `UALImport`.

Bản clip, controller, prefab và thiết lập avatar trước khi thay ở `SourceAssets/AnMotionBackups/2026-12-15/`.
