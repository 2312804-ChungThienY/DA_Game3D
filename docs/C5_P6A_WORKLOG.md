# C5 P6A — thoát hang và hai kết, 12/11/2026

## Phạm vi và phê duyệt

Đọc AGENTS, PROJECT_MEMORY/STATUS/CURRENT_ARCHITECTURE, đặc tả C5/nền tảng chung/§49 và worklogP5B. Dùng skill unity-scene-builder/unity-test-and-debug, UnityMCP instance DA_Game3D@20c142292867bca2, Unity6000.4.8f1 Windows Editor. Đầu lượt C5 EditMode sạch,6root, không PrefabStage/compile, Console0Error/0Warning. Git vốn dirty với C5 và các mở rộng trước; không reset/clean/commit. Backup scene/meta/font/cấu hình/source/báo cáo đầu lượt ở `SourceAssets/SceneBackups/2026-11-12_C5_P6A/`; baseline3471file có sẵn.

Người dùng duyệt [patch ba file](reports/C5_P6A_2026-11-12/P6A_Shared_Ending_Proposal.patch) sau khi xem đề xuất, yêu cầu hook chỉ nhận C5. Đã kiểm diff và `git apply --check` rồi áp:

- WorldIds **thêm** ending_1_seen/ending_2_seen, không đổi/xóa ID cũ.
- SaveService validation riêng C5: seen ending cần boss thắng/phase4 theo validator sẵn có; ending2 cần hidden_memory_ring. Hook static Continue chỉ trong UNITY_EDITOR, từ chối filename thoát thư mục, file không hợp lệ hoặc không phải chapterId=c5/scene06. Kiểm lại C5 trên mỗi lần đọc, kể cả nếu file bị thay nội dung sau chọn. Không fallback save cá nhân khi đang chọn slot test; Clear trở về đường mặc định. Không sửa writer/DeleteSaveFiles/schema4/migrationlegacy1–5 hoặc GameSession.Continue.
- BuildSettings chỉ nối scene06 vào sau00/01/02/03, giữ enabled/thứ tự/GUID/configObjects cũ. Không tạo build hoặc sửa scene C1–C4.

Trước ghép gameplayP6: baseline52EditMode đạt; sau patch **59/59 EditMode**, C1/C2 **26assertions** và nativeC5 Save→Menu→GameSession.Continue **19assertions** đạt. File riêng P6_Compatibility/P6A_Continue, không ghi save cá nhân. `Chapter05P6Entry` chỉ C5 bật dịch vụ P4 đã có trước native Continue restore; trong Editor giữ ticket filename để reload/load cùng slot sau chết, không giữ snapshot/HP/timer trong static.

## Cơ chế đã ghép

