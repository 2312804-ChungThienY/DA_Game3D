# C5 P4 — Đàn Đồng Tế, 12/11/2026

Tiếp tục đúng trạng thái bị ngắt ngày 11/11: giữ bản mở rộng đã áp dụng và bằng chứng 9 ca EditMode/26 assertions C1–C2. Đầu lượt tiếp tục: C5 sạch ở Edit Mode, sáu root, không Prefab Stage, không compile và Console 0 Error/0 Warning. MCP không được cung cấp trực tiếp trong lượt tiếp tục; kết nối lại cùng Unity instance qua MCP HTTP localhost, không mở Editor thứ hai.

## Phần đã tích hợp

- `RelicPlacementAltar` kiểm đúng bốn `*_relic_restored`. Thiếu bất kỳ cổ vật nào thì không đặt được, không bật vấn đáp, không cấp tiến trình chương khác.
- Đại Vấn Đáp dùng `QuizSequence` và `QuizPanel` hiện có, năm câu, sai có giải thích và nút thử lại; hủy không hoàn thành, trả lời lại không kiếm lại điểm đúng lần đầu. Hoàn thành chỉ công bố sau khi SaveAt thành công.
- `SequencePuzzleController`/`SequenceInputNode` hiện có: Chim Lạc → Sơn Tinh → Thủy Tinh → Kim Quy. Sai reset; chặn nhấn trùng trong debounce; restore hủy lượt gõ dở.
- Bốn cổ vật dùng hình đại diện primitive blockout, không tạo item hay model cổ vật C3/C4 giả. Bốn tia cylinder màu riêng, không collider, hội tụ `(0,7.05,101)`; mở barrier collider Z104 khi giải đúng.
- Bia ẩn không có E trước khám phá. Điều kiện ngang ≤0,8 m quanh `(0,7,101)`, giải trống trước, chiếu đèn 3 giây, grace 0,25 giây, Pause dừng tích lũy. Hai câu Cội Nguồn vẫn dùng `QuizSequence`/UI cũ. Nhận `hidden_memory_ring` qua batch, lưu tại `c5_cp_altar` rồi mới công bố/thẻ; lỗi lưu rollback cờ và cho thử lại, không cần trả lời lại.
- `Chapter05AltarState` suy toàn bộ hình ảnh từ world state: cổ vật, khóa vấn đáp/vành, tia sáng, cổng và hình đại diện Vành Ký Ức. Native Save/Load và nạp lại scene mới đã kiểm.
- Ba bia P4 dùng `LoreStele`, `LanternRevealSurface` và panel đọc sẵn có. Hai bản đối chiếu chủ đề C3/C4 dùng ID Lore **C5 riêng**, không đánh dấu bia/hoàn thành chương khác. Nội dung/nguồn ở [hồ sơ](C5_P4_CONTENT_SOURCES.md).
- `MemoryClueList` bổ sung đúng bốn câu trong Nhật ký ở ngưỡng 5/10/15/20, không cộng điểm riêng. Điểm vẫn suy từ `QuizFirstTry`.

Chỉ thêm dưới `Gameplay/P4`, không đổi hình học các phòng. SaveService/UI P4 nằm trong `P4_RuntimeServices` inactive khi mở scene; entry trigger P4 mới bật. Không thêm EventSystem, controller An, năng lực Earth/Water, đường tắt hay Build Settings. Checkpoint tự động Z89, spawn `(0,7.2,89.5)`.

Trong Editor, bộ điều phối **C5 riêng** chọn mặc định `SourceAssets/TestSaves/C5_P4/C5_P4_Editor.json` trước khi bật dịch vụ, bảo vệ save cá nhân cả khi kiểm tra thủ công. Probe chọn tên fixture riêng mỗi lần qua C5 `ConfigureEditorSaveSlot`; không thêm API chung mới. Bản build vẫn dùng đường SaveService mặc định, nhưng C5 chưa đưa vào build.

## Mở rộng chung đã được duyệt

Đề xuất gốc: [patch](reports/C5_P4_2026-11-11/P4_Shared_Integration_Proposal.patch). Đã xem diff/check trước áp dụng ở lượt 11/11; lượt tiếp tục đọc lại diff, không áp patch lần hai.

- `Core/WorldIds.cs`: chỉ bổ sung tên ID P4, lore/câu hỏi/cờ sai tương ứng, `hidden_memory_ring`, `c5_cp_altar → 06_TrucLinhMach`, tên `c3_relic_restored`/`c4_relic_restored`. Đăng ký tên không cấp trạng thái.
- `Save/SaveService.cs`: nhận diện chapter `c5`, kiểm chuỗi điều kiện P4 trong file C5, slot Editor riêng được chọn trước Start. Default slot và static MainMenu/Continue vẫn dùng đường cũ; writer tạm/flush/validate/replace/backup giữ nguyên. Schema native **4**, migration legacy **1–5** không đổi.
- `Knowledge/QuizSequence.cs`: duy nhất câu thông báo lỗi lưu dùng `speakerName`. C2 vốn cấu hình “Chim Lạc”, nên câu thông báo C2 giữ nguyên.

