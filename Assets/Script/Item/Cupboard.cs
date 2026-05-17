using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
public class Cupboard : MonoBehaviour, Interactable
{
    [Header("Hareket Ayarları")] [SerializeField]
    private Vector3 movementOffset = new Vector3(0f, 0f, 0.5f);
    [SerializeField] private float speed = 5f;
    private Vector3 initialPosition;
    private Vector3 targetPosition;
    private Coroutine movementCoroutine;
    private bool isOpen = false;
    [SerializeField] [CanBeNull] private AudioClip audioClip;
    private void Start()
    {
        initialPosition = transform.position;
        targetPosition = initialPosition + movementOffset;
    }
    public void Interact()
    {
        if (isOpen) return;
        isOpen = true;
        if (movementCoroutine != null) StopCoroutine(movementCoroutine);
        if (SoundManager.Instance) SoundManager.Instance.PlaySound(audioClip);
        movementCoroutine = StartCoroutine(MoveCupboard(targetPosition));
    }
    public void Drop()
    {
        if (!isOpen) return;
        isOpen = false;
        if (movementCoroutine != null) StopCoroutine(movementCoroutine);
        if (SoundManager.Instance) SoundManager.Instance.PlaySound(audioClip);
        movementCoroutine = StartCoroutine(MoveCupboard(initialPosition));
    }
    private IEnumerator MoveCupboard(Vector3 destination)
    {
        while ((transform.position - destination).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = destination;
        movementCoroutine = null;
    }
}