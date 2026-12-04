# Tài liệu dự án Sơn Đoòng

Kiểm kê toàn dự án ngày **04/11/2026**, cập nhật môi trường C1 mở rộng ngày **05/11/2026** và chỉ mục làm việc ngày **06/11/2026**, Asia/Bangkok. Mục tiêu: **5 chương; ưu tiên môi trường chương 1 trước; chưa chốt hạn mới**. Lịch 7 ngày và lịch 12 tuần trong spec là lịch tham chiếu cũ.

## Tìm tài liệu theo công việc

Đọc `PROJECT_MEMORY` và phần mới nhất của `PROJECT_STATUS` trước công việc gameplay/art. Chỉ mở tài liệu chuyên biệt, các hàng `REQUIREMENTS_MATRIX` và phần `spec/` liên quan tới thay đổi đang làm; khi chỉ sửa tài liệu, đọc nguồn mà tài liệu đó tóm tắt. `AGENTS.md` ở thư mục gốc là quy trình làm việc ngắn.

| Tài liệu | Dùng để biết |
| --- | --- |
| [PROJECT_MEMORY](PROJECT_MEMORY.md) | Thiết kế và quyết định hiện hành; quy tắc phải giữ |
| [PROJECT_STATUS](PROJECT_STATUS.md) | Trạng thái thật, bằng chứng kiểm thử và việc còn lại |
| [C1_MIRROR_AND_WARNING_REVISION](C1_MIRROR_AND_WARNING_REVISION_2026-11-12.md) | Đèn có bệ cho gương C1, bỏ dấu đỏ đòn C1–C2, ảnh và audit |
| [AN_HUMAN_MODEL_OPTIONS](AN_HUMAN_MODEL_OPTIONS_2026-11-12.md) | Nguồn model người miễn phí để chọn trước khi thay robot An |
| [AN_QUATERNIUS_IMPLEMENTATION](AN_QUATERNIUS_IMPLEMENTATION_2026-11-13.md) | An nam tóc đen ngắn từ A02/A03 Standard, nguồn CC0, prefab, ảnh và Play Mode C1 |
| [FOCUS_DIRECTION_AND_UI_REVIEW](FOCUS_DIRECTION_AND_UI_REVIEW_2026-11-19.md), [UI đã duyệt](UI_HUD_PROPOSAL_2026-11-19.md) | An đã hết đi ngược khi Focus theo xác nhận chơi tay; HUD/Túi đồ/Cài đặt đã áp dụng và kiểm Play Mode C1/C2 |
| [C1C2_ATTACK_VISUALS](C1C2_ATTACK_VISUALS_2026-11-12.md) | Rung trống/chuông và VFX skill enemy/boss hai chương |
| [C2_BELL_FIRE_REPAIR](C2_BELL_FIRE_REPAIR_2026-11-11.md) | Sửa tương tác ba chuông và thay đèn sen checkpoint C2 bằng lửa động |
| [C2_USER_GLB_REVISION](C2_USER_GLB_REVISION_2026-11-11.md) | Ba GLB người dùng đưa, cầu tây, vòng cổng thoát, ảnh và kiểm chứng 11/11 |
| [REQUIREMENTS_MATRIX](REQUIREMENTS_MATRIX.md) | Từng yêu cầu: nguồn, triển khai hiện có, khoảng thiếu và mức kiểm chứng |
| [CURRENT_ARCHITECTURE](CURRENT_ARCHITECTURE.md) | Component/API/ID/save/input/scene thực tế sau merge |
| [ART_BIBLE](ART_BIBLE.md) | Hướng Mid Poly Stylized Việt Nam, chuẩn texture/URP Lit/LOD và điều chưa chốt |
| [GAME_DESIGN](GAME_DESIGN.md) | Tóm tắt vòng chơi/chương và ranh giới map, nhân vật, NPC, vật phẩm |
| [TECHNICAL_DESIGN](TECHNICAL_DESIGN.md) | Hợp đồng kỹ thuật hiện dùng và quy tắc sửa runtime |
| [TASKS](TASKS.md) | Ảnh chụp công việc và mức bằng chứng; trạng thái mới nhất vẫn ở PROJECT_STATUS |
| [DONGSON_DRUM_WORKLOG](DONGSON_DRUM_WORKLOG.md) | Ba trống giải đố C1 dùng FBX ndnguyen3d từ ZIP06/11, texture2K/PBR, ảnh, credit và kiểm thử |
| [SPEC_INDEX](SPEC_INDEX.md) | Tìm đúng phần thiết kế nguồn và phiên bản đã đối chiếu |
| [CHAPTER02_MECHANICS_PLAN](CHAPTER02_MECHANICS_PLAN.md) | Chia cơ chế Chim Lạc thành từng lượt; sửa phần đã có trước, phần mới làm khi người dùng yêu cầu tiếp |
| [C2_OPENING_WORKLOG](C2_OPENING_WORKLOG.md) | Lượt1 đã đạt: sửa cổng C1 bị vách che, nối C1→C2, giấy/lông/hướng dẫn đầu chương, save/Continue |
| [C2_TRAVERSAL_WORKLOG](C2_TRAVERSAL_WORKLOG.md) | Lượt2 đã đạt:4Space/đáp bằng controller, cột gió trong suốt, camera và mid save/death/Continue |
| [C2_KNOWLEDGE_WORKLOG](C2_KNOWLEDGE_WORKLOG.md), [C2_KNOWLEDGE_SOURCES](C2_KNOWLEDGE_SOURCES.md) | Lượt3: chuông/giấy/bia/quiz, thưởng nguyên tử và cờ sai qua Continue; nguồn trực tiếp |
| [C2_BRIDGE_WORKLOG](C2_BRIDGE_WORKLOG.md) | Lượt4: Ghost/quái ném/choáng, đạn và cửa an toàn khi lưu lỗi; E/RMB/W/Space qua hai khe/hai gờ |
| [C2_ARENA_WORKLOG](C2_ARENA_WORKLOG.md) | Lượt5 cơ chế: pha2/hit/choáng/quạt, HUD, win/save-retry/Continue và chuỗi input thật; cân tay/art cuối7 |
| [C2_ENDING_WORKLOG](C2_ENDING_WORKLOG.md) | Lượt6: phục dựng/ba câu/lời Chim Lạc, save lỗi/thử lại/Journal và menu/Continue; art/Windows có bằng chứng lượt7 |
| [C2_ENVIRONMENT_WORKLOG](C2_ENVIRONMENT_WORKLOG.md), [asset/âm thanh C2](CHAPTER02_ASSET_CREDITS.md) | Lượt7: năm khu có đồ họa, HUD/túi C2 và âm thanh riêng; hồi quy/Windows và giới hạn nghiệm thu |
| [C2_APPROVED_WORLD_WORKLOG](C2_APPROVED_WORLD_WORKLOG.md), [model C2 cần bổ sung](C2_MISSING_MODELS.md) | Bản đồ vòng theo concept đã duyệt 08/11: P1–P5, đá lớn/thạch nhũ/trần hang, item và kiểm chứng riêng cho tọa độ mới |
| [Nguồn model thiếu C2 và bia đá cổ](C2_ASSET_SOURCES_2026-11-08.md) | Link cụ thể, license theo nguồn, mức phù hợp và phần cần chỉnh; phân biệt ứng viên với asset đã nhập |
| [C2: bia, Túi sơ cứu và cổng hai cánh](C2_USER_REVISION_2026-11-08.md) | Bia ZIP, nguyên liệu/craft, cổng mở chậm, bệ cuối; nguồn cột gió đã được duyệt ở lượt tiếp |
| [C2: cột gió Vefects trắng ngọc](C2_WIND_VEFECTS_WORKLOG.md) | Nguồn đã duyệt, license, bản hiệu ứng C2, ảnh và kiểm chứng riêng |
| [C2: đèn sen, cửa, Lá cẩm và bệ lông chim](C2_ART_FEEDBACK_2026-11-08.md) | Phản hồi mỹ thuật: cửa mở vào trong/khóa trận, cổng ra, đèn A21 và các bệ Đông Sơn |
| [C2: nguyên liệu, cửa, lông chim, chuông và Hắc Ảnh](C2_FOLLOWUP_2026-11-10.md) | Sửa phản hồi 09–10/11: 3+3 nguyên liệu, cổng vào/ra, gợi ý chuông và clip choáng C2; ảnh và Play Mode |
| [C1_GUIDES_PEDESTALS](C1_GUIDES_PEDESTALS.md) | Mới nhất05/11: giấy giới thiệu/điều khiển/trước Kim Quy, bệ và vật phẩm đúng tâm, khôi phục bệ đèn |
| [C1_REVISION_WORKLOG](C1_REVISION_WORKLOG.md) | Mới nhất 05/11: chế trong túi, giấy gợi ý, A20/A22/A23/A24, lửa động, choáng quái và sương |
| [CHAPTER01_COMPLETION_WORKLOG](CHAPTER01_COMPLETION_WORKLOG.md) | C1 mới nhất: sửa meta/khe hang/camera, FBX quái/đèn/cửa, UI/audio, Play Mode và bản Windows |
| [CHAPTER01_EXPANDED](CHAPTER01_EXPANDED.md) | C1 mở rộng 05/11: năm khoang, bốn lối hang nối, cấu trúc scene, tọa độ, asset và kiểm chứng |
| [CHAPTER01_ENVIRONMENT](CHAPTER01_ENVIRONMENT.md) | Bối cảnh toàn năm khu C1, sửa tiếp xúc đá/cỏ, asset miễn phí, ảnh và giới hạn kiểm chứng |
| [CAMP_ENVIRONMENT](CAMP_ENVIRONMENT.md) | Khu mẫu Trại Giếng Trời, scene preview, asset, bố cục và cách kiểm tra |
| [AUDIO_SETTINGS](AUDIO_SETTINGS.md), [QUEST_HUD](QUEST_HUD.md) | Cấu hình hiện có và yêu cầu âm thanh/HUD còn thiếu sau merge |
| [INVENTORY_POTIONS](INVENTORY_POTIONS.md), [CAMP_CRAFTING](CAMP_CRAFTING.md) | Túi/chế bình máu trong C1, dùng Q và E checkpoint lưu riêng |
| [ENVIRONMENT_ASSET_TRIALS](ENVIRONMENT_ASSET_TRIALS.md), [UNITY_IMPORT_FIXES](UNITY_IMPORT_FIXES.md) | Asset đã thử, lịch sử sửa import và giới hạn của bằng chứng |

