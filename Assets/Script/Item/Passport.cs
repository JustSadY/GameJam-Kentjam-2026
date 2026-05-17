using TMPro;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class Passport : GrabbableItem
{
    [SerializeField] private AudioClip _audioClip;

    public static Passport Instance { private set; get; }
    [SerializeField] private PassportData _data;
    [SerializeField] private GameObject _canvas;
    [SerializeField] private TMP_Text NameTMP;
    [SerializeField] private TMP_Text SurnameTMP;
    [SerializeField] private TMP_Text BirthdayTMP;
    [SerializeField] private TMP_Text CountryTMP;
    [SerializeField] private TMP_Text SKTMP;
    [SerializeField] private GameObject Onay;
    [SerializeField] private GameObject Red;
    
    private bool _IsApproved;
    private bool _IsSealed;
    private bool _shouldShowUI; 
    private Animator _animator;
    private Coroutine _dropRoutine;

    public bool IsApproved => _IsApproved;
    public bool IsSealed => _IsSealed;

    protected override void Awake()
    {
        base.Awake(); 
        _animator = GetComponent<Animator>();
        if (Instance == null) Instance = this;
    }

    public void SetPassportData(PassportData data)
    {
        _data = data;
        if (NameTMP != null) NameTMP.text = _data.name;
        if (SurnameTMP != null) SurnameTMP.text = _data.surname;
        if (BirthdayTMP != null) BirthdayTMP.text = _data.birthday;
        if (CountryTMP != null) CountryTMP.text = _data.country;
        if (SKTMP != null) SKTMP.text = _data.skt;

        ResetPassportStatus();
    }

    public void ResetPassportStatus()
    {
        _IsApproved = false;
        _IsSealed = false;
        if (Red != null) Red.SetActive(false);
        if (Onay != null) Onay.SetActive(false);

        if (_animator != null)
        {
            _animator.SetBool("IsInteracting", false);
        }
    }

    public override void Interact()
    {
        if (IsTransitioning || cameraTransform == null) return;

        base.Interact();
        if (SoundManager.Instance) SoundManager.Instance.PlaySound(_audioClip);
        
        _shouldShowUI = true;

        if (_animator != null)
        {
            _animator.SetBool("IsInteracting", true);
        }

        if (_dropRoutine != null)
        {
            StopCoroutine(_dropRoutine);
            _dropRoutine = null;
        }
    }

    public override void Drop()
    {
        if (IsTransitioning) return;

        base.Drop();
        if (SoundManager.Instance) SoundManager.Instance.PlaySound(_audioClip);
        
        _shouldShowUI = false;
        if (_canvas != null) _canvas.SetActive(false); 

        if (_animator != null)
        {
            _animator.SetBool("IsInteracting", false);
        }

        if (_dropRoutine != null)
        {
            StopCoroutine(_dropRoutine);
        }

        _dropRoutine = StartCoroutine(HandleDropSequence());
    }

    private IEnumerator HandleDropSequence()
    {
        NPCType npcAtDrop = (NPCManager.Instance != null) ? NPCManager.Instance.GetCurrentNpcType() : null;
        yield return new WaitForSeconds(1.0f);

        // KESİN DÜZELTME: Burada '_IsApproved' şartını kaldırdık. 
        // Artık mühür basıldıysa (_IsSealed), karar ne olursa olsun yeni NPC çağrılacak.
        if (_IsSealed && NPCManager.Instance)
        {
            bool canContinue = CheckPlayerDecision(npcAtDrop, _IsApproved);
            if (canContinue)
            {
                NPCManager.Instance.NextNpc();
            }
            
            ResetPassportStatus();
        }

        _dropRoutine = null;
    }

    public bool CheckPlayerDecision(NPCType targetNpc, bool playerApproved)
    {
        if (targetNpc == null || TicketMachine.Instance == null) return true;
        bool isWrongDecision = false;
        if (targetNpc.IsMyster && playerApproved)
        {
            isWrongDecision = true;
        }
        else if (!targetNpc.IsMyster && !playerApproved)
        {
            isWrongDecision = true;
        }

        if (isWrongDecision)
        {
            targetNpc.HasMadeMistake = true;
            TicketMachine.Instance.RegisterWrongDecision();
            if (TicketMachine.Instance.IsMaxErrorsReached()) return false;
        }
        else
        {
            targetNpc.HasMadeMistake = false;
            TicketMachine.Instance.RegisterCorrectDecision();
        }

        return true;
    }

    public void Stamp(bool approved)
    {
        _IsApproved = approved;
        _IsSealed = true;
        if (approved)
        {
            if (Onay != null) Onay.SetActive(true);
            if (Red != null) Red.SetActive(false);
        }
        else
        {
            if (Red != null) Red.SetActive(true);
            if (Onay != null) Onay.SetActive(false);
        }
    }

    public void Purna()
    {
        if (_canvas != null)
        {
            // DÜZELTME: UI mantığının da mühür basıldığında (Onay veya Ret fark etmeksizin) 
            // doğru çalışması için buradaki '_IsApproved' kontrolünü de temizledik.
            if (_IsSealed && !isHeld) return;
            _canvas.SetActive(_shouldShowUI);
        }
    }
}