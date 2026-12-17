# Kế hoạch Chương 5 – Trục Linh Mạch (`06_TrucLinhMach`) và tượng Kim Quy C1

Nguồn chuẩn: PDF "Hồ Sơ Kỹ Thuật 3D Blender – Tượng Kim Quy (C1) & Chương 5: Trục Linh Mạch". Cập nhật bảng trạng thái sau mỗi giai đoạn.

## Trạng thái

| # | Giai đoạn | Phụ thuộc | Xong khi | Trạng thái |
|---|---|---|---|---|
| 0 | Đọc PDF, khảo sát code/asset | – | Có danh sách dùng lại / sửa / mới | Xong 17/12/2026 |
| 1 | Blender: 4 sinh vật (mesh, UV, texture, rig, LOD, mảnh vỡ) | 0 | Render khớp Hình 6, số tris/xương theo bảng | Xong 17/12/2026 |
| 2 | Blender: toàn bộ clip bảng 4.1/4.2, 30 FPS | 1 | Đủ clip, dải ảnh đọc được tư thế | Xong 17/12/2026 |
| 3 | Blender: bản đồ 4 khu, kit, sàn trống, hai kết | 0 | Render khớp Hình 3, 5 | Xong 17/12/2026 |
| 4 | Unity: import, material, animator, event, prefab, VFX | 1–3 | Console sạch, không mất ref | Xong 17/12/2026 |
| 5 | Code: trùm (hybrid), 3 quái FSM, khắc chế, kết, ID/save/nhiệm vụ | 4 | Compile sạch | Xong 17/12/2026 |
| 6 | Scene 06 + NavMesh + build + nối từ C4 | 4, 5 | Đi hết từ vào tới hai kết | Xong 17/12/2026 |
| 7 | Huấn luyện `HacSuongVuongPolicy.onnx` | 5 | Policy chạy, fallback chạy | Xong 17/12/2026 |
| 8 | Play Mode: di chuyển, chiến đấu, 4 năng lực, 2 kết | 6, 7 | Có ảnh Game View, không lỗi nghiêm trọng | Xong 17/12/2026 |
| 9 | Tượng Kim Quy + vọng lâu trong C1 | 8 | Khớp Hình 2, 4 khối mesh, LOD, đi lại được | Xong 17/12/2026 |
| 10 | Cập nhật `docs/PROJECT_STATUS.md` | 9 | Có bằng chứng và phần còn thiếu | Xong 17/12/2026 |

Chưa làm: bản build Windows và đo FPS, người chơi tay, so sánh PPO với FSM. Cảnh vượt mốc tam giác của PDF (167 nghìn so với khoảng 120 nghìn). Ảnh Game View: `docs/qa/c5/play/`, tượng Kim Quy: `docs/qa/c5/kimquy/`.

## Dùng lại / sửa / mới

- **Dùng lại:** An, HUD, túi đồ, save, `WindColumn`, `EarthTile`, `WaterShrine`, `CheckpointAltar`, `ArenaGate`, `BossBase`, `BossHybridBrain`, `BossPolicyAgent`, `BossVfx/Beam/Wave`, `EnemyBrain`, `ThrowerBrain`, thư viện sculpt/rig/bake trong `SourceAssets/C1C2`, `C3C4`.
- **Sửa (thêm mục C5):** `WorldIds`, `GameSession`, `SaveService`, build settings.
- **Mới:** 4 sinh vật, scene 06, `BossHacSuongVuong*`, AI 3 quái, vũng Tà Khí, hai kết, nhiệm vụ C5.

## Quyết định khi tài liệu mâu thuẫn

1. Sáu ảnh đính kèm vẽ một chương cuối khác (Thuồng Luồng Thần Vương, `04_COIMONGKYTHAN`). Theo lời yêu cầu và PDF: trùm là Hắc Sương Vương, scene `06_TrucLinhMach`.
2. Hình 1, 4, 8, 9 trong PDF hỏng (ảnh 14×16 px). Phần đó làm theo bảng số và chữ.
3. Hành lang lên +3 m nhưng đấu trường ghi Y=0: hiểu Y=0 là cao độ cục bộ của đấu trường; đấu trường đặt ở +3 m, hai kết ở +4,5 m và −6 m so với sàn đấu trường.
4. Tàn Ảnh Khắc Cổ: bảng ghi 3 mảnh quay quanh, hình vẽ 4. Theo bảng (3 xương mảnh).
5. PDF thay cho `spec/chapters/C5_Truc_Linh_Mach.md` ở chỗ khác nhau; giữ ID và cốt truyện của spec.
6. Chỉ Hắc Sương Vương dùng ML; ba quái còn lại là FSM.

## Đường dẫn

Nguồn Blender `SourceAssets/C5/`; asset `Assets/_Project/Art/Chapter05/`; prefab `Assets/_Project/Prefabs/Chapter05/`; ảnh kiểm tra `docs/qa/c5/`.
