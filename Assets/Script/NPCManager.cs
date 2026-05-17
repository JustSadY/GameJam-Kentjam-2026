using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance { private set; get; }
    [Header("JSON Konfigürasyonu")] [SerializeField]
    private TextAsset jsonFile;
    [Header("NPC Konfigürasyonu")] [SerializeField]
    private List<Parts> allAvailableParts;
    [SerializeField] private int npcCountToSpawn = 5;
    [SerializeField] private Transform targetTransform;
    [SerializeField] private GameObject npcGameObject;
    [Header("Pasaport Materyalleri (Ülkeye Göre)")] [SerializeField]
    private Material[] materials;
    [Header("Vize Materyalleri")] [SerializeField]
    private Material[] TrueMaterials;
    [SerializeField] private Material[] FalseMaterials;
    private GameData _loadedJsonData;
    private List<NPCType> _npcs;
    private int _npcIndex = -1;
    private Dictionary<PartType, List<Parts>> _partsDictionary;
    private Dictionary<GameObject, Vector3> _initialPositions = new Dictionary<GameObject, Vector3>();
    private Dictionary<GameObject, Coroutine> _activeCoroutines = new Dictionary<GameObject, Coroutine>();
    public NPCType GetCurrentNpcType() => _npcs[_npcIndex];
    private void Awake()
    {
        if (Instance == null) Instance = this;
        BuildPartsDictionary();
    }
    private void Start()
    {
        LoadJson();
        CacheAndDeactivateSceneNpcs();
        SpawnInitialNpcs();
        NextNpc();
    }
    private void BuildPartsDictionary()
    {
        _partsDictionary = new Dictionary<PartType, List<Parts>>();
        if (allAvailableParts == null) return;
        foreach (var part in allAvailableParts)
        {
            if (!_partsDictionary.ContainsKey(part.type))
                _partsDictionary[part.type] = new List<Parts>();
            _partsDictionary[part.type].Add(part);
        }
    }
    private void LoadJson()
    {
        if (jsonFile != null)
            _loadedJsonData = JsonUtility.FromJson<GameData>(jsonFile.text);
        else
            Debug.LogError("[NPCManager] JSON dosyası atanmamış!");
    }