- EscapeRunState là trạng thái **transient**:90giây, bốn bước bắt buộc theo thứ tự; không WorldId/Save field cho thời gian hoặc witnessE1–E4. Chỉ bossflag c5_boss_hac_suong và phase4 đã được SaveAt hợp lệ mới cho bắt đầu. Start trigger tạiZ131, worldsize4×3×2, bao spawn c5_cp_escape(0,7.2,130.5); không thể bấm lại để refill khi đang chạy. Pause/menu ngừng timer/hazard.
- E1 FallingRockSpawner:1,2s chọn vị trí0–3m phía trước An, kẹp trong hành lang; circleR1,5 báo1s, sphere impact20DamageInfo→PlayerVitals/LOS Environment, mỗi impact thử một lần/actor. Primitive đá không có collider đẩy An, warning không collider. Reset xóa mọi warning/đá và cooldown.
- E2/E3: giữ tường2m ởZ152/kênh156–162 và marker Earth/Water. **Không có EarthTile/WaterBody/WaterShrine thay thế.** Hai slot EscapeChallengeProof cònnull, không chứng nhận vượt bằng vị trí/marker. Collider của Static_Level1_NoEarthLogic bị tắt để marker mức1 không trở thành bậc nhảy giả. Future adapter phải chứng minh trạng thái thật và ResetAttempt; không có bool serialized giả “đã giải”.
- E4 dùng **WindColumn C2 nguyên bản**, yêu cầu AbilityWind, startsActive, không ID cột gió mới; tâm(0,7,166), top18. EscapeWindProof phải thấy An ở chân cột rồi thực sự hover trên đỉnh sauE3; không chấp nhận chỉ xuất hiện trên gờ. E1 cũng cần witness vào/ra đúng thứ tự. Exit cần đủ1–4, đứng trên gờY17 trong đúng volume và còn giờ; direct EndingController.Play không vượt điều kiện.
- Hết giờ gọi Kill thật; chết khi chạy đặt ticket slot riêng trước EntryC5 cũ reload. World mới native LoadGame tại c5_cp_escape, đầy tài nguyên, timer90/witness0/cooldown mặc định. Trong player, native GameSession.Respawn dùng mốc đã lưu; chưa chứng nhận Windows build.
- EndingController lần lượt dùng **StoryCardPanel hiện có**: không vành→4StoryCard; có vành→6StoryCard rồi bảng danh đề lấy đúng tiêu đề LoreDefinition trong tậpLore, kèm điểm QuizFirstTry. Không thêm danh hiệu/ngưỡng điểm ngoài spec.10SO StoryCard riêngC5, ảnh trống theo blockout; lời dẫn mới bám C5/§49: kết1 phongấn/cảnh báo lãng quên; kết2 đủ5vành/HắcSương tan/bốnLinhThần/bìnhminh/nhậtký. Không sửa cốt truyện hoặc thêm dữ kiện lịch sử.
- Chỉ sau thẻ cuối/danh đề mới commit seen flag→native SaveAt(c5_cp_altar)→publish→Menu. Lỗi lưu rollback, giữ file cũ và UI thử lại, chưa vềMenu. Restore giữa chuỗi hủy callback cũ bằng generation. Continue native trở lại ĐànĐồngTế.
- EndingShrine nằm ở tâm P5 trên đáy hồ(0,5.4,118), thuộc hierarchy Runtime_P6A. Không đổi hình học P5; dùng hai dốc hồ đã có để tiếp cận. Hiện sau boss thắng, **chỉ tương tác xem lại khi đã có seen ending**, tránh bossflag đơn lẻ bỏ qua lượt thoát đầu tiên. Sau kết1 có thể tìm vành ởP4 rồi E để xem kết2; không cấp vành từ shrine.

## Kiểm thử

[EditMode cuối sau chốt reset E1](reports/C5_P6A_2026-11-12/FinalEditMode_AfterGuard.json): **67/67ca đạt,0fail/skip** —52ca trước P6,7ca save/ending/hook/build và8ca flow/scene/StoryCard/Wind/placeholder. Có kiểm native spawn nằm trong StartTrigger, không chỉ so kích thước local.

[P6 PlayMode cuối](reports/C5_P6A_2026-11-12/P6PlayMode.json): **90assertions đạt**,0failure/unexpected error/warning. Đã kiểm:

- Thiếu boss không start/end; SaveAtescape thành công mới bắt đầu90s; không restart để refill khi đang chạy. Điểm đá thực trong0–3m phía trước, cả khi quay về hai đầu E1, warning1s/impact20/dedup, Pause giữ timer/đá. Native timeout Kill sau90giây game và đá thật giết An20HP→scene mới→slot native→spawn130,5/fullHP/timer đầy/witness0/không còn đá cũ.
- W đi qua E1 và bị tườngE2 chặn; marker đất không hỗ trợ leo. LoadGame reset witness/timer. Cột gió thật nâng An nhưng không bỏ quaE2/E3; teleport tớiExit/directPlay/shrine trước seen flag đều bị chặn. Hai FixtureProof chỉ kiểm thứ tự orchestration, tiếp đó **E4 thật** chứng kiến chân→hover và W ra gờ chạm Exit để vào kết1.
- Bốn StoryCard qua Button callbacks, không trao seen flag sớm. Khóa `.tmp` của slot test:1logI/O dự kiến, rollback/giữ hash file cũ/retry UI/khôngMenu; mở khóa→retry→native flag/checkpointaltar→Menu. NativeContinue phục hồi ending1/không cấp vành và bỏ mọi FixtureProof.
- Fixture secret riêng có origin/ring và đúng2LoreID; E thật qua InteractionScanner ở EndingShrine→6StoryCard→danh đề chỉ2tiêu đề đã thu thập/điểm QuizFirstTry→save cả hai seen flags→Menu. Continue lần nữa vềaltar, giữvành/hai kết/khôngautoplay/timer90 chờ. Không có remaining-time trong JSON. Ba save cá nhân giữhash đầu lượt.

