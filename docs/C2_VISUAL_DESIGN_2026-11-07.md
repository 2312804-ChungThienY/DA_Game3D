# Bộ hình duyệt Chương 2 — Chim Lạc: Giếng Trời

**Đã được người dùng duyệt; yêu cầu tiếp tục dựng ngày 08/11/2026.** Bộ hình mở rộng [sơ đồ bố cục vòng](C2_MAP_PROPOSAL.md) ngày 06/11. Đây là ảnh concept để chốt hướng art, **không phải ảnh chụp Unity, asset 3D đã nhập hoặc bằng chứng gameplay chạy được**. Sơ đồ SVG trong tài liệu trước định nghĩa thứ tự khu; các ảnh dưới đây diễn tả góc nhìn, chất liệu và hình thái. Người dùng loại cả ba mẫu chim miễn phí bên dưới; model còn thiếu theo [danh sách bổ sung](C2_MISSING_MODELS.md).

## Toàn tuyến và năm khu

![Bố cục toàn chương](images/c2-map-concept-2026-11-06.png)

| Khu | Hình duyệt | Gameplay và tiêu điểm hình ảnh |
| --- | --- | --- |
| P1 Đáy Giếng Gió | ![P1](images/c2-design-p1-2026-11-07.png) | Spawn từ C1, lửa lưu `c2_cp_start`, Lông Chim Lạc, cột gió đầu, gờ +5 m, bia/bệ và mảnh 1. Tia nắng dẫn mắt từ lối vào tới lông và cột gió; mép vực, bệ đáp rõ ràng. |
| P2 Vách Gió | ![P2](images/c2-design-p2-2026-11-07.png) | Hai cột gió và hai bệ +9/+13 m, bia/bệ và mảnh 2. Đá vách tạo nhịp leo dọc; cây chỉ ở rìa, không che vùng đáp hoặc camera. |
| P3 Nhà Sàn Đá Treo | ![P3](images/c2-design-p3-2026-11-07.png) | Mốc `c2_cp_mid`, ba nhà sàn/ba chuông, phù điêu thứ tự **2–3–1**, cột cuối chỉ mở sau giải chuông, bia/bệ và mảnh 3 trên gờ +18 m. Chuông và dấu tương ứng phải nhìn thấy từ vị trí tương tác. |
| P4 Cầu Mây Gãy | ![P4](images/c2-design-p4-2026-11-07.png) | Cầu rộng gameplay 3 m, **hai khe 1,5 m**, hai Hắc Ảnh tuần tra, hai Hắc Ảnh Ném trên hai gờ, bệ trao Lông Gió Lớn + 2 thuốc, `c2_cp_arena`, cửa cần ba mảnh và công cụ. Bố trí vật nấp trước vùng bị ném; không che mép nhảy. |
| P5 Đỉnh Tổ Chim | ![P5](images/c2-design-p5-  2026-11-07.png) | Arena tròn khoảng 18 m, ba cột đậu, cột gió giữa, **hai khe rơi ở rìa**, Chim Lạc, bệ phục dựng, ba câu Linh Thần và lối kết. Cổng cuối trong hình ở trạng thái chưa hoạt động. Trùm mang dáng **thần điểu trang nghiêm** theo lựa chọn người dùng. |

Các bậc, cổng và họa tiết trong ảnh chỉ là diễn đạt hình ảnh. Không thêm đường tắt, chuông, vật phẩm, quái hoặc nhiệm vụ ngoài [đặc tả C2](../spec/chapters/C2_Chim_Lac.md). Hình P3/P4 có phông xa từ khu khác để diễn tả tầm nhìn; không đồng nghĩa khoảng cách mét hoặc lối đi có thể bỏ qua câu đố. Nhà sàn đá treo, cột gió, thần điểu và hoa văn phát sáng là **hư cấu**; tư liệu về hố sụt và hoa văn trống/nhà sàn đã được nhóm đối chiếu ở [nguồn tri thức C2](C2_KNOWLEDGE_SOURCES.md), không phải chứng cứ phục dựng một công trình lịch sử cụ thể.

## Vật phẩm, quái và bối cảnh gần

![Bảng vật phẩm](images/c2-design-items-2026-11-07.png)

