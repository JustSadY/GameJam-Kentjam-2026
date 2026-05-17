using UnityEngine;
using System.Collections;

public abstract class GrabbableItem : MonoBehaviour, Interactable
{
    protected Vector3 originalPosition;
    protected Quaternion originalRotation;
    protected Transform cameraTransform;
    protected Coroutine currentTransition;
    protected bool isHeld = false;
    protected bool isTransitioning = false;

    public bool IsTransitioning => isTransitioning;

    [SerializeField] protected Vector3 inspectOffset = new Vector3(0f, 0f, 0.5f);
    [SerializeField] protected Vector3 inspectRotationEuler = new Vector3(90, 0, 0);
    [SerializeField] protected float transitionDuration = 0.4f;

    // Alt sınıflar (Passport, Visa) ezebilsin diye virtual ve protected Awake yaptık
    protected virtual void Awake()
    {
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // İlk hafıza kaydı (Eğer kimse elle değiştirmezse burayı baz alır)
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    // KESİN ÇÖZÜM: NPCManager'ın masadaki temiz konumu buraya enjekte edebilmesi için fonksiyon
    public void SetOriginalPosition(Vector3 pos, Quaternion rot)
    {
        originalPosition = pos;
        originalRotation = rot;
    }

    public virtual void Interact()
    {
        if (isTransitioning || cameraTransform == null) return;

        isHeld = true;
        if (currentTransition != null) StopCoroutine(currentTransition);

        Vector3 targetPosition = cameraTransform.position +
                                 cameraTransform.forward * inspectOffset.z +
                                 cameraTransform.right * inspectOffset.x +
                                 cameraTransform.up * inspectOffset.y;
        Quaternion targetRotation = cameraTransform.rotation * Quaternion.Euler(inspectRotationEuler);

        currentTransition = StartCoroutine(TransitionRoutine(targetPosition, targetRotation));
    }

    public virtual void Drop()
    {
        if (isTransitioning) return;

        if (currentTransition != null) StopCoroutine(currentTransition);

        isHeld = false;
        if (originalPosition == Vector3.zero && originalRotation == Quaternion.identity) return;

        currentTransition = StartCoroutine(TransitionRoutine(originalPosition, originalRotation));
    }

    protected IEnumerator TransitionRoutine(Vector3 targetPos, Quaternion targetRot)
    {
        isTransitioning = true;
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        float elapsedTime = 0f;
        float inverseDuration = 1f / Mathf.Max(transitionDuration, 0.0001f);

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime * inverseDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = targetRot;
        isTransitioning = false;
    }
}