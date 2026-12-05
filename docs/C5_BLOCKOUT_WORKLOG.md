# C5 — Blockout Trục Linh Mạch, 11/11/2026

Lượt sau cùng ngày đã tích hợp An/camera để khảo sát trong Editor; xem [worklog tích hợp](C5_PLAYER_INTEGRATION_WORKLOG.md). Phần dưới ghi phạm vi và bằng chứng của giai đoạn blockout trước đó.

## Phạm vi

Theo yêu cầu người dùng: dựng hình học sáu phòng bằng Unity MCP, primitive và ProBuilder; chưa triển khai gameplay C5, boss hoặc hai ending. Nguồn: `AGENTS.md`, `spec/chapters/C5_Truc_Linh_Mach.md`, `spec/chapters/00_Nen_tang_dung_chung.md`, `CURRENT_ARCHITECTURE.md` và trạng thái dự án hiện hành.

Scene: `Assets/_Project/Scenes/06_TrucLinhMach.unity`, GUID `cb0f2673ea0309d448bbcce55663667b`. Scene đã lưu, mở lại và kiểm tra trong Unity 6000.4.8f1, Windows Editor, Edit Mode. Không thêm vào Build Settings; chưa có NavMesh bake, An, camera gameplay hoặc dịch vụ chương. Camera review trong scene để disabled.

## Bố cục đã dựng

| Khu | Hình học chính |
| --- | --- |
| P1 | X −3..3, Z 0..40, sàn Y0, trần Y5; gờ đông X3..5/Z30..33 có mặt trên Y2 |
| P2 | X −8..8/Z42..66; sàn vào Y0, đáy bể Y−3, bệ giữa X−2..2/Z58..62 mặt Y2, gờ ra X−3..3/Z62..66 mặt Y7 |
| P3 | X −9..9/Z68..86, sàn Y7; bệ quái ném X7..9/Z76..79 có mặt Y9 |
| P4 | X −8..8/Z88..104, sàn Y7; đàn (0,7,96), bốn vành bán kính 3, MemoryPoint (0,7,101), bia (0,7,103.5) quay −Z |
| P5 | Tâm (0,7,118), sàn vòng bán kính 12; lỗ hồ bán kính 4, đáy Y5; hai dốc đông/tây; tường vòng có mặt trong tiếp tuyến bán kính 12.5 |
| P6 | Hành lang X−3..3 từ Z132; tường cao 2m tại Z152, kênh Z156..162 đáy Y5, giếng Z166, gờ thoát Y17 |

Có năm hành lang nối: Z40..42/Y0, Z66..68/Y7, Z86..88/Y7, Z104..107/Y7 và Z129..132/Y7. Hai đoạn cuối chồng nhẹ vào vành P5 để không hở sàn ở cửa tròn. Không có đường tắt thay cho đất/nước/gió.

Phần đặc tả chưa cho kích thước trần được chọn để giữ khoảng không cho cơ chế tương lai: P2 Y11, P3/P4 Y13, P5 Y19, hành lang P6 Y13 và giếng/gờ thoát Y21. Cuối gờ thoát đặt Z172; tường khối dày 0.5m, sàn thường dày 0.5m. P5 dùng ProBuilder 96 phân đoạn; tường vòng là các Cube tiếp tuyến có chồng mép. Đây là lựa chọn blockout có thể chỉnh, không phải thông số gameplay mới.

Các phòng có tường/trần, collider Environment và các collider ranh giới không renderer. KillZone tâm (0,−8,85), kích thước 40×4×200, layer Hazard, trigger; dùng lại component `KillZone` hiện hữu. Không sửa collision matrix.

## Placeholder và vật liệu

