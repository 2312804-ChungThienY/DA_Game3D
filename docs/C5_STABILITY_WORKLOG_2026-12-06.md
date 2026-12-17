# C5 — ổn định gameplay độc lập, tiếp phiên 05–06/12/2026

Project `D:\Unity\DA_Game3D`, nhánh `2312757_NguyenNgocBaoThinh`, HEAD giữ `8b1f4cf6d83efdafeaaa55890ee96807f2434f5c`, Unity 6000.4.8f1. Không commit, đổi nhánh/lịch sử hoặc art pass. Đây là delta sau [worklog độc lập 05/12](C5_INDEPENDENT_GAMEPLAY_WORKLOG_2026-12-05.md), không viết lại audit 73 requirement ban đầu.

## Điểm dừng và phần tiếp tục

Phiên 05/12 đã sửa 8 script C5, tái hiện **34 checks đạt/11 assertion lỗi** trước sửa và **45/45** sau sửa; chưa chạy ba regression EditMode mới, chưa hoàn tất hồi quy rộng hơn, bảo toàn file và báo cáo. Khi nối lại 06/12: đúng HEAD/branch, có **18 modified và 1.842 untracked**, C5 Edit Mode sạch, không Prefab Stage. Đã lấy baseline mới **10.235 file** để giữ nguyên cả các thay đổi nhận từ phiên trước; font TMP/EditorSettings modified có sẵn không bị trả về HEAD.

Đã hoàn tất phần dang dở, chạy lại core 45/45 và hồi quy. Trong bước kiểm vòng đời bổ sung, phát hiện lỗi tắt/bật trực tiếp boss giữ cổng khóa và không vào lại được. Đã sửa trong hai script C5, thêm kiểm spam, mở rộng probe core lên **49** assertion và regression EditMode mới lên **4** ca. Không triển khai lại lore/quiz/quest hoặc các tính năng đã hoàn tất trước đó.

## Lỗi có bằng chứng và bản sửa

| ID | Tái hiện trước sửa | Sửa trong C5 |
| --- | --- | --- |
| S01 | Tương tác P1 đang chờ dịch vụ vẫn mở quiz sau Restore | Ticket lấy RestoreVersion thật; kiểm lại trước gọi native interaction. |
| S02 | Disable component P1 vẫn chạy coroutine; deactivate GameObject làm `busy` kẹt | Stop coroutine/clear busy ở OnDisable, finally cleanup, kiểm actor đang hoạt động/còn sống. |
| S03 | Tắt P1 progress → Restore snapshot altar → bật lại: yêu cầu lưu thưởng cũ còn tồn tại và ghi thừa/lùi checkpoint | Apply Restore bị bỏ lỡ trong OnEnable; hủy pending/saveRequested cũ; chỉ ghi khi Playing, không pause, actor còn sống. |
| S04 | Tương tác P3 đang chờ tiếp tục qua Restore khi cả hai snapshot đều có clear | Ticket RestoreVersion; giữ nguyên clear thật và native reward/claim. |
| S05 | Gọi Prepare/TryEnter P5 khi pause vẫn ghi checkpoint/kích hoạt trận | Guard active/session/time ở arena và boss. |
| S06 | Focus 1,9 giây → Load native → vào lại ngay → Focus 0,2 giây phá khiên | Reset Focus đồng bộ khi reset/rời pha/disable; không chờ LateUpdate. |
| S07 | Tắt controller arena → Load native → bật lại giữ `IsEngaged`/cổng khóa, TryEnter thất bại | OnEnable áp trạng thái Restore bị bỏ lỡ. |
| S08 | Retry Memory Ring lúc pause vẫn cấp cờ và ghi save | Áp hợp đồng Playing/không pause/actor còn sống cho Read/Claim, không thêm điều kiện relic hoặc điểm kiến thức. |
| S09 | Tắt boss giữa trận dừng AI nhưng không trả latch/cổng; bật boss lại không vào được | Boss publish Dormant/Defeated từ pha đã lưu sau khi dừng; arena chỉ engage khi actor activate thành công, trả cổng khi actor dừng. |

S01–S08 có **11 assertion lỗi** trong `Builds/C5_Stability_2026-12-05/BeforeFinal.json`; bản sửa cũ đạt45/0 và bản cuối giữ tất cả case đó. S09 có **3 assertion lỗi** trong `BossDisableBefore.json`, sau sửa đã đạt. Kiểm spam bắt thêm thiếu sót của **bản sửa trung gian**: vào trận thất bại khi boss disabled vẫn chạy SaveAt; đã thêm guard trước PrepareCheckpoint. Giữ `BossDisableSpamBefore.json` (1 fail) và `BossDisableSpamAfter_Final.json` (7/0), không che kết quả trung gian.

## File gameplay và regression

Chỉ 8 script gameplay C5 thay đổi so với baseline đầu lượt stability 05/12:

