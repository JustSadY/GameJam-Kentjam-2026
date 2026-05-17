using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Quest : Paper
{
    [Header("UI Ayarlari")] [SerializeField]
    private GameObject questCanvas;

    protected override void Awake()
    {
        base.Awake(); 
        if (questCanvas != null)
            questCanvas.SetActive(false);
    }

    public override void Interact()
    {
        base.Interact();
        if (questCanvas != null) questCanvas.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public override void Drop()
    {
        base.Drop();
        if (questCanvas != null) questCanvas.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // ANTİ-SPAM KONTROL MERKEZİ
    private bool CanAsk()
    {
        if (NPCManager.Instance == null || TextDialogueSystem.Instance == null) return false;

        // DÜZELTME GÜVENCESİ: TextDialogueSystem artık biten konuşmaları null yaptığı için 
        // bu kontrol tam zamanında çalışacak ve spam yapılmasını engelleyecektir.
        if (TextDialogueSystem.Instance.IsDialogueActive) return false;

        return true;
    }

    private string[] defaultMissingVisa =
        { "Vize almam gerektigini bilmiyordum.", "Vize evde kalmis olabilir...", "Hemen halledebilirim aslinda." };
    private string[] defaultFakeVisa =
        { "O vize tamamen gercektir!", "Nereden anladiniz sahte oldugunu?", "Benim bir sucum yok, acentenin hatasi!" };
    private string[] defaultWrongName =
    {
        "Ismimi yeni degistirdim, sisteme dusmemis olabilir.", "Kuzenimin pasaportunu almisim yanlislikla...",
        "Nasil yani? O benim pasaportum."
    };
    private string[] defaultWrongCountry =
        { "Cift vatandasim, digerini vermisim.", "Sinirlari karistirmis olabilirim.", "O benim ulkem degil miymis?" };
    private string[] defaultExpiredPassport =
    {
        "Tarih isini hallettigini soylemisti o herif...", "Evraklarimi yeniledigini iddia eden o herif beni kandirmis!",
        "Surenin gectigini fark etmemisim..."
    };
    private string[] defaultVisaOk =
    {
        "Vizem pasaportumun icinde, lutfen tekrar kontrol edin.", "Gecerli bir vizem var, emin misiniz?",
        "Nasil goremezsiniz? Orada duruyor."
    };
    private string[] defaultFakeVisaOk =
    {
        "Vizem tamamen gercek ve yasal, konsolosluktan aldim.", "Resmi acenteden aldim, ne sahtesi?",
        "Gerekli tum muhurler üzerinde var, sahte degil."
    };
    private string[] defaultNameOk =
    {
        "Ismim dogru, isterseniz tekrar heceleyin.", "Pasaportumda ismim acikca yaziyor.",
        "Keni adimi bilmiyor myum? Her sey dogru."
    };
    private string[] defaultCountryOk =
    {
        "Ulkem dogru yaziyor, lutfen dikkatli bakin.", "Baska birinin belgesiyle mi karistirdiniz?",
        "Ben o ulkenin vatandasiyim, belgem gercek."
    };
    private string[] defaultExpiredPassportOk =
    {
        "Pasaportumun suresi hala gecerli, iyi bakin.", "Daha yillar var suresinin bitmesine, nasil gecmis?",
        "Tarihi kontrol ettiginizden emin misiniz? Gecerli duruyor."
    };

    public void AskAboutMissingVisa()
    {
        if (!CanAsk()) return; // Spam koruması

        NPCType npc = NPCManager.Instance.GetCurrentNpcType();
        GameData db = TextDialogueSystem.Instance.GetDatabase();
        List<TextDialogueSystem.DialogueLine> lines = new List<TextDialogueSystem.DialogueLine>();
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Ben, "Vizenizi goremiyorum."));
        string answer = npc.MysteryReason == MysteryType.MissingVisa
            ? GetRandomAnswer(db?.missingVisaAnswers, defaultMissingVisa)
            : GetRandomAnswer(null, defaultVisaOk);
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Sen, answer));
        TextDialogueSystem.Instance.StartNewDialoguePack(lines);
    }

    public void AskAboutFakeVisa()
    {
        if (!CanAsk()) return; // Spam koruması

        NPCType npc = NPCManager.Instance.GetCurrentNpcType();
        GameData db = TextDialogueSystem.Instance.GetDatabase();
        List<TextDialogueSystem.DialogueLine> lines = new List<TextDialogueSystem.DialogueLine>();
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Ben, "Vizenizde hata var."));
        string answer = npc.MysteryReason == MysteryType.FakeVisa
            ? GetRandomAnswer(db?.fakeVisaAnswers, defaultFakeVisa)
            : GetRandomAnswer(null, defaultFakeVisaOk);
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Sen, answer));
        TextDialogueSystem.Instance.StartNewDialoguePack(lines);
    }

    public void AskAboutName()
    {
        if (!CanAsk()) return; // Spam koruması

        NPCType npc = NPCManager.Instance.GetCurrentNpcType();
        GameData db = TextDialogueSystem.Instance.GetDatabase();
        List<TextDialogueSystem.DialogueLine> lines = new List<TextDialogueSystem.DialogueLine>();
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Ben,
            "Pasaporttaki isim ile Vizedeki isim uyusmuyor."));
        string answer = npc.MysteryReason == MysteryType.WrongName
            ? GetRandomAnswer(db?.wrongNameAnswers, defaultWrongName)
            : GetRandomAnswer(null, defaultNameOk);
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Sen, answer));
        TextDialogueSystem.Instance.StartNewDialoguePack(lines);
    }

    public void AskAboutCountry()
    {
        if (!CanAsk()) return; // Spam koruması

        NPCType npc = NPCManager.Instance.GetCurrentNpcType();
        GameData db = TextDialogueSystem.Instance.GetDatabase();
        List<TextDialogueSystem.DialogueLine> lines = new List<TextDialogueSystem.DialogueLine>();
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Ben, "Pasaporttaki ulke yanlis."));
        string answer = npc.MysteryReason == MysteryType.WrongCountry
            ? GetRandomAnswer(db?.wrongCountryAnswers, defaultWrongCountry)
            : GetRandomAnswer(null, defaultCountryOk);
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Sen, answer));
        TextDialogueSystem.Instance.StartNewDialoguePack(lines);
    }

    public void AskAboutExpiredPassport()
    {
        if (!CanAsk()) return; // Spam koruması

        NPCType npc = NPCManager.Instance.GetCurrentNpcType();
        GameData db = TextDialogueSystem.Instance.GetDatabase();
        List<TextDialogueSystem.DialogueLine> lines = new List<TextDialogueSystem.DialogueLine>();
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Ben,
            "Bu pasaportun son kullanimi gecmis."));
        string answer = npc.MysteryReason == MysteryType.ExpiredPassport
            ? GetRandomAnswer(null, defaultExpiredPassport)
            : GetRandomAnswer(null, defaultExpiredPassportOk);
        lines.Add(new TextDialogueSystem.DialogueLine(TextDialogueSystem.Speaker.Sen, answer));
        TextDialogueSystem.Instance.StartNewDialoguePack(lines);
    }

    private string GetRandomAnswer(List<string> dbAnswers, string[] defaultAnswers)
    {
        if (dbAnswers != null && dbAnswers.Count > 0)
        {
            return dbAnswers[Random.Range(0, dbAnswers.Count)];
        }
        return defaultAnswers[Random.Range(0, defaultAnswers.Length)];
    }
}