# C5 P5B — chiến đấu pha Ánh sáng/Gió, 12/11/2026

## Phạm vi và hiện trạng đầu lượt

Tiếp tục P5A, giữ HacSuongPhaseFlow, 120HP/pha, chuyển pha bất tử3s và native save/checkpoint. Đọc AGENTS, bộ nhớ/trạng thái/kiến trúc, C5/nền tảng chung và worklogP5A; dùng skill unity-scene-builder và unity-test-and-debug. Unity6000.4.8f1 qua MCP HTTP localhost, instance DA_Game3D@20c142292867bca2. C5 EditMode sạch/6root, không PrefabStage; Console đầu lượt còn3Error I/O dự kiến từ fixtureP4 trước đó. Backup đúng nội dung đầu lượt ở `SourceAssets/SceneBackups/2026-11-12_C5_P5B/`; [baseline3441file](reports/C5_P5B_2026-11-12/BaselineFiles.json).

Không sửa API dùng chung, BossBase, EnemyHealth, EnemyProjectile, WindColumn, WorldIds, WorldStateStore, SaveService, schema4, scene/prefab/gameplayC1–C4. Không cấp cổ vật/năng lực C3/C4 cho scene sản xuất. Không đổi model/rigAn, input/package/Unity/BuildSettings hoặc dựng lại C5.

## Cơ chế trong scene

- `HacSuongShieldPhase`: boss tiến1,5m/s bằng motor transform riêng, giới hạn trong đấu trường và CapsuleCast Environment; khiên chặn damage. Focus liên tục2s qua LanternFocusScanner thật mở khiên8s. FogOrb báo0,6s, tốc độ8, damage15; hẹn lần ném kế3s từ lúc bắt đầu báo, không chồng với quét. Trong3,5m quét sau báo0,8s, hộp ngang4×3m/cao3m, damage20, active0,25s; hồi quét1,6s. Hộp/circle báo đòn không có collider.
- `HacSuongLightDome`: trigger cầu bán kính3m tại(0,7,109.5), gọi LanternController.AddEnergy(30×dt). `HacSuongFogOrb` dùng EnemyProjectile có sẵn, chạy sweep vòm trước Update sát thương của projectile, kể cả frame đi xuyên cả vòm; chỉ wrapper đạn P5, không thay EnemyProjectile hoặc chặn giả bằng collider tường.
- `HacSuongAirPhase`: bay tới(0,15,118), chờ4s trong Hover rồi báo vòngR3 tại chân An1,2s; lao0,4s, slam25/active0,25s, Landed1,5s cho phép damage, bay lên1s. Các đoạn nối tiếp nhau; **4s là thời gian Hover giữa các chu kỳ, không phải hai lần slam cách nhau4s bất kể thời gian phục hồi**. Từ Hover, chỉ Focus khi An thực sự IsHovering trong WindColumn đang active và đã có AbilityWind:1,5s→hạ xuống sàn0,5s→Stunned4s, BeginStunWindow(4,60). Landing lệch khỏi cột gió và ở vành sàn để người chơi có thể tới chém. Hết stun/cửa sổ đáp thì khóa damage.
- `HacSuongFocusTarget`: IEnemyLanternTarget của scanner hiện hành, bỏ va chạm riêng focus collider/CharacterController; ngắt Focus quá0,25s reset tiến độ. Không thay controller/rigAn. Khiên/stars/marker đáp là primitive blockout; chưa art/animation boss cuối.
- `HacSuongAttackZone`: overlap Player layer6, LOS Environment, DamageInfo→PlayerVitals; mỗi active window chỉ thử trúng một lần mỗi actor, Pause/chết/chuyển pha/reset hủy hoặc dừng đòn. Boss C5 thêm cầu nối tới BeginStunWindow/ClearPhaseStun được bảo vệ của BossBase; mã BossBase giữ nguyên.

