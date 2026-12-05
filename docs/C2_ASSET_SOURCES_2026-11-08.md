# Nguồn model còn thiếu C2 và bia đá cổ — 08/11/2026

**Cập nhật sau lượt tìm nguồn:** người dùng đã giao dùng `bia-a-chua-hien.zip`; năm bia đã được thay visual trong scene C2, không còn chỉ ở trạng thái đề xuất. Thông tin license nguồn vẫn chưa có. Nguồn cột gió chờ duyệt và bằng chứng dựng ở [lượt điều chỉnh C2](C2_USER_REVISION_2026-11-08.md). Phần bên dưới ghi kết quả nghiên cứu trước quyết định dùng ZIP.

Người dùng yêu cầu tìm nguồn cho toàn bộ [model còn thiếu](C2_MISSING_MODELS.md), bổ sung **bia đá cổ khắc chữ/hoa văn**. Ưu tiên miễn phí, Mid Poly Stylized Việt Nam, hang Sơn Đoòng giả tưởng/huyền bí; giữ hướng Chim Lạc thần điểu trang nghiêm. Ba mẫu chim dễ thương đã bị loại vẫn giữ trạng thái bị loại.

Đây là **danh sách nguồn để lựa chọn**, chưa tải gói model, nhập Unity, sửa scene hoặc tạo model mới. Số tam giác/rig/định dạng/license dưới đây là thông tin trang cung cấp, chưa phải kết quả kiểm tệp trong Unity. Một số trang Sketchfab chặn mở trực tiếp bằng HTTP403; thông tin của các trang đó được đối chiếu qua kết quả tìm kiếm được lập chỉ mục, chưa xác nhận tải thành công bằng tài khoản.

## Đề xuất theo từng mục

| Hạng mục | Nguồn nên xem trước | Kết luận thực tế |
| --- | --- | --- |
| Chim Lạc chiến đấu | R01; R02 chỉ để đối chiếu | Chưa tìm được model miễn phí vừa đúng hình đã duyệt vừa đủ bộ animation. R01 là nền chim thần có thể sửa lớn; chưa chọn làm bản cuối. R02 đúng tên nhưng có phí, không thuộc lựa chọn miễn phí. |
| Linh Thần Chim Lạc thu cánh | Dùng chung model/rig được chọn cho hàng trên | Là pose/animation của cùng Chim Lạc; không cần mua/tải một loài chim thứ hai. |
| Ba mảnh Mặt Trời Lông Chim và bản ghép | **R03 đã có trong project** | Ưu tiên tạo mesh dẫn xuất từ nguồn đồng Đông Sơn hiện có, kết hợp motif lông chim của dự án. Chưa có bộ ba mảnh tải sẵn đúng thiết kế. |
| Lông Gió Lớn | **R04**, R05 dự phòng | Có nguồn lông 3D miễn phí rõ định dạng; vẫn cần chỉnh hình và hoa văn đồng/ngọc theo concept. So sánh với mesh lông đã có trước khi nhập. |
| Hắc Ảnh cận chiến | **R06**, R07 dự phòng hình dáng | R06 thuận lợi hơn về FBX/rig; vẫn cần thay hình mặt, thân và dải khói để đạt concept. Không phải bản Hắc Ảnh cuối tải về dùng ngay. |
| Hắc Ảnh Ném | Dùng chung nền R06 và biến thể trình bày | Cần thêm/retarget động tác báo ném và ném; trang không xác nhận có các clip này. Giữ root/điểm phóng/ThrowerBrain của dự án. |
| Bia đá cổ khắc chữ/hoa văn | **R09**, rồi R10/R11 | Có nguồn thân bia stylized để đổi mặt khắc thành nội dung C2. R12 dùng tham khảo dáng bia Việt; chưa có quyền tải/sử dụng được xác minh. |

## Chim Lạc

