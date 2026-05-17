using System.Collections;
using UnityEngine;
public class Stamp : MonoBehaviour, Interactable
{
    public bool Approval;
    [SerializeField] private float moveAmount = 0.1f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float waitTimeAtBottom = 0.05f;
    [SerializeField] private AudioClip audioClip;
    private Vector3 originalPosition;
    private bool isStamping = false;
    void Start()
    {
        originalPosition = transform.localPosition;
    }
    public void Interact()
    {
        if (!isStamping)
        {
            if (SoundManager.Instance) SoundManager.Instance.PlaySound(audioClip);
            StartCoroutine(StampAnimation());
        }
    }
    public void Drop()
    {
    }
    IEnumerator StampAnimation()
    {
        isStamping = true;
        Vector3 targetPosition = originalPosition - new Vector3(0, moveAmount, 0);
        while (Vector3.Distance(transform.localPosition, targetPosition) > 0.001f)
        {
            transform.localPosition =
                Vector3.MoveTowards(transform.localPosition, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.localPosition = targetPosition;
        yield return new WaitForSeconds(waitTimeAtBottom);
        while (Vector3.Distance(transform.localPosition, originalPosition) > 0.001f)
        {
            transform.localPosition =
                Vector3.MoveTowards(transform.localPosition, originalPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.localPosition = originalPosition;
        isStamping = false;
    }
}