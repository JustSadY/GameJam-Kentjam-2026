using System.Collections;
using UnityEngine;

public class TicketMachine : MonoBehaviour
{
    private static TicketMachine _instance;
    [SerializeField] private AudioClip[] _audioClip;
    [SerializeField] private GameObject _Panel;


    public static TicketMachine Instance
    {
        get
        {
            if (_instance == null) return null;
            return _instance;
        }
    }

    [Header("Ceza Objeleri (Sırasıyla 1, 2, 3)")] [SerializeField]
    private Renderer[] errorObjects = new Renderer[3];

    [Header("Başarı Objesi")] [SerializeField]
    private Renderer successLightObject;

    [Header("Materyal Ayarları")] [SerializeField]
    private Material wrongDecisionMaterial;

    [SerializeField] private Material correctDecisionMaterial;
    [SerializeField] private float greenLightDuration = 0.6f;
    private Material[] _originalMaterials;
    private Material _originalSuccessMaterial;
    private int _wrongDecisionCount = 0;
    private Coroutine _successBlinkRoutine;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private AudioClip wrongClip;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _originalMaterials = new Material[errorObjects.Length];
        for (int i = 0; i < errorObjects.Length; i++)
        {
            if (errorObjects[i] != null)
            {
                _originalMaterials[i] = errorObjects[i].sharedMaterial;
            }
        }

        if (successLightObject != null)
        {
            _originalSuccessMaterial = successLightObject.sharedMaterial;
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public bool IsMaxErrorsReached()
    {
        return _wrongDecisionCount >= errorObjects.Length;
    }

    public void RegisterWrongDecision()
    {
        AudioSource.PlayClipAtPoint(_audioClip[_wrongDecisionCount], transform.position);
        if (_wrongDecisionCount >= errorObjects.Length)
        {
            return;
        }

        if (SoundManager.Instance) SoundManager.Instance.PlaySound(wrongClip);


        Renderer targetRenderer = errorObjects[_wrongDecisionCount];
        if (targetRenderer != null && wrongDecisionMaterial != null)
        {
            targetRenderer.material = wrongDecisionMaterial;
        }

        _wrongDecisionCount++;
        if (_wrongDecisionCount >= errorObjects.Length)
        {
            if (SoundManager.Instance) SoundManager.Instance.PlaySound(audioClip);
            PlayerController.Instance.Die();
            if (ShutterController.Instance != null)
            {
                StartCoroutine(ShutterController.Instance.CloseShutter());
            }

            if (TextDialogueSystem.Instance != null)
            {
                TextDialogueSystem.Instance.StopAndClearDialogue();
            }

            StartCoroutine(OpenPanelWithDelay(2));
        }
    }

    private IEnumerator OpenPanelWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_Panel != null)
        {
            _Panel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void UndoWrongDecision()
    {
        if (_wrongDecisionCount > 0)
        {
            _wrongDecisionCount--;
            Renderer targetRenderer = errorObjects[_wrongDecisionCount];
            if (targetRenderer != null && _originalMaterials != null && _originalMaterials[_wrongDecisionCount] != null)
            {
                targetRenderer.material = _originalMaterials[_wrongDecisionCount];
                Debug.Log(
                    $"[TicketMachine] Hata geri alındı. Yeni hata sayısı: {_wrongDecisionCount}. Obje: {targetRenderer.gameObject.name}");
            }
        }
    }

    public void RegisterCorrectDecision()
    {
        if (successLightObject == null || correctDecisionMaterial == null) return;
        if (_successBlinkRoutine != null)
        {
            StopCoroutine(_successBlinkRoutine);
        }

        _successBlinkRoutine = StartCoroutine(RoutineBlinkCorrectLight());
    }

    private IEnumerator RoutineBlinkCorrectLight()
    {
        successLightObject.material = correctDecisionMaterial;
        yield return new WaitForSeconds(greenLightDuration);
        successLightObject.material = _originalSuccessMaterial;
        _successBlinkRoutine = null;
    }

    public void ResetMachine()
    {
        _wrongDecisionCount = 0;
        for (int i = 0; i < errorObjects.Length; i++)
        {
            if (errorObjects[i] != null && _originalMaterials != null && _originalMaterials[i] != null)
            {
                errorObjects[i].material = _originalMaterials[i];
            }
        }

        if (successLightObject != null && _originalSuccessMaterial != null)
        {
            successLightObject.material = _originalSuccessMaterial;
        }
    }
}