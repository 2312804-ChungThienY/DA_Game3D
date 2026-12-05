# C5 P3 — Chiến Lũy, 11/11/2026

## Phạm vi và kết quả

Triển khai riêng P3 trong `Assets/_Project/Scenes/06_TrucLinhMach.unity`: trigger bắt đầu, hai cổng collider, NavMesh P3, template/spawn hai đợt và reset Editor. **P3 chưa hoàn thiện:** thiếu Hắc Ảnh Vỏ Đá; scene thật không tự coi placeholder đã chết để vượt qua đợt 1. Không sửa C1–C4 scene/prefab, hình học P1/P2/P4–P6, WorldIds/schema/checkpoint chung, An/rig, package hoặc Build Settings.

Đầu lượt C5 Edit Mode sạch, không Prefab Stage, Console0 Error/0 Warning. Baseline SHA-2563070 file; backup scene/meta, Entry và ba font tại `SourceAssets/SceneBackups/2026-11-11_C5_P3/`. Những thay đổi Git có sẵn được giữ nguyên.

## Tái sử dụng và thay đổi được duyệt

`StoneGuardian` cũ luôn yêu cầu world/ID boss và ghi `guardian_01` khi chết. Người dùng đã **duyệt rõ trong lượt này** bản đề xuất `reports/C5_P3_2026-11-11/StoneGuardian_NonPersistent_Proposal.patch`: thêm serialized `persistDefeat=true` mặc định. Chỉ khi false mới bỏ yêu cầu/subscription/ghi world boss; AttackId dùng tên actor. Nhánh true giữ hành vi cũ. Không thay cơ chế quét/nện/motor/sát thương của Hộ vệ.

Không có asset `PF_HoVeDa` như tên tham chiếu trong spec; Hộ vệ C1 nằm trực tiếp trong scene `02_HangLinhMach`. Đọc scene bằng Preview, sao chép actor Golem/EnemyHealth/EnemyLanternReceiver/StoneGuardian/telegraph/presentation sẵn có thành prefab C5 riêng. Không lưu scene C1. Hộ vệ P3 giữ180HP/quét20/nện25, một transform motor, arena clamp trong P3; `persistDefeat=false`, world/bossId/bossBar đều rỗng. Mỗi lần chơi lại tạo instance mới, không tái dùng object đã chết hoặc cờ boss.

Ba prefab riêng tại `Assets/_Project/Prefabs/Chapters/C5/`:

- `PF_C5_P3_HacAnh`: variant của PF_HacAnh với visual/Focus và stoppingDistance1.15 đang dùng ở P1; 60HP/15 damage.
- `PF_C5_P3_HacAnhNem`: variant của PF_HacAnhNem cấu hình hiện có; 50HP/12 damage, đạn7m/s.
- `PF_C5_P3_HoVeDa`: actor Hộ vệ C1 cấu hình không lưu, không có NavMeshAgent điều khiển song song.

Các template scene đều inactive và linked prefab; chỉ instantiate khi wave bắt đầu. Các bản sao runtime có tên riêng để tránh trùng AttackId. Không sửa prefab nguồn P1/C1/C2.

## Wave, cổng và điều kiện hoàn thành

`Chapter05WaveArena` là bộ điều phối riêng C5, không viết lại AI/combat. An đi thật qua trigger tại Z71 mới bắt đầu. Hai đợt:

| Đợt | Actor | Spawn |
| --- | --- | --- |
| 1 | 2 Hắc Ảnh | (−4,7,75), (4,7,75), hướng −Z |
| 1 | Vỏ Đá còn thiếu | (0,7,78), marker phi gameplay, slot bắt buộc null |
| 2 | 2 Hắc Ảnh | (−3,7,81), (3,7,81), hướng −Z |
| 2 | Hắc Ảnh Ném | (8,9,77.5), trên bệ gốc |
| 2 | Hộ vệ | (0,7,82), hướng −Z |

Trigger phủ ngang18m; cổng sau tại Z70 có kích thước18×6×0.3m, cổng ra Z86 có kích thước6×6×0.3m, layer Environment và BoxCollider đặc. Cổng có NavMeshObstacle carving và bị loại khỏi bake nguồn bằng NavMeshModifier. Không thêm lối đi tắt, bậc hoặc đường thay thế cơ chế P2.

