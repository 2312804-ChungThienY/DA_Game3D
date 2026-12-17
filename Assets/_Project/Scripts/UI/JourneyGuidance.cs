using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

public static class JourneyGuidance
{
    private const string Intro = "Những bước đầu của An";

    private static readonly (string Id, string Title, string Text)[] BossNotes =
    {
        (WorldIds.GuardianBoss, "Hộ Vệ Đá Kim Quy",
            "Quan sát nhịp quét và nện rồi bước ra khỏi vùng đòn. Tụ ánh Đèn Sen đến khi hộ vệ cúi đầu, đó là lúc có thể áp sát phản công."),
        ("c2_boss_chim_lac", "Chim Lạc",
            "Mượn cột gió để lên đủ cao. Tụ ánh Đèn Sen khi thấy rõ thần điểu để làm suy yếu Hắc Sương, rồi tiến tới khi nó hạ xuống."),
        (WorldIds.BossRetDa, "Rết Đá",
            "Nghe tiếng đất rung và quan sát cửa hang. Dùng Ấn Núi Lớn nâng ô chắn đúng cửa Rết Đá sắp lao qua, rồi áp sát khi đầu nó bị kẹt."),
        (WorldIds.BossThuongLuong, "Thuồng Luồng",
            "Dùng Ngọc Triều ở giữa vực để kéo nước xuống. Lùi khỏi làn đòn và tìm cơ hội phản công khi thủy quái mắc cạn."),
        (WorldIds.BossHacSuong, "Hắc Sương Vương",
            "Quan sát tín hiệu mỗi chiêu. Phúc Kim Quy giúp lộn né, Lông Chim Lạc đưa An lên cột gió, Ấn Núi dựng vật chắn và Ngọc Nước đổi thế nước trong đấu trường.")
    };

    public static void ShowNewGame(InputReader input)
    {
        var world = UnityEngine.Object.FindAnyObjectByType<WorldStateStore>();
        if (world == null || world.Has(StateSet.Flags, WorldIds.GuideNewGame)) return;
        FindPanel()?.TryShow(Intro, Controls(input), () => world.TryAdd(StateSet.Flags, WorldIds.GuideNewGame));
    }

    public static bool TryShowBoss(string bossId, WorldStateStore world, Action begin)
    {
        foreach (var note in BossNotes)
        {
            if (note.Id != bossId) continue;
            var panel = FindPanel();
            return panel != null && panel.TryShow(note.Title, note.Text, () =>
            {
                world.TryAdd(StateSet.Flags, WorldIds.BossGuideFlag(bossId));
                begin();
            });
        }
        return false;
    }

    public static void ShowCampfire(GameObject player)
    {
        var hp = player.GetComponent<PlayerVitals>();
        var stamina = player.GetComponent<PlayerStamina>();
        string resources = hp && stamina
            ? $"\nMáu {hp.CurrentHealth:0}/{hp.MaxHealth:0}  •  Thể lực {stamina.CurrentStamina:0}/{stamina.MaxStamina:0}" : string.Empty;
        if (FindPanel()?.TryShow("Lửa trại",
                "<b>ĐÃ LƯU TIẾN TRÌNH</b>\nĐiểm hồi sinh đã được cập nhật. Máu và thể lực đã hồi đầy." + resources,
                campfire: true) != true)
            AppRoot.Instance?.UI?.ShowToast("Đã lưu tiến trình");
    }

    public static void AppendNotes(StringBuilder text, WorldStateStore world, InputReader input)
    {
        if (world.Has(StateSet.Flags, WorldIds.GuideNewGame))
            text.Append($"\n\n<b>{Intro}</b>\n{Controls(input)}");
        foreach (var note in BossNotes)
            if (world.Has(StateSet.Flags, WorldIds.BossGuideFlag(note.Id)))
                text.Append($"\n\n<b>{note.Title}</b>\n{note.Text}");
    }

    private static StoryCardPanel FindPanel() => UnityEngine.Object.FindAnyObjectByType<StoryCardPanel>();

    private static string Controls(InputReader input)
    {
        if (input == null) return string.Empty;
        return $"<b>Di chuyển và tương tác</b>\n{Key(input.Move)} di chuyển • {Key(input.Look)} quan sát • {Key(input.Sprint)} chạy • " +
               $"{Key(input.Jump)} nhảy • {Key(input.Interact)} tương tác • {Key(input.Attack)} đánh dao.\n\n" +
               $"<b>Túi đồ</b>\nNhặt Lá cẩm và Linh chi. Mở túi bằng {Key(input.Inventory)} để chế Túi sơ cứu từ một cây mỗi loại. " +
               $"{Key(input.UsePotion)} dùng một túi và hồi 35 máu.\n\n" +
               $"<b>Đèn Sen và tri thức</b>\n{Key(input.ToggleLantern)} bật đèn • Giữ {Key(input.Focus)} để chiếu tập trung và gây choáng. " +
               $"Bật đèn, tới gần bia rồi nhấn {Key(input.Interact)} để đọc. Dùng dấu và manh mối trên đường để giải đố. " +
               $"Mở Nhật ký bằng {Key(input.Journal)} để đọc lại.\n\n" +
               $"<b>Lửa trại</b>\nNhấn {Key(input.Interact)} tại lửa để lưu, cập nhật điểm hồi sinh và hồi đầy máu, thể lực. " +
               "Mỗi lửa chỉ dùng một lần trong một mạng sống. Hồi sinh bắt đầu lượt dùng mới.";
    }

    private static string Key(InputAction action)
    {
        var names = new List<string>();
        for (int i = 0; i < action.bindings.Count; i++)
        {
            InputBinding binding = action.bindings[i];
            if (binding.isComposite || binding.effectivePath == null) continue;
            if (!binding.effectivePath.StartsWith("<Keyboard>") && !binding.effectivePath.StartsWith("<Mouse>")) continue;
            string label;
            switch (binding.effectivePath)
            {
                case "<Mouse>/delta": label = "chuột"; break;
                case "<Mouse>/leftButton": label = "chuột trái"; break;
                case "<Mouse>/rightButton": label = "chuột phải"; break;
                case "<Keyboard>/leftShift": label = "Shift trái"; break;
                case "<Keyboard>/leftCtrl": label = "Ctrl trái"; break;
                default: label = action.GetBindingDisplayString(i); break;
            }
            if (!names.Contains(label)) names.Add(label);
        }
        return string.Join("/", names);
    }
}
