# Model cần bổ sung cho Chương 02

**08/11/2026.** Theo yêu cầu mới: dựng địa hình, item và đạo cụ bằng asset đã có; model còn thiếu được ghi để người dùng bổ sung sau. Hướng hình là bộ concept C2 đã duyệt, Mid Poly Stylized Việt Nam, hang Sơn Đoòng giả tưởng và huyền bí, đá vôi khối lớn và thạch nhũ tự nhiên.

**Đã rà nguồn cho toàn bộ danh sách và bổ sung bia đá theo lựa chọn người dùng:** [12 nguồn cụ thể, license, mức phù hợp và phần còn thiếu](C2_ASSET_SOURCES_2026-11-08.md). Có nguồn nền miễn phí để thử; Chim Lạc đúng concept và bộ ba mảnh hoàn chỉnh chưa có bản free sẵn dùng được xác nhận. Chưa tải/nhập các ứng viên mới.

| Model | Tình trạng và hình cần bổ sung | Yêu cầu tích hợp |
| --- | --- | --- |
| **Chim Lạc thần điểu trang nghiêm — boss** | **Đã gắn mẫu mới ngày 26/11**. Đồng patina và lông xanh ngọc, mỏ dài, mào vuốt, cánh phân lớp. Dùng hai mức LOD. | Hai cánh, cổ và đuôi xoay theo trạng thái của boss. `BossChimLac` giữ quyền di chuyển, hitbox, Focus và tiến trình. [Ảnh Play Mode](images/c2-chim-lac-boss-in-game-2026-11-26.png). |
| **Bản Linh Thần Chim Lạc thu cánh** | **Đã gắn tượng mới ngày 26/11**. Cùng phần đầu và thân với boss, cánh thu, đặt cạnh bệ Mặt Trời Lông Chim. | Tượng xuất hiện khi phục dựng xong. Dùng cùng bộ vật liệu với boss và giữ liên kết Vấn Đáp. [Ảnh Play Mode](images/c2-chim-lac-statue-in-game-2026-11-26.png). |
| **Ba mảnh Mặt Trời Lông Chim — bản chạm khắc cuối** | Có mesh lông chim và visual cổ vật của dự án để làm bản đọc gameplay. Chưa có bộ ba mảnh điêu khắc đồng khớp chính xác thành một mặt trời như concept. | Ba mesh riêng và một mesh ghép hoàn chỉnh; có bề dày, mặt trước đọc rõ từ camera thứ ba; cùng chất liệu đồng/xanh ngọc, texture 1K hoặc dùng chung atlas 2K cho cả bộ. Không tạo item ID mới. |
| **Lông Gió Lớn — bản trang trí cuối** | Có thể dùng biến thể lớn của mesh `Feather_LowPoly.asset`. Chưa có mesh độc nhất với hoa văn chi tiết đúng ảnh concept. | Tỷ lệ khác Lông Chim Lạc thường, hình lông dài với đường đồng rõ; gắn vào visual của bệ P4, giữ `c2_tool_long_gio_lon`. |
| **Hắc Ảnh/Hắc Ảnh Ném — hình cuối theo concept** | Prefab và rig Ghost A08 đang có để kiểm gameplay, nhưng chưa có thân cao, tay dài và dải khói rách như bảng quái đã duyệt. Đây là thay visual của hai loại hiện hành, không thêm loại quái. | Giữ root, hitbox, receiver, EnemyBrain/ThrowerBrain và điểm phóng đạn; model nguồn có rig/clip di chuyển, cận chiến, báo ném/ném, choáng và chết; texture 2K/URP Lit. Không đổi màu thân khi suy yếu; giữ sao choáng. |
| **Bia đá cổ khắc chữ/hoa văn** | **Đã dùng ZIP người dùng giao ngày08/11** cho năm bia hiện có. Bản dẫn xuất LOD0/1, atlas nhúng GLB thu1K và URP Lit; giữ lore/ref/ID. [Bằng chứng](C2_USER_REVISION_2026-11-08.md). | Không còn thiếu mesh bia. Còn thiếu thông tin tác giả/URL/LICENSE của ZIP; không suy thành CC0/CC BY. Chưa coi là nghiệm thu mỹ thuật bằng tay. |

Đá/vách A09, cây A11, cầu/cột A10, mái cong/chuông C2, bệ A24, cổng A22, lá/nấm/chai thuốc và Hắc Ảnh/Hắc Ảnh Ném đã có nguồn hoặc visual trong dự án để tiếp tục dựng. Chưa cần thêm pack địa hình. Mái/hoa văn/thần điểu là cách điệu hư cấu lấy cảm hứng Việt Nam.

Khi bổ sung model, kèm tác giả, URL nguồn, tệp LICENSE/điều khoản và credit cần ghi. Các hồ sơ nguồn A22/A24 còn phải hoàn thiện trước phát hành theo `CHAPTER02_ASSET_CREDITS.md`.
