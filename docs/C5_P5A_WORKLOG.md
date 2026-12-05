# C5 P5A — kiến trúc Hắc Sương Vương, 12/11/2026

Đã triển khai bộ điều phối bốn pha,120HP mỗi pha, chuyển pha bất tử3giây, lưu/khôi phục pha và chiến thắng nguyên tử. **Chưa hoàn thiện boss chiến đấu:** cả bốn slot cơ chế còn trống; scene thật không nhận sát thương khi thiếu cơ chế. Fixture Editor chỉ cho phép kiểm vòng đời, không tạo Earth/Water hoặc bỏ điều kiện P4.

## Phạm vi, baseline và phê duyệt

Đầu lượt: C5 Edit Mode sạch,6root, không Prefab Stage/compile, Console0Error/0Warning. Đã đọc AGENTS, nền tảng chung, C5, kiến trúc/trạng thái, bộ nhớ dự án và worklog P4. Giữ mọi Git changes có sẵn; không reset/clean/commit. Kết nối cùng Unity6000.4.8f1 instance qua MCP HTTP localhost bằng client P4 đã có. Backup scene/meta/source/font/cấu hình và báo cáo trước lượt ở `SourceAssets/SceneBackups/2026-11-12_C5_P5A/`; baseline3380file.

Người dùng duyệt riêng [P5A_Shared_State_Proposal.patch](reports/C5_P5A_2026-11-12/P5A_Shared_State_Proposal.patch), yêu cầu kiểm tương thích trước ghép P5. Đã áp **đúng ba file đề xuất**:

- WorldIds: thêm `c5_boss_hac_suong`, `c5_cp_boss`, `c5_cp_escape`, key `c5_boss_phase` với range1–4. Không đổi/xóa ID cũ, không đăng ký Earth/Water state giả.
- WorldStateStore: GetInt/SetInt/TrySetInt nội bộ, export các int đã biết, restore thay toàn bộ và Changed một lần; ghi cùng giá trị không phát lại event. Dùng `WorldSnapshot.ints` đã tồn tại, không sửa DTO/schema.
- SaveService: validation int/range/duplicate/prerequisite chỉ trong nhánh C5: phase cần giải bốn vành; bossDown cần phase4; mốcboss cầnphase; mốcescape cầnchiến thắng. Writer/đường save mặc định/static Continue/native4/migrationlegacy1–5 giữ nguyên.

Trước ghép scene: **28/28 EditMode**, C1/C2 **26 assertions**, P4 **92 assertions** đạt. [EditMode](reports/C5_P5A_2026-11-12/CompatibilityEditMode.json), [Play Mode trước P5](reports/C5_P5A_2026-11-12/PreP5_CompatibilityPlayModeSummary.json). Một lỗi Invoke trong source test mới đã sửa trước kết quả28ca; không có lỗi tương thích save được phát hiện. Không sửa thêm API chung ngoài patch.

## BossBase, HP và trạng thái pha

BossBase.OnDied private hiện kết thúc boss sau một lần về0: đặt dead, ngừngAI, tắt collider, ghiBosses, lưu và ẩn. C5 kế thừa BossBase nhưng **OnEnable tự đăng ký EnemyHealth.Died**, không gọi base.OnEnable nên handler chết một pha của base không được gắn. Vẫn dùng base.Awake/filter/Activate/ResetBoss/CanAct/OnDisable. Không sửa BossBase hoặc EnemyHealth; lớpC2 và Hộ vệ C1 giữ hợp đồng cũ.

EnemyHealth dùng `ED_C5_HacSuong_Phase`120HP, team/filter/DamageInfo/ResetToFull chuẩn. Hết máu các pha1–3 không tắt actor hoặc ghiBosses; khóa sát thương, chờ3giây game-time, commit pha kế ở c5_cp_boss, rồi reset120HP. Pause/death dừng tiến độ; snapshot restore hủy transition dở. Bộ điều phối cũng từ chối lời gọi commit pha/thắng khi EnemyHealth chưa chết hoặc flow chưa ở đúng trạng thái chờ lưu.