Bảng vật phẩm sắp theo thứ tự trái sang phải: hàng trên **Lông Chim Lạc → mảnh 1 → mảnh 2 → mảnh 3 → Lông Gió Lớn**; hàng dưới **Bình máu → Lá cẩm → Linh chi → chuông gió → Mặt Trời Lông Chim đã phục dựng**. Ba mảnh tạo đúng một cổ vật; hình vẽ không gợi ý thêm loại thưởng hoặc công thức. Vật phẩm có viền sáng/hoa văn để đọc được từ camera thứ ba, nhưng màu và kích thước cuối phải xem trong Game View.

![Bảng Hắc Ảnh và Chim Lạc](images/c2-design-enemies-2026-11-07.png)

Hai Hắc Ảnh dùng cùng họ silhouette tối: bản cận chiến và bản ném phân biệt ở dáng tay/báo đòn. Hình nhỏ cúi đầu và sao ở bảng là **trạng thái choáng**, không phải quái thứ ba; thân không đổi màu khi suy yếu. Chim Lạc là sinh vật có cánh/cổ/đuôi cần chuyển động theo FSM; tượng chim ở kiến trúc chỉ là trang trí, không thay model trùm. Bảng hình mới là mục tiêu mỹ thuật, chưa phải mesh/rig/animation có thể gắn trực tiếp.

## Kiểm kê nguồn trước khi tạo asset mới

| Hạng mục | Đang có trong dự án | Quyết định cho bản duyệt |
| --- | --- | --- |
| Nền/vách/đá/cây | A09 Mines and Cave Set, A11 Ultimate Stylized Nature Pack, mesh/material `Chapter02Environment` | Ưu tiên tái dùng, chỉnh vật liệu/LOD dẫn xuất sau khi được duyệt; không cần tìm pack mới lúc này. |
| Cầu/lan can/cột/nhà sàn | A10 Ultimate Modular Ruins Pack; `Curved_House_Roof.asset`, `Bronze_Wind_Bell.asset` | Ưu tiên bản đang có; không xem mái cong hư cấu là nhà sàn Đông Sơn xác thực. |
| Gameplay props | `PF_WindColumn`, `PF_SequenceBell`, `PF_QuizPedestal`, `PF_RelicAltar`, cổng A22/bệ A24, visual pickup và audio C2 hiện có | Giữ component/ID/ref; có thể làm visual variant, không thay logic để khớp hình. A22/A24 cần hồ sơ URL/tác giả/license trước phát hành. |
| Quái thường | `PF_HacAnh` và `PF_HacAnhNem`, dùng Ghost A08 theo worklog | Dùng lại prefab/rig/receiver; chỉ đổi visual trong phạm vi được duyệt. |
| Thuốc/lá/nấm | A17 Ultimate RPG Pack, A19 Ultimate Crops Pack và visual pickup C2 hiện có | Dùng lại/điều chỉnh material nếu phù hợp; không tự thêm item ID. |
| Chim Lạc cuối | Chỉ có combat proxy và `ChimLacPresentation` hiện tại | Đây là thiếu hụt art thực sự. Thử nguồn miễn phí bên dưới; chỉ cân nhắc tạo mới nếu không nguồn nào phù hợp rig, silhouette, license và FSM. |

**Ba ứng viên cũ đã bị người dùng loại vì không hợp thần điểu trang nghiêm; giữ link làm lịch sử, không dùng cho bản dựng:**

