# Nguồn đồ họa và âm thanh C2 —06/11/2026

**Checkpoint lửa11/11:** dùng lại `WoodLog.fbx` từ A16 Survival Pack — Quaternius và ba material `Fire_Wood`, `Fire_Ash`, `Particle_Fire` đã có trong art C1. Tạo bố trí/hạt lửa mới trong scene C2, không nhập nguồn ngoài; đèn sen A21 tại hai checkpoint được ẩn, nguồn và đèn của An vẫn giữ. [Hình và kiểm chứng](C2_BELL_FIRE_REPAIR_2026-11-11.md).

**GLB do người dùng cung cấp11/11:** `chinese_bell_optimized.glb` thay hình ba chuông câu đố; `abstract_peacock_feather.glb` thay ba lông bệ; `3_great_feathers_pack.glb` cung cấp ba biến thể cho 13 lông sàn. GLB gốc giữ ở `SourceAssets/Models/C2UserGLB_2026-11-11/`, FBX/texture/material/prefab dẫn xuất ở `Assets/_Project/Art/Chapter02Approved/UserGLB/`. Chưa có tác giả/URL/LICENSE đủ xác nhận quyền phân phối; không gán giấy phép suy đoán. [SHA-256, chuyển đổi và ảnh](C2_USER_GLB_REVISION_2026-11-11.md).

**Follow-up10/11:** dùng lại A11 `Plant_2.fbx` làm cụm Lá cẩm tím, A10 `Doors_RoundArch_Covered.fbx` cho hai cánh cửa đúng hướng, mesh chuông/lông C2 sẵn có để thêm vòng khắc/quả lắc/lông xếp quạt. Clip choáng Hắc Ảnh C2 dẫn xuất từ `Shadow_Stunned.anim` của C1 thành override riêng; không sửa controller C1. Vòm ra A10 và material ngọc đã có. Không nhập nguồn ngoài hoặc phát sinh giấy phép mới cho lượt sửa này. [Ảnh và bằng chứng](C2_FOLLOWUP_2026-11-10.md).

**Phản hồi mỹ thuật08–09/11:** đèn sen dùng FBX `MC_10003` và atlas256px từ RAR A21 sẵn có, nguồn giữ ở `SourceAssets/Models/C2Lotus_A21/`; RAR không kèm tác giả/URL/LICENSE nên hồ sơ này còn thiếu, không gán license theo suy đoán. Cổng ra dùng A10 `Arch_Round_RoundColumn.fbx`; Lá cẩm dùng A11 `Plant_2.fbx`. Bệ dùng chân/cột A10 và mặt đồng **ndnguyen3d, CC BY4.0**, material/atlas1K riêng; ghi công và URL theo [hồ sơ Đông Sơn](DONGSON_DRUM_WORKLOG.md). A22/A24 cũ giữ inactive tại các vị trí được thay. Không tải thêm asset ngoài. [Chi tiết và ảnh](C2_ART_FEEDBACK_2026-11-08.md).

**Cột gió hiện hành 15/12/2026:** hiệu ứng tự làm của project ở `Art/Chapter02Approved/JadeWind`, không dùng asset ngoài. Game không còn chứa Vefects; đoạn dưới giữ làm lịch sử.

