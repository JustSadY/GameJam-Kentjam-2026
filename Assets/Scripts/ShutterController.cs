using System.Collections;
using UnityEngine;

public class ShutterController : MonoBehaviour
{
    public static ShutterController Instance { private set; get; }

    [Header("Kepenk Pozisyon Konfigürasyonu")] [SerializeField]
    private Vector3 shutterOpenPosition;

    [SerializeField] private Vector3 shutterClosedPosition;
    [SerializeField] private float shutterSpeed = 8f;
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        transform.position = shutterOpenPosition;
    }

    public IEnumerator CloseShutter()
    {
        yield return StartCoroutine(MoveTowards(shutterClosedPosition));
    }

    public IEnumerator OpenShutter(NPCType currentNpc)
    {
        if (TextDialogueSystem.Instance)
        {
            TextDialogueSystem.Instance.StartDialogueForNpc(currentNpc);
        }

        yield return StartCoroutine(MoveTowards(shutterOpenPosition));
    }

    private IEnumerator MoveTowards(Vector3 target)
    {
        while ((transform.position - target).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, shutterSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = target;
    }
}