Hai slot đầu gắn cơ chế thật. Slot3/4 vẫnnull, damage khóa khi tới pha3; điểm đặt BossTile/Shrine/Core vẫn placeholder. Không EarthTile/WaterBody/WaterShrine thay thế. Cả hai trợ lực đã nhận từ đầu pha tiếp tục bật theo quy tắc tích lũy của ArenaP5A, gồm sau restore. Save chỉ ghi pha; khiên/Focus/timer/đạn/stun là transient, reset khi chết/load.

## Scene và hình học

Chỉ chỉnh `Gameplay/P5` và `World_Geometry/P5_LoiHacSuong`. Gắn **WindColumn C2 nguyên bản** vào marker đã có tại(4.2,7,122.2), trigger3×11×3 từY7 tới18, hoverTop15,5; startsActive=true nhưng vẫn bắt buộc AbilityWind, không ghi ID cột gió mới. Dome/Wind thay hai marker trợ lực; hai marker Earth/Water còn nguyên phi gameplay. Thêm6material URP Lit blockout, các primitive báo đòn/khiên/sao và đèn cục bộ P5.

Boss cao5m bay tạiY15 vượt trần blockoutY19. Đã nâng **riêng trần P5** lên mặt dướiY21,82collider ranh giới lênY21,25, hai cổng đấu trường lênY21; giữ đáyY7, tâm/phạm vi sàn/hồ và cửa nối. Không thêm cầu hay đường tắt qua hồ; hồ vẫn hình học tĩnh, thiếu Water gameplay. Camera gameplay cũ giữ nguyên; review camera không bật. GUID scene giữ nguyên.

## Kiểm thử và bằng chứng

Unity6000.4.8f1 Windows Editor. [EditMode](reports/C5_P5B_2026-11-12/FinalEditMode.json): **52/52ca đạt,0fail/skip** —46ca cũ về native/legacy/int/flow/P3/P4/P5 và6ca P5B về ref, dome sweep, Wind, projectile/telegraph, trần/cổng, phạm vi/không EarthWater.

[P5B PlayMode](reports/C5_P5B_2026-11-12/P5BPlayMode.json): **113 assertions đạt**,0failure/error/warning. Đã kiểm:

- Thiếu P4 không vào/lưu boss, không tự cấp C3/C4. Khiên chặn damage; Focus ngắn/ngắt reset; RMB thật2s→mở8s→khóa lại. Boss thực sự tiến1,5m/s. Vòm hồi đèn30/s khi Focus tiêu12/s, chặn AI orb và frame sweep0,8s; đạn AI ngoài vòm gây15HP.
- Quét báo0,8s/damage20/dedup, Pause dừng đòn. AI quét giết An20HP→scene cũ bị hủy→native file pha1→full120HP và checkpoint(0,7.2,105.5), chờ vào lại arena. Chém thật6LMB qua khiên đã phá→transition3s bất tử→native pha2.
- Air hover/báo1,2s/nện25; nện kế giết An25HP→native pha2/full120HP. Reset khiên/Focus/air transient; WindColumn nguyên bản nâng An tớiY15,20356 (top15,5, dung sai0,3m của motor). FocusRMB1,5s từ hover thực→boss hạ sàn/choáng4s; LMB20 và EnemyHealth damage bị BossBase cap tổng60. Hết cửa sổ khóa damage. Chém khi Landed rồi deplete pha2→native pha3/full120, **slot3 thiếu nên không thể gây damage/thắng**.
- Camera gameplay ở đỉnh cột không giao Environment tại góc kiểm, thân boss bay cao5m không giao trần; ảnh [khiên](reports/C5_P5B_2026-11-12/P5_Phase1_Shield.png), [trên cột gió](reports/C5_P5B_2026-11-12/P5_Phase2_WindFocus.png), [choáng](reports/C5_P5B_2026-11-12/P5_Phase2_Stunned.png). Chỉ ảnh/collision query góc kiểm, không chứng nhận toàn quỹ đạo camera.
- File native schema4 ghi intphase3 và chưa có Bosses/c5_boss_hac_suong, không Earth/Water ability giả. Cả ba đường dẫn save cá nhân giữ hash đầu lượt.