// NPCManager.cs içerisindeki sadece bu fonksiyonu güncelleyin:
    private void CacheAndDeactivateSceneNpcs()
    {
        foreach (GameObject npc in GameObject.FindGameObjectsWithTag("NPC"))
        {
            if (_initialPositions.ContainsKey(npc)) continue;
        
            // 1. Objeyi henüz masadan oynatmadık, burası gerçek masanın üzeri!
            _initialPositions.Add(npc, npc.transform.position);

            // KESİN ÇÖZÜM ENJEKSİYONU: 
            // Eğer "NPC" tagına sahip bu obje (vize veya pasaport) masada duruyorsa, 
            // ona masadaki bu temiz yerini "originalPosition" olarak zorla kaydettiriyoruz.
            if (npc.TryGetComponent(out GrabbableItem grabbable))
            {
                grabbable.SetOriginalPosition(npc.transform.position, npc.transform.rotation);
            }

            // 2. Şimdi objeyi güvenle karakter spawn alanına taşıyabiliriz, artık hafızası bozulamaz.
            npc.transform.position = npcGameObject.transform.position;
            npc.SetActive(false);
        }
    }
    private void SpawnInitialNpcs()
    {
        _npcs = new List<NPCType>(npcCountToSpawn);
        for (int i = 0; i < npcCountToSpawn; i++)
            SpawnRandomNpcType();
    }
    private void SpawnRandomNpcType()
    {
        NPCType npc = new NPCType();
        if (_loadedJsonData != null)
        {
            npc.PassportData = new PassportData
            {
                name = _loadedJsonData.firstNames[Random.Range(0, _loadedJsonData.firstNames.Count)],
                surname = _loadedJsonData.lastNames[Random.Range(0, _loadedJsonData.lastNames.Count)],
                country = _loadedJsonData.nations[Random.Range(0, _loadedJsonData.nations.Count)],
                birthday = Random.Range(1960, 2000).ToString(),
                skt = Random.Range(2026, 2035).ToString()
            };
        }
        float spawnChance = 0.5f;
        foreach (PartType type in Enum.GetValues(typeof(PartType)))
        {
            if (type == PartType.None) continue;
            if (Random.value > spawnChance) continue;
            Parts part = GetRandomPart(type);
            if (part.type != PartType.None)
                npc.PartsMap[type] = part;
        }
        CalculateMysteryChance(npc);
        _npcs.Add(npc);
    }
    private const string VisaFreeCountry = "Kolvenia Cumhuriyeti";
    private void CalculateMysteryChance(NPCType npc)
    {
        const float mysteryChance = 0.70f;
        npc.IsMyster = false;
        npc.IsVize = false;
        npc.IsVisaValid = true;
        npc.HasNoVisa = false;
        npc.RealCountryBeforeMystery = npc.PassportData.country;
        npc.RealNameBeforeMystery = npc.PassportData.name; 
        npc.MysteryReason = MysteryType.None;
        if (Random.value >= mysteryChance) return;
        int type = Random.Range(1, 6);
        bool isVisaFree = (npc.RealCountryBeforeMystery == VisaFreeCountry);
        switch (type)
        {
            case 1:
                npc.IsMyster = true;
                npc.MysteryReason = MysteryType.WrongCountry;
                ApplyWrongCountry(npc);
                break;
            case 2:
                if (isVisaFree) break;
                npc.IsVize = true;
                npc.IsVisaValid = false;
                npc.IsMyster = true;
                npc.MysteryReason = MysteryType.FakeVisa;
                break;
            case 3:
                npc.HasNoVisa = true;
                npc.IsMyster = !isVisaFree;
                if (!isVisaFree) npc.MysteryReason = MysteryType.MissingVisa;
                break;
            case 4:
                if (isVisaFree) break;
                npc.IsMyster = true;
                npc.MysteryReason = MysteryType.WrongName;
                npc.PassportData.name = GetRandomDifferentName(npc.PassportData.name);
                break;
            case 5:
                npc.IsMyster = true;
                npc.MysteryReason = MysteryType.ExpiredPassport;
                npc.PassportData.skt = Random.Range(2020, 2026).ToString();
                break;
        }
    }
    private string GetRandomDifferentName(string currentName)
    {
        if (_loadedJsonData == null || _loadedJsonData.firstNames.Count <= 1) return currentName;
        string wrongName = currentName;
        while (wrongName == currentName)
            wrongName = _loadedJsonData.firstNames[Random.Range(0, _loadedJsonData.firstNames.Count)];
        return wrongName;
    }
    private void ApplyWrongCountry(NPCType npc)
    {
        if (_loadedJsonData == null || _loadedJsonData.nations.Count <= 1) return;
        string realCountry = npc.PassportData.country;
        string wrongCountry = realCountry;
        while (wrongCountry == realCountry)
            wrongCountry = _loadedJsonData.nations[Random.Range(0, _loadedJsonData.nations.Count)];
        npc.RealCountryBeforeMystery = realCountry;
        npc.PassportData.country = wrongCountry;
    }
    public void NextNpc()
    {
        StartCoroutine(NextNpcSequence(true));
    }
    public void PreviousNpc()
    {
        StartCoroutine(NextNpcSequence(false));
    }
    private IEnumerator NextNpcSequence(bool forward)
    {
        if (PlayerController.Instance != null)
            PlayerController.Instance.DropCurrentItem();

        if (!forward)
        {
            yield return StartCoroutine(ScreenFadeRoutine(0f, 1f, 0.1f));
        }

        NPCType oldNpc = null;
        if (_npcIndex >= 0 && _npcIndex < _npcs.Count)
        {
            oldNpc = _npcs[_npcIndex];
        }

        foreach (var pair in _initialPositions)
            MoveNpcToSpawnPoint(pair.Key);
        if (ShutterController.Instance != null)
            yield return StartCoroutine(ShutterController.Instance.CloseShutter());
        yield return new WaitForSeconds(0.01f);
        foreach (Transform child in npcGameObject.transform)
            Destroy(child.gameObject);
        if (forward)
        {
            _npcIndex = (_npcIndex + 1) % _npcs.Count;
        }
        else
        {
            // Ayrıldığımız NPC'nin hatasını sil (3. hata durumu için)
            if (oldNpc != null && oldNpc.HasMadeMistake)
            {
                if (TicketMachine.Instance != null)
                    TicketMachine.Instance.UndoWrongDecision();
                oldNpc.HasMadeMistake = false;
            }

            _npcIndex = (_npcIndex - 1 + _npcs.Count) % _npcs.Count;

            // Gittiğimiz NPC'nin hatasını sil (Zaten ilerlemişsek geri döndüğümüzde düzeltme şansı ver)
            NPCType newCurrentNpc = GetCurrentNpcType();
            if (newCurrentNpc != null && newCurrentNpc.HasMadeMistake)
            {
                if (TicketMachine.Instance != null)
                    TicketMachine.Instance.UndoWrongDecision();
                newCurrentNpc.HasMadeMistake = false;
            }
        }
        NPCType currentNpc = GetCurrentNpcType();
        ApplyPassportMaterial(currentNpc);
        ApplyVisaMaterial(currentNpc);
        SpawnNpcParts(currentNpc);
        if (ShutterController.Instance != null)
            yield return StartCoroutine(ShutterController.Instance.OpenShutter(currentNpc));
        foreach (var pair in _initialPositions)
            MoveNpcToSavedLocation(pair.Key);
        if (!forward)
        {
            yield return StartCoroutine(ScreenFadeRoutine(1f, 0f, 0.05f));
        }
    }
    private UnityEngine.UI.Image _fadeImage;
    private IEnumerator ScreenFadeRoutine(float startAlpha, float targetAlpha, float duration)
    {
        if (_fadeImage == null)
        {
            GameObject fadeObj = new GameObject("ScreenFadeCanvas");
            Canvas canvas = fadeObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;
            _fadeImage = fadeObj.AddComponent<UnityEngine.UI.Image>();
            _fadeImage.color = new Color(0, 0, 0, 0);
            _fadeImage.raycastTarget = false;
        }
        _fadeImage.raycastTarget = true;
        float time = 0;
        Color c = _fadeImage.color;
        while (time < duration)
        {
            time += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            _fadeImage.color = c;
            yield return null;
        }
        c.a = targetAlpha;
        _fadeImage.color = c;
        if (targetAlpha <= 0.01f)
            _fadeImage.raycastTarget = false;
    }
    private void ApplyPassportMaterial(NPCType npc)
    {
        if (Passport.Instance == null) return;
        Passport.Instance.SetPassportData(npc.PassportData);
        Renderer r = GetRendererSafe(Passport.Instance.gameObject);
        if (r == null) return;
        Material mat = CountryToMaterial(npc.RealCountryBeforeMystery);
        SetFirstMaterial(r, mat);
    }
    private void ApplyVisaMaterial(NPCType npc)
    {
        if (Visa.Instance == null) return;
        bool isVisaFreeCountry = (npc.RealCountryBeforeMystery == VisaFreeCountry);
        if (npc.HasNoVisa || isVisaFreeCountry)
        {
            Visa.Instance.gameObject.SetActive(false);
            return;
        }
        Visa.Instance.gameObject.SetActive(true);
        Renderer r = GetRendererSafe(Visa.Instance.gameObject);
        if (r == null) return;
        Visa.Instance.SetVisaName(npc.RealNameBeforeMystery + " " + npc.PassportData.surname);
        bool isFakeVisa = npc.IsVize && !npc.IsVisaValid;
        if (npc.AssignedVisaMaterial == null)
        {
            Material[] pool = isFakeVisa ? FalseMaterials : TrueMaterials;
            if (pool != null && pool.Length > 0)
            {
                npc.AssignedVisaMaterial = pool[Random.Range(0, pool.Length)];
            }
        }
        if (npc.AssignedVisaMaterial != null)
        {
            SetFirstMaterial(r, npc.AssignedVisaMaterial);
        }
    }
    private void SpawnNpcParts(NPCType npc)
    {
        if (npc.PartsMap == null) return;
        foreach (var pair in npc.PartsMap)
        {
            Parts part = pair.Value;
            if (part.sprite == null) continue;
            GameObject holder = new GameObject("NPC_Part_" + pair.Key);
            holder.transform.SetParent(npcGameObject.transform);
            holder.transform.position = part.worldLocation;
            holder.AddComponent<SpriteRenderer>().sprite = part.sprite;
        }
    }
    public void MoveNpcToSavedLocation(GameObject npc)
    {
        bool isVisa = Visa.Instance != null && npc == Visa.Instance.gameObject;
        if (!isVisa) npc.SetActive(true);
        if (!_initialPositions.ContainsKey(npc)) return;
        RestartCoroutine(npc, RoutineMoveToSaved(npc));
    }
    public void MoveNpcToSpawnPoint(GameObject npc)
    {
        if (!_initialPositions.ContainsKey(npc)) return;
        RestartCoroutine(npc, RoutineMoveToSpawn(npc));
    }
    private void RestartCoroutine(GameObject npc, IEnumerator routine)
    {
        if (_activeCoroutines.TryGetValue(npc, out Coroutine existing) && existing != null)
            StopCoroutine(existing);
        _activeCoroutines[npc] = StartCoroutine(routine);
    }
    private IEnumerator RoutineMoveToSaved(GameObject npc)
    {
        npc.transform.position = npcGameObject.transform.position;
        yield return StartCoroutine(MoveTowards(npc, targetTransform.position));
        yield return StartCoroutine(MoveTowards(npc, _initialPositions[npc]));
        _activeCoroutines[npc] = null;
    }
    private IEnumerator RoutineMoveToSpawn(GameObject npc)
    {
        yield return StartCoroutine(MoveTowards(npc, targetTransform.position));
        yield return StartCoroutine(MoveTowards(npc, npcGameObject.transform.position));
        npc.SetActive(false);
        _activeCoroutines[npc] = null;
    }
    private IEnumerator MoveTowards(GameObject obj, Vector3 target, float speed = 5f)
    {
        while ((obj.transform.position - target).sqrMagnitude > 0.0001f)
        {
            obj.transform.position = Vector3.MoveTowards(
                obj.transform.position, target, speed * Time.deltaTime);
            yield return null;
        }
        obj.transform.position = target;
    }
    private Parts GetRandomPart(PartType type)
    {
        if (_partsDictionary != null
            && _partsDictionary.TryGetValue(type, out List<Parts> list)
            && list.Count > 0)
        {
            return list[Random.Range(0, list.Count)];
        }
        return default;
    }
    private Material CountryToMaterial(string country)
    {
        return country switch
        {
            "Kolvenia Cumhuriyeti" => materials[0],
            "Northen Cumhuriyeti" => materials[1],
            "Tremhen Krallığı" => materials[2],
            "Panian Birleşik Devletleri" => materials[3],
            "Sakerhan" => materials[4],
            _ => materials[0]
        };
    }
    private static Renderer GetRendererSafe(GameObject go)
        => go.GetComponent<Renderer>() ?? go.GetComponentInChildren<Renderer>();
    private static void SetFirstMaterial(Renderer r, Material mat)
    {
        Material[] mats = r.materials;
        if (mats.Length > 0)
        {
            mats[0] = mat;
            r.materials = mats;
        }
        else
        {
            r.materials = new Material[] { mat };
        }
    }
}