| Mã và nguồn trực tiếp | Miễn phí/license theo nguồn | Dữ liệu và mức phù hợp |
| --- | --- | --- |
| **R01 — [phoenix bird — NORBERTO-3D](https://sketchfab.com/3d-models/phoenix-bird-844ba0cf144a413ea92c779f18912042)** | Có Download Free, **CC Attribution** | Khoảng 4,1k tam giác; tác giả ghi có rig/animation. Có dáng chim thần nhưng hình thái/màu phượng lửa khác concept đồng–ngọc; phải chỉnh cổ, mỏ, mào, đuôi và cánh. Chưa có bằng chứng đủ clip đậu/quạt/lao/choáng/giải thoát. Chỉ là ứng viên nền kỹ thuật. |
| **R02 — [Chim Lac Bird – Rigged – Animated — polybankstudio](https://www.cgtrader.com/3d-models/animal/bird/chim-lac)** | **$145** khi kiểm, Royalty Free; không miễn phí | Trang ghi nguồn Blender và rig/animation. Ghi riêng để người dùng biết mẫu đúng tên đã được kiểm; không mua, không tính là đáp ứng yêu cầu free. |

Quyết định đề xuất: giữ concept đã duyệt làm chuẩn hình, không thay bằng chim nhỏ hoặc mẫu phượng lửa nguyên bản chỉ vì có rig. Nếu nguồn miễn phí tiếp tục không đạt hình, phần tạo hình riêng vẫn là khoảng thiếu được ghi rõ; tìm được link không đồng nghĩa đã giải quyết model cuối.

## Cổ vật và lông gió

| Mã và nguồn trực tiếp | Miễn phí/license theo nguồn | Cách dùng đề xuất |
| --- | --- | --- |
| **R03 — [Trống đồng Đông Sơn – Việt Nam — ndnguyen3d](https://sketchfab.com/3d-models/trong-ong-ong-son-viet-nam-21e418a517a74b49a17ebbad94ba26c0)** | Download Free, **CC Attribution** | Khoảng 9,9k tam giác theo trang; nguồn và texture đã có tại `Assets/_Project/Art/DongSonDrum/Source`. Dùng mặt trống/hoa văn làm nền để xây bản cổ vật C2 và ba mảnh dẫn xuất; giữ bản nguồn và credit. Việc chia mảnh/ghép hình lông chim vẫn phải làm riêng. [Hồ sơ đã nhập](DONGSON_DRUM_WORKLOG.md). |
| **R04 — [Feather — Pixor](https://pixor.art/library/pickups/feather/)** | **CC0**, có tải GLB và Blender | 172 tam giác, có bộ phận/material đặt tên. Đây là **mesh 3D**, không bắt buộc dùng sprite pixel. Nền lông dễ chỉnh; tăng độ dày/chi tiết, đổi đồng–ngọc và khắc thêm đường nét để thành Lông Gió Lớn. |
| **R05 — [Light Princess Feather LowPoly — dudecon](https://sketchfab.com/3d-models/light-princess-feather-lowpoly-d423b5a3e60c43faa21953c9b14e105b)** | Có tải miễn phí; badge **CC Attribution**, mô tả tác giả lại ghi Public Domain | 35 tam giác, hình lông cong màu vàng; khá thô cho bản cuối. Trang dẫn [bản medium](https://skfb.ly/pwNJY), nhưng lượt này chưa mở/xác minh được bản medium. Giữ dự phòng, chưa ghi CC0 hoặc hứa chất lượng bản medium. |

R03 là nguồn phù hợp để **tái dùng trước khi tải mới**. Không dùng mặt trời Aztec, huy hiệu game khác hoặc huy chương phương Tây để thay trực tiếp cổ vật Mặt Trời Lông Chim. Ba mảnh C2 vẫn là cùng một cổ vật và giữ các ID `c2_frag_1..3`.

## Hắc Ảnh và Hắc Ảnh Ném

| Mã và nguồn trực tiếp | Miễn phí/license theo nguồn | Dữ liệu và phần còn phải làm |
| --- | --- | --- |
| **R06 — [Ghoul Low Poly PBR and Hand paint — fairblay96](https://www.cgtrader.com/free-3d-models/character/fantasy-character/ghoul-low-poly-3d-model-pbr-and-hand-paint)** | **Free Download**, Royalty Free License **(no AI)** | Trang ghi 21.160 tam giác, FBX/OBJ/Maya/Max, có rig và animation thở/pose; texture4K cần bản import2K. Là nền humanoid để thử đổi hình/bề mặt và retarget; chưa có đủ bộ clip cận chiến/ném/choáng/chết được xác nhận. Không dùng model làm dữ liệu đầu vào cho công cụ tạo sinh khi điều khoản không cho phép. |
| **R07 — [Creeping Shadow Creature — Purple.Point](https://sketchfab.com/3d-models/creeping-shadow-creature-free-horror-3d-model-53e77576ca0b4c5988ba2991a4bff075)** | Download Free, **CC Attribution** | 99,2k tam giác, PBR; gần chủ đề bóng tối hơn nhưng nặng và thiên horror. Trang chưa xác nhận rig/clip. Cần giảm poly, rig và chỉnh mức stylized; không ưu tiên nhập ngay. |
| **R08 — [Demon — Stormhyde / Hayden Barnett](https://www.stormhyde.com/demon)** | Tác giả cho dùng miễn phí cá nhân và thương mại | Có rig Maya `.ma/.mb`, mesh `.obj` và diffuse. Có thể thử làm nền anatomy; cần quy trình chuyển rig sang FBX, sửa hình quỷ và làm animation. OBJ không tự chứa rig; không coi đây là FBX sẵn dùng trong Unity. |

Ưu tiên thử **một** nền R06 cho hai vai trò hiện có, sau đó chỉnh hình riêng. Dải khói rách, cúi đầu và sao choáng cần khớp gameplay; không đổi cơ chế suy yếu hoặc thêm loại quái mới. Có thể giữ rig/clip A08 hiện tại trong khi so sánh, thay vì nhập cả ba nguồn cùng lúc.

## Bia đá cổ khắc chữ/hoa văn

| Mã và nguồn trực tiếp | Miễn phí/license theo nguồn | Đánh giá cho C2 |
| --- | --- | --- |
| **R09 — [Rune Stone — Grab3D](https://grab3d.com/models/props/rune-stone/)** | **$0, CC0**; nguồn ghi không cần đăng nhập | 12.146 tam giác, texture2K, trang cung cấp GLB/FBX/BLEND/OBJ. Bia đứng stylized có rêu và phần khắc phát sáng; hình khối phù hợp để thử trước. Đổi mặt khắc thành chữ/hoa văn C2; tạo bản texture1K và material URP Lit. Chưa kiểm file tải. |
| **R10 — [Runestone — Rob Ortiz](https://sketchfab.com/3d-models/runestone-1aa38beb0c3049a188edf2096a9731fb)** | Download Free, **CC Attribution** | 10,1k tam giác; chủ đề cổ/mystical, phù hợp làm nguồn thân đá. Cần đổi nội dung mặt khắc và kiểm các phần scene đi kèm khi tải. |
| **R11 — [Low Poly Fantasy Rune Stone — Danciu Cristian-Alexa](https://sketchfab.com/3d-models/low-poly-fantasy-rune-stone-b78539a01fce41fea5d4ad1d1afd7b83)** | Download Free, **CC Attribution** | 2,1k tam giác, mặt đá có ký hiệu sáng. Nền nhẹ, hình đơn giản hơn concept; cần chỉnh mặt chữ/hoa văn và cân emission. |
| **R12 — [Bia đá lưng rùa Chùa Trầm — Atlantic Truong / Vietnam 3D](https://sketchfab.com/3d-models/turtle-borne-stele-at-tram-pagoda-224e0c872e354e4c8c0b98083a8e5c26)** | **Chưa thấy Download hoặc license dùng lại trên trang đọc được** | 638,3k tam giác theo trang. Dáng bia Việt phù hợp làm tham chiếu khung/đế/độ cũ; chưa tính là nguồn free được phép nhập. Muốn dùng chính model phải có quyền từ tác giả và tối ưu riêng. |

Đề xuất cho game: thân đá cũ có mép mòn, mặt khắc có khoảng trống để đọc; dùng nội dung bia C2 và motif chim–mặt trời–sóng nước theo concept hư cấu. Những mẫu rune trên là **nguồn hình khối**, không phải bia Việt Nam xác thực. R12 là tư liệu dáng bia, không dùng nguyên văn bia chùa để kể chuyện Linh Thần.

Bia mới là nhu cầu **model/visual**. Số lượng/vị trí và việc gắn vào các `Lore_C2_P1..P5` được xử lý khi dựng, không tự thêm quest, câu hỏi hoặc ID lưu trong lượt tìm nguồn.

## Nguồn đã xem nhưng không đưa vào danh sách nhập

- [Runestones — Athikar](https://sketchfab.com/3d-models/runestones-dfbeea75d69842ff831dcf83ba60ea64): CC BY-NC, không chọn cho danh sách dùng chung của game.
- [Devanagari inscription — Maritime Asia Heritage Survey](https://sketchfab.com/3d-models/devanagari-inscription-from-the-maldives-390ad564ff504c4ca9ca13091b7b9614): CC BY-NC-ND, khác bối cảnh và không phù hợp việc sửa hoa văn.
- [Fallout: Feral Ghoul](https://sketchfab.com/3d-models/fallout-feral-ghoul-9f9441a483ca476a8ba54223717404d1): mô tả ghi xuất trực tiếp từ Fallout4; không dùng cho Hắc Ảnh.
- [Wraith — Agora](https://agora.community/store/assets?resource=Wraith): trang giới hạn thương mại, không chọn.
- [Flying Phoenix — Open3DModel](https://open3dmodel.com/3d-models/flying-phoenix-rigged_588085.html): trang ghi Personal/Education; không chọn làm nguồn chim cho dự án.

## Hồ sơ nguồn cũ còn thiếu

### Gói bia Chùa Hiến đã có trên máy

Tìm thấy `C:/Users/ACER/Downloads/bia-a-chua-hien.zip` (64.454.602 byte). Đã đọc danh mục ZIP và metadata GLB, **không giải nén/nhập Unity**: gói có `source/8.glb` (32.846.348 byte, một mesh) và `textures/texture_0.jpeg` (31.608.010 byte). Metadata chỉ ghi Blender glTF exporter, không có tác giả/URL/license; ZIP không kèm LICENSE hoặc README. Tìm theo tên gói chưa xác định được trang gốc. Tên gói gợi ý bia Việt Nam nhưng chưa kiểm hình dáng; chưa tính là nguồn miễn phí được xác minh và chưa thay ưu tiên R09. Cần URL tải gốc hoặc giấy phép của gói trước khi sử dụng.

A22 đang có `source/portal_COMPLETE.fbx`; A24 có `source/pillar_04.obj` và texture. Trong các thư mục đã đọc chưa có URL/tác giả/LICENSE; tìm theo tên tệp chưa đủ xác định nguồn gốc. Giữ nguyên khoảng thiếu hồ sơ này, không gán license của một portal/pillar khác chỉ vì hình hoặc tên giống. Cần trang tải hoặc metadata gói gốc để hoàn thiện credit.

Khi chọn tải: lấy file nguồn cùng LICENSE/credit, kiểm mesh/UV/normal/rig/clip thực tế rồi mới áp bản dẫn xuất trong `_Project`. CC Attribution giữ tên tác giả, link model/license và nêu phần đã chỉnh. Danh sách này chưa chứng nhận tương thích Unity6000.4/URP17.4 hoặc thẩm mỹ cuối.
