using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Túi 12 ô (I), chế túi sơ cứu qua giao dịch InventoryService; dùng thuốc bằng Q ngoài menu.
public class InventoryPanel : MonoBehaviour, IUiPauseOwner
{
    [SerializeField] private InventoryService inventory;
    [SerializeField] private WorldStateStore worldState;
    [SerializeField] private LanternController lantern;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button[] slotButtons = new Button[InventoryService.SlotCount];
    [SerializeField] private TMP_Text[] slotTexts = new TMP_Text[InventoryService.SlotCount];
    [SerializeField] private TMP_Text detailText;
    [SerializeField] private TMP_Text keyItemsText;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button craftPotionButton;
    [SerializeField] private TMP_Text recipeText;
    [SerializeField] private TMP_Text craftingStatusText;
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private Image selectedItemIcon;
    [SerializeField] private Sprite craftResultIcon;
    [SerializeField] private Color normalColor = new Color(0.15f, 0.15f, 0.18f, 0.95f);
    [SerializeField] private Color selectedColor = new Color(0.55f, 0.42f, 0.12f, 0.95f);

    private InputReader input;
    private int selected = -1;
    private bool showQuest;
    private int questPage;
    private Button bagTab, questTab, prevPage, nextPage;
    private TMP_Text pageLabel;
    private Image potionIcon;
    private readonly List<JourneyInventory.Entry> questItems = new List<JourneyInventory.Entry>();
    private float nextCraft,nextCraftRefresh,noticeUntil;
    private static readonly List<KeyValuePair<string,int>> PotionRecipe=new List<KeyValuePair<string,int>>{new KeyValuePair<string,int>(InventoryService.LaCam,1),new KeyValuePair<string,int>(InventoryService.LinhChi,1)};

    public bool IsOpen => panel != null && panel.activeSelf;