- `Chapter05P1Interaction.cs`: ticket, hủy coroutine, trả busy, xác thực actor trước delegate.
- `Chapter05P1Progress.cs`: getter RestoreVersion chỉ đọc, đồng bộ khi enable, chặn stale auto-save và lệnh lưu không hợp lệ.
- `Chapter05P3Interaction.cs`: ticket tương tự; giữ quyền mở nội dung sau clear thật.
- `Chapter05P3Progress.cs`: getter RestoreVersion chỉ đọc để adapter hủy công việc cũ.
- `Chapter05P5Arena.cs`: đồng bộ Restore, guard entry, engagement/cổng theo actor thật, không ghi checkpoint khi actor disabled.
- `BossHacSuongVuong.cs`: guard Activate, reset Focus, dừng/publish đúng vòng đời pha đã lưu.
- `HacSuongFocusTarget.cs`: ResetFocus đồng bộ; giữ ngưỡng 2/1,5 giây và grace hiện có.
- `MemoryStele.cs`: guard runtime cho đọc/nhận ring; giữ nguyên bốn relic, quiz và save transaction.

Hai nguồn regression trong Assets là `Tests/Chapter05StabilityProbe.cs` (Editor-only, opt-in,49 assertion) và `Tests/C5/Editor/Chapter05StabilityContractTests.cs` (4 ca). Hai file nhận từ phiên trước được giữ nguyên các case cũ và bổ sung regression, không thay kỳ vọng để che lỗi. Getter/reset method mới chỉ thuộc C5. **Không sửa WorldIds, SaveService, WorldStateStore, GameSession, PlayerMotor, input asset hoặc API chung trong lượt stability này.** Schema4/legacy1–5/ID cũ và serialized field/GUID giữ nguyên. Không sửa scene/prefab/SO/NavMesh/BuildSettings, C1–C4, hình ảnh/model/material/animation.

Diff riêng stability, không trộn thay đổi có trước: `Builds/C5_Stability_Resume_2026-12-06/Stability_Source_Delta_Final.patch`.

## Kiểm thử đã thực hiện

Evidence mới ở `Builds/C5_Stability_Resume_2026-12-06/`; baseline/before-after phiên trước ở `Builds/C5_Stability_2026-12-05/`. Đây là các phạm vi kiểm riêng, không cộng assertion thành số test case hoặc tỷ lệ hoàn thiện chương.

| Kiểm tra | Kết quả | Evidence tương đối trong thư mục resume |
| --- | --- | --- |
| Unity compile + Unity Test Runner EditMode | **58/58**, 0 fail/skip; 0 lỗi C# | `EditMode58_Final.json`, `FinalEditorValidation.json` |
| Core lifecycle/save/interaction | **49 assertions**, 0 fail/runtime error | `Stability49_Final.json` |
| Boss disable/re-enable/spam | **7 assertions**, 0 fail/error | `BossDisableSpamAfter_Final.json` |
| Pause/death/disable trong transition | **17 assertions**, 0 fail/error | `TransitionDeath.json` |
| P3 đọc save đã clear, reward và Continue | **21 assertions**, 0 fail/error | `P3SavedHistory.json` |
| P1 nội dung/camp/quiz/reward | **70 assertions**, 0 fail/runtime error | `ProbeReports/C5_P1_Content_2026-11-12/P1ContentPlayMode.json` |
| P4 relic/rings/quiz/Memory Ring/Load | **92 assertions**, 0 fail/runtime error | `ProbeReports/C5_P4_2026-11-11/P4PlayMode.json` |
| P5 hai pha thật Kim Quy/Chim Lạc | **113 assertions**, 0 fail/error | `ProbeReports/C5_P5B_2026-11-12/P5BPlayMode.json` |
| P6 giới hạn trước Earth/Water | **49 assertions**, 0 fail/error | `ProbeReports/C5_P6A_2026-11-12/P6PlayMode.json` |
| Replay normal/secret, credits và Continue | **33 assertions**, 0 fail/error | `EndingReplay.json` |
| Save cũ/legacy1–5 | **20/20 assertion NUnit gọi trực tiếp**, không phải thêm20ca Test Runner | `CompatibilityIsolated.json` |
| Hồi quy C1/C2 | **26 assertions**, 0 fail; còn2log lỗi asset C2 đã biết | `ProbeReports/C5_P4_2026-11-11/SharedSavePlayMode.json` |

Các điểm khó đã kiểm:

