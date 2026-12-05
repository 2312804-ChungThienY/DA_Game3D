# C5 P1 — hoàn thiện nội dung Cửa Linh Mạch, 12/11/2026

Tiếp tục scene đã có, giữ combat P1 và mọi thay đổi Git đầu lượt. Đã đọc AGENTS/PROJECT_MEMORY/PROJECT_STATUS/CURRENT_ARCHITECTURE/REQUIREMENTS_MATRIX, đặc tả C5/nền tảng chung và worklog P1/P3/P4/P5A/P5B/P6A. Unity MCP instance `DA_Game3D@20c142292867bca2`, Unity6000.4.8f1; scene06 clean/Edit Mode/6root/không Prefab Stage trước author. Console đầu lượt có lỗi I/O từ fixture P6 trước đó; không xóa Console bằng tool.

## Phạm vi đã duyệt

- Người dùng duyệt đúng [patch hai file](reports/C5_P1_Content_2026-11-12/P1_Shared_Registration_Proposal.patch), đã xem diff và `git apply --check` trước áp dụng. Chỉ thêm ID/checkpoint P1 và validation riêng C5 `c5_ped_p1` phải có `c5_qz_p1` đã trả lời. Schema4/legacy1–5/IDcũ/writer/defaultSave-Continue C1–C2 giữ nguyên. Patch mới so với backup đầu lượt khớp đúng proposal.
- Người dùng chọn **không thêm cổng P1→P2**. Quiz tùy chọn, không cần đánh bại placeholder Vỏ Đá để mở đường. Không cấp năng lực hay tiến trình P2/C3/C4.
- Backup scene, shared scripts, font và báo cáo cũ ở `SourceAssets/SceneBackups/2026-11-12_C5_P1_Content/`; hash3518file trước sửa ở [BaselineFiles](reports/C5_P1_Content_2026-11-12/BaselineFiles.json). Không reset về HEAD, không thay GUID scene, không dựng lại C5.

## Runtime và nội dung

`Lore_C5_P1` tạiZ10 dùng LoreStele/LanternRevealSurface nguyên bản: bật đèn, trong5m, không có Environment chắn thì hiện và ghi bia. E đi qua adapter C5 để bật dịch vụ hiện có trước khi mở StoryCardPanel. Nội dung Văn Lang → Âu Lạc có nhãn Lịch sử và [nguồn đã đối chiếu](C5_P1_CONTENT_SOURCES.md). Câu hỏi dùng lại dữ liệu `QZ_C5_CoiNguon_1` nhưng có ID P1/relatedLore riêng, không trả lời hộ câu Cội Nguồn P4.

`QuizPedestal_C5_P1` tạiZ38 dùng QuizPedestal/QuizPanel/RewardService hiện có, đúng2Bình máu. Sai có giải thích/retry; đúng sau sai không có điểm lần đầu; Esc không thưởng. Túi đầy không nhận một phần và không ghi claim; sau khi chừa chỗ, E nhận đủ mà không hỏi lại. Inventory+claim commit cùng giao dịch RAM của RewardService. Chapter05P1Progress theo dõi claim mới, lưu nguyên snapshot bằng native checkpoint; lỗi I/O giữ đúng một phần thưởng trong RAM và E thử lưu lại, không gọi grant lần hai. Load quay về snapshot đã lưu gồm cả túi và claim; restore đóng quiz P1 để loại callback cũ. Đây không phải thay writer hoặc bảo đảm commit file trước mọi sự kiện RAM.

`CP_C5_Start` tại(-2,0,4) dùng CheckpointAltar; spawn chính xác(0,0.2,2). Camp lưu/hồi đầy HP/stamina/đèn qua SaveService. Dịch vụ vẫn lazy cho tới camp/bia/quiz, không tự đọc save cá nhân khi vào C5 trực tiếp. Editor dùng slot riêng hiện có; chết trong P1 sau checkpoint P1 đã lưu thì adapter gửi ticket native restore cho Entry C5 hiện có. Ngoài P1, không can thiệp death routing P3/P5/P6. Native Menu/Continue dùng hook fixture đã duyệt, không sửa GameSession.

ChapterQuestTracker nguyên bản hiện mục tiêu tùy chọn bia/quiz trong P1; hoàn tất hai mục hiện “Tiếp tục tới Cầu Tứ Linh”, không tuyên bố cả chương hoặc P2 hoàn thành. HUD mục tiêu ẩn khi ra khỏi P1. Lối đi và hình học P2–P6 giữ nguyên. Vỏ Đá vẫn không script/collider/AI/HP. Camp có marker than không tạo Light mới, giữ bóng tối/đèn chính P1.

