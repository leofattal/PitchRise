using System.Collections.Generic;
using PitchRise.Models;
using UnityEngine;

namespace PitchRise.Systems
{
    public static class TransferSystem
    {
        public static void GenerateOffers(CareerData career)
        {
            career.transferOffers.Clear();
            var player = career.player;

            // Determine how many offers based on reputation
            int maxOffers = 0;
            if (player.reputation >= 80) maxOffers = 3;
            else if (player.reputation >= 60) maxOffers = 2;
            else if (player.reputation >= 40) maxOffers = 1;

            if (maxOffers == 0) return;

            // Build candidate pool from clubs the player isn't already at
            var candidates = new List<ClubData>();
            foreach (var club in career.leagueClubs)
                if (club.id != player.clubId) candidates.Add(club);
            foreach (var club in career.topClubs)
                if (club.id != player.clubId) candidates.Add(club);

            // Filter by reputation thresholds
            var eligible = new List<ClubData>();
            foreach (var club in candidates)
            {
                if (player.reputation >= 80 || club.rating <= player.Overall + 15)
                {
                    if (player.reputation >= 60 || club.rating <= player.Overall + 8)
                    {
                        eligible.Add(club);
                    }
                }
            }

            // Shuffle and pick
            Shuffle(eligible);
            int offerCount = Mathf.Min(maxOffers, eligible.Count);

            for (int i = 0; i < offerCount; i++)
            {
                var club = eligible[i];
                string role = DetermineRole(player.Overall, club.rating);
                int salary = CalculateSalary(player, club);

                career.transferOffers.Add(new TransferOffer
                {
                    clubId = club.id,
                    clubName = club.clubName,
                    clubRating = club.rating,
                    salaryOffered = salary,
                    roleOffered = role,
                    leaguePrestige = club.leaguePrestige,
                    message = GenerateMessage(club, role),
                    expiresWeek = career.currentWeek + 2
                });
            }
        }

        public static void AcceptOffer(CareerData career, TransferOffer offer)
        {
            career.player.clubId = offer.clubId;
            career.player.salary = offer.salaryOffered;
            career.player.coachTrust = 50; // Reset trust at new club
            career.player.morale = Mathf.Min(100, career.player.morale + 10);
            career.transferOffers.Clear();
        }

        public static void RejectOffer(CareerData career, TransferOffer offer)
        {
            career.transferOffers.Remove(offer);
        }

        private static string DetermineRole(int playerOverall, int clubRating)
        {
            int diff = playerOverall - clubRating;
            if (diff >= 5) return "Key Player";
            if (diff >= -5) return "Starter";
            return "Squad Player";
        }

        private static int CalculateSalary(PlayerData player, ClubData club)
        {
            int baseSalary = player.Overall * 200 + club.rating * 100;
            // Add prestige bonus
            baseSalary += club.leaguePrestige * 2000;
            // Round to nearest 500
            return (baseSalary / 500) * 500;
        }

        private static string GenerateMessage(ClubData club, string role)
        {
            if (role == "Key Player")
                return $"We see you as the centerpiece of our project at {club.clubName}.";
            if (role == "Starter")
                return $"You'd be a great addition to our starting lineup at {club.clubName}.";
            return $"We'd love to bring you in and give you a chance to develop at {club.clubName}.";
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}
