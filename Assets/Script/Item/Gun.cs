using UnityEngine;
using System.Collections; // Coroutine (IEnumerator) kullanabilmek için ekledik

public class Gun : MonoBehaviour, Interactable
{
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private AudioClip _shoot;
    [SerializeField] private AudioClip _finalSound; // YENİ: En sonda çalmasını istediğin ses dosyası

    [SerializeField] private int _ammoCount = 3;
    [SerializeField] private GameObject[] _bulletPrefabs;
    private Animator _animator;
    private bool _isFiring = false;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Interact()
    {
        if (_isFiring || _ammoCount <= 0) return;

        if (_animator != null)
        {
            _isFiring = true;
            _animator.SetTrigger("Fire");
        }
    }

    public void Drop()
    {
    }

    public void Reload()
    {
        if (SoundManager.Instance != null && _audioClip != null)
        {
            SoundManager.Instance.PlaySound(_audioClip);
        }
    }

    public void Fire()
    {
        if (_ammoCount > 0)
        {
            _ammoCount--;
            if (_bulletPrefabs != null && _ammoCount < _bulletPrefabs.Length && _bulletPrefabs[_ammoCount] != null)
            {
                _bulletPrefabs[_ammoCount].SetActive(false);
            }
        }

        if (SoundManager.Instance != null && _shoot != null)
        {
            SoundManager.Instance.PlaySound(_shoot);
        }

        if (NPCManager.Instance != null)
        {
            NPCManager.Instance.PreviousNpc();
        }

        // YENİ: Bütün görsel olayların (şutör, fade vb.) bitmesini bekleyip ses çalacak Coroutine'i başlatıyoruz
        StartCoroutine(PlayFinalSoundRoutine());

        _isFiring = false;
    }

    // YENİ: Gecikmeli ses çalma rutini
    private IEnumerator PlayFinalSoundRoutine()
    {
        // NPCManager'ın ekranı karartıp yeni NPC'yi getirmesi tahmini ne kadar sürüyorsa o kadar bekle.
        // Oyununun temposuna göre bu '1.5f' (saniye) değerini arttırıp azaltabilirsin.
        yield return new WaitForSeconds(1.5f); 

        // Eğer beklemek İSTEMİYORSAN, yukarıdaki 'yield return' satırını silebilirsin.
        if (SoundManager.Instance != null && _finalSound != null)
        {
            SoundManager.Instance.PlaySound(_finalSound);
        }
    }
}