# C5 — Tích hợp An và camera để khảo sát trong Editor, 11/11/2026

## Kết quả và phạm vi

`Assets/_Project/Scenes/06_TrucLinhMach.unity` chạy trực tiếp trong Editor với An, camera gameplay, HUD máu/thể lực/đèn và input sẵn có. Giữ GUID scene `cb0f2673ea0309d448bbcce55663667b` và sáu root. Không tạo PlayerController, không thay model/rig An, không sửa C1–C4, package, ID hoặc save schema. C5 vẫn chưa nằm trong Build Settings và chưa phải chương chơi hoàn chỉnh.

## Nguồn tái sử dụng

- An là **instance còn liên kết** với `Assets/_Project/Prefabs/Player/PF_An_Prototype.prefab`; lấy các override liên quan của An trong C2 và gán lại tham chiếu vào C5. Giữ PlayerMotor, PlayerActionState, PlayerCameraController, Animator, combat/lantern/scanner và một CharacterController. Không có StarterAssets ThirdPersonController hoặc PlayerInput điều khiển song song.
- MainCamera và PlayerFollowCamera dùng các prefab A01 đang có trong C1/C2, cùng cấu hình Cinemachine 3 của C2. Follow bám `An/PlayerCameraRoot`; camera distance 4m, shoulder X1, camera side 0.6, avoid obstacles bật, mask9, radius0.2. Giữ CaveCameraCollisionGuard và dùng lại CameraBodyOcclusion hiện có ở C1.
- Input vẫn là `Assets/_Project/Input/PlayerControls.inputactions`, GUID `5e6a5a87de4955a4496d4037b67e7727`, Gameplay/UI maps, do InputReader trên AppRoot quản lý. Không tạo input asset hoặc singleton mới.
- HUD cơ bản lấy từ `Template_Chapter`: giữ thanh máu/thể lực/đèn, prompt và dấu khóa; gỡ các panel túi/chế/quiz/nhật ký/thẻ truyện/boss khỏi bản sao C5 để không hiển thị nội dung C1/C2 sai chương. Không sửa template hoặc UI nguồn.
- `ChapterContext/C5SceneServices` chỉ có WorldStateStore và InventoryService với catalog vật phẩm hiện có. Không có SaveService hoặc cơ chế Earth/Water giả.

An và `Gameplay/P1/Spawn_C5` đều lưu tại **(0,0.2,2)**, rotation identity. Gameplay cameras nằm dưới `Cameras`; review camera giữ nguyên và disabled. Một AudioListener trên MainCamera; một EventSystem do AppRoot tạo khi Play. HUD C5 được lưu inactive trong Edit Mode, Entry bật khi Play để không sinh dữ liệu atlas font dùng chung trong lúc author scene.

## API còn thiếu và cách giới hạn phiên khảo sát

Đã báo trước khi sửa: C5 chưa có ID checkpoint trong WorldIds, chưa có SaveService nhận diện C5 và vẫn thiếu int-state/đất/nước. Không thêm ID hoặc sửa API chung để vượt rào cản này.

`Scripts/Chapters/C5/Chapter05EditorEntry.cs` là lớp ghép riêng C5, không điều khiển chuyển động. Chỉ trong Editor, nó dùng PlayerMotor.Teleport tại Spawn, đặt góc qua PlayerCameraController, bật HUD và đèn bằng API LanternController/flag đèn hiện hữu trong RAM. Không giả hoàn tất C1–C4 hoặc trao Earth/Water/movement_kit.

GameSession/AppRoot hiện có đưa scene tới Playing. Khi chết, Entry nạp lại **đường dẫn C5** bằng EditorSceneManager.LoadSceneInPlayMode; không gọi Respawn đọc save cá nhân. Scene/Entry cũ hủy đăng ký event khi unload. Không thay handler Boot, Main Menu hoặc Continue. Trong build, Entry disabled; không dùng phiên khảo sát Editor làm bằng chứng build C5 đã sẵn sàng.

## Kiểm chứng

Unity **6000.4.8f1**, Windows Editor. Scene C5 đã sạch trước khi chạy Play; không vào Prefab Stage, không SaveOpenScenes. Backup scene/meta trước lượt ở `SourceAssets/SceneBackups/2026-11-11_C5_An/`.

