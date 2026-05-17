using System.Collections.Generic;
using UnityEngine;
public enum MysteryType
{
    None = 0,
    WrongCountry = 1,
    FakeVisa = 2,
    MissingVisa = 3,
    WrongName = 4,
    WrongSurname = 5,
    ExpiredPassport = 6
}
public class NPCType
{
    public bool IsVize;
    public bool IsVisaValid;
    public bool HasNoVisa;
    public PassportData PassportData;
    public bool IsMyster;
    public string RealCountryBeforeMystery;
    public string RealNameBeforeMystery;
    public Dictionary<PartType, Parts> PartsMap = new Dictionary<PartType, Parts>();
    public MysteryType MysteryReason = MysteryType.None;
    public Material AssignedVisaMaterial;
    public bool HasMadeMistake;
}