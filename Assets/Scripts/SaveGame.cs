using UnityEngine;

namespace WorldCricket
{
    [System.Serializable]
    public class CareerSave
    {
        public int matches;
        public int wins;
        public int losses;
        public int ties;
        public int draws;
        public int totalRuns;
        public int wickets;
        public int highestScore;
        public int highestTeamTotal;
    }

    public static class SaveGame
    {
        private const string Key = "worldcricket.career.v2";

        public static CareerSave Load()
        {
            string json = PlayerPrefs.GetString(Key, string.Empty);
            if (string.IsNullOrEmpty(json))
                json = PlayerPrefs.GetString("worldcricket.career.v1", string.Empty);
            if (string.IsNullOrEmpty(json)) return new CareerSave();
            try
            {
                CareerSave save = JsonUtility.FromJson<CareerSave>(json);
                return save ?? new CareerSave();
            }
            catch
            {
                return new CareerSave();
            }
        }

        public static void Store(CareerSave save)
        {
            if (save == null) return;
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(save));
            PlayerPrefs.Save();
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}