Hai catalog Lore của JournalPanel và EndingController được thêm duy nhất ref bia P1, giữ thứ tự/ref cũ. Không thay gameplay/hình học P4/P6. Catalog quiz hiện15ID (14trước lượt này); điểm15 khả thi về số lượng catalog, điểm20 vẫn thiếu câu. Phụ thuộc cổ vật C3/C4 tiếp tục ngăn nghiệm thu toàn tuyến thật.

Kiểm nativeE phát hiện collider mới chưa có trong NavMesh cũ khiến AI xuyên bệ0,52m. Đã thêm **NavMeshObstacle carving** chỉ trên ba body mới Camp_StoneBase/Stele_Interactable/Quiz_Interactable; không bake lại NavMesh, không sửa prefab/AI hoặc đối tượng combat cũ. Lượt sau AI đi vòng tới An, độ xuyên đo được0. HUD trợ giúp C5 được thay riêng nội dung cũ “chưa quiz/checkpoint/chưa lưu”, mục tiêu P1 dời xuống tránh bộ đếm. Đã gặp ảnh quiz chỉ hiện khung khi tắt Canvas mục tiêu trong modal; giữ Canvas trongP1 và dùng lớp modal hiện có để che nền, ảnh cuối đủ chữ/4đáp án/nút đóng. Native test thêm kiểm contrast render ở vùng nút, không chỉ gọi callback. Ngoài P1 chỉ có hai ref catalog và đúng một trường text trợ giúp C5, không đổi hình học phòng khác.

## File gameplay/data/test

- Sửa scene `Assets/_Project/Scenes/06_TrucLinhMach.unity` trong phạm vi P1 và đúng hai ref catalog Lore.
- Thêm `Scripts/Chapters/C5/Chapter05P1Progress.cs`, `Chapter05P1Interaction.cs` và meta.
- Thêm `Data/Chapters/C5/P1/LR_C5_P1.asset`, `QZ_C5_P1.asset`, folder/meta.
- Shared đúng proposal: `Scripts/Core/WorldIds.cs`, `Scripts/Save/SaveService.cs`.
- Thêm `Tests/Chapter05P1ContentProbe.cs`, `Chapter05P1InteractionProbe.cs`, `Tests/C5/Editor/Chapter05P1SaveCompatibilityTests.cs`, `Chapter05P1ContentContractTests.cs` và meta.
- Chỉnh hai probe C5: P1 ghi chẩn đoán Focus/đợi theo thời gian gameplay với giới hạn wall-clock, tái lấy Game View focus; P6 fixture đặt An vào cảnh báo đá thực thay vì phụ thuộc seed RNG toàn cục. Không sửa combat hoặc runtime P6.
- Tài liệu: worklog này, nguồn nội dung, PROJECT_STATUS/CURRENT_ARCHITECTURE/REQUIREMENTS_MATRIX/PROJECT_MEMORY; helper/report riêng dưới SourceAssets/TestSaves và docs/reports/C5_P1_Content_2026-11-12.

## Kiểm chứng

Trước patch:27ca EditMode tương thích save đạt; C1–C2 26assertions đạt. P1 baseline có5assertion Focus thất bại trước patch; giữ [báo cáo](reports/C5_P1_Content_2026-11-12/P1Baseline_FocusFailure.json). Lượt chẩn đoán kế tiếp sau patch đạt92, đường chiếu không bị chặn. Probe P1 được đổi timeout theo thời gian gameplay để đồng nhất bộ tích lũy Focus, vẫn yêu cầu input/scan thật và giới hạn15s wall-clock.

Sau patch:33EditMode tương thích (thêm6ca P1) và26C1/C2/92P1 đạt trước gắn scene. Sau tích hợp: **75/75ca EditMode**, bao gồm toàn bộ67ca cũ và8ca P1. [Kết quả](reports/C5_P1_Content_2026-11-12/AllC5_EditMode.json).

