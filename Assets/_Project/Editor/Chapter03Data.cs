using UnityEditor;
using UnityEngine;

// Dữ liệu thiết kế chương 3: bia, câu hỏi, thẻ truyện, chỉ số địch. Chạy lại thì ghi đè nội dung, giữ GUID.
public static class Chapter03Data
{
    const string Knowledge = "Assets/_Project/Data/Knowledge/";
    const string Cards = "Assets/_Project/Data/Chapters/C3/";
    const string Enemies = "Assets/_Project/Data/Enemies/";
    const string Checked = " | đối chiếu 15/12/2026";
    const string PhongChau = "https://vi.wikipedia.org/wiki/Phong_Ch%C3%A2u ; https://vi.wikipedia.org/wiki/H%C3%B9ng_V%C6%B0%C6%A1ng (dẫn Đại Việt sử ký toàn thư)";
    const string Cave = "https://oxalisadventure.com/cave/son-doong-cave/";
    const string Legend = "https://loigiaihay.com/son-tinh-thuy-tinh-truyen-co-tich-viet-nam-a185829.html";
    const string TanVien = "https://vi.wikipedia.org/wiki/S%C6%A1n_Tinh";

    public static LoreDefinition[] Lore;

    public static void Build()
    {
        C34ArtLibrary.Folder(Cards.TrimEnd('/'));
        Lore = new[]
        {
            L("p1", ContentTag.LichSu, "Nhà nước Văn Lang",
                "Sử cũ chép vua Hùng dựng nước Văn Lang, chia nước làm 15 bộ và đóng đô ở Phong Châu, vùng đất nay thuộc Phú Thọ. Vị trí chính xác của kinh đô hiện vẫn chưa được xác định.", PhongChau),
            L("p2", ContentTag.TuNhien, "Nước mở lòng núi đá vôi",
                "Nước mưa và nước sông hòa tan khí cacbonic nên có tính axit nhẹ. Dòng nước ấy hòa tan và bào mòn đá vôi suốt hàng triệu năm, tạo nên những hang động lớn như Sơn Đoòng.", Cave),
            L("p3", ContentTag.TruyenThuyet, "Vua Hùng kén rể",
                "Truyện kể rằng Hùng Vương thứ mười tám có người con gái tên là Mỵ Nương, sắc đẹp tuyệt trần. Vua muốn kén cho nàng một người chồng thật xứng đáng. Sơn Tinh và Thủy Tinh cùng đến cầu hôn.", Legend),
            L("p4", ContentTag.TruyenThuyet, "Sính lễ của hai vị thần",
                "Vua ra sính lễ gồm cơm nếp, bánh chưng, voi chín ngà, gà chín cựa, ngựa chín hồng mao. Ai đem đến trước thì được rước dâu. Sơn Tinh đến trước; Thủy Tinh đến sau, nổi giận đem quân đuổi theo.", Legend),
            L("p5", ContentTag.TruyenThuyet, "Thần núi Tản Viên",
                "Trong tín ngưỡng dân gian, Sơn Tinh còn gọi là Tản Viên Sơn Thánh, vị thần cai quản dãy núi Ba Vì, tức núi Tản Viên. Ông là một trong bốn vị Tứ bất tử của người Việt.", TanVien),
        };

        Q("p1", ContentTag.LichSu, "Theo sử cũ, vua Hùng chia nước Văn Lang thành bao nhiêu bộ?", 2,
            "Bia ở Cổng Thành Đá ghi: nước Văn Lang chia làm 15 bộ.", Lore[0], PhongChau, "5 bộ", "12 bộ", "15 bộ", "50 bộ");
        Q("p2", ContentTag.TuNhien, "Hang động đá vôi như Sơn Đoòng chủ yếu hình thành do đâu?", 0,
            "Nước có tính axit nhẹ hòa tan và bào mòn đá vôi suốt hàng triệu năm.", Lore[1], Cave,
            "Nước hòa tan đá vôi trong thời gian rất dài", "Núi lửa phun trào", "Con người đục đá", "Gió thổi cát mài đá");
        Q("p3", ContentTag.TruyenThuyet, "Trong truyện, Hùng Vương thứ mười tám kén rể cho người con gái nào?", 1,
            "Người con gái của Hùng Vương thứ mười tám tên là Mỵ Nương.", Lore[2], Legend, "Âu Cơ", "Mỵ Nương", "Mỵ Châu", "Tiên Dung");
        Q("p4", ContentTag.TruyenThuyet, "Ai mang sính lễ đến trước và được rước dâu?", 3,
            "Sơn Tinh đem đủ lễ vật đến trước nên được rước Mỵ Nương về núi.", Lore[3], Legend, "Thủy Tinh", "Lạc Long Quân", "An Dương Vương", "Sơn Tinh");
        Q("lt1", ContentTag.LichSu, "Các vua Hùng đóng đô nước Văn Lang ở đâu?", 0,
            "Sử cũ chép kinh đô Văn Lang là Phong Châu, vùng đất nay thuộc Phú Thọ.", Lore[0], PhongChau, "Phong Châu", "Cổ Loa", "Thăng Long", "Mê Linh");
        Q("lt2", ContentTag.TruyenThuyet, "Vua Hùng yêu cầu những lễ vật quý nào?", 0,
            "Sính lễ có voi chín ngà, gà chín cựa, ngựa chín hồng mao.", Lore[3], Legend,
            "Voi chín ngà, gà chín cựa, ngựa chín hồng mao", "Trâu chín sừng, gà chín cựa, ngựa chín đuôi",
            "Voi chín ngà, rồng chín móng, hạc chín lông", "Hổ chín vằn, gà chín cựa, ngựa chín hồng mao");
        Q("lt3", ContentTag.TruyenThuyet, "Sơn Tinh là vị thần của ngọn núi nào?", 2,
            "Sơn Tinh là thần núi Tản Viên, thuộc dãy Ba Vì.", Lore[4], TanVien, "Yên Tử", "Bà Đen", "Tản Viên (Ba Vì)", "Ngũ Hành Sơn");

        Card("SC_C3_AnNui", "Ấn Núi",
            "Sơn Tinh: “Ấn này từng dời núi chặn nước cho muôn dân. Đặt tay lên ô đất có dấu, đất sẽ nghe ngươi.”\n\n" +
            "• Nhìn vào ô đất có dấu núi và nhấn E: khối đất lên mức 1, mức 2 rồi hạ về 0.\n" +
            "• Mỗi mức cao 1 m, vừa một lần nhảy.\n" +
            "• Không nâng được ô mà An đang đứng.\n\n" +
            "Dùng khối đất làm bậc, làm cầu, làm tường chắn.");
        Card("SC_C3_RelicRestored", "Sơn Tinh hiện thân",
            "Ba mảnh Vành Núi khớp lại. Pho tượng đá mở mắt.\n\n" +
            "Sơn Tinh: “Ta là Sơn Tinh, chúa núi Tản Viên. Hắc Sương nhốt ta dưới thành đá này bằng chính cơn giận của ta.”\n" +
            "An: “Cơn giận?”\n" +
            "Sơn Tinh: “Ta và Thủy Tinh cùng cầu hôn Mỵ Nương. Ta đến trước, rước nàng về núi. Thủy Tinh nổi giận dâng nước đánh ta, năm nào cũng vậy. " +
            "Hắc Sương thì thầm vào mối thù ấy, đến khi núi và nước quên rằng cả hai cùng giữ một mạch đất.”\n" +
            "“Trước khi trao sức, ta muốn biết ngươi đã thật sự đọc đá.”\n\n" +
            "Hãy trò chuyện với Sơn Tinh tại pho tượng.");
        Card("SC_C3_Awaken", "Sơn Tinh thức tỉnh",
            "Sơn Tinh: “Ngươi nhớ, nên ngươi xứng. Ấn Núi theo ngươi đến cuối đường.”\n" +
            "“Đi sâu nữa là sông ngầm, đất của Thủy Tinh. Hắn nói gì cũng đừng vội tin. Nước giỏi len vào mọi khe nứt, kể cả khe nứt trong lòng người.”\n" +
            "An: “Nếu Thủy Tinh cũng bị nhốt như ngài thì sao?”\n" +
            "Sơn Tinh: “...Thì hãy nhìn bằng đèn của ngươi, đừng nhìn bằng lời ta.”\n\n" +
            "“Khi trống cổ cần vang lên, hãy nhớ: Vành của ta đứng thứ hai.”\n\n" +
            "Đây là lời kể hư cấu của game, không phải lời trích dẫn lịch sử.");

        var small = Asset<EnemyDefinition>(Enemies + "ED_HoVeDaNho.asset");
        small.enemyName = "Hộ Vệ Đá Nhỏ"; small.maxHealth = 80; small.damage = 20; small.walkSpeed = 1.8f; small.chaseSpeed = 2.2f;
        small.detectionRadius = 8; small.viewAngle = 120; small.attackRange = 2; small.attackTelegraph = 1; small.attackActive = .25f;
        small.attackCooldown = 2.2f; small.leashDistance = 12;
        EditorUtility.SetDirty(small);
        var boss = Asset<EnemyDefinition>(Enemies + "ED_RetDa.asset");
        boss.enemyName = "Rết Đá"; boss.maxHealth = 220; boss.damage = 25;
        EditorUtility.SetDirty(boss);
        AssetDatabase.SaveAssets();
    }

