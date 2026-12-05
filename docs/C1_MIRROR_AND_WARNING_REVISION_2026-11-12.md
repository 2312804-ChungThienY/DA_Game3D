# Nguồn sáng câu đố gương C1 và cảnh báo đòn C1–C2 — 12/11/2026

## Thay đổi

- `BeamSource` của C1 vẫn ở `(25, 1.5, 211)`, hướng `+Z`. Đã đặt **đèn sen A21** trên **bệ đá A24** ngay dưới điểm phát tia, thêm lõi sáng URP Lit màu ngà và hai đèn cục bộ hướng về gương. Bệ chạm mặt đất ở `y=0`, mặt bệ `y=1`, đáy đèn `y≈1`. Visual không có collider mới, nguồn ray và logic phản xạ không đổi.
- Ẩn renderer của **12 cảnh báo đỏ**: C1 gồm hai Hắc Ảnh và hai đòn Hộ Vệ Đá; C2 gồm hai Hắc Ảnh, hai quái ném (nhắm/cận chiến), đường lao và vòng đáp của Chim Lạc. Giữ GameObject/ref, thời gian báo trước, hitbox, sát thương và VFX kỹ năng đã gắn ở lượt trước. Cảnh báo quạt gió màu xanh của Chim Lạc không thuộc nhóm đỏ nên vẫn hiện.
- Lời nhắc HUD của Chim Lạc nay hướng dẫn né ngang khi trùm bổ nhào, không còn yêu cầu nhìn vệt đỏ.

Ảnh Editor: [toàn cảnh](images/c1-mirror-grounded-lamp-wide-2026-11-12.png), [cận cảnh](images/c1-mirror-grounded-lamp-detail-2026-11-12.png).

## Kiểm chứng và giới hạn

- [Audit scene](reports/C1_Mirror_NoRed_Verify_2026-11-12.txt): bệ và đèn tiếp xúc, 2 Light, 0 collider mới; tia đầu tiên vẫn raycast trúng `MirrorSurface` cách 3,93 m; 4 renderer cảnh báo C1 và 8 renderer C2 đã tắt; 3 actor C1 và 5 actor C2 vẫn gắn `AttackVisualEffects`; cả hai scene sạch sau khi đọc.
- Unity Editor **6000.4.8f1** biên dịch đạt (`compilationFailed=false`), Console hiện hành 0 error. Đã lưu riêng hai scene C1/C2; bản trước sửa ở `SourceAssets/SceneBackups/C1MirrorNoRed/2026-11-12/`.
- Chưa chạy Play Mode cho toàn câu đố/trận đánh, kiểm cảm giác né đòn khi không còn dấu đỏ hoặc Windows build. Ảnh là render Editor, không phải nghiệm thu Game View.

An hiện vẫn dùng mesh robot `Armature_Mesh` từ Starter Assets A01. Người dùng đã chọn **xem nguồn model người miễn phí trước**, nên chưa nhập/đổi rig hoặc prefab An; xem [đề xuất model](AN_HUMAN_MODEL_OPTIONS_2026-11-12.md).