**Cột gió được duyệt08/11:** Wind VFX URP của **Vefects**, lấy đúng release [v1.0.0 chính thức](https://github.com/vefects/Free-Unity-VFX/releases/tag/v1.0.0). Áp dụng **Vefects Free Asset License**, không phải CC0; giữ LICENSE trong vendor và hồ sơ tải. Bản C2 dẫn xuất từ Flows/Trails/Tree Leaves/Dust Specs, trắng ngọc xoắn nhẹ hướng lên, lá/bụi mỏng ở chân. Nguồn và derivative được bỏ qua Git theo điều khoản không mirror asset editable công khai; mã authoring/credit/hướng dẫn tái nhập giữ trong repo. [Hồ sơ, SHA và kiểm chứng](C2_WIND_VEFECTS_WORKLOG.md).

**Bổ sung08/11:** người dùng yêu cầu sử dụng ZIP bia Chùa Hiến. Bản nguồn/ZIP ở `SourceAssets/Models/ChuaHienStele/`, SHA256 `de93f6efd4e985cf5f2c98bb65b0fc748753bec6157bb265e06325e1f5fdaf8a`; chưa có tác giả/URL/LICENSE trong gói, chưa xác nhận license cụ thể. Dẫn xuất nối đỉnh/giảm lưới/LOD, dùng atlas nhúng GLB thu1K, không dùng JPEG rời khác UV. Cổng hai cánh từ A10 `Doors_RoundArch_Covered.fbx` (Quaternius/CC0 theo credit pack hiện có); FirstAidKit từ **A16 Survival Pack — Quaternius** thay hình vật phẩm hồi máu và icon. Bệ cuối dùng lại A24 C1. Cột gió Vefects chỉ là nguồn chờ duyệt, chưa nhập. [Chi tiết](C2_USER_REVISION_2026-11-08.md).

Chỉ dùng bộ đã có trong dự án và nội dung tự tạo; không tải hoặc mua asset trong lượt7.

| Nguồn | Cách dùng trong C2 |
| --- | --- |
| A09 Mines and Cave Set | Các khối đá, trụ đá và vách xa. Giữ bản nguồn; fit ở nhóm trang trí, không thêm collider vào tuyến chơi |
| A10 Ultimate Modular Ruins Pack — Quaternius | Cột nhà sàn, trụ đậu, lan can, lát đá. CC0 theo hồ sơ asset hiện có |
| A11 Ultimate Stylized Nature Pack — Quaternius | Cây cọ, bụi, cỏ, đá theo cụm; dùng vật liệu URP của bản mẫu C1. Giữ license/tệp nguồn của bộ đã nhập |
| A16 Survival Pack — Quaternius | FirstAidKit làm icon Túi sơ cứu và model xem trước phần thưởng P4 từ08/11; giữ item ID và công thức. Chai A17 là hình ở mốc dựng cũ |
| A22/A24 do người dùng nhập | Bản FBX tối ưu của cổng và bệ từ lượt C1. Dùng lại, không sửa source |
| Fog Particles đã nhập | Vật liệu URP bản sao ở C1 cho các hạt gió/lửa nhỏ; giữ nguồn/giấy phép theo hồ sơ C1 |
| Đồ họa tự tạo trong dự án | Mesh vách kín với UV theo mét, mái cong, chuông, lông chim, cổ vật mặt trời, tạo hình Chim Lạc và bố cục HUD. Không tuyên bố đây là phục dựng kiến trúc/lịch sử |
| Âm thanh tự tạo trong dự án | `SourceAssets/Tools/c2_audio.py`: gió, tiếng chuông tổng hợp, tiếng chim cách điệu, hai vòng âm nhạc. Không dùng mẫu thu ngoài hoặc gọi đây là bản thu nhạc cụ truyền thống |
| Nguồn C1 dùng lại | Music/SFX/UI AudioMixer, tiếng UI/nhặt đồ/đòn đánh; [hồ sơ C1](CHAPTER01_ASSET_CREDITS.txt) |

Người dùng xác nhận A22/A23/A24 lấy từ Sketchfab free. Chưa có URL từng model/tác giả/giấy phép cụ thể trong thư mục nhập; giữ trạng thái hồ sơ này, không gán nhãn CC0 cho ba mẫu. Bản Windows lượt7 là development build để thử cục bộ, không phải công bố phát hành.

Giữ `.meta` và GUID của asset cũ. C2 chỉ dùng bản sao material/mesh/audio do dự án quản lý; không đổi pipeline hoặc vật liệu C1 để đạt màu C2.

## Map vòng theo concept đã duyệt — 08/11/2026

Tiếp tục tái dùng A09/A10/A11, bệ/cổng và đạo cụ C2 đã có. `Chapter02Approved` chứa mesh UV dẫn xuất riêng, trần hang hư cấu, material C2 và texture `Limestone_Painted_1K.png` được giảm chi tiết/tương phản từ `Chapter01Expanded/Textures/MossyRock_Tileable_1K.jpg`; giữ nguồn/credit texture theo hồ sơ C1, không gán tác giả mới cho texture gốc. Thạch nhũ High/Low lấy từ `Chapter01GiengTroi`. Bề mặt sàn nhà dùng lại `Floor_Standard_Half.fbx` A10. Không tải/mua pack hoặc nhập một model chim bên ngoài trong lượt dựng map này.

FBX Chim Lạc `Guardian_v01` từ lượt thử trước vẫn là bản thử, không gắn làm model boss cuối. Ba ứng viên chim cũ đã bị người dùng loại. [Model cần bổ sung](C2_MISSING_MODELS.md), [bản dựng/bằng chứng](C2_APPROVED_WORLD_WORKLOG.md).
