using UnityEditor;
using UnityEngine;

// Dữ liệu thiết kế chương 4: bia, câu hỏi, thẻ truyện, chỉ số địch. Chạy lại thì ghi đè nội dung, giữ GUID.
public static class Chapter04Data
{
    const string Knowledge = "Assets/_Project/Data/Knowledge/";
    const string Cards = "Assets/_Project/Data/Chapters/C4/";
    const string Enemies = "Assets/_Project/Data/Enemies/";
    const string Checked = " | đối chiếu 15/12/2026";
    const string Cave = "https://oxalisadventure.com/cave/son-doong-cave/";
    const string Speleothem = "https://en.wikipedia.org/wiki/Speleothem ; https://js.vnu.edu.vn/EES/article/view/4971/4150";
    const string Legend = "https://loigiaihay.com/son-tinh-thuy-tinh-truyen-co-tich-viet-nam-a185829.html";
    const string VanLang = "https://loigiaihay.com/ly-thuyet-doi-song-nguoi-viet-thoi-van-lang-au-lac-lich-su-6-chan-troi-sang-tao-a89930.html";
    const string Drum = "https://baotanglichsu.vn/VI/Articles/1001/19707/bao-vat-quoc-gia-viet-nam-trong-djong-ngoc-lu.html";

    public static LoreDefinition[] Lore;

