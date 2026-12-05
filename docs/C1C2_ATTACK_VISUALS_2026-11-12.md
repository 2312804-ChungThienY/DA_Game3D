# Chuyển động trống, chuông và hiệu ứng đòn đánh C1–C2 — 12/11/2026

## Phạm vi đã thực hiện

- **C1:** ba mặt trống Đồng Sơn `Circle.005` rung theo phương thẳng đứng khi `DrumPuzzleController.TryHit` nhận cú gõ. Chỉ mesh mặt trống chuyển động; thân, collider và root câu đố đứng yên. Dao động tắt dần trong 0,65 giây và trả về đúng transform ban đầu.
- **C2:** ba chuông GLB do người dùng cung cấp lắc thân đồng và dây treo quanh điểm móc khi `SequencePuzzleController.TryInput` nhận lượt đánh. Khung gỗ, collider tương tác, nhãn và controller đứng yên. Chuyển động tắt dần trong 1,25 giây.
- **Hắc Ảnh C1/C2:** phát hạt tím tại nhịp đánh cận chiến. **Hắc Ảnh Ném C2:** hạt tím tại tay khi ném, tại vị trí va chạm của đạn và lúc đánh cận chiến.
- **Hộ Vệ Đá C1:** vệt chém cam cho quét tay; xung lực xanh ngọc tại tâm nện đất. **Chim Lạc C2:** hai nhịp hạt gió xanh ngọc trong 2 giây quạt gió; vệt cam lúc lao xuống và khi tiếp đất.

Hiệu ứng sử dụng prefab URP đã có trong `Assets/Eric VFX Studio/Free Game VFX/Prefab/` (`FX_Purple_Hit_02`, `FX_Orange_Slash_1`, `FX_Green_Hit`, `FX_Greenlight_shrink`). `AttackVisualEffects` giữ một instance cho mỗi kiểu đòn trên mỗi actor, tái phát và tự dừng sau 1,1 giây; collider của bản hiệu ứng được vô hiệu hóa. Không tải asset mới. Các điểm gọi hiệu ứng không thay damage, cửa sổ ra đòn, điều kiện câu đố, ID hay save.

## File và kiểm chứng

Runtime mới: `DrumHeadRumble.cs`, `BellSway.cs`, `AttackVisualEffects.cs` trong `Assets/_Project/Scripts/Presentation/`. Các hook nằm ở `DrumInteractable`, `SequenceInputNode`, `EnemyBrain`, `StoneGuardian`, `ThrowerBrain`, `EnemyProjectile`, `BossChimLac`. Chỉ scene `02_HangLinhMach.unity` và `03_GiengTroiChimLac.unity` được lưu. Bản sao trước thay đổi ở `SourceAssets/SceneBackups/C1C2AttackVisual/2026-11-11/`.

- Unity Editor **6000.4.8f1**: biên dịch hoàn tất, `compilationFailed=false`.
- [Kiểm tra scene](reports/C1C2_AttackVisual_Verify_2026-11-11.txt): C1 có 3 trống và 3 actor gắn VFX; C2 có 3 chuông và 5 actor gắn VFX; tham chiếu mesh/prefab hợp lệ, shader hỗ trợ, scene sạch sau khi đọc.
- [Play Mode fixture](reports/C1C2_AttackVisual_PlayMode_2026-11-11.txt): **19/19 checks, 0 failure, 0 runtime error**. Kiểm mặt trống với scale nhập khẩu 0,1, chuông lắc và hoàn nguyên, cả bốn nguồn VFX phát/tắt, tái sử dụng instance và không có collider VFX.
- [Danh sách đối tượng](reports/C1C2_AttackVisual_Inventory_2026-11-11.txt) và [kiểm nguồn VFX](reports/C1C2_VfxPrefab_Audit_2026-11-11.txt) ghi hiện trạng trước khi gắn.

Play Mode trên là fixture hình ảnh độc lập, chưa phải chơi tay cả hai chương hoặc quan sát từng đòn trong góc camera gameplay. Cần duyệt nhịp và kích thước VFX ở Game View khi đánh thật; Windows build/benchmark chưa chạy.