    static T Asset<T>(string path) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (a) return a;
        a = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(a, path);
        return a;
    }

    public static QuizDefinition Quiz(string id) => AssetDatabase.LoadAssetAtPath<QuizDefinition>($"{Knowledge}QZ_c3_qz_{id}.asset");
    public static StoryCard StoryCard(string name) => AssetDatabase.LoadAssetAtPath<StoryCard>(Cards + name + ".asset");
    public static EnemyDefinition Enemy(string name) => AssetDatabase.LoadAssetAtPath<EnemyDefinition>(Enemies + name + ".asset");

    static LoreDefinition L(string id, ContentTag tag, string title, string body, string source)
    {
        var a = Asset<LoreDefinition>($"{Knowledge}LR_c3_lore_{id}.asset");
        a.loreId = "c3_lore_" + id; a.tag = tag; a.title = title; a.body = body; a.sourceRef = source + Checked; a.verified = true;
        EditorUtility.SetDirty(a);
        return a;
    }

    static void Q(string id, ContentTag tag, string question, int correct, string why, LoreDefinition lore, string source, params string[] options)
    {
        var a = Asset<QuizDefinition>($"{Knowledge}QZ_c3_qz_{id}.asset");
        a.quizId = "c3_qz_" + id; a.tag = tag; a.question = question; a.options = options; a.correctIndex = correct;
        a.explanation = why; a.relatedLore = lore; a.sourceRef = source + Checked; a.verified = true;
        EditorUtility.SetDirty(a);
    }

    static void Card(string name, string title, string body)
    {
        var a = Asset<StoryCard>(Cards + name + ".asset");
        a.title = title; a.body = body;
        EditorUtility.SetDirty(a);
    }
}