    private void Awake()
    {
        bool slotsOk = slotButtons != null && slotTexts != null &&
                       slotButtons.Length == InventoryService.SlotCount && slotTexts.Length == InventoryService.SlotCount;
        if (slotsOk)
            for (int i = 0; i < InventoryService.SlotCount; i++)
                slotsOk &= slotButtons[i] != null && slotTexts[i] != null;

        if (inventory == null || worldState == null || lantern == null || panel == null || !slotsOk ||
            detailText == null || keyItemsText == null || closeButton == null)
        {
            Debug.LogError($"{name}: InventoryPanel thiếu tham chiếu.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < InventoryService.SlotCount; i++)
        {
            int index = i;
            slotButtons[i].onClick.AddListener(() => Select(index));
        }
        closeButton.onClick.AddListener(Close);
        BuildReliefInventory();
        panel.SetActive(false);
    }

    private void Start()
    {
        input = AppRoot.Instance != null ? AppRoot.Instance.Input : null;
        potionIcon.sprite = inventory.GetDefinition(InventoryService.ThuocMau)?.icon ?? craftResultIcon;
    }

    private void OnEnable()
    {
        if (inventory != null) inventory.Changed += Refresh;
        if (worldState != null) worldState.Changed += Refresh;
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.Changed -= Refresh;
        if (worldState != null) worldState.Changed -= Refresh;
    }

    private void Update()
    {
        if(IsOpen&&craftPotionButton&&Time.unscaledTime>=nextCraftRefresh){RefreshCrafting();nextCraftRefresh=Time.unscaledTime+.12f;}
        if (input == null || !input.IsReady || !input.Inventory.WasPressedThisFrame()) return;

        if (IsOpen) Close();
        else if (input.GameplayEnabled) Open();
    }

    public void Open()
    {
        GameSession session = AppRoot.Instance != null ? AppRoot.Instance.Session : null;
        if (!enabled || IsOpen || session == null || !session.PushUiPause(this)) return;

        // Gameplay đã tắt; bật riêng phím I để đóng túi bằng chính phím mở.
        input.Inventory.Enable();
        panel.SetActive(true);
        SoundscapeRuntime.Play(SoundCue.PanelOpen);
        Refresh();
    }

    public void Close()
    {
        if (!IsOpen) return;
        SoundscapeRuntime.Play(SoundCue.PanelClose);
        panel.SetActive(false);
        if (AppRoot.Instance != null) AppRoot.Instance.Session.PopUiPause(this);
        if (input != null && !input.GameplayEnabled) input.Inventory.Disable();
    }

    public void CloseFromBack() => Close();

    public bool TryCraftPotion()
    {
        var session=AppRoot.Instance?AppRoot.Instance.Session:null;
        var vitals=lantern?lantern.GetComponent<PlayerVitals>():null;
        if(!IsOpen||session==null||session.State!=GameSession.SessionState.InMenu||!vitals||vitals.IsDead||Time.unscaledTime<nextCraft)return false;
        if(!inventory.TryCraft(PotionRecipe,InventoryService.ThuocMau,1,out _))
        {RefreshCrafting();return false;}
        nextCraft=Time.unscaledTime+.25f;
        noticeUntil=Time.unscaledTime+2.5f;
        if(craftingStatusText)craftingStatusText.text="Crafted 1 First Aid Kit.";
        SoundscapeRuntime.Play(SoundCue.Craft);RefreshCrafting();return true;
    }
    private void RefreshCrafting()
    {
        if(!craftPotionButton)return;
        bool ready=inventory.CanCraft(PotionRecipe,InventoryService.ThuocMau,1,out _);
        craftPotionButton.interactable=IsOpen&&ready&&Time.unscaledTime>=nextCraft;
        int perilla = inventory.Count(InventoryService.LaCam);
        int lingzhi = inventory.Count(InventoryService.LinhChi);
        if(recipeText)recipeText.text=$"<b>1 Purple Perilla</b> ({perilla}/1)\n+ <b>1 Lingzhi Mushroom</b> ({lingzhi}/1)\n\nPress Q to restore 35 HP.";
        if (craftingStatusText && Time.unscaledTime >= noticeUntil)
            craftingStatusText.text = ready ? "" :
                perilla < 1 ? "Missing Purple Perilla." :
                lingzhi < 1 ? "Missing Lingzhi Mushroom." : "No room for a First Aid Kit.";
    }

    private void Select(int index)
    {
        selected = index;
        Refresh();
    }

    private void BuildReliefInventory()
    {
        TMP_Text font = detailText;
        var card = DongSonUi.Card(panel.transform, 860, 620, 42);
        DongSonUi.Heading(card, font, "INVENTORY / CRAFTING", 252, 610);
        slotIcons = new Image[InventoryService.SlotCount];
        for (int i = 0; i < InventoryService.SlotCount; i++)
        {
            Button slot = slotButtons[i];
            DongSonUi.Place((RectTransform)slot.transform, card, -349 + (i % 4) * 91, 139 - (i / 4) * 99, 84, 84);
            DongSonUi.Paint(slot.image, "InventorySlot");
            slot.transition = Selectable.Transition.None;
            slotIcons[i] = DongSonUi.Image("Biểu tượng", slot.transform, "", 0, 9, 50, 50);
            slotIcons[i].enabled = false;
            slotIcons[i].preserveAspect = true;
            DongSonUi.Place(slotTexts[i].rectTransform, slot.transform, 0, -27, 82, 28);
            slotTexts[i].fontSize = 12;
            slotTexts[i].fontSizeMin = 9;
            slotTexts[i].fontSizeMax = 12;
            slotTexts[i].enableAutoSizing = true;
            slotTexts[i].overflowMode = TextOverflowModes.Ellipsis;
            slotTexts[i].alignment = TextAlignmentOptions.Center;
            slotTexts[i].color = DongSonUi.Ivory;
        }
        bagTab = DongSonUi.Button("Túi", card, font, "Items", -278, -167, 175, 42);
        questTab = DongSonUi.Button("Nhiệm vụ", card, font, "Quest Items", -95, -167, 175, 42);
        pageLabel = DongSonUi.Label("Trang", card, font, "", -186, -217, 214, 35, 19);
        prevPage = DongSonUi.Button("Trang trước", card, font, "‹", -347, -217, 56, 39);
        nextPage = DongSonUi.Button("Trang sau", card, font, "›", -30, -217, 56, 39);
        bagTab.onClick.AddListener(() => SetPage(false, 0));
        questTab.onClick.AddListener(() => SetPage(true, 0));
        prevPage.onClick.AddListener(() => SetPage(true, questPage - 1));
        nextPage.onClick.AddListener(() => SetPage(true, questPage + 1));
        DongSonUi.Image("Khung chế tạo", card, "Frame", 190, 86, 378, 242);
        DongSonUi.Label("Tiêu đề chế tạo", card, font, "CRAFT A FIRST AID KIT", 190, 172, 360, 34, 22);
        recipeText = DongSonUi.Label("Công thức", card, font, "", 164, 107, 286, 92, 18, TextAlignmentOptions.TopLeft);
        craftingStatusText = DongSonUi.Label("Trạng thái", card, font, "", 190, 30, 340, 47, 16);
        craftPotionButton = DongSonUi.Button("Chế Túi sơ cứu", card, font, "Craft First Aid Kit", 190, -12, 273, 46);
        craftPotionButton.onClick.AddListener(() => TryCraftPotion());
        potionIcon = DongSonUi.Image("Túi sơ cứu", card, "Lotus", 315, 106, 59, 59);
        potionIcon.preserveAspect = true;
        selectedItemIcon = DongSonUi.Image("Vật phẩm đang chọn", card, "Lotus", 43, -105, 56, 56);
        selectedItemIcon.preserveAspect = true;
        DongSonUi.Place(detailText.rectTransform, card, 216, -124, 283, 138);
        detailText.fontSize = 18;
        detailText.enableAutoSizing = false;
        detailText.alignment = TextAlignmentOptions.TopLeft;
        detailText.color = DongSonUi.Ivory;
        DongSonUi.Place((RectTransform)closeButton.transform, card, 0, -265, 200, 44);
        var closeLabel = closeButton.GetComponentInChildren<TMP_Text>(true);
        if (closeLabel != null) closeLabel.text = "Close";
        DongSonUi.Skin(closeButton);
        DongSonUi.HidePrevious(panel.transform, card);
    }

    private void SetPage(bool quest, int page)
    {
        showQuest = quest;
        questPage = Mathf.Max(0, page);
        selected = -1;
        Refresh();
    }

    private void Refresh()
    {
        if (!IsOpen) return;
        questItems.Clear();
        JourneyInventory.Fill(questItems, worldState, lantern.HasLantern);
        int pages = Mathf.Max(1, Mathf.CeilToInt(questItems.Count / (float)InventoryService.SlotCount));
        questPage = Mathf.Min(questPage, pages - 1);
        int occupied = 0;
        for (int i = 0; i < InventoryService.SlotCount; i++)
        {
            var entry = EntryAt(i);
            if (!entry.IsEmpty) occupied++;
            slotTexts[i].text = entry.IsEmpty ? "" : $"{entry.Name} · {entry.Count}";
            slotIcons[i].sprite = entry.Icon;
            slotIcons[i].enabled = slotIcons[i].sprite != null;
            slotButtons[i].image.color = i == selected && !entry.IsEmpty ? new Color(1f, .86f, .63f) : Color.white;
        }
        var current = EntryAt(selected);
        selectedItemIcon.sprite = current.Icon;
        selectedItemIcon.enabled = !current.IsEmpty && current.Icon != null;
        detailText.text = current.IsEmpty ? "" :
            $"<b>{current.Name}</b> ×{current.Count}\n{current.Description}";
        pageLabel.text = showQuest ? $"Page {questPage + 1}/{pages}" : $"{InventoryService.SlotCount - occupied}/12 empty slots";
        prevPage.gameObject.SetActive(showQuest && pages > 1);
        nextPage.gameObject.SetActive(showQuest && pages > 1);
        prevPage.interactable = questPage > 0;
        nextPage.interactable = questPage + 1 < pages;
        bagTab.interactable = showQuest;
        questTab.interactable = !showQuest;
        RefreshCrafting();
    }

    private JourneyInventory.Entry EntryAt(int index)
    {
        if (index < 0) return default;
        if (showQuest)
        {
            int slot = questPage * InventoryService.SlotCount + index;
            return slot < questItems.Count ? questItems[slot] : default;
        }
        var item = inventory.GetSlot(index);
        ItemDefinition definition = item.IsEmpty ? null : inventory.GetDefinition(item.itemId);
        if (definition == null) return default;
        switch (item.itemId)
        {
            case InventoryService.LaCam:
                return new JourneyInventory.Entry("Purple Perilla", "Combine with a Lingzhi Mushroom to craft a First Aid Kit.", item.quantity, definition.icon);
            case InventoryService.LinhChi:
                return new JourneyInventory.Entry("Lingzhi Mushroom", "Combine with Purple Perilla to craft a First Aid Kit.", item.quantity, definition.icon);
            case InventoryService.ThuocMau:
                return new JourneyInventory.Entry("First Aid Kit", "Press Q to use one kit and restore 35 HP.", item.quantity, definition.icon);
            default:
                return new JourneyInventory.Entry(definition.displayName, definition.description, item.quantity, definition.icon);
        }
    }
}
