# C2 — đèn sen, cửa, Lá cẩm và bệ lông chim — 08/11/2026

**Kiểm chứng hoàn tất09/11/2026, Asia/Bangkok.**

## Phản hồi và nguyên nhân

Người dùng yêu cầu đèn hoa sen; sửa cổng rời chương bị lệch; cửa vào đàn mở lùi vào trong thay trượt ngang; bỏ khối vuông tím lúc khóa trận; làm rõ Lá cẩm và hoàn thiện bệ chứa lông chim.

Khảo sát scene trên đĩa/Editor cho thấy đèn tay vẫn là `Body` prototype; có sáu `item_la_cam` và sáu `item_linh_chi`, nhưng Lá cẩm dùng cỏ nhỏ nên khó phân biệt với môi trường. Visual cổng ra dùng A22 có trục/độ cao không khớp collider. `Gate_C2_Back` còn renderer `M_BO_Boss` màu tím. Bệ cũ dùng A24 dạng chậu/bát lặp lại. [Baseline](reports/C2_ArtFeedback_Baseline_2026-11-08.txt).

## Thay đổi trong C2

- **Đèn:** dùng FBX `MC_10003` và atlas đi kèm trong RAR **A21 đã có trong project**. Bản nguồn giải nén giữ ở `SourceAssets/Models/C2Lotus_A21/`; bản nhập/material URP Lit ở `_Project/Art/Chapter02Approved/Feedback/LotusSource`. Đèn tay dùng đúng anchor/controller cũ và `LotusLanternVisual` để giữ thẳng; quai đồng mảnh, fill light giảm nhẹ, không thay spotlight tập trung/range/năng lượng. Đèn trên các bệ checkpoint cũng đồng bộ. Không thay model/rig An. Atlas gốc256px được giữ, không phóng lớn ảnh để tạo chi tiết giả.
- **Cửa vào đàn:** giữ root `Door_C2_Arena`, điều kiện ba mảnh + Lông Gió Lớn và checkpoint. Hai cánh A10 đã có được fit lại, pivot ở mép ngoài, **quay95° lùi vào đàn trong2,8s**. Không trượt ngang. Collider chính giữ đến khi mở hết.
- **Khóa trận:** `ArenaGate.doorPresentation` là liên kết visual tùy chọn sang `DoubleLeafGate`. Khi trigger khóa trận, collider cũ vẫn khóa đường, renderer tím tắt, hai cánh cửa đóng lại. Hạ trùm thì mở lại. `DoubleLeafGate` tách yêu cầu cửa mở theo world state với khóa trận tạm thời; không thêm ID/save field. C1 không gán liên kết này nên giữ hành vi cũ. Restore/Continue áp pose theo trạng thái như trước.
- **Cổng rời chương:** dùng vòm tròn đối xứng A10 `Arch_Round_RoundColumn.fbx`, căn theo đúng tâm/trục collider `ChapterExit`, chân sát sàn. Bản A22 thử nghiệm giữ inactive. Giữ điều kiện `c2_linhthan_done`, interaction và fallback khi C3 chưa có.
- **Lá cẩm:** sáu ID cũ dùng model lá rộng `Plant_2.fbx` A11 cao khoảng0,68m, material riêng và icon tương ứng. Hai cây P1 chuyển ra tuyến tiếp cận, các vùng còn lại giữ vị trí. Không đổi sáu Linh chi, tổng số pickup, công thức1+1 hay save ID. Đây là hình nguyên liệu cách điệu, không phải phục dựng thực vật học.
- **Bệ:** bốn bệ thưởng, bệ nhận lông đầu chương và đàn phục dựng cuối dùng chân đá giật cấp/thân cột khắc A10, mặt đồng Đông Sơn dẫn xuất với atlas1K. Bệ đầu đặt ngoài root `AbilityPickup` để còn sau khi nhặt lông. Bệ thưởng giữ closed/opened visual và reward refs. Túi sơ cứu P4 chuyển xuống khay bên để không che lông chim/hoa văn. Giữ thử thách và Vấn Đáp cuối.

## Nguồn và giữ trạng thái

