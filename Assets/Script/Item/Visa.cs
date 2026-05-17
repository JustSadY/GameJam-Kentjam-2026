using TMPro;
using UnityEngine;

public class Visa : Paper
{
    public static Visa Instance { private set; get; }
    [SerializeField] private TMP_Text NameText;
    
    public void SetVisaName(string name) => NameText.text = name;

    // DÜZELTME: override yapıldı ve base.Awake() eklenerek GrabbableItem kodları aktif edildi
    protected override void Awake()
    {
        base.Awake(); 
        if (Instance == null) Instance = this;
    }
}