- Coroutine chờ dịch vụ, Restore cùng trạng thái clear, component/GO disable, spam tương tác.
- Reward native P1/P3 không nhân đôi; bỏ pending cũ không ghi đè snapshot đã Load.
- P3 production giữ slot Vỏ Đá null; giết các địch hiện có vẫn bị chặn đợt1, không có clear/thưởng.
- P3 positive test **chỉ đọc save lịch sử đã clear** trong slot riêng rồi kiểm 3 thuốc/spam/2 Continue; không đánh tráo Vỏ Đá hoặc chứng nhận thắng encounter.
- P4 thứ tự Sun→Mountain→Wave→Turtle, quiz sai/retry, restore giữa puzzle, 0/2/3 relic bị chặn; lỗi ghi và retry giữ snapshot cũ.
- Boss Focus partial qua Load, hai pha120HP/damage thật, phase save/death/retry; pause và chết ngay trong3giây chuyển pha không tự nhảy pha; coroutine cũ không công bố pha2 sau unload. Disable/re-enable trong transition cũng không ghi pha cũ muộn.
- P6 90game-giây, pause, đá rơi20damage, chết do timeout/đá, respawn/reset timer/rocks, Load và Wind thật. Probe dừng trước phần thiếu Earth/Water; không gắn proof thay thế, stage2/3 vẫn không hoàn thành và first exit bị từ chối.
- Ending normal4cards, secret6cards+credits, nhận Memory Ring qua hai câu quiz native, giữ cả2seen flags/ring khi Continue, không autoplay/nhân trạng thái. Replay test bắt đầu từ save lịch sử đã xem normal, không bỏ lượt escape đầu trong production.
- Load khi ending đang mở, callback cũ sau Restore/unload không chạy tiếp; spam20Replay chỉ nhận1; Continue3lần giữ đúng nhánh và đúng1subscription ending.

Các probe chạy **Editor Play Mode thực**, không phải Unity Test Runner PlayMode test cases. Prior relic/boss/seen-ending history, vị trí, readiness và sát thương trong một số case là fixture QA nêu rõ; không được tính như đã đi tuyến production/đánh đủ quái/boss4pha. Harness chọn writer/reader cô lập **trước Start**, native SaveService vẫn đọc/validate/ghi giao dịch. Tất cả save mới chỉ dưới Builds, không vào EditorSaves/TestSaves/SceneBackups hoặc personal slot.

Không che vấn đề QA: hai ca chuẩn bị P3 đầu chưa cô lập đủ precondition (list snapshot chưa có set Puzzles; sau đó lore tự phát hiện chen vào nhánh pending save). Đã sửa **fixture trước khi sửa gameplay**, giữ các report đầu và chạy `BeforeFinal.json` để thấy lỗi thật. Một lần chuẩn bị harness resume trùng type test không dùng và dùng sai tên enum; đã sửa harness trước khi chạy, không sửa assertion gameplay. Compile cảnh báo của các bản probe cũ/field chưa dùng phân biệt với lỗi C# project.

## Bảo toàn workspace và giới hạn

Baseline lúc resume gồm10.235file,18modified/1.842untracked; baseline đầu stability gồm10.231file. Snapshot/backup của cả hai mốc được giữ riêng. Khôi phục **chỉ delta tự sinh trong lần test resume** của font TMP và EditorSettings bằng SHA-256; giữ các bản font/settings đã modified khi nhận phiên, không trả chúng về HEAD. Nội dung hiện có của PROJECT_STATUS được giữ và chỉ thêm mục stability. Hai nguồn regression hiện có được bổ sung như mô tả, không bỏ case cũ. Xem `Preservation.json` về file thiếu/ngoài scope, save cá nhân và1.875file save/backup có sẵn; không xóa/di chuyển/ghi đè dữ liệu đó. Console/domain/scene reload settings trả về baseline resume, C5 Edit Mode sạch.

C2 vẫn thiếu `PF_C2_Vefects_JadeUpdraft.prefab`, GUID `fc436daef083db74f9eb18c29b456957`,7instance; hai log scene/prefab được giữ trong report C1/C2, tách khỏi lỗi code C5. Không tạo prefab giả hoặc sửa C2.

**C5 vẫn PARTIAL, toàn tuyến BLOCKED_BY_C3_C4.** Vỏ Đá P1/P3 thiếu; P2 cần module thật; P4 yêu cầu relic thật; P5 phaseMechanics[2]/[3] và P6 earthProof/waterProof còn null. Không tự cấp ability/relic hoặc auto-clear trong production.

Chưa kiểm: thắng P3 đủ loại quái thật, P5bốn pha, P6Earth/Water/first exit thật, fullplaythrough cả hai kết không fixture, cold Editor normal-user-slot Continue, Windows exe exit/relaunch/Continue, hồi quy toàn C1/C2 ngoài những đường đã thử và hiệu năng. Không tuyên bố hoàn thành toàn chương hoặc READY FOR ART.

## Công việc tiếp theo

1. Nhận module C3/C4 và đối chiếu contract/data/save thật; không tạo stub production.
2. Nối Vỏ Đá/P2, hoàn thiện quest bước2/handoff; kiểm đủ wave bằng encounter thật.
3. Nối hai pha cuối P5 và proof P6 theo module chính thức; kiểm checkpoint/rollback/death/reset với cơ chế thật.
4. QA độc lập còn có thể mở rộng: stress nhiều chu kỳ Continue, các tổ hợp I/O thất bại đúng lúc transition/unload, test bệ P3 đầy túi bằng input thật. Chỉ sửa thêm nếu tái hiện lỗi; không có feature gameplay độc lập mới nào được tự thêm trong lượt này.
5. Full playthrough normal/secret và Windows acceptance sau khi tuyến thật không còn bị chặn.

[Báo cáo JSON](reports/C5_Stability_2026-12-06.json) ghi file thay đổi, before/after, phạm vi kiểm và Git cuối.