```mermaid
stateDiagram-v2
    Dormant --> Active: vào đấu trường / pha đã lưu
    Active --> Transition: hết HP pha 1–3
    Transition --> Active: đủ 3s và lưu pha kế thành công
    Transition --> AwaitingPhaseSave: lỗi ghi
    AwaitingPhaseSave --> Active: thử lưu lại thành công
    Active --> AwaitingVictorySave: hết HP pha 4
    AwaitingVictorySave --> Defeated: ghi boss + c5_cp_escape thành công
```

HacSuongPhaseFlow chỉ quản lý vòng đời. BossHacSuongVuong ghép EnemyHealth và bốn slot HacSuongPhaseMechanic. Slot trống/chưa sẵn sàng luôn chặn damage; không thay thế các cửa sổ đèn/gió/Earth/Water bằng chém tự do. Fixture riêng trong test mới cho phép nhận damage để kiểm pha.

Chapter05P5Progress gọi WorldStateStore/SaveService hiện có. Chuyển pha: snapshot→TrySetInt im lặng→SaveAt→PublishChange; thất bại rollback, giữ pha đã commit và chặn damage. Pha4 tương tự với TryAddBatch Bosses và checkpointescape. Chỉ sau lưu thành công mới mở cổng/ẩn boss; retry không cấp lại chiến thắng.

## Scene P5 và hồi sinh Editor

Chỉ sửa dưới `Gameplay/P5`, không đổi sàn/tường/hồ hoặc hình học các phòng khác. Giữ scene/GUID cũ. Boss capsule/collider cao5m, EnemyHealth120HP, không NavMeshAgent/EnemyBrain/controller mới. Lõi dưới hồ vẫn placeholder phi gameplay, ẩn; không tạo Hurtbox gây sát thương pha4 thay Water.

| Điểm / collider | Cấu hình |
| --- | --- |
| CP_C5_Boss | anchor(0,7,105), spawn(0,7.2,105.5); đăng ký ICheckpoint với SaveService hiện có |
| ArenaGate_C5 | anchor(0,7,108), Box trigger4×3×2 tâm(0,8.5,108), layer2; chờ chân An qua tâm Z108 mới đóng cổng để không kẹp capsule ngoài cửa |
| Cổng sau | Z107,12×6×0,3m, Environment, phủ tiết diện phía nam; đóng trong trận, mở khi restore/chết hoặc thắng |
| Cổng bắc | Z130,6×6×0,3m, Environment; chỉ mở sau commit chiến thắng |
| PhaseAnchors | ground(0,7,118), air(0,15,118), surface(0,7,118), core(0,5.6,118), landing(0,7,113) |
| c5_cp_escape | điểm lưu/spawn(0,7.2,130.5) ở cửa ra; chưa khởi động P6/đếm ngược |
| Trợ lực | bốn marker không collider tại LightDome/WindColumn/BossTile/Shrine; bật tích lũy≤pha đã lưu. Chỉ là điểm ghép, chưa phải cơ chế thật |
| Retry | dấu sáng(2,8.1,109), Interactable, chỉ hiện khi lưu thất bại; E gọi thử commit lại |

Canvas P5 chỉ hiển thị pha/HP hoặc băng “Linh Thần trợ lực!” trong3giây, không pause. Không thêm EventSystem. P4gate và tất cả dữ liệu P1/P3/P4 giữ nguyên.

Trong Editor, Chapter05P5Arena xếp yêu cầu nạp **cùng slot riêng** khi chết trong P5. `Chapter05EditorEntry` cũ vẫn tự reload C5, không sửa file đó hoặc GameSession. P5 mới sau reload bật SaveService hiện có, đợi Playing, gọi native LoadGame: world/phase/túi/vành được tải từ file, An tại c5_cp_boss, boss đầy120HP và chờ vào lại arena. Không mang HP/snapshot RAM qua static; static chỉ giữ tên slot. P1/P3/P4 giữ cách restart cũ.

## Kiểm thử thực chạy