Hồi quy cuối sau scene/script P5B, [summary](reports/C5_P5B_2026-11-12/RegressionSummary_2026-11-12.json):

| Probe | Assertions đạt | Phạm vi |
| --- | ---: | --- |
| P5A | 69 | Flow bốn pha/native save/death pha3/rollback-retry/thắng cuối bằng fixture vòng đời; không nghiệm thu cơ chế3–4 |
| C1/C2 | 26 | Hợp đồng native/legacy, checkpoint và save mặc định hiện hành |
| P1 | 92 | Input/AI/Focus/damage/va chạm/death Editor |
| P3 | 146 | Hai đợt/AI/Hộ vệ không lưu/va chạm/reset; nhánh thiếuVỏĐá và fixture sequencing cũ giữ nguyên |
| P4 | 92 | Altar/quiz/MemoryStele/vành/native save-load/rollback-retry |

Tất cả0failure/unexpected error/warning. Lỗi I/O chủ đích của fixtureP5A/P4 được phân loại trong report; không tính là lỗi runtime bất ngờ. Các report/ảnh hồi quy mới đã chép vào thư mục bằng chứng P5B rồi trả báo cáo gốcP1/P3/P4/P5A đúng bytes đầu lượt.

Probe mới `Chapter05P5BProbe` opt-in Editor, dùng inputRMB/LMB thật và native SaveService; slot duy nhất `P5B_<guid>.json` dưới `SourceAssets/TestSaves/C5_P4/`. Fixture khởi tạo **tiến trình trước P5 và Wind C2 trong RAM, chỉ ghi xuống slot test riêng**, không lưu vào scene hoặc save cá nhân; đặt vị trí actor và bất tử tạm thời để tách kiểm cửa sổ damage/camera. Không thay mechanic/filter boss. Nhánh damage/death bỏ bất tử, chết bởi AI thật rồi reload scene/native file. Không dùng fixture để nghiệm thu pha3/4.

Các lần probe ban đầu được giữ trong báo cáo: điểm đặt cận chiến từng rơi xuống hồR4; nhát chém bị AI ngắt vì SaveAt native hồi tài nguyên và xóa invulnerability test. Đã sửa vị trí test giữ An trên vành sàn, dùng trạng thái CombatController để đồng bộ nhát chém và chỉ bật invulnerability fixture **sau** checkpoint. Không sửa combat dùng chung để ép pass. Lần đầu kéo theo MissingReference trong probe sau death ngoài dự kiến; đã dừng/ghi lại trước chạy lại.

Probe từng chờY>15,3 nên bỏ lỡ Hover đầu tiên, vì PlayerMotor gốc dừng ở hoverTopY−0,3; sửa assertion theo dung sai gốc, không sửa motor hoặc cột gió C2. Báo cáo `InitialProbe_Failed.json`, `AnnulusFixture_Failed.json`, `OneFrameClick_Failed.json`, `AttackScheduling_Failed.json`, `NativeCheckpointResources_Failed.json`, `NativeWindTolerance_Failed.json` giữ các lần chưa đạt; chỉ `P5BPlayMode.json` cuối113assertions dùng làm bằng chứng đạt.

## File thay đổi

