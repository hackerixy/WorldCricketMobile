using UnityEngine;
namespace WorldCricket {
 [System.Serializable] public class CareerSave { public int matches; public int wins; public int losses; public int totalRuns; public int wickets; public int highestScore; }
 public static class SaveGame {
  const string Key="worldcricket.career.v1";
  public static CareerSave Load(){var json=PlayerPrefs.GetString(Key,string.Empty);return string.IsNullOrEmpty(json)?new CareerSave():JsonUtility.FromJson<CareerSave>(json);}
  public static void Store(CareerSave save){PlayerPrefs.SetString(Key,JsonUtility.ToJson(save));PlayerPrefs.Save();}
 }
}
