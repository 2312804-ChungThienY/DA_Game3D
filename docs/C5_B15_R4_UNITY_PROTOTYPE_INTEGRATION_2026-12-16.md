# Chặng 3B — Round 4: thử tích hợp prototype P2 Altar

**Ngày:** 2026-12-16  
**Project:** `D:/Unity/DA_Game3D` · **Branch:** `2312757_NguyenNgocBaoThinh` · **Unity:** `6000.4.8f1`  
**Kết luận:** **PARTIAL — đã tích hợp để xem trong Editor; nghiệm thu hình ảnh/LOD/runtime chưa hoàn tất.** Dừng tại đây chờ duyệt model.

## Trạng thái ban đầu

- Unity MCP `DA_Game3D@20c142292867bca2` phản hồi. Scene `Assets/_Project/Scenes/06_TrucLinhMach.unity` đang ở Edit Mode, không dirty; không có Prefab Stage. MCP scene GUID: `cb0f2673ea0309d448bbcce55663667b`.
- FBX Round 4 chưa có trong Assets; folder đích prototype cũng chưa tồn tại. Nguồn Blender/FBX chỉ đọc. SHA-256 FBX nguồn: `53A05C196E41D39C194EB1A46C72B48A3C363EA7EA2BB42C40263AA5EB462849`.
- `Plat_C5_Mid` đã có transform local `(0,-0.5,60)`, scale `(4,5,4)`, BoxCollider đang bật. Mặt trên gameplay ở Y=2. Hai LOD renderer của altar B15 cũ đang bật trước khi so sánh.

## Thay đổi đã thực hiện

1. Import FBX thành `Assets/_Project/Art/Chapter05/Prototype_B15_R4/P2Altar_R4_Prototype.fbx`, GUID mới `e36e3e191e0c483419508f1a4d1353f4`. Không ghi đè file Blender/FBX nguồn hoặc asset production. FBX import có một LODGroup với hai mức và hai mesh renderer, tương ứng LOD0/LOD1.
2. Tạo hierarchy:

   `World_Geometry/P2_CauTuLinh/Plat_C5_Mid/VisualRoot_C5_B15_R4_Proto/P2Altar_R4_Prototype/{P2Altar_R4_LOD0,P2Altar_R4_LOD1}`

   VisualRoot local position `(0,0.5,0)`, rotation `(0,0,0)`, scale `(0.25,0.2,0.25)`; world position `(0,2,60)`. FBX child đặt local origin `(0,0,0)`, rotation `(0,0,0)`.
3. FBX importer đưa mesh child vào Unity với scale nội bộ `100` và bounds local lớn (`82 × 82 × 100`). Đặt scale **đồng nhất** `0.0005` trên instance FBX (không scale méo). Renderer bounds đo được trong Unity sau căn chỉnh: center `(0,-0.5,60)`, size `4.1 × 5.0 × 4.1 m`; mép trên ở Y=2.0, khớp mặt gameplay. Mesh LOD0/1 vẫn ở cùng origin và qua một LODGroup.
4. Đặt layer `Ignore Raycast` (2) trên VisualRoot, FBX instance và hai child mesh. Không thêm collider, Rigidbody, MonoBehaviour hay interaction point.
5. Tạm tắt đúng hai MeshRenderer altar B15 cũ để so sánh: `.../CarvedBellPlatform/SM_C5_B15_CarvedBellPlatform_LOD0` và `.../LOD1` (trước đó cả hai `enabled=true`, sau đó `false`). Không xóa object/mesh/material; không tắt Surface B03, khung chuông, chuông, `Pool_NorthWall`, hay renderer khác.
6. Không đổi transform/root gameplay `Plat_C5_Mid`, Collider, NavMesh, marker, tượng, interaction, Player, camera controller, lighting toàn cục hoặc save. Không tạo prefab hoặc build.

## File được thêm/sửa