- Sửa scene `Assets/_Project/Scenes/06_TrucLinhMach.unity` đúng nhánhP5, giữ scene/meta/GUID và mọi root khác.
- Sửa **C5** `Scripts/Chapters/C5/BossHacSuongVuong.cs`: public cầu nối tới protected stun API/cờ CanRunMechanic; không viết lại P5A flow/save/damage filter.
- Thêm7script vàmeta dưới cùng thư mục: `HacSuongCombatPhase`, `HacSuongShieldPhase`, `HacSuongAirPhase`, `HacSuongFocusTarget`, `HacSuongLightDome`, `HacSuongFogOrb`, `HacSuongAttackZone`.
- Thêm6material/meta `Materials/Blockout/C5/M_BO_P5_{Dome,Shield,Telegraph,Orb,Weak,Water_Static}.mat`; material Water_Static chỉ hiển thị mặt hồ, không Water gameplay.
- Thêm probe `Tests/Chapter05P5BProbe.cs` và6ca `Tests/C5/Editor/Chapter05P5BContractTests.cs` cùngmeta. Sửa test C5 `Chapter05P5Probe.cs`/`Chapter05P5SceneContractTests.cs` để nhận hai slot thật: fixture P5A phải LeavePhase cơ chế thật trước thay trong RAM; reload bỏ fixture nhưng giữ hai slot thật. Không sửa probe C1–C4/P1/P3/P4.
- Worklog này, PROJECT_STATUS/CURRENT_ARCHITECTURE/REQUIREMENTS_MATRIX; bằng chứng trong `docs/reports/C5_P5B_2026-11-12/`, script MCP/audit ở `SourceAssets/TestSaves/C5_P5B/`. Không commit/reset/clean.

## Kiểm phạm vi và trạng thái cuối

[Scene diff](reports/C5_P5B_2026-11-12/SceneDiffAudit_2026-11-12.json):2844document trước/2916sau,72mới,0document đổi ngoàiP5, không xóa document cũ, GUID giữ nguyên. [Hash3441file](reports/C5_P5B_2026-11-12/FinalFileAudit_2026-11-12.json): chỉ sceneC5/BossC5/hai source testC5 cũ thay;0file ngoài dự kiến. Mọi code/scene/prefabC1–C4, sharedAPI/save/ID/schema/BossBase/EnemyHealth/EnemyProjectile/WindColumn, EntryC5 và hình học P1–P4/P6 giữ nguyên. Fontdynamic3file và URP newline tự sinh đã trả **đúng bytes đầu lượt**, giữ thay đổi Git có sẵn; không trả vềHEAD hoặc xóa save/fixture.

[Xác minh sau AssetDatabase.Refresh](reports/C5_P5B_2026-11-12/PostRefreshVerification.json): vẫn đúng4fileC5 cũ thay,0meta thiếu trong15asset mới, báo cáo gốcP1/P3/P4/P5A khớp toàn bộ backup đầu lượt. Không lặp restore sau khi bằng chứng hồi quy đã được bảo toàn.

[Editor cuối](reports/C5_P5B_2026-11-12/FinalEditorInspection.json): chỉ C5 mở,6root/75objectP5/0missingScript,EditMode không dirty/compile/PrefabStage; bossinactive ở scene sạch, hai slot thật/hai slotnull, C5 vẫn ngoàiBuildSettings. Ba file save cá nhân vẫn không tồn tại đúng baseline. [Console cuối](reports/C5_P5B_2026-11-12/FinalConsole.json) còn **3Error Sharing violation chủ đích cùng file P4_1e0993a2047c48f996831eaf9bec2279.json.tmp** từ lượt hồi quyP4 kiểm rollback,0Warning/0lỗi ngoài dự kiến. Không clear Console để làm đẹp; CS0618 ở các probe cũ ngoài phạm vi xuất hiện khi compile, không có compile error bản cuối. `git diff --check` đạt (chỉ thông báo chính sách LF/CRLF của file vốn dirty).

## Giới hạn còn lại

- Chỉ hai cơ chế đầu; **boss chưa hoàn thiện**, chưa Earth/Water/pha3–4, P6/ending. Phase3 khóa damage đúng phụ thuộc.
- Tuyến thật vẫn thiếu cổ vật C3/C4, VỏĐáP1/P3 và gameplayP2. Không dùng snapshot test làm tiến trình production.
- Chưa Windows build, Boot/Menu/ContinueC5, trận tay/cân bằng toàn boss, art/animation/audio cuối hoặc benchmarkFPS. Hồi sinh P5 chỉ kiểm Editor/slot riêng theo kiến trúc P5A.
- Chưa nghiệm thu chiến đấu/thoát hồ ở nhánh Water; không tạo giả cơ chế bơi/rút nước/đất. Các ảnh chỉ là kiểm camera blockout trong Editor.