- Đánh dấu Spawn, năm checkpoint (kể cả `c5_cp_escape` tại Z131), cửa, phong ấn, bia/bệ quiz, đàn/bốn vành, điểm ký ức, wave/quái và boss. Tên ID chỉ là nhãn trong hierarchy, chưa đăng ký vào catalog/save.
- Boss chỉ là Cylinder cao 5m; không AI/HP/đánh/chuyển pha. EndingShrine chỉ đánh dấu vị trí; không có ending flow.
- Đất/nước/bè/cột gió là hình khối tĩnh. Bè P2 3×3 ở mực Giữa (mặt trên Y−1.3); ô P2 và ô boss ở mức 0; EscapeTile ở mức 1. Không tạo script hoặc cơ chế thay thế cho Ấn Núi/Ngọc Nước.
- Water volumes chỉ là trigger; không thay đổi mực nước, sát thương nước sâu hoặc reset. Các trigger checkpoint/cửa không có hành vi.
- Dùng material blockout có sẵn cho Floor/Wall/Interact/Enemy/Boss. Tạo ba material URP Lit riêng ở `Assets/_Project/Materials/Blockout/C5/`: Mechanic, Water và Telegraph; hai material sau trong suốt. Không sửa material dùng bởi C1/C2.
- C5 lưu ambient intensity 0.05, không skybox, Directional Light disabled; P1 không có đèn riêng, các phòng sau có Point Light yếu. Ảnh review có chiếu sáng kiểm tra tạm thời; trạng thái được trả lại trước khi lưu.

## Bảo toàn scene người dùng

Đầu lượt Editor mở scene chưa có tên, dirty, gồm Main Camera và Directional Light. Unity từ chối tạo scene additive cạnh scene chưa lưu; preview scene cũng không cho SaveScene. Đã dựng trước trong preview riêng. Sau khi người dùng cho phép, lưu nguyên scene cũ thành `SourceAssets/SceneBackups/2026-11-11_C5_Blockout/Untitled_UserScene.unity`, rồi chuyển sáu root blockout sang scene C5 bình thường và đóng preview.

So sánh tên/root/component và EditorJson trước/sau xác nhận nội dung hai object cũ không đổi. Chỉ đóng scene backup sau khi đã lưu sạch. Cuối lượt chỉ C5 đang mở và sạch. Không dùng SaveOpenScenes hoặc ghi đè scene C1–C4.

## Kiểm chứng thực sự đã chạy

| Kiểm tra | Kết quả |
| --- | --- |
| Scene validate sau lưu/mở lại | 0 issues, 0 missing scripts, 0 broken prefabs; không auto-repair |
| Hierarchy | 6 root chuẩn, transform root identity; 466 GameObject, 241 mesh primitive + 1 ProBuilder |
| Collider | 181 solid Environment, 12 trigger: 3 Water, 8 Ignore Raycast, 1 Hazard |
| Kích thước/cao độ | 16 kiểm tra bounds đạt; hai dốc P5 đạt; sàn vòng không bịt tâm hồ |
| Anchor | 11 vị trí quan trọng đạt, gồm Spawn, năm checkpoint, đàn/bia/boss và điểm thoát |
| Sàn/capsule Edit Mode | 282/282 mẫu có sàn đúng cao độ; 281 mẫu capsule thông thoáng, 1 chạm ô đất tĩnh E2 theo dự kiến; 0 lỗi ngoài dự kiến |
| Persistence | Đã lưu và nạp lại C5 trước kiểm collider/mesh; mesh ProBuilder còn hợp lệ |
| Console cuối | 0 Error; 1 Warning transport MCP: WebSocket is not initialised; không clear Console |

Bài kiểm capsule dùng bán kính 0.3m và cao 1.8m trên các đoạn sàn, không phải điều khiển An hoặc thử vượt cơ chế. Điểm Z150 chạm cạnh ô đất tĩnh bắt đầu Z150.25 được ghi là vật cản có chủ đích. Các khung cửa nối đã được kiểm tra và sửa collider trong lượt blockout.

Bằng chứng: [geometry](reports/C5_Blockout_2026-11-11/GeometryValidation.json), [bounds và dốc](reports/C5_Blockout_2026-11-11/Dimensions.json), [bảo toàn file](reports/C5_Blockout_2026-11-11/Preservation.json), [Console](reports/C5_Blockout_2026-11-11/Console.json), [nhìn từ trên](reports/C5_Blockout_2026-11-11/Overview_Top.png), [ngoại thất P4/P5](reports/C5_Blockout_2026-11-11/P4_P5_Exterior.png). Ảnh ngoại thất có trần; dùng hierarchy để kiểm từng phòng.

## Việc còn lại

Chưa chạy Play Mode, Windows build, NavMesh hoặc kiểm thử gameplay/thời lượng/FPS. P2 và P6 chưa thể vượt bằng cơ chế thật. Chưa có checkpoint/save C5, quiz/reward, wave, boss, timer hoặc ending. Giai đoạn sau cần thống nhất API int-state, save/ID và module đất/nước với C3/C4 trước khi tích hợp; không coi blockout này là chương chơi hoàn chỉnh.