1. [Stylized bird — Sketchfab](https://sketchfab.com/3d-models/stylized-bird-a9fe3d83b94d4d249d1597537de018ee): trang ghi rig, CC BY; cần kiểm file gốc/clip và mức chỉnh dáng.
2. [Low Poly Bird (Animated) — Sketchfab](https://sketchfab.com/3d-models/low-poly-bird-animated-82ada91f0ac64ab595fbc3dc994a3590): rig + animation, CC BY; có thể làm nền rig nhưng chi tiết thấp hơn concept.
3. [Sparrow – Quirky Series — Sketchfab](https://sketchfab.com/3d-models/sparrow-quirky-series-289e7db66cfa45fbbe7624b8f48f6c8c): trang ghi nhiều clip và LOD, CC BY; hình dễ thương có thể không đạt hướng thần điểu trang nghiêm.

Các trang nguồn chỉ là **ứng viên**. Trước khi nhập phải kiểm nội dung tệp tải, chủ sở hữu, license/credit, chất lượng rig/animation, số poly/texture và tương thích Unity 6000.4/URP 17.4.0. Không mua asset, không tự tạo model Chim Lạc trong lượt duyệt hình.

## Đối chiếu cơ chế trước khi dựng

- **P1–P3:** năng lực gió phải được nhặt trước khi cột hoạt động; nhảy từ hover sang đúng gờ +5/+9/+13/+18 m. P3 vẫn phải giải chuông 2–3–1 để mở cột cuối, bia/phù điêu cần tầm nhìn và khoảng tương tác thật. Hình cảnh quan không được che trigger, mép đáp hoặc prompt.
- **P4:** hai khe phải giữ kích thước/collider đủ cho lộn/nhảy hiện hành; hai quái ném có tầm 14 m và LOS nên gờ/đá nấp phải được đặt để người chơi thấy và né báo đòn khi tới khe. Đổi hướng cầu sang tây đòi hỏi đặt lại patrol, facing, projectile LOS, checkpoint và camera; đây là thay đổi gameplay hình học, không thể coi test trên scene cũ là nghiệm thu.
- **P5:** cột giữa chỉ bật sau khi nhận `c2_tool_long_gio_lon`; Focus Chim Lạc khi đang đậu và An đang hover đủ 1,5 s, rơi choáng 4 s/trần 60 sát thương, HP≤100 đổi nhịp. Ba cột đậu và hai khe rơi phải giữ LOS/cảnh báo gió/lao. Thắng mới phục dựng, sau đó ba câu Linh Thần rồi lối kết; C3 chưa có, nên lối kết không chuyển giả sang C3.
- **Túi/save:** mảnh 1–3, công cụ, thuốc, quiz, checkpoint và boss giữ ID/schema hiện tại. Bệ P4 vẫn nhận lại được thưởng nếu trước đó túi đầy, không nhân thưởng; Continue tại ba mốc phải đưa An vào vị trí an toàn mới.
- **Nhịp chơi:** năm khu, bốn bệ vấn đáp, câu đố chuông, cầu/quái và boss 200 HP có thể vượt mục tiêu 10–15 phút nếu đường vòng quá dài hoặc đánh lặp. Bản vẽ không thêm nhiệm vụ bắt buộc; phải chơi tay toàn tuyến và đo thời lượng người mới sau khi dựng. Chưa có kết luận cân bằng từ concept.

## Trình tự thực hiện sau khi người dùng duyệt

1. Chụp trạng thái Editor, scene/prefab dirty, root/ref/ID, collider/NavMesh/checkpoint; lưu bản nguồn C2 an toàn rồi lập bảng vị trí cũ→mới. Không đụng scene C1 đang dirty hoặc model/rig An.
2. Dựng/kiểm **P1** rồi **P2**, mỗi khu có ảnh Game View, đường đi/cột gió/camera/Continue.
3. Dựng/kiểm **P3**, xác nhận ba chuông, phù điêu, mảnh và checkpoint giữa.
4. Dựng/kiểm **P4**, hai khe/gờ, quái ném, cửa và checkpoint trước trùm.
5. Dựng/kiểm **P5**, chọn asset chim miễn phí phù hợp trước khi tạo mới, rồi hoàn thiện visual/animation trùm và kết chương.
6. Chạy compile/Console, kiểm scene/ref/ID/save, Play Mode toàn tuyến và Windows build; chơi tay để đánh giá cơ chế, nhịp trận, âm thanh, hiệu năng và thời lượng theo máy/tuyến rõ ràng. Báo riêng điều chưa đạt.

**Kiểm chứng lượt này:** đã đọc source/design/worklog và kiểm asset trên đĩa; ảnh tạo bằng imagegen tích hợp, chưa có model/game asset mới. Unity MCP không hiện trong bộ tool của phiên nên chưa đọc live Editor/Console hoặc chạy Play Mode; không sửa `03_GiengTroiChimLac.unity`, prefab, script, scene dirty hay save.
