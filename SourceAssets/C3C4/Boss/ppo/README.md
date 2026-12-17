# Huấn luyện PPO cho Rết Đá và Thuồng Luồng

Chỉ hai trùm cuối C3 và C4 dùng ML-Agents. Game chạy offline bằng ONNX, không cần Python.

## Phiên bản
Unity 6000.4.8f1, `com.unity.ml-agents` 4.0.3, `com.unity.ai.inference` 2.6.1 (nhúng ở `Packages/`, đã bỏ bản `Google.Protobuf_Packed.dll` trùng vì nó làm hỏng mọi bản build). Python 3.10.12, `mlagents` 1.1.0.

## Các bước
1. Unity: `Tools/Chapter 3-4/Boss/3. Build training scenes` dựng `92_Train_BossRetDa` và `93_Train_BossThuongLuong`, mỗi cảnh 10 sân.
2. Build headless bằng `C34BossTraining.BuildPlayer(thư_mục)`.
3. Huấn luyện:

```
mlagents-learn ret_da_ppo.yaml --env=<RetDa/Train.exe> --run-id=BossRetDa_v1 --num-envs=2 --no-graphics --time-scale 1 --base-port 5105
mlagents-learn thuong_luong_ppo.yaml --env=<ThuongLuong/Train.exe> --run-id=BossThuongLuong_v1 --num-envs=2 --no-graphics --time-scale 1 --base-port 5205
```

   Cảnh tự đặt 30 khung/giây mô phỏng nên để `--time-scale 1`.
4. Chép ONNX vào `Assets/_Project/Data/Policies/RetDaPolicy.onnx` và `ThuongLuongPolicy.onnx`. Giữ nguyên tên tệp để không mất tham chiếu.

## Lượt đang dùng (2026-12-16)
500.000 bước mỗi trùm, chạy song song khoảng 59 phút. `*_v1.configuration.yaml` là cấu hình mlagents ghi lại; đường cong thưởng ở `docs/qa/c34_boss/ppo_reward.csv`.

| Trùm | Thưởng 5 mốc đầu | Thưởng 10 mốc cuối |
|---|---|---|
| Rết Đá | −5,72 | −4,66 |
| Thuồng Luồng | −0,44 | +1,41 |

Thưởng Rết Đá âm vì mỗi lượt đều kết thúc bằng việc trùm bị hạ hoặc bị đánh khi kẹt; cả hai đường đã phẳng từ khoảng 100.000–200.000 bước.

Sau huấn luyện, lớp luật có thêm ba giới hạn: chiêu bị bỏ quá 4 đòn thì phải dùng, không lặn tiếp khi gần hết 10 giây canh, hồi vồ mồi 8 giây. Đổi quan sát, số hành động hoặc sát thương thì phải huấn luyện lại.