| Kiểm tra | Kết quả thực tế |
| --- | --- |
| Kiểm blockout trước tích hợp | 16 bounds chính P1–P6/KillZone đúng, 193 collider cũ |
| Bảo toàn hình học sau Play | **466 transform và 193 collider cũ** đối chiếu snapshot: 0 khác biệt; năm hành lang nối giữ nguyên |
| Prefab/ref | An vẫn linked prefab; 0 cross-scene references, 0 missing scripts; một motor/controller gameplay |
| Scene validate cuối | 0 issues, 0 missing scripts, 0 broken prefabs; không auto-repair |
| Probe Play Mode cuối | **63 assertions đạt, 0 failures, 0 runtime errors, 0 warnings**; bao gồm các assertion focus/input guard |
| Console cuối | 0 Error, 0 Warning |
| Git/file | SHA-256 toàn bộ file bảo vệ ở baseline: chỉ scene C5 thay đổi; script/prefab/scene cũ, font, Input/Resources, ProjectSettings và Packages giữ nguyên bytes |
| Save cá nhân | Primary/bak/tmp đều chưa tồn tại đầu lượt và vẫn chưa tồn tại sau kiểm tra |

Các hành vi đã chạy qua **Keyboard events của Input System → InputReader → PlayerMotor**, không bypass Application.isFocused: W, Shift+W, Space; chặn tường tây và tường đầu P1; nhảy cao khoảng 1.2m rồi chạm đất; Pause đứng yên/Resume đi tiếp; camera không xuyên tường P1 ở bốn góc; đi thật qua hành lang P1 tới sàn vào P2. Các điểm đặt thử ở P3/P4/vành P5/E1-P6 dùng Teleport làm fixture vị trí rồi đi thật; không chứng minh vượt P2 hoặc hoàn tất C5. Tường 2m P6 vẫn chặn người chơi.

Đã cho An rơi thật vào KillZone C5: Died → nạp lại C5 → đầy máu/tại spawn, AppRoot/InputReader không nhân đôi. Đã gọi ReturnToMainMenu và chạy **00_Boot → 01_MainMenu** bằng scene hiện hữu; menu Continue vẫn theo SaveService.HasValidSave. Vì không có save hợp lệ đầu lượt, **chưa kiểm tải một save C1/C2 hợp lệ bằng Continue**, và không hỗ trợ Continue vào C5.

Lượt probe đầu có một assertion kiểm tiếp đất quá sớm tại spawn cao 0.2m; sửa probe để chờ grounded tối đa 2s rồi chạy lại. Không đổi spawn/motor để làm bài kiểm đạt. Lượt cuối chạy sau thay đổi bật HUD khi Play và đạt toàn bộ.

TMP tự ghi glyph/atlas khi Play. Đã khôi phục đúng ba font theo SHA-256 đầu lượt, bao gồm trạng thái atlas 1×1 và các chỉnh sửa có sẵn của người dùng; không reset font về HEAD. HUD inactive trong Edit Mode tránh phát sinh lại khi mở C5. Các font backup khớp hash được giữ cùng backup lượt.

Bằng chứng: [Edit Mode và hình học](reports/C5_An_2026-11-11/EditMode.json), [bounds trước sửa](reports/C5_An_2026-11-11/GeometryBefore.json), [Play Mode cuối](reports/C5_An_2026-11-11/PlayMode.json), [lượt probe đầu](reports/C5_An_2026-11-11/PlayMode_FirstRun.json), [bảo toàn file](reports/C5_An_2026-11-11/Preservation.json), [Console cuối](reports/C5_An_2026-11-11/Console.json).

## Giới hạn còn lại

Chưa có lưu/checkpoint/Continue C5, chuyển chương từ C4, tiến trình C1–C4, inventory/journal/quest C5, Earth/Water, wave/boss/timer/ending, NavMesh hoặc Windows build. Năng lực lộn chưa được cấp trong phiên khảo sát này. P2 và các đoạn cần năng lực ở P6 chưa đi xuyên chương được; không thêm cầu/ramp/đường tắt để giả hoàn thành. Chưa đo FPS, thời lượng hoặc nghiệm thu người chơi mới.
