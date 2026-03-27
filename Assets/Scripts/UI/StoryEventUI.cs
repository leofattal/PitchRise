using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.UI
{
    public class StoryEventUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject eventPanel;

        [Header("Event Display")]
        public TextMeshProUGUI speakerNameText;
        public TextMeshProUGUI dialogueText;
        public TextMeshProUGUI eventTypeText;

        [Header("Choice Buttons")]
        public Button choice1Button;
        public Button choice2Button;
        public Button choice3Button;
        public TextMeshProUGUI choice1Text;
        public TextMeshProUGUI choice2Text;
        public TextMeshProUGUI choice3Text;

        [Header("Effect Hints")]
        public TextMeshProUGUI choice1HintText;
        public TextMeshProUGUI choice2HintText;
        public TextMeshProUGUI choice3HintText;

        [Header("Response")]
        public GameObject responsePanel;
        public TextMeshProUGUI responseText;
        public Button continueButton;

        private StoryEventData currentEvent;
        private EventChoice selectedChoice;

        private void Start()
        {
            choice1Button.onClick.AddListener(() => OnChoiceSelected(0));
            choice2Button.onClick.AddListener(() => OnChoiceSelected(1));
            choice3Button.onClick.AddListener(() => OnChoiceSelected(2));
            continueButton.onClick.AddListener(OnContinue);

            GameManager.Instance.OnStateChanged += OnStateChanged;
            UpdateVisibility();
        }

        private void OnStateChanged(GameState state)
        {
            UpdateVisibility();
            if (state == GameState.StoryEvent)
                ShowEvent();
        }

        private void UpdateVisibility()
        {
            eventPanel.SetActive(GameManager.Instance.CurrentState == GameState.StoryEvent);
        }

        private void ShowEvent()
        {
            var career = GameManager.Instance.CurrentCareer;
            currentEvent = StoryEventSystem.GetTriggeredEvent(career);

            if (currentEvent == null)
            {
                // No event, skip to dashboard
                GameManager.Instance.ReturnToDashboard();
                return;
            }

            responsePanel.SetActive(false);

            speakerNameText.text = currentEvent.speakerName;
            dialogueText.text = currentEvent.dialogue;
            eventTypeText.text = GetEventTypeLabel(currentEvent.type);

            // Set up choices
            var choices = currentEvent.choices;

            SetupChoiceButton(choice1Button, choice1Text, choice1HintText, choices.Count > 0 ? choices[0] : null);
            SetupChoiceButton(choice2Button, choice2Text, choice2HintText, choices.Count > 1 ? choices[1] : null);
            SetupChoiceButton(choice3Button, choice3Text, choice3HintText, choices.Count > 2 ? choices[2] : null);
        }

        private void SetupChoiceButton(Button button, TextMeshProUGUI text, TextMeshProUGUI hint, EventChoice choice)
        {
            if (choice == null)
            {
                button.gameObject.SetActive(false);
                return;
            }

            button.gameObject.SetActive(true);
            text.text = choice.text;

            if (hint != null)
            {
                hint.text = GetEffectHint(choice.effects);
            }
        }

        private string GetEffectHint(ChoiceEffects effects)
        {
            var hints = new System.Collections.Generic.List<string>();

            if (effects.coachTrust > 0) hints.Add("+Trust");
            if (effects.coachTrust < 0) hints.Add("-Trust");
            if (effects.morale > 0) hints.Add("+Morale");
            if (effects.morale < 0) hints.Add("-Morale");
            if (effects.reputation > 0) hints.Add("+Rep");
            if (effects.reputation < 0) hints.Add("-Rep");
            if (effects.fatigue > 0) hints.Add("+Fatigue");
            if (effects.fatigue < 0) hints.Add("-Fatigue");

            return string.Join("  ", hints);
        }

        private void OnChoiceSelected(int index)
        {
            if (currentEvent == null || index >= currentEvent.choices.Count) return;

            selectedChoice = currentEvent.choices[index];

            // Apply effects
            StoryEventSystem.ApplyChoice(GameManager.Instance.CurrentCareer, selectedChoice);

            // Show response
            choice1Button.gameObject.SetActive(false);
            choice2Button.gameObject.SetActive(false);
            choice3Button.gameObject.SetActive(false);

            responsePanel.SetActive(true);
            responseText.text = $"{currentEvent.speakerName}: \"{selectedChoice.responseDialogue}\"";
        }

        private void OnContinue()
        {
            GameManager.Instance.ReturnToDashboard();
        }

        private string GetEventTypeLabel(StoryEventType type)
        {
            switch (type)
            {
                case StoryEventType.CoachFeedback: return "Coach's Office";
                case StoryEventType.MediaInterview: return "Press Conference";
                case StoryEventType.TeammateInteraction: return "Training Ground";
                case StoryEventType.AgentCall: return "Phone Call";
                case StoryEventType.InjuryDecision: return "Medical Room";
                case StoryEventType.ContractRenewal: return "Boardroom";
                default: return "Event";
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnStateChanged -= OnStateChanged;
        }
    }
}
