using System.Collections.Generic;
using PitchRise.Models;
using UnityEngine;

namespace PitchRise.Systems
{
    public static class StoryEventSystem
    {
        private static List<StoryEventData> allEvents;

        public static void Initialize()
        {
            allEvents = StoryEventDatabase.GetAllEvents();
        }

        public static StoryEventData GetTriggeredEvent(CareerData career)
        {
            if (allEvents == null) Initialize();

            var player = career.player;
            var candidates = new List<StoryEventData>();

            foreach (var evt in allEvents)
            {
                // Check cooldown
                if (career.completedEventIds.Contains(evt.id))
                {
                    if (career.currentWeek - evt.lastTriggeredWeek < evt.cooldownWeeks)
                        continue;
                }

                // Check trigger conditions
                if (MeetsCondition(evt.triggerCondition, career))
                {
                    candidates.Add(evt);
                }
            }

            if (candidates.Count == 0) return null;

            // Pick a random qualifying event
            var selected = candidates[Random.Range(0, candidates.Count)];
            selected.lastTriggeredWeek = career.currentWeek;

            if (!career.completedEventIds.Contains(selected.id))
                career.completedEventIds.Add(selected.id);

            return selected;
        }

        public static void ApplyChoice(CareerData career, EventChoice choice)
        {
            var player = career.player;
            var effects = choice.effects;

            player.morale = Mathf.Clamp(player.morale + effects.morale, 0, 100);
            player.coachTrust = Mathf.Clamp(player.coachTrust + effects.coachTrust, 0, 100);
            player.reputation = Mathf.Clamp(player.reputation + effects.reputation, 0, 100);
            player.AddFatigue(effects.fatigue);

            if (effects.statXPBonus > 0)
            {
                // Apply bonus XP to a relevant stat
                var types = new StatType[] { StatType.Shooting, StatType.Passing, StatType.Dribbling };
                var randomStat = types[Random.Range(0, types.Length)];
                float current = player.statXP.Get(randomStat);
                player.statXP.Set(randomStat, current + effects.statXPBonus);
            }
        }

        private static bool MeetsCondition(string condition, CareerData career)
        {
            var player = career.player;
            float lastRating = player.recentRatings.Count > 0 ?
                player.recentRatings[player.recentRatings.Count - 1] : 0f;

            switch (condition)
            {
                case "post_match_good":
                    return lastRating >= 6.5f && lastRating < 8.0f;
                case "post_match_bad":
                    return lastRating > 0 && lastRating < 6.0f;
                case "post_match_great":
                    return lastRating >= 8.0f;
                case "post_match_scored":
                    return player.seasonStats.goals > 0;
                case "reputation_above_40":
                    return player.reputation >= 40;
                case "reputation_above_50":
                    return player.reputation >= 50;
                case "reputation_above_60":
                    return player.reputation >= 60;
                case "transfer_window":
                    return career.IsTransferWindow();
                case "random_weekly":
                    return Random.value < 0.3f; // 30% chance each week
                case "starter_status":
                    return player.CurrentRole >= RoleStatus.Starter;
                case "role_key_player":
                    return player.CurrentRole >= RoleStatus.KeyPlayer;
                case "injured":
                    return player.fatigue > 80;
                case "end_of_season":
                    return career.currentWeek >= 36;
                default:
                    return false;
            }
        }
    }
}