Không đổi API chung khác, ID cũ, SaveData/migration, GameSession, An/rig, scene/prefab/gameplay C1–C4. Thay đổi StoneGuardian đang có thuộc lượt P3 đã duyệt, không sửa tiếp.

## Kiểm thử thực chạy

Unity **6000.4.8f1**, Windows Editor; input giả lập đi qua Input System thật, không bypass focus guard. Nhánh đủ bốn cổ vật chỉ trong opt-in `Chapter05P4Probe` và file fixture `SourceAssets/TestSaves/C5_P4/`, không nằm trong scene/prefab. Ba file save cá nhân được đối chiếu hash trước/sau mỗi probe.

| Phép thử | Kết quả / bằng chứng |
| --- | --- |
| EditMode cuối | **25/25 đạt**, 0 fail/skip: 9 tương thích save, 12 hợp đồng P4/ngưỡng manh mối, 4 hợp đồng P3. [Kết quả](reports/C5_P4_2026-11-11/EditorRegression_Final_2026-11-12.json). |
| P4 Play Mode | **92 assertions đạt**, 0 fail/unexpected error/warning; gồm slot Editor mặc định riêng và Focus với frame mô phỏng0,3s. [Báo cáo](reports/C5_P4_2026-11-11/P4PlayMode.json). |
| C1/C2 sau tích hợp | **26 assertions đạt**; scene gốc chỉ nạp trong Play, không lưu. Input W, Pause, SaveAt/LoadGame native, checkpoint/đầy HP, schema/chapter, không cấp C3/C4, personal Continue không đổi. [Báo cáo](reports/C5_P4_2026-11-11/C1C2Regression_2026-11-12.json). |
| Hồi quy P1/P3 | **92 / 146 assertions đạt**, 0fail/error/warning. [Báo cáo chạy lại](reports/C5_P4_2026-11-11/RegressionSummary_2026-11-12.json); không dùng số cũ thay cho lượt chạy mới. |

P4 kiểm đủ 0/2/3 cổ vật từ chối, E đặt đủ bốn, sai/thử lại/hủy vấn đáp, E gõ vành, thứ tự sai/đúng/debounce, bốn endpoint tia sáng/cổng, giới hạn bán kính, đứt chiếu/Pause/NaN, RMB thật, E đọc bia vừa hiện, hai đáp án Cội Nguồn, không trao lặp, native LoadGame và scene mới khôi phục, manh mối 5/10 bằng JournalPanel. Ngưỡng 15/20 kiểm hàm sinh nội dung trong EditMode.

Cố ý khóa `.tmp` **slot fixture** ở ba nhánh: commit Đại Vấn Đáp, commit cờ Vành Ký Ức, SaveAt thường. Ba diagnostic I/O dự kiến được ghi riêng trong `expectedErrors`; không gọi là Console không có lỗi trong phép thử đó. Mỗi nhánh giữ file trước đó và thử lại thành công. Các báo cáo diagnostic ban đầu giữ riêng, không tính là đạt.

Lỗi phát hiện/sửa trong phạm vi P4: collider vành Chim Lạc cao đã chặn tia E từ camera tới bia, hạ về độ cao bệ rồi kiểm E lại; MemoryStele xét mất chiếu sau LanternFocusScanner, tránh xóa tiến độ trước lượt chiếu của frame hiện tại. Test bổ sung thả/giữ RMB và refill năng lượng chỉ trong fixture trước phép thử chiếu lần hai để tách kiểm tra restore khỏi tiêu hao năng lượng.

## File và bảo toàn phạm vi

Sửa scene `Assets/_Project/Scenes/06_TrucLinhMach.unity` hiện có, giữ GUID. File mới/phần P4:

- `Assets/_Project/Scripts/Chapters/C5/`: `RelicPlacementAltar.cs`, `Chapter05AltarState.cs`, `Chapter05P4EntryTrigger.cs`, `MemoryStele.cs`, `Chapter05MemoryQuizInteraction.cs`, `MemoryClueList.cs` và meta.
- `Assets/_Project/Data/Chapters/C5/P4/`: LR_C5_P4, LR_C5_P4_Review_C3/C4, QZ_C5_Dai_1..5, QZ_C5_CoiNguon_1..2, SQ_C5_Rings, SC_C5_VanhKyUc và meta.
- `Assets/_Project/Materials/Blockout/C5/M_BO_P4_ring_sun/mountain/wave/turtle.mat` và meta.
- `Assets/_Project/Tests/Chapter05P4Probe.cs`, `Chapter05SharedSaveProbe.cs`; `Tests/C5/Editor/Chapter05P4ContractTests.cs`, `Chapter05SaveCompatibilityTests.cs` và meta. Giữ asmdef/test P1/P3 có sẵn.
- Công cụ kết nối/author/kiểm phạm vi có opt-in rõ ràng ở `SourceAssets/TestSaves/C5_P4/`; không được gắn vào scene hoặc chạy tự động khi mở project.

