# Huấn luyện Hộ Vệ Đá và Chim Lạc

Cần Python 3.10 với `mlagents` 1.1.0. Không đặt môi trường Python trong thư mục dự án Unity.

1. Trong Unity: `Tools/Chapter 1-2/Boss ML/1. Build training scenes`, rồi gọi `C12EliteTraining.BuildPlayer("<thư mục build>")` để có hai bản `Train.exe`.
2. Chạy từng trùm (hai lệnh dùng cổng khác nhau nên chạy song song được):

```
mlagents-learn StoneGuardianElite.yaml --env=<build>/StoneGuardianElite/Train.exe --run-id=StoneGuardianElite_v1 --num-envs=2 --no-graphics --time-scale 1 --base-port 5305 --torch-device cpu
mlagents-learn ChimLacElite.yaml --env=<build>/ChimLacElite/Train.exe --run-id=ChimLacElite_v1 --num-envs=2 --no-graphics --time-scale 1 --base-port 5405 --torch-device cpu
```

3. Theo dõi: `tensorboard --logdir results`. Ngoài các chỉ số chuẩn có nhóm `Elite/*`: tỷ lệ trùm thắng, tỷ lệ trúng, thời lượng trận, tỷ lệ dùng từng chiêu, tỷ lệ cắt rọi đèn bằng gió.
4. Chép tệp `.onnx` cuối vào `Assets/_Project/Data/Policies/` với đúng tên `StoneGuardianElite.onnx`, `ChimLacElite.onnx`, rồi chạy `Boss ML/3. Install boss arena in open scene` ở scene 02 và 03.
5. Đo PPO so với FSM: `C12EliteTraining.BuildScene(chim, số_trận, dùng_ML, tệp_báo_cáo, đường_dẫn_scene)`, mở scene đó rồi Play. Chỉ để scene đo tồn tại trong lúc đo.

Đổi số quan sát hoặc số hành động thì phải huấn luyện lại. Nếu không, trò chơi vẫn chạy nhưng trùm dùng FSM dự phòng.

Bản đang dùng trong game: `StoneGuardianElite_v1` và `ChimLacElite_v3`. Lý do bỏ v1, v2 của Chim Lạc và bảng kết quả: `docs/C1C2_BOSS_ML_WORKLOG.md`.
