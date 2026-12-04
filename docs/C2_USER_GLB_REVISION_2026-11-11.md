# C2 — thay chuông, lông chim và căn vòng cổng — 11/11/2026

## Nguồn và cách nhập

Người dùng cung cấp ba GLB trong thư mục Downloads và yêu cầu dùng trực tiếp cho C2. Bản gốc được sao vào `SourceAssets/Models/C2UserGLB_2026-11-11/`; các FBX và texture dẫn xuất nằm ở `Assets/_Project/Art/Chapter02Approved/UserGLB/`. Không sửa GLB gốc. SHA-256:

| Nguồn | SHA-256 | Dùng trong C2 |
| --- | --- | --- |
| `chinese_bell_optimized.glb` | `bb74225183c36d4dd37f9f5cc14112e6f2a9080732dd215e70fa8b348661210d` | Ba chuông câu đố, gồm chuông đồng và giá gỗ |
| `abstract_peacock_feather.glb` | `e0167d84ed9dc310fd189467e17cc22a09029456ab67c0c53e39bbd7eae61e9f` | Ba lông trên bệ thưởng |
| `3_great_feathers_pack.glb` | `b297f827acddfc0067ea7960c9fdb8d2c263e427cbb50504012cfb210407bc3f` | 13 dấu lông trên sàn, dùng ba biến thể |

Blender 5.2 dùng để tách texture, chuẩn hóa đơn vị/điểm gốc và xuất FBX; vật liệu dẫn xuất là URP Lit. Chuông khoảng 32.326 tam giác. Lông trừu tượng được giảm từ 175.378 xuống 49.102 tam giác, bản nguồn vẫn còn. Ba mẫu lông sàn tổng khoảng 230 tam giác. [Báo cáo nhập](reports/C2_UserGLB_Prepared_2026-11-11.json) và [ảnh nguồn](images/c2-user-source-bell-2026-11-11.png) lưu trong repo. Ba GLB không kèm thông tin tác giả/URL/giấy phép đủ để xác nhận quyền phát hành; hiện chỉ dùng cục bộ theo yêu cầu, cần bổ sung provenance trước khi công bố build hoặc phân phối asset.

## Scene C2

- Giữ nguyên ba root `SequenceInputNode`, ID câu đố, collider/tương tác, chỉ ẩn hình chuông cũ và gắn prefab mới. [Ảnh chuông](images/c2-user-glb-detail-bell-north-2026-11-11.png).
- Giữ nguyên ba root `QuizPedestal`, `closedVisual`, dấu chỉ số và reward; chỉ thay hình lông trong preview. Bệ P4 Túi sơ cứu giữ nguyên. [Ảnh bệ](images/c2-user-glb-detail-altar-south-2026-11-11.png).
- Thay 13 `Feather_Inlay` trên sàn bằng ba model trong gói; sửa hệ số import FBX để lông có kích thước khoảng 0,5–1,35 m. [Ảnh lông sàn](images/c2-user-glb-after-floor-2026-11-11.png).
- Ẩn riêng `Bridge_Cover_Stone` che gần nửa lối cầu tây; không xóa object. NavMesh C2 dựng lại vào asset cũ. Khoảng nhảy của **cầu gãy** vẫn giữ đúng đặc tả. [Ảnh cầu sau sửa](images/c2-user-glb-after-bridge-west-2026-11-11.png).
- Bản sao scene chưa lưu trước thao tác ở `SourceAssets/SceneBackups/C2Approved/BeforeUserGLB_2026-11-11/`. Bản sao chỉ khác scene trên đĩa ở transform cổng thoát. Đã khôi phục vị trí `(-10, 18, 26)` và rotation từ bản sao, sau đó chuyển `VIS_Exit_JadeHalo` sang tọa độ **local** và bù tỷ lệ parent. Vòng tròn nằm trong vòm và sẽ đi theo cổng; root cổng không bị dịch chuyển trong bước căn vòng. [Ảnh cổng](images/c2-user-glb-after-exit-2026-11-11.png).

## Kiểm chứng

- Unity Editor 6000.4.8f1, URP17.4.0: compile thành công, Console cuối lượt 0 lỗi. Có hai cảnh báo biên dịch C1 đã có trước và một cảnh báo tên NavMesh khi lưu asset; không thấy lỗi runtime mới.
- [Audit Edit Mode: 10/10](reports/C2_UserGLB_FinalAudit_2026-11-11.txt): số model đúng, lông sàn có kích thước nhìn được, cổng giữ vị trí, toàn bộ điểm vòng nằm trong vòm, sàn đến mép cầu có NavMesh và khoảng nhảy cố ý còn nguyên, NavMesh giữ asset C2 cũ.
- [Play Mode: 25/25](reports/C2_Followup_PlayMode_2026-11-09.json) chạy lại ngày 11/11: cổng hiện sau phục dựng nhưng chỉ cho rời chương sau vấn đáp, câu đố chuông 2–3–1, pickup 3+3, save cá nhân không đổi; 0 failure/0 runtime error.
- Ảnh là render Editor từ các góc kiểm tra, không thay thế chơi tay toàn tuyến. Chưa chạy Windows build mới hoặc benchmark. Model Chim Lạc cuối vẫn là bản thử như hồ sơ thiếu model hiện hành.