- Thêm FBX import và `.meta` Unity: `Assets/_Project/Art/Chapter05/Prototype_B15_R4/`.
- Thêm ảnh kiểm tra Editor vào `Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/`.
- Sửa scene `Assets/_Project/Scenes/06_TrucLinhMach.unity`: thêm prototype visual riêng và tắt đúng hai renderer altar cũ nêu trên. Scene đã lưu.
- Không sửa Blender source, code, prefab, physics asset, project settings, collider, NavMesh hay personal save. Không commit/push/merge/reset/clean/stash.

## Ảnh Unity Game View

Ảnh được chụp qua `C5_ReviewCamera` bằng các camera pose đặt trước trong MCP; đây **không phải** chơi tay hoặc bằng chứng người chơi điều khiển camera. Game View trả ảnh `465×262` dù MCP được yêu cầu tối đa 1280 px. Một vài pose bị vách hang che hoặc quá tối nên chỉ dùng làm chẩn đoán, không tính PASS.

- [Overview wide](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_Overview_Wide_After.png)
- [Three-quarter high altar](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_ThreeQuarter_HighAltar_After.png)
- [Player approach entry pose](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_PlayerApproach_Entry_After.png)
- [Altar và chuông cận cảnh](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_Bell_Altar_Close_After.png)
- [Approach close-up](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_GameView_CloseApproach_After.png)
- [Pose Three-quarter low pool — bị che/tối](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_ThreeQuarter_LowPool_After.png)
- [Pose On-platform return — bị che](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_OnPlatform_Return_After.png)
- [Pose LOD near](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_LOD_Near_After.png)
- [Pose LOD mid — bị che/tối](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_LOD_Mid_After.png)
- [Pose LOD far — nền bị khuất, chỉ còn silhouette](../Assets/_Project/Art/Chapter05/Prototype_B15_R4/Evidence/B15_R4_LOD_Far_After.png)

Ảnh overview/approach cho thấy model nằm trên vị trí bệ giữa không gian P2, nhưng ánh sáng hiện có tối và các pose low-pool/return chưa đạt để đánh giá đọc hình. Vì vậy mỹ thuật Round 4 **chưa được nghiệm thu**.

## Kiểm chứng và giới hạn

- Unity scene validation: **0 issue, 0 missing script, 0 broken prefab**. Scene trở về Edit Mode, không dirty sau lưu.
- Collider GameObjects: **246** (trước thao tác cũng 246). `Plat_C5_Mid` BoxCollider vẫn enabled; subtree prototype chỉ có Transform, LODGroup, MeshFilter, MeshRenderer.
- Có **2 NavMeshSurface** trong scene; không thay đổi/bake NavMesh. Không chạy định lượng vertex/index mới.
- Unity compilation: không chạy C# compile vì không sửa code; Editor sau import ở trạng thái không compiling/domain-reload. Console có **0 error** trong truy vấn cuối; ghi nhận một cảnh báo MCP `WebSocket is not initialised`, không phải lỗi scene/C# xác nhận.
- LOD cấu trúc: hai mức/renderer được import đúng; LOD0 nguồn 2.214 tris, LOD1 1.074 tris. Chưa chứng minh chuyển tự nhiên ở khoảng cách xa: các pose mid/far bị môi trường che. Không chạy build Windows, PlayMode/gameplay, input vật lý hoặc test save.
- BBox Unity đúng theo mục tiêu; tuy nhiên footprint hình ảnh 4.1m vượt collider nền 4.0m khoảng 5cm mỗi mép. Collider không bị nới; cần xem xét trực quan ở góc gameplay trước khi duyệt sử dụng.
- Visual này chỉ là thử nghiệm tích hợp; P2/B15 vẫn PARTIAL. Giữ asset prototype riêng cho đến khi người dùng duyệt.

## Bảo toàn Git

Working tree vốn đã có nhiều thay đổi chưa commit trước thao tác. Thay đổi mới thuộc lượt này giới hạn ở folder `Prototype_B15_R4`, evidence trong folder đó và scene C5 nêu trên. Không dùng lệnh thay đổi lịch sử Git. Source FBX giữ nguyên SHA-256 nêu ở đầu báo cáo.
