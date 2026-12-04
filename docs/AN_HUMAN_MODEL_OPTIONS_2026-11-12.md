# Nguồn model người cho An — đề xuất trước khi thay

**Trạng thái đề xuất ngày 12/11:** `PF_An_Prototype` khi đó dùng mesh robot A01. An theo truyện là nhà khảo cổ học trẻ; robot trong [ảnh scene](images/c1-c2-match-den-tay-an-2026-11-11.png) không phù hợp. Người dùng sau đó chọn A02+A03 Standard, An **nam tóc đen ngắn**. [Bản tích hợp ngày 13/11](AN_QUATERNIUS_IMPLEMENTATION_2026-11-13.md) đã thay hình trong prefab và kiểm Play Mode C1.

| Hướng | Nguồn free đã kiểm | Đánh giá cho An |
|---|---|---|
| **Đề xuất:** người + trang phục ghép | [Quaternius Universal Base Characters Standard](https://quaternius.itch.io/universal-base-characters) có 6 dáng người rig Humanoid; [Modular Character Outfits Fantasy Standard](https://quaternius.itch.io/modular-character-outfits-fantasy) có 12 bộ/62 phần, tương thích cùng base. Hai bản Standard tải với mức 0 USD, tác giả ghi CC0. | Gần chuẩn Mid Poly Stylized hơn. Chọn mặt/tóc người Việt, áo vải/tông đất, quần dã ngoại, giày đi hang; thêm túi dụng cụ và phụ kiện khảo cổ từ asset sẵn. Trang phục Fantasy chưa phải bộ khảo cổ hoàn chỉnh, cần chỉnh vật liệu/chi tiết và kiểm xuyên mesh. |
| Phương án nhẹ hơn | [KayKit Adventurers Free 2.0](https://kaylousberg.itch.io/kaykit-adventurers) có 5 nhân vật rig/animation, atlas 1K và phụ kiện, tác giả ghi CC0. | Nhập nhẹ hơn nhưng hình rất low poly/kiểu phiêu lưu hầm ngục; cần chỉnh mạnh để hợp Sơn Đoòng và chưa chắc khớp phong cách hiện tại. |

Khi chọn mẫu, cần kiểm bản ZIP Standard/Free thực tế, giấy phép đi kèm, Avatar Humanoid, chiều cao/đơn vị, clip đi/né/đánh, da/tóc/trang phục và socket Lồng Đèn Sen/dao. Việc thay visual phải giữ `PlayerMotor`, `CharacterController`, Input, camera, HP, inventory, save và ID. Có thể gửi FBX/GLB riêng của An nếu bạn đã có mẫu đúng hơn.

Không cần tải mẫu skill mới cho đòn C1/C2 hiện tại: bốn prefab VFX A25 sẵn có đã được gắn và kiểm chạy trong [lượt hiệu ứng](C1C2_ATTACK_VISUALS_2026-11-12.md).