Ảnh [thẻ đầu kết1](reports/C5_P6A_2026-11-12/Ending1_FirstCard.png) và [danh đề kết2](reports/C5_P6A_2026-11-12/Ending2_KnowledgeCredits.png) đã kiểm trực quan; ảnhStoryCard đểtrống theo blockout.

[Hồi quy C5 sau ghép scene và siết biên E1](reports/C5_P6A_2026-11-12/RegressionSummary_2026-11-12.json):

| Probe | Assertions đạt |
| --- | ---: |
| P5B hai pha thật | 113 |
| Native Save/Menu/Continue C5 | 19 |
| P5A vòng đời/rollback/retry | 69 |
| C1/C2 Save/Load tương thích | 26 |
| P1 combat | 92 |
| P3 waves | 146 |
| P4 altar/memory/save | 92 |

Đều0failure/unexpected error/warning. P5A/P3 vẫn dùng fixture vòng đời/sequencing đã ghi trong worklog gốc cho phần phụ thuộc thiếu. Sau bảng hồi quy này chỉ thêm chốt return E1 khi callbackdamage/death/reset đồng bộ xóa danh sách đá; đã chạy lại67EditMode và P6 với impact frame0,32s để kiểm nhánh đó, không sửa hệ thống các phòng trước.

Probe Editor riêng khởi tạo tiến trình trướcP6 và boss thắng trong RAM/slot riêng, không kiểm thắng P5 thật. Nhánh orchestration đủE2/E3 dùng hai FixtureProof trong RAM và teleport qua đoạn thiếu; không tạo cơ chế/đường tắt trong scene và **không nghiệm thu Earth/Water/toàn tuyến**. E1 điW và nhận damage/chết, E4 bay/đi ra gờ, shrineE, Save/Load/Continue dùng hệ thật. Timeout dùng frame captureDeltaTime tăng tốc tới90giây game; không gọi đó là90giây chơi tay theo đồng hồ thực. UI thẻ chạy callback của Button/StoryCardPanel hiện có.

Lượt đầu phát hiện StartTrigger gốc worlddepth0,4m không bao spawn130,5; giữ báo cáo InitialStartTrigger_Failed. Đã sửa worldbounds bằng transform/collider đúng4×3×2 và kiểm Contains(spawn), không thay vị trí mốcP5. Một lượt tạm dừng để hiệu chỉnh local size so với transform scale, lưu TriggerScale_Stopped. Compile lỗi trùng tên Key trong probe mới đã sửa trước chạy lại; không sửa input chung.

Lượt LoreFixture_Failed: snapshot không có tậpLore thì Get(Lore) trả danh sách tạm; fixture được sửa tạo StringSetDto thật, không sửa WorldSnapshot/logic danh đề. Lượt85assertions sau đó đạt được giữ riêng trước siết điểm đá ở biên. Console Error Pause của testI/O được resume rồi probe dùng Editor delayCall cho lỗi chủ đích; không clear Console. Ba UniversalAdditionalLightData tự sinh trên đènP5 khi Editor serialize đã bỏ khỏi bản scene lưu để khôi phục đúng document P5 đầu lượt; không đổi ánh sáng/hình học P5.

## File thay đổi