Unity6000.4.8f1 Windows Editor. [P5 Play Mode](reports/C5_P5A_2026-11-12/P5PlayMode.json): **69 assertions đạt**,0fail/unexpected error/warning. File fixture mới có tên `P5A_<guid>.json` dưới `SourceAssets/TestSaves/C5_P4/`, tái sử dụng hook Editor đã duyệt của P4. Không đọc/ghi save cá nhân bằng object gameplay; chỉ SaveService đọc/ghi JSON.

- Scene thật không có C3/C4 completion, không vào arena khi chưa giải trốngP4, không damage khi bốn slot trống.
- W thật qua CP/trigger, cổng không kẹp An, đi lùi bị collider cản. InputReader focus guard giữ nguyên.
- EnemyHealth120HP, team/NaN/âm bị từ chối, giảm máu từng pha, không cho skip/commit sớm khi cònHP. Pha1→2 đủ3s, Pause dừng timer/damage; pha3→4 đầyHP và cóint trên đĩa.
- Cố ý khóa `.tmp` slot riêng khi chuyển2→3: rollback về2, giữ file cũ, bất tử/chờretry; IInteractable retry commit3 đúng một lần. Khi thắng pha4 lỗi ghi cũng giữ file4 cũ/cổng khóa/không cóBosses; retry mới công bố thắng. **2 diagnostic I/O dự kiến**, ghi riêng `expectedErrors`, không gọi chúng là lỗi runtime bất ngờ.
- Pha3 nhận37damage còn83HP, PlayerVitals.Kill thật→scene cũ bị hủy→scene/world/boss instance mới→native file pha3→HP120/An đầy/tại spawn105.5, giữ hidden_memory_ring. Bốn fixture biến mất sau reload và phải gắn lại trong RAM để kiểm tiếp.
- Chỉ khi pha4 hếtHP và ghi thành công mới có c5_boss_hac_suong/c5_cp_escape; cả hai cổng mở, actor ẩn, không trao lặp. Restore native phase3 sau chiến thắng dựng lại actor; load file thắng ẩn lại. Nạp scene mới và LoadGame vẫn nhận Defeated pha4 dù actor chưa Awake, An ở spawn130.5.
- Không cấp Earth/Water. Hash cả ba file save cá nhân trước/sau không đổi.

[EditMode cuối](reports/C5_P5A_2026-11-12/FinalEditMode.json): **46/46 đạt**,0fail/skip:9legacy/nativeC1/C2/P4,11int-state/validationP5,8flow,2sceneP5,12P4,4P3. Hồi quy Play C1/C2/P1/P3/P4 chạy lại sau scene/script cuối: [kết quả](reports/C5_P5A_2026-11-12/RegressionSummary_2026-11-12.json). Không dùng kết quả trước P5 để thay lượt chạy lại.

| Hồi quy cuối sau P5 | Assertions | Kết quả |
| --- | --- | --- |
| C1/C2 | 26 | đạt,0fail/error/warning |
| P1 | 92 | đạt,0fail/error/warning |
| P3 | 146 | đạt,0fail/error/warning; vẫn thiếu Vỏ Đá trong scene thật |
| P4 | 92 | đạt,0fail/unexpected error/warning;3I/O test chủ đích ghi riêng |

## File

- Chung đúng phê duyệt: `Scripts/Core/WorldIds.cs`, `WorldStateStore.cs`, `Scripts/Save/SaveService.cs`.
- C5 mới: `HacSuongPhaseFlow.cs`, `HacSuongPhaseMechanic.cs`, `BossHacSuongVuong.cs`, `Chapter05P5Progress.cs`, `Chapter05P5Arena.cs`, `Chapter05P5Checkpoint.cs`, `Chapter05P5Trigger.cs`, `Chapter05P5SaveRetry.cs` và meta.
- Scene `Assets/_Project/Scenes/06_TrucLinhMach.unity`; SO `Assets/_Project/Data/Chapters/C5/P5/ED_C5_HacSuong_Phase.asset` và meta. Tái sử dụng vật liệu blockout có sẵn, không nhập asset/package.
- Test mới `Tests/Chapter05P5Probe.cs` (fixture chỉ opt-in Editor), `Tests/C5/Editor/Chapter05P5PhaseFlowTests.cs`, `Chapter05P5StateCompatibilityTests.cs`, `Chapter05P5SceneContractTests.cs` và meta. Không sửa probe/source C1–C4 hoặc test P1/P3/P4.
- Công cụ author/kiểm phạm vi trong `SourceAssets/TestSaves/C5_P5A/`; báo cáo `docs/reports/C5_P5A_2026-11-12/`; worklog này và cập nhật PROJECT_STATUS/CURRENT_ARCHITECTURE/REQUIREMENTS_MATRIX.