A10/A11 tái dùng nguồn Quaternius theo credit hiện có. Mặt đồng dùng **ndnguyen3d, CC BY4.0**, nguồn và tác giả theo [hồ sơ Đông Sơn](DONGSON_DRUM_WORKLOG.md); chỉ tạo bản material/atlas1K riêng, không sửa trống C1. A21 là nguồn nằm sẵn trong project; RAR không có tác giả/URL/LICENSE, nên hồ sơ nguồn còn cần bổ sung, không gán CC0/CC BY theo suy đoán. Không tải thêm asset ngoài.

Bản scene trước sửa ở `SourceAssets/SceneBackups/C2Approved/BeforeArtFeedback/`. Giữ reference đèn/focus, pickup/item ID, requirement door, exit, quiz/reward và relic altar; giữ bảy cột Vefects. Không đổi package, schema4 hoặc triển khai C3. [Báo cáo dựng](reports/C2_ArtFeedback_2026-11-08.json).

## Ảnh và kiểm chứng

Ảnh camera Editor: [đèn sen](images/c2-feedback-lotus-2026-11-08.png), [Lá cẩm](images/c2-feedback-leaf-2026-11-08.png), [cửa vào đàn](images/c2-feedback-entry-closed-2026-11-08.png), [cổng rời chương](images/c2-feedback-exit-2026-11-08.png), [bệ P4](images/c2-feedback-p4-altar-2026-11-08.png), [bệ đầu chương](images/c2-feedback-ability-altar-2026-11-08.png), [đàn cuối](images/c2-feedback-final-altar-2026-11-08.png).

Ảnh bổ sung [hai cánh mở lùi vào trong](images/c2-feedback-entry-open-editor-pose-2026-11-09.png) là pose Editor tạm thời, đã trả nguyên rotation và giữ scene sạch; không phải ảnh trong trận.

- [Kiểm dựng17/0](reports/C2_ArtFeedback_2026-11-08.json): ref/ID, vị trí, nguồn, collider và scene được lưu. Có baseline/bản sao trước sửa.
- [Play Mode mỹ thuật29/0, runtime errors0](reports/C2_ArtFeedback_PlayMode_2026-11-08.json): đèn A21 cao khoảng32cm và đúng controller; sáu Lá cẩm/sáu Linh chi; bệ đầu còn sau nhặt; bốn bệ thưởng; cổng ra đúng tâm/mặt sàn; bản lề cố định, hai cánh đi vào phía sau mặt cổng; trigger ArenaGate thật khóa cửa, giấu renderer tím và mở lại theo fixture hạ trùm. Không ghi save cá nhân. Lượt đầu vấp phép đo chỉ nhận MeshRenderer, đã sửa probe để nhận cả SkinnedMeshRenderer của A21; [attempt giữ riêng](reports/C2_ArtFeedback_PlayMode_RendererAttempt_2026-11-08.json).
- [Hồi quy craft/native Continue19 đạt,0 lỗi kiểm tra/runtime,1 nhóm bỏ qua](reports/C2_UserRevision_PlayMode_2026-11-08.json), chạy lại sau sửa: nhặt nguyên liệu, nút chế thật/không autosave, cửa mở2,8s, tải native save với cửa đã mở/pickup đã nhận và phục dựng cuối vẫn cần hạ chim/Vấn Đáp. Save chính/bak/tmp cá nhân khôi phục nguyên byte. Nhóm hồi35/cooldown dùng đồ bỏ qua vì thiếu OS focus; guard thật giữ nguyên, không giả lập phím Q. [Report trước sửa](reports/C2_UserRevision_PlayMode_BeforeArtFeedback_2026-11-08.json) được giữ.

Unity6000.4.8f1, compile hoàn tất không lỗi; log biên dịch còn các warning API obsolete/cảnh báo có sẵn của mã cũ. [Editor cuối](reports/C2_ArtFeedback_FinalState_2026-11-09.txt) dừng ở scene C2 sạch, không Prefab Stage/không missing script, cửa ở pose đóng trên đĩa. Các phép thử dùng fixture world/năng lực và cô lập AI; không phải chơi tay liên tục, chiến đấu thắng trùm thật hoặc kiểm phím Q/E. Chưa build Windows/benchmark trong lượt này. Model/animation Chim Lạc cuối vẫn theo danh sách thiếu, không suy nghiệm thu toàn chương từ các chỉnh sửa này.