Ba source chung sửa đúng mục đã duyệt ở trên. Tài liệu: worklog này, hồ sơ nội dung, PROJECT_STATUS, CURRENT_ARCHITECTURE, REQUIREMENTS_MATRIX và bằng chứng trong `reports/C5_P4_2026-11-11/`.

Baseline 3091 file, backup scene/meta/source chung/font/ProBuilder và snapshot 1061 object ngoài P4 được giữ từ lượt trước. Không reset/clean/commit Git. Bằng chứng kiểm phạm vi cuối: [scene diff](reports/C5_P4_2026-11-11/SceneDiffAudit_2026-11-12.json), [hash file](reports/C5_P4_2026-11-11/FinalFileAudit_2026-11-12.json). Bản report/ảnh P1/P3 bị probe ghi lại đã được sao chép sang thư mục P4 rồi trả đúng bytes trước lượt kiểm tra; không mất bằng chứng cũ.

Kiểm hash sau AssetDatabase.Refresh: trong **3091 file đã có trước P4**, chỉ scene C5 và ba source chung được duyệt khác baseline; không có file ngoài dự kiến. Không mất chuỗi ID cũ. Ba font trả đúng bytes ban đầu (bao gồm thay đổi Git có sẵn của người dùng); URP chỉ tự đổi newline đã trả đúng hash ban đầu, ProBuilder giữ nguyên. Scene có2421 document trước P4,2772 sau; **0 document thay đổi ngoài P4**,0document cũ bị xóa, GUID giữ nguyên. Camera bị Cinemachine dịch nhẹ trong Edit Mode đã trả đúng tọa độ baseline trước lưu cuối; không thay gameplay/camera P1/P3.

Cuối lượt: C5 Edit Mode sạch,6root,108object trong P4,0missing script/meta, không compile/Prefab Stage; [trạng thái Editor](reports/C5_P4_2026-11-11/FinalEditorInspection_2026-11-12.json). [Console cuối](reports/C5_P4_2026-11-11/FinalConsole_2026-11-12.json): **0 Error/0 Warning**. Không xóa Console bằng công cụ; diagnostic I/O trong phép thử được giữ trong báo cáo P4. Cả ba file save cá nhân vẫn không tồn tại như baseline, không tạo/ghi đè save cá nhân. `git diff --check` đạt; cảnh báo Git chuyển LF/CRLF trên file dirty có sẵn không phải lỗi runtime.

## Phụ thuộc và giới hạn

- **C3/C4 chưa có gameplay cấp cổ vật thật.** Scene sạch không có hai cờ này nên đàn vẫn khóa đúng yêu cầu. Đã chạy được nhánh đủ cổ vật bằng fixture riêng, chưa nghiệm thu tuyến người chơi thật từ C1–C4 đến P4. Hình cổ vật/vành vẫn blockout.
- Thứ tự vành theo đặc tả; thẻ thức tỉnh/hint C3/C4 chưa có runtime, không sửa thẻ hay tiến trình C1/C2 để bù phụ thuộc.
- Catalog hiện chỉ 14 câu riêng biệt (7 C2 + 7 P4). Ngưỡng manh mối 15/20 cần nội dung C3/C4 thật; không thêm điểm/ID giả. Hai bia đối chiếu P4 cần rà soát lại khi bia C3/C4 tồn tại.
- C5 chưa có tuyến Build/Boot/MainMenu/Continue hay chuyển từ C4; không mở rộng phần đó. SaveAt/LoadGame P4 đã chạy trong Editor qua instance SaveService. `Chapter05EditorEntry` vẫn khởi động Spawn_C5 và reload C5 khi chết; **chưa tự nạp save P4 sau chết/Continue**. Không tuyên bố đã kiểm nhánh chết giữ Vành Ký Ức hoặc ending.
- P1/P3 vẫn thiếu Hắc Ảnh Vỏ Đá, P3 giữ fail-closed; P2/Earth/Water, boss P5, thoát hang P6 và hai ending chưa triển khai. Không sửa để vượt phụ thuộc.
- Chưa chơi tay cân bằng/độ đọc, kiểm toàn tuyến hoặc Windows build/benchmark.
