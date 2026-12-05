# C2 — sửa tương tác chuông và lửa checkpoint — 11/11/2026

## Nguyên nhân và thay đổi

Ba `Bell_1..3` vẫn có `SequenceInputNode`, controller và collider trên layer Interactable, nhưng collider hình cầu của visual cũ nằm tại **y=17,32**, còn phần thân chuông đồng mới ở khoảng **y=14,5–15,5**. Khi người chơi ngắm thân chuông, `InteractionScanner` không bắt được collider. Đã đưa ba collider về tâm **y=14,77**, bán kính world khoảng **0,65 m**; giữ nguyên root, `nodeId`, controller, layer, thứ tự 2–3–1 và model GLB.

Hai `CheckpointAltar` C2 (`c2_cp_start`, `c2_cp_mid`) đã ẩn riêng visual đèn sen, giữ checkpoint, spawn, collider và logic lưu. Trên mỗi bệ có củi A16 và hai hệ hạt lửa/tàn lửa chuyển động, dùng lại vật liệu URP lửa của C1 cùng đèn vàng ấm. [Ảnh checkpoint đầu](images/c2-checkpoint-fire-start-west-2026-11-11.png) và [checkpoint giữa](images/c2-checkpoint-fire-mid-north-2026-11-11.png). `CheckpointTrigger` tự động ở đấu trường không có đèn sen, giữ nguyên.

Bản scene trước sửa ở `SourceAssets/SceneBackups/C2Approved/BeforeBellFire_2026-11-11/03_GiengTroiChimLac.unity`; mã dựng ở `Assets/_Project/Editor/Chapter02BellFireRepair.cs`. Không nhập asset mới hoặc đổi save schema/ID.

## Kiểm chứng

- Unity 6000.4.8f1 compile thành công. [Audit Edit Mode 11/11](reports/C2_BellFire_Audit_2026-11-11.txt): ba raycast từ khoảng cách người chơi bắt đúng `SequenceInputNode` trong tầm 3 m; hai checkpoint có lửa/tàn lửa và spawn cũ.
- [Play Mode 29/29, 0 failure, 0 runtime error](reports/C2_Followup_PlayMode_2026-11-09.json) chạy lại ngày11/11: tia ngắm/tầm tương tác của từng chuông, hạt lửa/tàn lửa đang chạy ở hai checkpoint, câu đố sai/đúng 2–3–1, cổng cuối và save fixture. Không thấy lỗi mới trong Console sau lượt sửa. Console vẫn có một lỗi lưu từ **trước lượt sửa** khi vào C2 mà chưa hoàn thành C1; không dùng lỗi đó để kết luận bản sửa phát sinh lỗi.
- Chưa bấm E chơi tay bằng Game View có focus, chưa chạy Windows build mới. Ảnh là render Editor với hạt lửa được mô phỏng để kiểm visual.
