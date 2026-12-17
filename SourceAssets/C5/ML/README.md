# Huấn luyện PPO cho Hắc Sương Vương

Chỉ Hắc Sương Vương dùng ML ở Chương 5; ba quái còn lại là FSM. Môi trường Python giống `SourceAssets/C3C4/Boss/ppo/README.md`.

1. Unity: `Tools/Son Doong/C5/3. Build training scene` dựng `96_Train_HacSuongVuong` (10 sân), rồi gọi `Chapter05Training.BuildPlayer("<thư mục>")`.
2. `mlagents-learn hac_suong_vuong_ppo.yaml --env=<thư mục>/Train.exe --run-id=BossHacSuongVuong_v1 --num-envs=2 --no-graphics --time-scale 1 --base-port 5505 --torch-device cpu`
3. Chép ONNX vào `Assets/_Project/Data/Policies/HacSuongVuongPolicy.onnx` (giữ nguyên tên), rồi chạy `C5/2. Build scene 06`.

Lượt v1 (17/12/2026): 500.000 bước, 42 phút. Thưởng trung bình 1,74 ở mốc 10.000, lên khoảng 2,6 từ mốc 50.000 rồi đi ngang tới hết. Chưa đo PPO so với FSM.

Sân tập không có ảo ảnh, nên quan sát "đang có phân thân" luôn bằng 0 lúc huấn luyện. Đổi số quan sát hoặc số hành động thì phải huấn luyện lại; nếu không, trùm tự dùng FSM.