## Kiểm phạm vi và trạng thái cuối

[Scene diff](reports/C5_P5A_2026-11-12/SceneDiffAudit_2026-11-12.json):2772document trước,2844sau,72document mới, **0document đổi ngoàiP5**, không xóa document cũ, GUIDC5 giữ nguyên. [Hash3380file](reports/C5_P5A_2026-11-12/FinalFileAudit_2026-11-12.json): trong các file có sẵn chỉ sceneC5 và ba source chung đã duyệt khác baseline,0file ngoài dự kiến; xác minh lại sau AssetDatabase.Refresh vẫn đúng. BossBase,EnemyHealth,EntryC5,P4source,scene/prefabC1–C4,NavMesh/package/ProjectSettings không đổi so đầu lượt. Không mất chuỗi ID cũ; file/meta mới đủ.

Ba font dynamic đã trả **đúng bytes đầu lượt**, giữ cả thay đổi Git sẵn có; không reset vềHEAD. Báo cáo/ảnh P1/P3/P4 bị probe ghi lại đã sao chép sang bằng chứng P5 rồi trả đúng bytes đầu lượt. Không xóa save/fixture hoặc dữ liệu người dùng. Cả ba file save cá nhân vẫn không tồn tại như baseline.

[Editor cuối](reports/C5_P5A_2026-11-12/FinalEditorInspection.json): chỉ C5 mở,EditMode sạch,6root,55object trongP5,0missingScript/PrefabStage/compile,4slot cơ chế vẫnnull,bossinactive ởspawnP1,C5 ngoài BuildSettings. `git diff --check` đạt. [Console cuối](reports/C5_P5A_2026-11-12/FinalConsole.json) còn **3 logError I/O dự kiến của lượt hồi quyP4**, cùng tênfileP4fixture;0warning/0lỗi ngoài dự kiến. Không clear Console để làm đẹp. ProbeP5 có2I/O dự kiến riêng trong P5PlayMode; mọi ca rollback/retry đạt. Cảnh báo CS0618 từ probe cũ khi compile không được sửa ngoài phạm vi; không có compile error trong bản cuối.

## Phụ thuộc và giới hạn

- **Cả bốn cơ chế chiến đấu chưa ghép:** khiên/Focus pha1, gió/đòn trên cao pha2, Earth/sóng pha3, Water/xoáy/lõi pha4. Bốn slot production trống, nhậndamage bị khóa; không gọi boss hoàn thiện từ fixture69assertions. Chưa cân nhịp đòn/AI/hoạt ảnh/chơi tay.
- Marker trợ lực/điểm đặt không chứng minh LightDome/WindColumn/EarthTile/WaterShrine chạy. Không tạo Earth/Water thay thế. P5 không cần NavMesh mới ở giai đoạn không di chuyển/đòn đánh này.
- C3/C4 chưa có cổ vật thật, P3 thiếu Vỏ Đá/P2 chưa gameplay; tuyến người chơi tới P5 còn bị chặn hợp lệ. Nhánh đủ P4 chỉ trong fixture riêng.
- Chưa P6/escape timer/ending hoặc hồi sinh sau chiến thắng; c5_cp_escape mới là điểm native save/load được kiểm. C5 vẫn ngoài Build Settings; chưa Boot/MainMenu/Continue C5/Windows build hoặc benchmark. C1/C2 không đổi tuyến Continue cũ.
- Resume P5 hiện kiểm trong Editor bằng slot riêng và reload của Entry cũ; không tuyên bố đã có vòng đời C5 production build. Native schema4/legacy1–5 vẫn giữ.
