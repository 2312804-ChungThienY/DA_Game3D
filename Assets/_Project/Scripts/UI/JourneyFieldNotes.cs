using System.Collections.Generic;
using System.Text;

public static class JourneyFieldNotes
{
    public readonly struct Note
    {
        public readonly string Stele, Title, Body;
        public string Id => "guide_" + Stele;
        public Note(string stele, string title, string body) { Stele = stele; Title = title; Body = body; }
    }

    public static IReadOnlyList<Note> All { get; } = new[]
    {
        new Note("BiaGoiY_C3_P1_AnNui", "Cổng Thành Đá",
            "Nhận Ấn Núi, nhắm vào ô đất trước mặt rồi bấm E. Mỗi lần nâng đổi mức. Bước ra khỏi ô trước khi nâng và ghép các bậc thấp lên cao."),
        new Note("BiaGoiY_C3_P2_CauDat", "Mỏ Cột Núi",
            "Đứng ở mép chắc, nâng lần lượt các ô đất trước mặt làm bậc sang bờ bên kia. Nhìn mép đáp rồi nhảy. Về bệ Vấn Đáp để nhận mảnh sau khi vượt qua."),
        new Note("BiaGoiY_C3_P3_DangNui", "Sân Dáng Núi",
            "Quan sát hình dáng núi được khắc cạnh bệ. Nâng hoặc hạ từng ô bằng E để đường đỉnh của bốn khối khớp hình."),
        new Note("BiaGoiY_C3_P4_DaLan", "Hành Lang Đá Lăn",
            "Dừng trong khe giữa các ô. Khi nghe báo trước, nhìn về hướng đá tới và nâng ô phía trước lên mức hai. Hạ tường khi đá đã vỡ để đi tiếp. Có thể tránh trong hốc bên."),
        new Note("BiaGoiY_C3_P5_RetDa", "Điện Sơn Tinh",
            "Mang đủ ba mảnh Vành Núi và Ấn Núi Lớn tới cổng. Trong điện, nghe rung đất và nhìn cửa hang sắp mở để chọn vị trí dựng chắn."),
        new Note("BiaGoiY_C3_P5_VanhNui", "Vành Núi",
            "Sau khi hạ Rết Đá, đưa ba mảnh về bệ phục dựng. Đọc các bia đã gặp để trả lời Linh Thần."),
        new Note("BiaGoiY_C4_P1_MucNuoc", "Bến Ngầm",
            "Nhận Ngọc Nước. Tương tác trụ để thay đổi mực nước. Bè nổi lên xuống cùng nước, hãy đứng trên mép chắc và bước sang khi bè ngang tầm."),
        new Note("BiaGoiY_C4_P2_CuaVan", "Hồ Cửa Van",
            "Quan sát hai cần gạt và đường đến chúng. Đổi mực nước để bè đưa An lên điểm cao, xuống thấp để tới cần còn lại. Gạt đủ hai cần để mở cửa."),
        new Note("BiaGoiY_C4_P3_DenNgap", "Đền Ngập",
            "Rút nước tại trụ, xuống lấy chìa và dùng ở ổ khóa. Canh đồng hồ triều ngầm, lên bậc hoặc vùng khô trước khi nước tràn lại. Ấn Núi có thể nâng bậc thoát."),
        new Note("BiaGoiY_C4_P4_VoDa", "Thác Ngược",
            "Tụ ánh Đèn Sen vào quái bọc đá để phá lớp bảo vệ. Tiến đến Bệ Vấn Đáp và nhận Ngọc Triều trước khi vào vực."),
        new Note("BiaGoiY_C4_P5_ThuongLuong", "Vực Thuồng Luồng",
            "Đến bệ giữa vực để dùng Ngọc Triều. Khi nước rút, quan sát thủy quái mắc cạn và phản công sau khi né khỏi vùng quẫy."),
        new Note("BiaGoiY_C4_P5_VanhSong", "Vành Sóng",
            "Gom đủ ba mảnh Vành Sóng và phục dựng cổ vật sau trận. Xem lại bia đá trong Nhật ký trước khi đáp lời Thủy Tinh."),
        new Note("BiaGoiY_C5_P1", "Bốn phúc lành",
            "Đèn Sen làm lộ dấu trong Hắc Sương. Phúc Kim Quy giúp lộn né, Lông Chim Lạc mở lối trên cột gió, Ấn Núi dựng bậc và Ngọc Nước đổi dòng chảy."),
        new Note("BiaGoiY_C5_P2", "Qua vực Trục Linh Mạch",
            "Nhìn từng bậc đá trước khi nhảy. Nâng khối đất bằng Ấn Núi, rồi mượn cột gió ở lối kế tiếp để tới bờ cao."),
        new Note("BiaGoiY_C5_P3", "Thanh tẩy linh mạch",
            "Dùng Ngọc Nước ở bệ bên bờ suối để cuốn màn Hắc Sương chắn lối. Tìm luồng nước xanh trước đường vào đấu trường."),
        new Note("BiaGoiY_C5_P4", "Trước Trục Linh Mạch",
            "Nhớ vị trí các ô đất, cột gió và bệ nước quanh sân. Khi Hắc Sương Vương đổi thế, thử năng lực tương ứng với dấu hiệu trong đấu trường."),
        new Note("BiaGoiY_C5_P5", "Ngã rẽ của bốn Linh Thần",
            "Sau trận, hai lối dẫn đến hai lựa chọn cho linh mạch. Đi tới điểm tương tác để đọc điều lựa chọn của An có thể thay đổi.")
    };

    public static bool TryFind(string stele, out Note match)
    {
        foreach (Note note in All)
            if (note.Stele == stele) { match = note; return true; }
        match = default;
        return false;
    }

    public static void AppendRead(StringBuilder text, WorldStateStore world)
    {
        foreach (Note note in All)
            if (world.Has(StateSet.Flags, note.Id))
                text.Append($"\n\n<b>{note.Title}</b>\n{note.Body}");
    }
}
