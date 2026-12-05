# C5 P1 — Cửa Linh Mạch, 11/11/2026

## Phạm vi đã thực hiện

Chỉ chỉnh scene `Assets/_Project/Scenes/06_TrucLinhMach.unity`, thêm NavMesh P1 và probe kiểm thử riêng C5. Giữ nguyên prefab/source C1–C4, API chung, WorldIds, save schema, An/model/rig, input asset, packages và Build Settings. Scene đầu lượt sạch; backup bytes ở `SourceAssets/SceneBackups/2026-11-11_C5_P1/`. Đây là P1 chiến đấu khảo sát trong Editor, chưa phải toàn bộ P1 theo đặc tả hoặc chương C5 hoàn chỉnh.

| Nhóm | Instance linked prefab | Vị trí thế giới |
| --- | --- | --- |
| A | `C5_P1_A_HacAnh_1`, `C5_P1_A_HacAnh_2` | (−1.5,0,15), (1.5,0,18) |
| B | `C5_P1_B_HacAnh_1`, `C5_P1_B_HacAnh_2` | (−1.5,0,29), (1.5,0,35) |
| Gờ đông | `C5_P1_HacAnhNem_Ledge` | (4,2,31.5) |

Bốn melee giữ `PF_HacAnh` (60 HP/15 damage); thrower giữ `PF_HacAnhNem` (50 HP/12 damage, đạn 7m/s). Lấy override trình bày/Focus của scene C2, gán lại ref trong instance C5; dùng Ghost/Animator/EnemyPresentation/ThrowerPresentation và EnemyStunIndicator có sẵn. Không sửa prefab gốc. Root quay về −Z, không thêm patrol giả. Bốn melee chỉ có NavMeshAgent làm motor; thrower đứng yên trên gờ.

Riêng bốn instance C5 đặt `NavMeshAgent.stoppingDistance=1.15` (nguồn0.2, attackRange1.7). Probe đã tái hiện khoảng dừng0.2 khiến agent tiếp tục áp sát trong cooldown, đẩy An dọc hành lang ra ngoài leash sau năm đòn; khoảng dừng mới giữ An ở vị trí giao chiến và nhận đủ bảy đòn đến chết. Không sửa EnemyBrain hoặc prefab nguồn để xử lý vấn đề này.

NavMeshSurface trên `World_Geometry/P1_CuaLinhMach` chỉ thu PhysicsColliders layer Environment trong volume tâm (1,1.5,20), kích thước (10,6,41), voxel0.1, agent type0. Data riêng `06_TrucLinhMach_P1_NavMesh.asset`. Không bake lại C1/C2 hoặc dựng đường vòng qua P2.

## Ánh sáng, AI và vùng tiếp cận

P1 không có đèn môi trường trực tiếp. Scene dùng Flat ambient intensity0.05, ambientColor RGB0.0025 và reflectionIntensity0.05; màu Flat phải giảm thực tế để tránh P1 sáng đều dù tắt đèn. Đây là thiết lập ambient chung scene C5; các point light và hình học P2–P6 giữ nguyên. Đèn Sen của An là nguồn chính; dùng F/RMB sẵn có.

AI hiện có xét khoảng cách/FOV/Environment LOS, **không xét độ sáng hoặc trạng thái bật đèn** để phát hiện An. Không tự thêm stealth. Tường đông che LOS vào gờ, cửa mở Z30–33 cho phép bắn/Focus. Mép gờ y2 có thể chặn tia Focus khi đứng quá sát: vị trí X2.0, Z31.5 nhìn lên là fixture kiểm tra, không thêm bậc/đường tắt hoặc thay hitbox. Spawn Z2 ở ngoài tầm phát hiện ban đầu.

## Phụ thuộc còn thiếu — giữ placeholder

- `A_HacAnhVoDa`: không có prefab/hệ ArmorShellReceiver C4. Giữ marker phi gameplay, không EnemyHealth/AI/collider, thêm nhãn dependency; không viết quái thay thế.
- `Lore_C5_P1`: có API LoreStele/LoreDefinition, nhưng Awake yêu cầu ID thuộc WorldIds.Lore. Chưa có `c5_lore_p1` và asset LR_C5_P1 với nội dung/nguồn đã duyệt. Không gán ID/nội dung C1/C2; giữ placeholder. Đặc tả nêu chủ đề kiến thức, chưa có asset nội dung P1 hợp lệ để tích hợp.
- `QuizPedestal_C5_P1`: thiếu ID quiz/pickup hợp lệ và asset QZ_C5_P1. Chưa trả lời quiz hoặc thưởng hai thuốc.
- `CP_C5_Start`: thiếu ID checkpoint/SaveService C5. Chưa là lửa trại lưu game. Cơ chế Editor có sẵn chỉ restart toàn scene ở Spawn_C5 khi chết, không đọc/ghi save cá nhân, không thay Continue.
- P2–P6, Earth/Water, wave, boss và hai ending chưa triển khai trong lượt này.

## Kiểm chứng và bằng chứng

Unity **6000.4.8f1**, Windows Editor, thông qua Unity MCP. Bằng chứng tại `docs/reports/C5_P1_2026-11-11/`:

| Kiểm tra đã chạy | Kết quả cuối |
| --- | --- |
| Combat probe `PlayMode.json` | **92 assertions đạt, 0 failures, 0 runtime errors, 0 warnings**; số assertions bao gồm kiểm focus/input guard |
| Controller regression `ControllerRegression.json` | **63 assertions đạt, 0 failures, 0 runtime errors, 0 warnings** |
| Nội dung combat | Đủ 4 melee/1 thrower; aggro bằng W; FOV/LOS tường và cửa gờ; đòn AI15HP; LMB20/20/20, chết/despawn một lần; RMB làm yếu/stun, LMB30; năng lượng và Pause; đạn7m/s/12HP, né bằng W; Focus + hai nhảy/chém giết thrower từ sàn |
| Chết/hồi sinh thật | 7 đòn AI, HP100→0 trong ~14.89 giây mô phỏng; restart C5 đầy máu tại Spawn, cả5 địch đầy máu và NavMesh hoạt động |
| Ánh sáng render | Ảnh MainCamera256×144 ở P1: trung bình luma vùng giữa bật0.02198/tắt0.00523 (~4.2 lần); là phép so ảnh cố định, không phải đo lux/hiệu năng |
| Di chuyển hồi quy | Input W/Shift/Space thật, collider tường/nhảy/camera/Pause, cửa P1→P2, fixture vùng đi bộ P3–P6, KillZone→restart C5, ReturnToMainMenu và Boot→Menu |
| `EditMode.json` | 5 instance còn linked prefab đúng nguồn; 0 missing scripts, 0 cross-scene refs; 417 object/1068 component bảo vệ không đổi (bỏ qua instanceID transient khi so JSON) |
| NavMesh | 117 mẫu sàn P1 đều có NavMesh; cả4 vị trí melee có đường PathComplete về đầu P1; dữ liệu chỉ bake P1 |
| `GeometryPreservation.json` | 471 block Transform cũ giữ nguyên mọi field trừ danh sách child ở9 anchor có thêm instance/nhãn; 190 collider native serialized cũ không đổi; các collider nằm trong prefab được kiểm qua snapshot/ref |
| Scene validate | 0 issues, 0 missing scripts, 0 broken prefabs; không auto-repair; cuối lượt C5 Edit Mode sạch |
| `FilePreservation.json` | Trong3066 file baseline, chỉ scene C5 và probe traversal C5 đổi; 0 file ngoài phạm vi thay đổi, 0 mất file. Ba font TMP đã khôi phục đúng bytes đầu lượt, giữ nguyên thay đổi Git có sẵn |
| Save/Console | Primary/bak/tmp không tồn tại đầu lượt và vẫn không tồn tại sau hai probe; Console cuối0 Error/0 Warning. Full compile có hiện CS0618 ở probe C1/C2 cũ, không sửa chúng; hai lượt Play cuối không có warning |

File mới: NavMesh asset/meta, `Assets/_Project/Tests/Chapter05P1CombatProbe.cs`/meta, worklog và báo cáo/ảnh/backup C5. File có sẵn thay đổi: scene C5, `Chapter05TraversalProbe.cs` (fixture tắt NPC, lọc device runtime và xuất báo cáo hồi quy riêng), `PROJECT_STATUS.md`, `CURRENT_ARCHITECTURE.md`, `REQUIREMENTS_MATRIX.md`. `Chapter05EditorEntry.cs` giữ nguyên.

Probe combat dùng Keyboard/Mouse giả lập qua chính InputReader/Input System và cửa sổ Game View có focus. Chỉ lọc thiết bị trong RAM khi test rồi khôi phục; không bỏ focus guard hoặc sửa input asset. Một số ca dùng reload/teleport/isolate một địch để kiểm đúng từng hợp đồng; không phải chơi tay toàn P1. Probe controller tắt NPC chỉ trong fixture, kiểm AI/chiến đấu ở probe riêng. Không có prefab test hoặc test component lưu trong scene.

Các lần thử đầu lưu riêng: phát hiện ánh sáng Flat quá cao, vị trí Focus sát mép gờ, nhiễu input/góc camera từ môi trường Editor và lỗi khoảng dừng NPC. `PlayMode_FirstRun`, `SecondRun`, `ThirdRun`, `FourthRun_Interrupted`, `FifthRun` giữ kết quả cũ; `PlayMode.json` là lượt cuối sau sửa khoảng dừng C5. Lượt4 được dừng để chỉnh fixture input. Kiểm prefab link chuyển về Edit Mode vì metadata prefab không được giữ như instance authoring khi Play; kiểm riêng5 link cuối đều đạt. Không xóa Console hoặc bỏ kiểm tra gameplay thất bại.

Chưa có Windows build, benchmark, cân bằng chiến đấu nhóm/chơi tay toàn P1, Continue với save hợp lệ hoặc checkpoint C5. Bia/quiz/phần thưởng/lửa trại/vỏ đá vẫn thiếu các phụ thuộc nêu trên; không gọi P1 hoàn thành toàn đặc tả.