**70assertions Play Mode nội dung P1 đạt**,0failure/unexpectedError/warning: bia đèn/range/LOS/E/read/restore; quiz Esc/sai/đúng/FirstTry;2thuốc; túi đầy/chừa đúng2chỗ; claim/load/đồ đã dùng; khóa file tmp/lưu lỗi/retry; callback quiz cũ; native damage/chết/reload/respawn; native Menu/Continue giữ túi/claim; save cá nhân chính/bak/tmp bất biến. Nhánh test chỉ cần fixture túi/vị trí, không cấp C3/C4 hoặc vành. [Report](reports/C5_P1_Content_2026-11-12/P1ContentPlayMode.json). Một lần đầu assertion đi bộ dùng timeout1,2s wall-clock thất bại; sau điều chỉnh chờ di chuyển thực/giới hạn game+wall time, An đi W tớiZ42,22 khi quiz chưa trả lời. Không tạo cổng hay thay movement.

Hồi quy C5 sau tích hợp đã đạt **P6 90/P5B113/Continue19/P5A69/C1C2 26/P1combat94/P3 146/P4 92**,0failure/unexpectedError/warning trong [RegressionSummary](reports/C5_P1_Content_2026-11-12/RegressionSummary_2026-11-12.json). Lượt P6 đầu thất bại2assertion damage khi warning không ở gần actor; giữ [report](reports/C5_P1_Content_2026-11-12/P6FirstRegression_RandomPositionFailure.json). Chỉ fixture vị trí được chỉnh; runtime FallingRockSpawner/EscapeSequence không đổi. CountP1 có thể tăng do guard kiểm tra Game View focus được gọi khi công cụ Editor lấy focus, không phải thêm cơ chế combat.

**25assertions nativeE/Q/AI/render đạt:** scanner chọn đúng ba collider, E mở camp/bia/quiz; callback nút đúng trao/lưu2thuốc; Q thật hồi35HP/trừ1thuốc, nativeLoad giữ1thuốc và claim; clone EnemyBrain/NavMeshAgent nguyên bản với vị trí sinh riêng để kiểm đường qua bệ, không xuyên/không kẹt; render nút quiz có contrastG0,8078 so nền; ba hash save cá nhân giữ nguyên. [Report](reports/C5_P1_Content_2026-11-12/P1InteractionPlayMode.json), ảnh [bia](reports/C5_P1_Content_2026-11-12/P1_Lore_RealE.png)/[quiz](reports/C5_P1_Content_2026-11-12/P1_Quiz_RealE.png). Lượt đầu testQ bấm khi còn hurt và quái bị dời quá leash đã sửa fixture; lượt tiếp theo mới bộc lộ penetration thật, được sửa bằng ba obstacle mới. Báo cáo lỗi ban đầu được giữ riêng.

Sau obstacle/HUD:75EditMode đạt lại; P1content70/nativeE25 kiểm cuối trong [P1FinalRegressionSummary](reports/C5_P1_Content_2026-11-12/P1FinalRegressionSummary.json), combat cuối92 ở [report riêng](reports/C5_P1_Content_2026-11-12/P1CombatFinalRegression_2026-11-12.json). Audit [VerifiedScope](reports/C5_P1_Content_2026-11-12/VerifiedScope.json) so2967document gốc/3029hiện tại,62document mới đều nằmP1; combat P1 cũ và hình học P2–P6 giữ nguyên, shared delta đúng proposal. [FinalFileAudit](reports/C5_P1_Content_2026-11-12/FinalFileAudit_2026-11-12.json) đối chiếu3518file mã/asset/cấu hình, chỉ5file cũ trong tập này thay đổi đúng scope; tài liệu đối chiếu backup riêng. Font3file/báo cáo cũ đã hoàn nguyên đúng bytes đầu lượt, không dùng HEAD làm nguồn khôi phục. Scene cuối6root/13colliderP1/5enemy/3obstacle mới/0missingScript/EditMode sạch, Spawn_C5(0,0.2,2); Console còn1Error I/O chủ đích từ file testP1,0Warning/0lỗi ngoài dự kiến. Không sửa hoặc ghi save cá nhân.

## Giới hạn và việc còn lại

Chưa có PF_HacAnhVoDa C4; không nghiệm thu toàn bộ combat theo danh sách đặc tả. P2 gameplay/Earth/Water, P5pha3–4 và E2/E3 P6 vẫn thiếu; không xem test C5 orchestration có fixture là toàn tuyến hoàn thiện. Chưa Windows build, restart process hoặc chơi tay toàn chương. Kiểm thử quiz chủ yếu gọi IInteractable/native UI callback; hồi quy combat dùng input thực. Không cấp cổ vật/secret hoặc biến placeholder thành cơ chế thay thế.
