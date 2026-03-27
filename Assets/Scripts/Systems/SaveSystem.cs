using UnityEngine;
using PitchRise.Models;

namespace PitchRise.Systems
{
    public static class SaveSystem
    {
        private const string SaveKey = "PitchRise_CareerSave";

        public static void Save(CareerData career)
        {
            string json = JsonUtility.ToJson(career, true);
            System.IO.File.WriteAllText(GetSavePath(), json);
        }

        public static CareerData Load()
        {
            string path = GetSavePath();
            if (!System.IO.File.Exists(path)) return null;

            string json = System.IO.File.ReadAllText(path);
            return JsonUtility.FromJson<CareerData>(json);
        }

        public static bool HasSave()
        {
            return System.IO.File.Exists(GetSavePath());
        }

        public static void DeleteSave()
        {
            string path = GetSavePath();
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }

        private static string GetSavePath()
        {
            return System.IO.Path.Combine(Application.persistentDataPath, "career_save.json");
        }
    }
}