Trước trận và sau reset, cả hai cổng mở như yêu cầu reset của đặc tả. Đi qua trigger phủ ngang phòng sẽ khóa lại hai cổng; đang chiến đấu hoặc `BlockedMissingEnemy` thì không mở. Reset khi chết là khởi tạo lượt mới, không công nhận chiến thắng.

Khi vào trận, cả hai cổng đóng. Chỉ tính địch bị hạ qua EnemyHealth.Died; tắt/hủy actor không có sự kiện chết không được tính là thắng. Khi đủ địch đợt1 chết, chờ2 giây thời gian mô phỏng rồi sinh đợt2; Pause dừng khoảng chờ. Chỉ mở cổng chiến thắng sau khi mọi slot bắt buộc ở cả hai đợt đã hoàn thành. Scene thật hiện dừng ở `BlockedMissingEnemy` sau hai Hắc Ảnh đợt1 vì Vỏ Đá chưa có, không sinh đợt2 hoặc mở cổng giả.

`c5_pz_chien_luy` chưa thuộc WorldIds. Bộ điều phối kiểm catalog trước khi ghi; không gọi TryAdd bằng ID lạ hoặc mượn puzzle C1/C2. Nhánh đủ địch trong fixture chỉ hoàn thành tại RAM (`ProgressRegistered=false`), chưa phải lưu/restore C5.

## Reset và phạm vi Editor

`Chapter05EditorEntry` có thêm yêu cầu restart P3 trong RAM Editor. Chết khi wave đang chạy/chờ/bị chặn sẽ nạp lại C5 theo asset path và đặt An ở `(0,7.2,68.8)` cạnh CP_C5_Bridge; quái được tạo lại từ template đầy máu, wave về đầu. Không thay checkpoint ID/shared Respawn, không đọc/ghi save cá nhân. Khởi động Play mới/P1 vẫn dùng Spawn_C5 `(0,0.2,2)`; yêu cầu restart được tiêu thụ/clear, không lưu vào file.

P2 vẫn chưa có Earth/Water nên chưa chứng nhận đi bộ toàn tuyến P1→P3. Probe dùng fixture vị trí ở lối vào P3 và input W thật qua trigger; không thêm đường nối giả trong scene.

## Kiểm thử

Unity **6000.4.8f1**, Windows Editor, Unity MCP; báo cáo tại `docs/reports/C5_P3_2026-11-11/`:

| Kiểm tra đã chạy | Kết quả cuối |
| --- | --- |
| Unity Test Runner EditMode | **4/4 ca đạt, 0 fail/skip** (`EditModeTests.json`): mặc định C1 vẫn lưu boss, Hộ vệ C5 không lưu/không ref boss, slot Vỏ Đá null và đầy đủ đợt2, cổng/trigger/NavMesh đúng P3 |
| Probe P3 Play Mode | **146 assertions đạt, 0 failures/runtime errors/warnings** (`PlayMode.json`); có assertion focus/input guard, không gọi là146 test cases |
| Hồi quy P1 | **92 assertions đạt, 0 failures/runtime errors/warnings** (`P1Regression.json`), cùng hai ảnh đèn mới; source probe P1 không sửa |
| Hồi quy controller C5 | **63 assertions đạt, 0 failures/runtime errors/warnings** (`ControllerRegression.json`): input/va chạm/camera/Pause, các fixture sàn, KillZone, Spawn P1 và Boot/Menu; source probe không sửa |
| AI/va chạm/chuyển đợt | W thật kích trigger/aggro; cả hai cổng chặn CharacterController; một địch còn sống giữ khóa; thiếu Vỏ Đá chặn; đủ slot fixture mới delay2s, Pause dừng delay; chỉ hết cả đợt2 mới mở; reenter không sinh lặp; AI melee đi vòng bệ đặc bằng NavMesh |
| Sát thương P3 | Hộ vệ quét20/nện25, mỗi cửa sổ một hit; RMB gây stun/làm yếu, LMB30 trên180HP. Thrower bệ bắn đạn7m/s, thực trúng12HP; Focus+hai nhảy/chém từ sàn giết50HP, không thêm bậc/đường tắt |
| Reset/ID | Chết thật do melee đợt1 và Hộ vệ đợt2→bridge, đầy máu, wave về đầu; Hộ vệ lần sau180HP. Nhánh false không ghi boss; fixture nhánh true vẫn ghi đúng boss RAM, và cờ C1 có sẵn không ẩn Hộ vệ P3 |
| `EditModeScene.json` | **850 object/1674 component ngoài P3 không đổi**, 0 missing scripts/cross-scene refs; bỏ qua instanceID transient khi so JSON. Ba template đều linked prefab/inactive; scene vẫn6 root |
| NavMesh |74 mẫu vùng sàn đạt,4 spawn melee có PathComplete về trước P3; đã thử agent thật đi vòng bệ. Không kiểm bao phủ mọi vị trí bằng chơi tay |
| `GeometryPreservation.json` |190 block collider native có sẵn giữ nguyên field; collider prefab/ref được bảo vệ qua snapshot/hash. Thay đổi trigger P3 nằm ở Transform; floor/wall/ceiling/bệ gốc không sửa |
| Scene/Console cuối | C5 Edit Mode sạch, validate0 issues/missing/broken prefabs; Console0 Error/0 Warning; không explicit clear Console |
| `FilePreservation.json` |3070 file baseline chỉ scene C5, Entry C5 và thay đổi StoneGuardian đã duyệt khác hash; 0 mất file/ngoài phạm vi. Giữ nguyên input/packages/WorldIds/Save Schema/scene-meta và P1 NavMesh |
| Save và tự sinh | Primary/bak/tmp vẫn không tồn tại như đầu lượt. Ba font TMP trả đúng bytes. ProBuilder tự thêm `experimental.enabled=false` khi khởi tạo Editor test; đã khôi phục chính xác hash baseline, không reset cấu hình về HEAD. Báo cáo/ảnh P1 gốc trả đúng bytes, bằng chứng hồi quy mới giữ riêng trong P3 |

