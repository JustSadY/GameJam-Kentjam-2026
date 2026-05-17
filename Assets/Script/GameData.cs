using System.Collections.Generic;
[System.Serializable]
public class GameData
{
    public List<string> firstNames;
    public List<string> lastNames;
    public List<string> nations;
    public List<DialoguePack> normalPacks;
    public List<DialoguePack> missingVisaPacks;
    public List<DialoguePack> fakeVisaPacks;
    public List<DialoguePack> wrongNamePacks;
    public List<DialoguePack> wrongCountryPacks;
    public List<DialoguePack> expiredPassportPacks;
    public List<string> missingVisaAnswers;
    public List<string> fakeVisaAnswers;
    public List<string> wrongNameAnswers;
    public List<string> wrongCountryAnswers;
    public List<string> expiredPassportAnswers;
    public List<string> everythingOkAnswers;
}