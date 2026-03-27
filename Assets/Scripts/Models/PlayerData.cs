using System;
using System.Collections.Generic;

namespace PitchRise.Models
{
    [Serializable]
    public class PlayerData
    {
        public string id;
        public string playerName;
        public int age;
        public Position position;
        public Archetype archetype;
        public string clubId;
        public int salary;

        // Core stats (1-99)
        public int pace;
        public int shooting;
        public int passing;
        public int dribbling;
        public int defending;
        public int physical;

        // Hidden stats
        public int morale;
        public int coachTrust;
        public int reputation;
        public float form; // rolling avg of last 5 match ratings
        public int fatigue;

        // Progression
        public int level;
        public int xp;
        public int skillPoints;
        public StatXP statXP;

        // Season stats
        public SeasonStats seasonStats;

        // Recent match ratings for form calculation
        public List<float> recentRatings;

        public PlayerData()
        {
            id = Guid.NewGuid().ToString();
            recentRatings = new List<float>();
            statXP = new StatXP();
            seasonStats = new SeasonStats();
            morale = 60;
            coachTrust = 50;
            reputation = 20;
            form = 6.0f;
            fatigue = 0;
            level = 1;
            xp = 0;
            skillPoints = 0;
        }

        public int Overall
        {
            get
            {
                float[] weights = GetPositionWeights();
                return (int)(pace * weights[0] + shooting * weights[1] + passing * weights[2] +
                             dribbling * weights[3] + defending * weights[4] + physical * weights[5]);
            }
        }

        public float PerformanceMultiplier
        {
            get
            {
                float mult = 1f;
                if (morale < 30) mult -= 0.10f;
                if (fatigue > 60) mult -= 0.05f;
                if (fatigue > 80) mult -= 0.10f;
                if (fatigue > 90) mult -= 0.10f;
                return Math.Max(0.5f, mult);
            }
        }

        public RoleStatus CurrentRole
        {
            get
            {
                if (Overall >= 78 && reputation >= 70) return RoleStatus.Star;
                if (coachTrust > 80 && form >= 7.5f) return RoleStatus.KeyPlayer;
                if (coachTrust > 65 && form >= 6.5f) return RoleStatus.Starter;
                if (coachTrust > 40) return RoleStatus.SquadPlayer;
                return RoleStatus.Youth;
            }
        }

        public bool ShouldStart => CurrentRole >= RoleStatus.Starter;

        public void UpdateForm(float newRating)
        {
            recentRatings.Add(newRating);
            if (recentRatings.Count > 5)
                recentRatings.RemoveAt(0);

            float sum = 0;
            foreach (float r in recentRatings) sum += r;
            form = sum / recentRatings.Count;
        }

        public void RecoverFatigue(int days)
        {
            fatigue = Math.Max(0, fatigue - (15 * days));
        }

        public void AddFatigue(int amount)
        {
            fatigue = Math.Min(100, fatigue + amount);
        }

        public int GetStat(StatType type)
        {
            switch (type)
            {
                case StatType.Pace: return pace;
                case StatType.Shooting: return shooting;
                case StatType.Passing: return passing;
                case StatType.Dribbling: return dribbling;
                case StatType.Defending: return defending;
                case StatType.Physical: return physical;
                default: return 0;
            }
        }

        public void SetStat(StatType type, int value)
        {
            value = Math.Clamp(value, 1, 99);
            switch (type)
            {
                case StatType.Pace: pace = value; break;
                case StatType.Shooting: shooting = value; break;
                case StatType.Passing: passing = value; break;
                case StatType.Dribbling: dribbling = value; break;
                case StatType.Defending: defending = value; break;
                case StatType.Physical: physical = value; break;
            }
        }

        public void UpgradeStat(StatType type)
        {
            if (skillPoints <= 0) return;
            int current = GetStat(type);
            if (current >= 99) return;
            SetStat(type, current + 1);
            skillPoints--;
        }

        private float[] GetPositionWeights()
        {
            // pace, shooting, passing, dribbling, defending, physical
            switch (position)
            {
                case Position.ST:
                    return new float[] { 0.15f, 0.30f, 0.10f, 0.20f, 0.05f, 0.20f };
                case Position.CAM:
                    return new float[] { 0.10f, 0.20f, 0.25f, 0.25f, 0.05f, 0.15f };
                case Position.CM:
                    return new float[] { 0.10f, 0.15f, 0.25f, 0.15f, 0.20f, 0.15f };
                case Position.CB:
                    return new float[] { 0.10f, 0.05f, 0.10f, 0.05f, 0.35f, 0.35f };
                case Position.GK:
                    return new float[] { 0.05f, 0.05f, 0.10f, 0.10f, 0.35f, 0.35f };
                default:
                    return new float[] { 0.167f, 0.167f, 0.167f, 0.167f, 0.167f, 0.167f };
            }
        }
    }

    [Serializable]
    public class StatXP
    {
        public float pace;
        public float shooting;
        public float passing;
        public float dribbling;
        public float defending;
        public float physical;

        public float Get(StatType type)
        {
            switch (type)
            {
                case StatType.Pace: return pace;
                case StatType.Shooting: return shooting;
                case StatType.Passing: return passing;
                case StatType.Dribbling: return dribbling;
                case StatType.Defending: return defending;
                case StatType.Physical: return physical;
                default: return 0;
            }
        }

        public void Set(StatType type, float value)
        {
            switch (type)
            {
                case StatType.Pace: pace = value; break;
                case StatType.Shooting: shooting = value; break;
                case StatType.Passing: passing = value; break;
                case StatType.Dribbling: dribbling = value; break;
                case StatType.Defending: defending = value; break;
                case StatType.Physical: physical = value; break;
            }
        }

        public static float RequiredXP(int currentStat)
        {
            return 10f + (currentStat * 0.5f);
        }
    }

    [Serializable]
    public class SeasonStats
    {
        public int appearances;
        public int goals;
        public int assists;
        public float avgRating;
        public int motmCount;
        public int tackles;
        public int keyPasses;

        private float ratingSum;

        public void RecordMatch(float rating, int matchGoals, int matchAssists, int matchTackles, int matchKeyPasses)
        {
            appearances++;
            goals += matchGoals;
            assists += matchAssists;
            tackles += matchTackles;
            keyPasses += matchKeyPasses;
            ratingSum += rating;
            avgRating = ratingSum / appearances;
            if (rating >= 9.0f) motmCount++;
        }
    }

    public enum Position { ST, CAM, CM, CB, GK }
    public enum Archetype { GoalPoacher, Playmaker, BoxToBox, Speedster, Rock, ShotStopper }
    public enum StatType { Pace, Shooting, Passing, Dribbling, Defending, Physical }
    public enum RoleStatus { Youth = 0, SquadPlayer = 1, Starter = 2, KeyPlayer = 3, Star = 4 }
}