File có sẵn sửa: scene `06_TrucLinhMach.unity`, `Scripts/Chapters/C5/Chapter05EditorEntry.cs`, **`Scripts/AI/StoneGuardian.cs` theo duyệt**, `docs/PROJECT_STATUS.md`, `CURRENT_ARCHITECTURE.md`, `REQUIREMENTS_MATRIX.md`. File mới: `Chapter05WaveArena.cs`/meta, P3 NavMesh asset/meta,3 prefab C5/meta và folder meta, `Chapter05P3WaveProbe.cs`/meta, thư mục `Tests/C5/Editor` (asmdef +4 ca Test Runner)/meta, worklog/báo cáo/backup. Không tạo commit.

Probe P3 tách hai loại bằng chứng: cấu hình scene thật xác minh Vỏ Đá thiếu chặn tiến trình; fixture chỉ trong RAM gán dữ liệu Hắc Ảnh vào slot thiếu để kiểm máy trạng thái hai đợt, Hộ vệ và nhánh mở cổng. Fixture này **không phải** cơ chế Vỏ Đá và không được lưu. Sát thương API được dùng để dựng trạng thái chết cho các ca chuyển đợt; sát thương AI, Focus/LMB, projectile và tử vong/reset được kiểm riêng bằng hành vi thật. Thiết bị giả lập đi qua InputReader, vẫn giữ focus guard.

Lượt đầu phát hiện Hắc Ảnh quay lưng với lối vào do rotation anchor; đã sửa hướng −Z riêng P3 và thêm ca aggro tự nhiên. Lượt2 đạt120 assertions; lượt3 bổ sung thực chiến quái bệ đạt146. Lượt cuối chạy lại146 sau đối chiếu trạng thái cổng Ready/reset với đặc tả. Các báo cáo cũ giữ riêng `PlayMode_FirstRun/SecondRun/ThirdRun.json`; bản cuối là `PlayMode.json`. Cấu hình asmdef thử ban đầu bị trùng ref TestRunner; đã sửa trước lượt EditMode cuối4/4. Không tính job0 tests trong lúc compile là test đã chạy.

Chưa có Windows build, benchmark, cân bằng trận chơi tay, save/Continue C5 hay toàn tuyến traversal. Vỏ Đá/ArmorShellReceiver C4, ID puzzle/checkpoint C5 và Lore/Quiz/nội dung P3 vẫn là phụ thuộc còn thiếu; không thay chúng bằng cơ chế hoặc nội dung chương khác.