- **Ba file đã duyệt:** `Scripts/Core/WorldIds.cs`, `Scripts/Save/SaveService.cs`, `ProjectSettings/EditorBuildSettings.asset`; patch giữ đúng phần mở rộng tối thiểu đã duyệt, đã kiểm reverse-apply-check để xác nhận.
- Scene `Assets/_Project/Scenes/06_TrucLinhMach.unity`: chỉ đổi document dưới Gameplay/P6, không xóa/tạo lại scene/GUID hoặc thay địa hình/collider blockout P1–P5.
- 9script C5 mới vàmeta: `Chapter05P6Entry`, `EscapeRunState`, `EscapeChallengeProof`, `EscapeWindProof`, `EscapePassageTrigger`, `EscapeSequence`, `FallingRockSpawner`, `EndingController`, `EndingShrine` dưới `Scripts/Chapters/C5/`.
- 10StoryCard/meta và folder `Data/Chapters/C5/P6/SC_Ending1_01..04`, `SC_Ending2_01..06`; không nhập ảnh/model/audio/package mới.
- Test mới/meta: `Tests/Chapter05P6Probe.cs`, `Chapter05P6ContinueProbe.cs`, `Tests/C5/Editor/Chapter05P6SaveCompatibilityTests.cs`, `Chapter05P6ContractTests.cs`. Sửa **một dòng** test C5 `Chapter05P5BProbe.cs` lấy WindColumn từ phase2 đã gán, thay giả định chỉ có một WindColumn toàn scene; P6 nay có cột gió riêng. Không sửa test/gameplayC1–C4/P1/P3/P4/P5A.
- Worklog/PROJECT_STATUS/CURRENT_ARCHITECTURE/REQUIREMENTS_MATRIX; PROJECT_MEMORY chỉ ghi quyết định mới người dùng đã duyệt. SourceAssets/TestSaves/C5_P6A chứa client orchestration/author/audit; reports cùng ngày chứa bằng chứng. Không commit hoặc xóa dữ liệu/fixture.

## Kiểm phạm vi và trạng thái cuối

[Scene diff](reports/C5_P6A_2026-11-12/SceneDiffAudit_2026-11-12.json):2916document trước/2967sau,51mới, **0document ngoàiGameplay/P6 thay đổi**, không xóa document cũ, GUID cb0f2673ea0309d448bbcce55663667b giữ nguyên. Địa hình/collider World_Geometry P1–P5 không thay; điểm EndingShrine mới nằm ởP5 nhưng thuộc nhánhP6, không xây đường đi mới.

[Hash3471file](reports/C5_P6A_2026-11-12/FinalFileAudit_2026-11-12.json): chỉ sceneC5/WorldIds/SaveService/BuildSettings/một dòng probeP5B cũ thay,0file ngoài dự kiến. Fonts3file tự sinh đã trả **đúng bytes đầu lượt**, giữ Git changes cũ. Báo cáo/ảnh hồi quy mới chép sang bằng chứngP6A rồi trả mọi file báo cáo gốcP1/P3/P4/P5A/P5B đúng backup. [Sau AssetDatabase.Refresh](reports/C5_P6A_2026-11-12/PostRefreshVerification.json) vẫn đúng5file cũ đổi,23asset mới đủmeta, toàn bộ5nhóm báo cáo gốc khớp. Không reset vềHEAD, không xóa fixture hoặc save.

[Editor cuối](reports/C5_P6A_2026-11-12/FinalEditorInspection.json): chỉ C5 mở/6root/31objectP6/0missingScript, EditMode sạch/khôngcompile/PrefabStage, EarthWater slotsnull, Windtop18/inactive trước lượt chạy, hai mảngStoryCard4/6, không fixture được lưu. StartTrigger bao native spawn. Buildsettings5scene đúng00/01/02/03/06 cùngenabled. Save cá nhân3đường dẫn vẫn không tồn tại như đầu lượt.

[Console cuối](reports/C5_P6A_2026-11-12/FinalConsole.json): **1Error Sharing violation chủ đích** ở `P6A_e18cc9dab42549389c994a6a0c2c6ab6.json.tmp` từ kiểm rollback,0Warning/0lỗi ngoài dự kiến. Không clear Console. Bản cuối compile không lỗi; CS0618 ở các probe cũ khi compile được giữ ngoài phạm vi. `git diff --check` đạt, chỉ có thông báo chính sách LF/CRLF ở file vốn dirty.

## Phụ thuộc và giới hạn

- **P6/ending chưa hoàn thiện toàn tuyến:** Earth/Water E2/E3 và bossP5 pha3–4 còn thiếu. Scene thật chặn tiến trình đúng phụ thuộc; fixture không cấp thành tích production.
- C3/C4 chưa cấp cổ vật thật, P3 còn thiếu VỏĐá; P2 chưa gameplay. Không sửa chúng trong lượt này.
- Chưa Windows build, chơi tay90s/cân đá rơi/camera toàn tuyến, art/ảnh/âm thanh ending cuối. Danh đề chỉ liệt kê LoreDefinition hiện có đã thu thập; nội dung các chương chưa có chưa được bịa thêm.
