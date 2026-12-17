#if UNITY_EDITOR
using System.Collections;

// FILE TẠM: PlaytestBot.cs đã gọi Showcase/EndShowcase (chế độ tự chơi c3show/c4show) nhưng phần cài đặt chưa được viết,
// khiến cả dự án không biên dịch. Thay toàn bộ file này bằng bản thật khi hoàn thiện chế độ tự chơi.
public partial class PlaytestBot
{
    private IEnumerator Showcase(int chapter)
    {
        Fail($"Chế độ tự chơi chương {chapter} chưa được cài đặt");
        yield break;
    }

    private void EndShowcase() { }
}

#endif