## Cách giải quyết khác biệt

1. Yêu cầu mới nhất của người dùng ưu tiên cao nhất. Ngày06/11 chốt **Mid Poly Stylized Việt Nam**, texture 1K mặc định/2K cho nhân vật và công trình chính, URP Lit, LOD cho vật thể lớn; low poly ngày04/11 là mốc trước. Các quyết định **Master/Music/SFX**, HUD mở đầu **Vườn Rêu**, tiến độ **3mảnh/2câu đố** vẫn giữ. Ngày05/11 chuyển chế thuốc vào túi thay bàn, dùng A20/A22/A23/A24 thực tế, giấy gợi ý tùy chọn và choáng Hắc Ảnh4s/Hộ vệ2s; trống giải đố đã thay bằng model mới 06/11. Ngày13/11, An được thay hình thành người Quaternius nam, giữ gameplay root; đang chờ duyệt art cuối.
2. `spec/chapters/` và kế hoạch §55 chi tiết hóa chương; §40–54 thay các điểm mâu thuẫn trong §1–39. Phần cũ còn giá trị khi chưa bị thay thế.
3. Code/scene là bằng chứng của **cái đang có**. Code thiếu một yêu cầu không có nghĩa người dùng đã bỏ yêu cầu đó. Ghi khoảng thiếu vào bảng yêu cầu; không tự sửa thiết kế để hợp thức hóa code.
4. File/prefab tồn tại, cấu hình đã đọc, thử Editor, thử Play Mode và thử Windows build là các mức khác nhau. Không chuyển kết quả của phiên bản trước merge sang phiên bản hiện tại.

## Báo cáo và lịch sử

- [Rà soát runtime](reports/RuntimeAudit_2026-11-04.md), [rà soát phạm vi/chương](reports/ScopeAudit_2026-11-04.md), [kiểm kê cấu trúc/tham chiếu](reports/ProjectAudit_2026-11-04.json).
- [53 kiểm tra Play Mode Trại Giếng Trời](reports/CampEnvironment_PlayMode_2026-11-04.json) là bằng chứng sau merge cho đoạn trại, không phải toàn bộ 5 chương.
- [PROJECT_STATUS trước đồng bộ](history/PROJECT_STATUS_before_sync_2026-11-04.md) và [PROJECT_MEMORY trước đồng bộ](history/PROJECT_MEMORY_before_sync_2026-11-04.md) giữ nhật ký cũ. Các mô tả “hiện tại” trong thư mục `history/` chỉ thuộc mốc cũ, không dùng làm chỉ dẫn triển khai.

Đợt đồng bộ tài liệu ban đầu chỉ đối chiếu tĩnh. Các lượt điều khiển và bối cảnh C1 sau đó có sửa code/scene và kiểm thử riêng, ghi tại PROJECT_STATUS. Backlog còn thiếu không tự trở thành lệnh triển khai.
