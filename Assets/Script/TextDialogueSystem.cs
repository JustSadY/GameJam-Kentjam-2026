using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class DialoguePack
{
    public List<TextDialogueSystem.DialogueLine> lines;
}

public class TextDialogueSystem : MonoBehaviour
{
    public static TextDialogueSystem Instance { private set; get; }
    
    public enum Speaker
    {
        Sen = 0,
        Ben = 1
    }
    
    [System.Serializable]
    public struct DialogueLine
    {
        public Speaker speaker;
        public string text;
        public DialogueLine(Speaker speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }
    
    public static event Action OnDialogueStart;
    public static event Action OnDialogueEnd;
    public static event Action<DialogueLine> OnAnyLineComplete;
    public static event Action OnBenLineComplete;
    public static event Action OnSenLineComplete;
    
    private List<DialogueLine> unwrittenDialogue = new List<DialogueLine>();
    private List<DialogueLine> writtenDialogue = new List<DialogueLine>();
    
    [Header("Yazı Ayarları")] 
    public float typingSpeed = 0.05f;
    public float displayDuration = 2.0f;
    
    [Header("JSON Verisi")] 
    public TextAsset detailsJsonAsset;
    private GameData gameDatabase;
    private DialogueLine currentLine;
    private Coroutine dialogueCoroutine;
    private bool isPaused = false;
    
    [SerializeField] private TMP_Text textComponent;

    // KESİN ÇÖZÜM: Okunmamış satır varsa veya yazı coroutine'i hala çalışıyorsa diyalog aktiftir.
    public bool IsDialogueActive => unwrittenDialogue.Count > 0 || dialogueCoroutine != null;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        LoadDatabaseFromJSON();
    }
    
    private void LoadDatabaseFromJSON()
    {
        if (detailsJsonAsset != null)
        {
            gameDatabase = JsonUtility.FromJson<GameData>(detailsJsonAsset.text);
        }
        else
        {
            Debug.LogWarning("Details JSON asset is not assigned!");
        }
    }
    
    public GameData GetDatabase()
    {
        return gameDatabase;
    }
    
    public void StartDialogueForNpc(NPCType npc)
    {
        if (gameDatabase == null)
        {
            Debug.LogWarning("Dialogue database is empty or not loaded!");
            return;
        }
        List<DialoguePack> targetPacks = gameDatabase.normalPacks;
        if (targetPacks != null && targetPacks.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, targetPacks.Count);
            StartNewDialoguePack(targetPacks[randomIndex].lines);
        }
        else
        {
            Debug.LogWarning("Normal Packs bulunamadı veya içi boş!");
        }
    }
    
    public void AccuseNpc(int mysteryIndex)
    {
        if (gameDatabase == null || NPCManager.Instance == null)
        {
            Debug.LogWarning("Database veya NPCManager bulunamadi!");
            return;
        }
        NPCType currentNpc = NPCManager.Instance.GetCurrentNpcType();
        MysteryType accusedReason = (MysteryType)mysteryIndex;
        if (currentNpc.IsMyster && currentNpc.MysteryReason == accusedReason)
        {
            List<DialoguePack> targetPacks = null;
            switch (accusedReason)
            {
                case MysteryType.WrongCountry:
                    targetPacks = gameDatabase.wrongCountryPacks;
                    break;
                case MysteryType.FakeVisa:
                    targetPacks = gameDatabase.fakeVisaPacks;
                    break;
                case MysteryType.MissingVisa:
                    targetPacks = gameDatabase.missingVisaPacks;
                    break;
                case MysteryType.WrongName:
                    targetPacks = gameDatabase.wrongNamePacks;
                    break;
                case MysteryType.ExpiredPassport:
                    targetPacks = gameDatabase.expiredPassportPacks;
                    break;
            }
            if (targetPacks != null && targetPacks.Count > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, targetPacks.Count);
                StartNewDialoguePack(targetPacks[randomIndex].lines);
            }
            else
            {
                TriggerGenericDefense();
            }
        }
        else
        {
            TriggerGenericDefense();
        }
    }
    
    private void TriggerGenericDefense()
    {
        List<DialogueLine> defenseLines = new List<DialogueLine>
        {
            new DialogueLine(Speaker.Ben, "Hayir memur bey, orada bir hata yok. Lutfen tekrar bakin.")
        };
        StartNewDialoguePack(defenseLines);
    }
    
    public void StartNewDialoguePack(List<DialogueLine> newLines)
    {
        StopAndClearDialogue();
        unwrittenDialogue.AddRange(newLines);
        if (unwrittenDialogue.Count > 0)
        {
            OnDialogueStart?.Invoke();
            ShowNextLine();
        }
    }

    public void StopAndClearDialogue()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }
        unwrittenDialogue.Clear();
        writtenDialogue.Clear();
        isPaused = false;
        if (textComponent != null) textComponent.text = "";
    }
    
    void AdvanceDialogue()
    {
        if (isPaused) return;
        MoveToWritten();
        if (unwrittenDialogue.Count > 0)
        {
            ShowNextLine();
        }
        else
        {
            if (textComponent != null) textComponent.text = "";
            OnDialogueEnd?.Invoke();
            unwrittenDialogue.Clear();
            writtenDialogue.Clear();
            
            // DÜZELTME: Bütün diyalog paketi bittiğinde Coroutine referansını temizle
            dialogueCoroutine = null; 
        }
    }
    
    void ShowNextLine()
    {
        if (unwrittenDialogue.Count > 0)
        {
            currentLine = unwrittenDialogue[0];
            if (dialogueCoroutine != null) StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = StartCoroutine(TypeText(currentLine));
        }
    }
    
    IEnumerator TypeText(DialogueLine line)
    {
        string currentText = "";
        string prefix = $"[{line.speaker}]: ";
        if (textComponent != null) textComponent.text = prefix;
        foreach (char letter in line.text.ToCharArray())
        {
            while (isPaused) yield return null;
            currentText += letter;
            if (textComponent != null) textComponent.text = prefix + currentText;
            yield return new WaitForSeconds(typingSpeed);
        }
        TriggerLineCompleteEvents(line);
        float timer = 0;
        while (timer < displayDuration)
        {
            if (!isPaused) timer += Time.deltaTime;
            yield return null;
        }
        AdvanceDialogue();
    }
    
    public void ToggleStopResume()
    {
        isPaused = !isPaused;
    }
    
    public void ResetDialogue()
    {
        if (unwrittenDialogue.Count > 0 || writtenDialogue.Count > 0)
        {
            List<DialogueLine> currentActivePack = new List<DialogueLine>();
            currentActivePack.AddRange(writtenDialogue);
            currentActivePack.AddRange(unwrittenDialogue);
            StartNewDialoguePack(currentActivePack);
        }
    }
    
    void MoveToWritten()
    {
        if (unwrittenDialogue.Count > 0)
        {
            writtenDialogue.Add(unwrittenDialogue[0]);
            unwrittenDialogue.RemoveAt(0);
        }
    }
    
    void TriggerLineCompleteEvents(DialogueLine line)
    {
        OnAnyLineComplete?.Invoke(line);
        if (line.speaker == Speaker.Ben) OnBenLineComplete?.Invoke();
        else if (line.speaker == Speaker.Sen) OnSenLineComplete?.Invoke();
    }
    
    void OnDestroy()
    {
        OnDialogueStart = null;
        OnDialogueEnd = null;
        OnAnyLineComplete = null;
        OnBenLineComplete = null;
        OnSenLineComplete = null;
    }
}