using UnityEngine;

public class Paper : GrabbableItem
{
    [SerializeField] private AudioClip _audioClip;

    public override void Drop()
    {
        base.Drop();
        if (SoundManager.Instance) SoundManager.Instance.PlaySound(_audioClip);
    }

    public override void Interact()
    {
        base.Interact();
        if (SoundManager.Instance) SoundManager.Instance.PlaySound(_audioClip);
    }
}