    public static void Build()
    {
        C34ArtLibrary.Folder(Cards.TrimEnd('/'));
        Lore = new[]
        {
            L("p1", ContentTag.TuNhien, "Sông ngầm trong Sơn Đoòng",
                "Sơn Đoòng nằm trong núi đá vôi và có một con sông ngầm chảy bên trong. Chính dòng nước đã bào mòn đá, mở ra lòng hang dài gần 9 km.", Cave),
            L("p2", ContentTag.TuNhien, "Nước nhỏ giọt dựng thạch nhũ",
                "Nước thấm qua núi đá vôi mang theo chất đá hòa tan. Từng giọt rơi xuống để lại một chút đá vôi. Qua thời gian rất dài, chúng thành nhũ đá rủ từ trần và măng đá mọc từ nền hang.", Speleothem),
            L("p3", ContentTag.TruyenThuyet, "Mùa nước dâng",
                "Truyện kể rằng sau khi không cưới được Mỵ Nương, năm nào Thủy Tinh cũng dâng nước đánh Sơn Tinh. Người xưa dùng câu chuyện ấy để giải thích vì sao lũ lụt xảy ra hằng năm.", Legend),
            L("p4", ContentTag.LichSu, "Người Văn Lang và cây lúa nước",
                "Cư dân Văn Lang, Âu Lạc chủ yếu sống bằng nghề nông trồng lúa nước. Họ dùng lưỡi cày, lưỡi hái, rìu, cuốc bằng đồng làm công cụ sản xuất.", VanLang),
            L("p5", ContentTag.LichSu, "Thuyền trên mặt trống đồng",
                "Tang trống đồng Ngọc Lũ chạm hình thuyền chở người. Những hình khắc ấy cho thấy sông nước gắn bó với đời sống của cư dân Đông Sơn.", Drum),
        };

        Q("p1", ContentTag.TuNhien, "Điều gì đã mở ra lòng hang Sơn Đoòng?", 1,
            "Bia ở Bến Ngầm ghi: sông ngầm chảy trong núi đá vôi đã bào mòn đá, mở ra lòng hang.", Lore[0], Cave,
            "Động đất trong một đêm", "Sông ngầm bào mòn đá vôi", "Người xưa đào hang", "Sóng biển đánh vào vách núi");
        Q("p2", ContentTag.TuNhien, "Khối đá mọc từ nền hang lên, do nước nhỏ giọt bồi dần, gọi là gì?", 2,
            "Nhũ đá rủ từ trần xuống, còn măng đá mọc từ nền hang lên.", Lore[1], Speleothem, "San hô", "Cột buồm", "Măng đá", "Đá cuội");
        Q("p3", ContentTag.TruyenThuyet, "Trong truyện, vì sao Thủy Tinh dâng nước đánh Sơn Tinh?", 0,
            "Thủy Tinh đến sau, không cưới được Mỵ Nương nên nổi giận dâng nước.", Lore[2], Legend,
            "Vì không cưới được Mỵ Nương", "Vì bị mất trống đồng", "Vì vua Hùng đòi thuế", "Vì muốn xây thành");
        Q("p4", ContentTag.LichSu, "Lưỡi cày, lưỡi hái của cư dân Văn Lang, Âu Lạc thường làm bằng gì?", 3,
            "Bia ghi: họ dùng lưỡi cày, lưỡi hái, rìu, cuốc bằng đồng.", Lore[3], VanLang, "Nhựa", "Nhôm", "Vàng", "Đồng");
        Q("lt1", ContentTag.TuNhien, "Thạch nhũ trong hang động đá vôi hình thành như thế nào?", 0,
            "Nước nhỏ giọt để lại chất đá vôi, bồi dần qua thời gian rất dài.", Lore[1], Speleothem,
            "Nước nhỏ giọt để lại đá vôi qua thời gian rất dài", "Dung nham nguội lại", "Băng tan chảy", "Gió bào mòn");
        Q("lt2", ContentTag.TruyenThuyet, "Truyện Sơn Tinh – Thủy Tinh được người xưa dùng để giải thích hiện tượng nào?", 2,
            "Thủy Tinh năm nào cũng dâng nước: đó là cách người xưa giải thích lũ lụt hằng năm.", Lore[2], Legend,
            "Động đất", "Nhật thực", "Lũ lụt hằng năm", "Hạn hán");
        Q("lt3", ContentTag.LichSu, "Cư dân Văn Lang sống chủ yếu bằng nghề gì?", 1,
            "Cư dân Văn Lang sống chủ yếu bằng nghề trồng lúa nước.", Lore[3], VanLang,
            "Chăn nuôi du mục", "Trồng lúa nước", "Khai mỏ", "Buôn bán đường biển");

        Card("SC_C4_NgocNuoc", "Ngọc Nước",
            "Thủy Tinh: “Ngươi cầm ngọc của ta, vậy thì nghe ta. Nước rút thì lộ đường, nước dâng thì nâng bước. Núi chỉ biết đứng yên, còn nước biết chảy.”\n\n" +
            "• Đứng cạnh đền nước và nhấn E: mực nước đổi Thấp → Giữa → Cao rồi trở lại Thấp.\n" +
            "• Bè nổi theo mặt nước. Phải rời bè rồi mới đổi được mực nước.\n" +
            "• An không biết bơi: rơi xuống nước sâu thì mất 10 máu và về chỗ khô gần nhất.");
        Card("SC_C4_RelicRestored", "Thủy Tinh hiện thân",
            "Ba mảnh Vành Sóng khớp lại. Mặt nước dưới chân tượng lặng đi.\n\n" +
            "Thủy Tinh: “Ta là Thủy Tinh, chúa vùng nước. Người đời kể ta là kẻ dâng lũ vì thua một đám cưới.”\n" +
            "“Ta đến muộn một buổi sáng mà mang tiếng hung dữ cả nghìn năm. Ta đã giận thật. Hắc Sương nuôi cơn giận ấy lớn lên, rồi dùng nó xích ta dưới vực.”\n" +
            "An: “Sơn Tinh cũng bị nhốt bằng cơn giận của chính ngài ấy.”\n" +
            "Thủy Tinh: “...Vậy là cả hai ta cùng bị lừa.”\n" +
            "“Kể ta nghe điều ngươi đã học dưới sông ngầm. Ta muốn biết người đời còn nhớ về nước ra sao.”\n\n" +
            "Hãy trò chuyện với Thủy Tinh tại pho tượng.");
        Card("SC_C4_Awaken", "Núi và nước hòa giải",
            "Sơn Tinh: “Thủy Tinh.”\n" +
            "Thủy Tinh: “Sơn Tinh. Ngươi vẫn còn dựng núi chặn ta?”\n" +
            "Sơn Tinh: “Ta dựng núi vì sợ nước cuốn mất dân ta. Chưa bao giờ ta muốn ngươi chìm dưới đáy vực.”\n" +
            "Thủy Tinh: “Còn ta dâng nước vì tưởng núi khinh ta. Nước có lúc giận, nhưng cũng chính nước làm lúa chín.”\n" +
            "Sơn Tinh: “Núi giữ đất, nước nuôi đất. Hắc Sương chia đôi chúng ta để mạch đất gãy làm hai.”\n" +
            "Thủy Tinh: “Thế thì lần này, núi và nước cùng đi với người cầm đèn.”\n" +
            "Cả hai: “Xuống Trục Linh Mạch đi. Khi ngươi cần, núi sẽ dựng chỗ đứng, nước sẽ mở lối.”\n\n" +
            "Thủy Tinh: “Khi trống cổ cần vang lên, hãy nhớ: Vành của ta đứng thứ ba.”\n\n" +
            "Đây là lời kể hư cấu của game, không phải lời trích dẫn lịch sử.");

        var wet = Asset<EnemyDefinition>(Enemies + "ED_HacAnhNuoc.asset");
        wet.enemyName = "Hắc Ảnh Nước"; wet.maxHealth = 70; wet.damage = 15; wet.walkSpeed = 2; wet.chaseSpeed = 3;
        wet.detectionRadius = 12; wet.viewAngle = 360; wet.leashDistance = 14;
        EditorUtility.SetDirty(wet);
        var shell = Asset<EnemyDefinition>(Enemies + "ED_HacAnhVoDa.asset");
        shell.enemyName = "Hắc Ảnh Vỏ Đá"; shell.maxHealth = 60; shell.damage = 18; shell.walkSpeed = 2; shell.chaseSpeed = 2.5f;
        shell.detectionRadius = 10; shell.viewAngle = 120; shell.leashDistance = 16;
        EditorUtility.SetDirty(shell);
        var boss = Asset<EnemyDefinition>(Enemies + "ED_ThuongLuong.asset");
        boss.enemyName = "Thuồng Luồng"; boss.maxHealth = 240; boss.damage = 22;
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

    public static QuizDefinition Quiz(string id) => AssetDatabase.LoadAssetAtPath<QuizDefinition>($"{Knowledge}QZ_c4_qz_{id}.asset");
    public static StoryCard StoryCard(string name) => AssetDatabase.LoadAssetAtPath<StoryCard>(Cards + name + ".asset");
    public static EnemyDefinition Enemy(string name) => AssetDatabase.LoadAssetAtPath<EnemyDefinition>(Enemies + name + ".asset");

    static LoreDefinition L(string id, ContentTag tag, string title, string body, string source)
    {
        var a = Asset<LoreDefinition>($"{Knowledge}LR_c4_lore_{id}.asset");
        a.loreId = "c4_lore_" + id; a.tag = tag; a.title = title; a.body = body; a.sourceRef = source + Checked; a.verified = true;
        EditorUtility.SetDirty(a);
        return a;
    }

    static void Q(string id, ContentTag tag, string question, int correct, string why, LoreDefinition lore, string source, params string[] options)
    {
        var a = Asset<QuizDefinition>($"{Knowledge}QZ_c4_qz_{id}.asset");
        a.quizId = "c4_qz_" + id; a.tag = tag; a.question = question; a.options = options; a.correctIndex = correct;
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
