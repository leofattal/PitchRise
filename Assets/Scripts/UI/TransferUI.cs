using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class TransferUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject transferPanel;

        [Header("No Offers")]
        public GameObject noOffersPanel;

        [Header("Offer Display")]
        public GameObject offerPanel;
        public TextMeshProUGUI offerClubNameText;
        public TextMeshProUGUI offerClubRatingText;
        public TextMeshProUGUI offerSalaryText;
        public TextMeshProUGUI offerRoleText;
        public TextMeshProUGUI offerPrestigeText;
        public TextMeshProUGUI offerMessageText;

        [Header("Current Club Comparison")]
        public TextMeshProUGUI currentClubNameText;
        public TextMeshProUGUI currentClubRatingText;
        public TextMeshProUGUI currentSalaryText;
        public TextMeshProUGUI currentRoleText;
        public TextMeshProUGUI currentPrestigeText;

        [Header("Navigation")]
        public Button acceptButton;
        public Button rejectButton;
        public Button nextOfferButton;
        public Button backButton;
        public TextMeshProUGUI offerCountText;

        private int currentOfferIndex;

        private void Start()
        {
            acceptButton.onClick.AddListener(OnAccept);
            rejectButton.onClick.AddListener(OnReject);
            if (nextOfferButton != null) nextOfferButton.onClick.AddListener(OnNextOffer);
            backButton.onClick.AddListener(OnBack);

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
            if (state == GameState.TransferOffer)
            {
                currentOfferIndex = 0;
                Refresh();
            }
        }

        private void UpdateVisibility()
        {
            transferPanel.SetActive(GameManager.Instance.CurrentState == GameState.TransferOffer);
        }

        private void Refresh()
        {
            var career = GameManager.Instance.CurrentCareer;
            if (career == null) return;

            bool hasOffers = career.transferOffers.Count > 0;
            noOffersPanel.SetActive(!hasOffers);
            offerPanel.SetActive(hasOffers);

            if (!hasOffers) return;

            // Show current offer
            var offer = career.transferOffers[currentOfferIndex];
            offerClubNameText.text = offer.clubName;
            offerClubRatingText.text = $"Rating: {offer.clubRating}";
            offerSalaryText.text = $"${offer.salaryOffered:N0}/week";
            offerRoleText.text = $"Role: {offer.roleOffered}";
            offerPrestigeText.text = $"Prestige: {"*".PadRight(offer.leaguePrestige, '*')}";
            offerMessageText.text = $"\"{offer.message}\"";

            // Current club comparison
            var currentClub = career.GetPlayerClub();
            currentClubNameText.text = currentClub?.clubName ?? "Current Club";
            currentClubRatingText.text = $"Rating: {currentClub?.rating ?? 0}";
            currentSalaryText.text = $"${career.player.salary:N0}/week";
            currentRoleText.text = $"Role: {career.player.CurrentRole}";
            currentPrestigeText.text = $"Prestige: {"*".PadRight(currentClub?.leaguePrestige ?? 1, '*')}";

            offerCountText.text = $"Offer {currentOfferIndex + 1} of {career.transferOffers.Count}";
            if (nextOfferButton != null)
                nextOfferButton.interactable = career.transferOffers.Count > 1;
        }

        private void OnAccept()
        {
            var career = GameManager.Instance.CurrentCareer;
            if (career.transferOffers.Count == 0) return;
            var offer = career.transferOffers[currentOfferIndex];
            TransferSystem.AcceptOffer(career, offer);
            GameManager.Instance.ReturnToDashboard();
        }

        private void OnReject()
        {
            var career = GameManager.Instance.CurrentCareer;
            if (career.transferOffers.Count == 0) return;
            var offer = career.transferOffers[currentOfferIndex];
            TransferSystem.RejectOffer(career, offer);

            if (career.transferOffers.Count > 0)
            {
                currentOfferIndex = 0;
                Refresh();
            }
            else
            {
                GameManager.Instance.ReturnToDashboard();
            }
        }

        private void OnNextOffer()
        {
            var career = GameManager.Instance.CurrentCareer;
            if (career.transferOffers.Count <= 1) return;
            currentOfferIndex = (currentOfferIndex + 1) % career.transferOffers.Count;
            Refresh();
        }

        private void OnBack()
        {
            GameManager.Instance.ReturnToDashboard();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
