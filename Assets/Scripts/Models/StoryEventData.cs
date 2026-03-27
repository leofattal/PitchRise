using System;
using System.Collections.Generic;

namespace PitchRise.Models
{
    [Serializable]
    public class StoryEventData
    {
        public string id;
        public StoryEventType type;
        public string triggerCondition;
        public string speakerName;
        public string dialogue;
        public List<EventChoice> choices;
        public int cooldownWeeks;
        public int lastTriggeredWeek;

        public StoryEventData()
        {
            choices = new List<EventChoice>();
        }
    }

    [Serializable]
    public class EventChoice
    {
        public string text;
        public ChoiceEffects effects;
        public string responseDialogue;
    }

    [Serializable]
    public class ChoiceEffects
    {
        public int morale;
        public int coachTrust;
        public int reputation;
        public int fatigue;
        public int statXPBonus; // flat bonus to a random stat
    }

    public enum StoryEventType
    {
        CoachFeedback,
        MediaInterview,
        TeammateInteraction,
        AgentCall,
        InjuryDecision,
        ContractRenewal
    }

    public static class StoryEventDatabase
    {
        public static List<StoryEventData> GetAllEvents()
        {
            return new List<StoryEventData>
            {
                // ─── Coach Feedback Events ───
                new StoryEventData
                {
                    id = "coach_good_01",
                    type = StoryEventType.CoachFeedback,
                    triggerCondition = "post_match_good",
                    speakerName = "Coach",
                    dialogue = "Good effort out there today. Keep this up and you'll be a regular in no time.",
                    cooldownWeeks = 3,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Thanks, coach. I'll keep pushing.", effects = new ChoiceEffects { coachTrust = 5, morale = 3 }, responseDialogue = "That's the attitude I like to see." },
                        new EventChoice { text = "I think I deserve to start.", effects = new ChoiceEffects { reputation = 5, coachTrust = -3 }, responseDialogue = "Earn it on the pitch, not in my office." },
                        new EventChoice { text = "Whatever.", effects = new ChoiceEffects { morale = -5, coachTrust = -5 }, responseDialogue = "Watch your attitude, kid." }
                    }
                },
                new StoryEventData
                {
                    id = "coach_bad_01",
                    type = StoryEventType.CoachFeedback,
                    triggerCondition = "post_match_bad",
                    speakerName = "Coach",
                    dialogue = "That wasn't your best performance. I need to see more effort out there.",
                    cooldownWeeks = 3,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "You're right. I'll work harder in training.", effects = new ChoiceEffects { coachTrust = 5, morale = -2 }, responseDialogue = "Good. I'll be watching." },
                        new EventChoice { text = "I had an off day. It happens.", effects = new ChoiceEffects { coachTrust = -2, morale = 2 }, responseDialogue = "Don't make it a habit." },
                        new EventChoice { text = "Maybe if the team was better...", effects = new ChoiceEffects { coachTrust = -8, reputation = 3, morale = -3 }, responseDialogue = "The team isn't the problem here." }
                    }
                },
                new StoryEventData
                {
                    id = "coach_great_01",
                    type = StoryEventType.CoachFeedback,
                    triggerCondition = "post_match_great",
                    speakerName = "Coach",
                    dialogue = "Outstanding performance! The whole team fed off your energy today.",
                    cooldownWeeks = 4,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Thanks. The boys made it easy for me.", effects = new ChoiceEffects { coachTrust = 8, morale = 5 }, responseDialogue = "Humble and talented. Rare combination." },
                        new EventChoice { text = "I was on fire out there!", effects = new ChoiceEffects { reputation = 8, morale = 5 }, responseDialogue = "Ha! You certainly were." },
                    }
                },

                // ─── Media Interview Events ───
                new StoryEventData
                {
                    id = "media_rising_01",
                    type = StoryEventType.MediaInterview,
                    triggerCondition = "reputation_above_50",
                    speakerName = "Reporter",
                    dialogue = "You've been in great form recently. Some fans are calling you the best young player in the league. Thoughts?",
                    cooldownWeeks = 6,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "I'm just focused on the team.", effects = new ChoiceEffects { coachTrust = 8, morale = 3 }, responseDialogue = "A team player through and through." },
                        new EventChoice { text = "I'm showing what I can do.", effects = new ChoiceEffects { reputation = 10, coachTrust = -2 }, responseDialogue = "Confidence isn't in short supply!" },
                        new EventChoice { text = "Obviously. I'm the best here.", effects = new ChoiceEffects { reputation = 15, coachTrust = -10, morale = -5 }, responseDialogue = "Bold words! Let's see if you can back them up." }
                    }
                },
                new StoryEventData
                {
                    id = "media_goal_01",
                    type = StoryEventType.MediaInterview,
                    triggerCondition = "post_match_scored",
                    speakerName = "Reporter",
                    dialogue = "Great goal today! Walk us through it.",
                    cooldownWeeks = 5,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "The team set it up perfectly. Credit to them.", effects = new ChoiceEffects { coachTrust = 5, morale = 3 }, responseDialogue = "Team spirit at its finest." },
                        new EventChoice { text = "I saw the gap and took my chance. That's what I do.", effects = new ChoiceEffects { reputation = 8, morale = 3 }, responseDialogue = "Clinical finishing. The fans love it." },
                    }
                },
                new StoryEventData
                {
                    id = "media_transfer_01",
                    type = StoryEventType.MediaInterview,
                    triggerCondition = "transfer_window",
                    speakerName = "Reporter",
                    dialogue = "There are rumors that bigger clubs are interested in signing you. Any comment?",
                    cooldownWeeks = 8,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "I'm happy here. No plans to leave.", effects = new ChoiceEffects { coachTrust = 10, reputation = -3 }, responseDialogue = "Loyal to the badge. The fans will love that." },
                        new EventChoice { text = "I'd be open to a new challenge.", effects = new ChoiceEffects { reputation = 8, coachTrust = -8 }, responseDialogue = "Interesting. This could be a big summer." },
                        new EventChoice { text = "No comment.", effects = new ChoiceEffects { morale = 2 }, responseDialogue = "Playing it close to the chest." }
                    }
                },

                // ─── Teammate Interactions ───
                new StoryEventData
                {
                    id = "teammate_training_01",
                    type = StoryEventType.TeammateInteraction,
                    triggerCondition = "random_weekly",
                    speakerName = "Teammate",
                    dialogue = "Hey, want to do some extra shooting drills after training? I think we could work on our link-up play.",
                    cooldownWeeks = 4,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Sure, let's do it!", effects = new ChoiceEffects { fatigue = 10, statXPBonus = 5, morale = 3 }, responseDialogue = "Nice one! Let's get to work." },
                        new EventChoice { text = "Not today. I need to rest.", effects = new ChoiceEffects { fatigue = -5, morale = 0 }, responseDialogue = "No worries. Another time." }
                    }
                },
                new StoryEventData
                {
                    id = "teammate_social_01",
                    type = StoryEventType.TeammateInteraction,
                    triggerCondition = "random_weekly",
                    speakerName = "Teammate",
                    dialogue = "A few of us are heading out tonight. Want to join? Good for team bonding.",
                    cooldownWeeks = 5,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Sounds great, I'm in!", effects = new ChoiceEffects { morale = 8, fatigue = 10, coachTrust = -3 }, responseDialogue = "Let's go! Team chemistry is important." },
                        new EventChoice { text = "I'll pass. Early night for me.", effects = new ChoiceEffects { coachTrust = 3, morale = -2 }, responseDialogue = "Fair enough. Dedicated, I respect that." }
                    }
                },
                new StoryEventData
                {
                    id = "teammate_rivalry_01",
                    type = StoryEventType.TeammateInteraction,
                    triggerCondition = "starter_status",
                    speakerName = "Teammate",
                    dialogue = "You've taken my spot in the team. Don't think I'll just let you keep it.",
                    cooldownWeeks = 8,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Competition makes us both better.", effects = new ChoiceEffects { morale = 3, coachTrust = 3 }, responseDialogue = "...Fair point. May the best player win." },
                        new EventChoice { text = "I earned this spot. Deal with it.", effects = new ChoiceEffects { reputation = 5, morale = -3 }, responseDialogue = "We'll see about that." }
                    }
                },

                // ─── Agent Calls ───
                new StoryEventData
                {
                    id = "agent_interest_01",
                    type = StoryEventType.AgentCall,
                    triggerCondition = "transfer_window",
                    speakerName = "Agent",
                    dialogue = "I've got good news. A club is interested in you. Want me to push for a deal?",
                    cooldownWeeks = 10,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Yes, let's see what they offer.", effects = new ChoiceEffects { reputation = 5, coachTrust = -5 }, responseDialogue = "I'll make some calls. Sit tight." },
                        new EventChoice { text = "No, I'm focused on this season.", effects = new ChoiceEffects { coachTrust = 5, reputation = -3 }, responseDialogue = "Your call. I'll let them know." }
                    }
                },
                new StoryEventData
                {
                    id = "agent_contract_01",
                    type = StoryEventType.AgentCall,
                    triggerCondition = "reputation_above_60",
                    speakerName = "Agent",
                    dialogue = "With the way you're playing, I think we can negotiate a better contract. Want me to talk to the club?",
                    cooldownWeeks = 12,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Go for it. I've earned it.", effects = new ChoiceEffects { reputation = 3, coachTrust = -3 }, responseDialogue = "Leave it to me." },
                        new EventChoice { text = "Not now. Let my football do the talking.", effects = new ChoiceEffects { coachTrust = 5, morale = 3 }, responseDialogue = "Admirable. But don't leave money on the table forever." }
                    }
                },

                // ─── Injury Events ───
                new StoryEventData
                {
                    id = "injury_minor_01",
                    type = StoryEventType.InjuryDecision,
                    triggerCondition = "injured",
                    speakerName = "Physio",
                    dialogue = "You've picked up a knock. You could rest for 2 weeks, or push through — but it might get worse.",
                    cooldownWeeks = 6,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "I'll rest and recover properly.", effects = new ChoiceEffects { fatigue = -30, morale = -5 }, responseDialogue = "Smart choice. You'll be back stronger." },
                        new EventChoice { text = "Tape it up. I'm playing.", effects = new ChoiceEffects { fatigue = 15, coachTrust = 5, morale = 3 }, responseDialogue = "Tough as nails. But be careful out there." }
                    }
                },

                // ─── Contract Renewal ───
                new StoryEventData
                {
                    id = "contract_renewal_01",
                    type = StoryEventType.ContractRenewal,
                    triggerCondition = "end_of_season",
                    speakerName = "Club Director",
                    dialogue = "We'd like to offer you a new contract. Better terms, reflecting your contribution this season.",
                    cooldownWeeks = 38,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "I'd love to stay. Let's do it.", effects = new ChoiceEffects { coachTrust = 10, morale = 8, reputation = 3 }, responseDialogue = "Welcome aboard for another year!" },
                        new EventChoice { text = "I'll need to think about it.", effects = new ChoiceEffects { reputation = 5, coachTrust = -3 }, responseDialogue = "Take your time. But don't wait too long." },
                        new EventChoice { text = "I want to explore other options.", effects = new ChoiceEffects { reputation = 10, coachTrust = -15, morale = -5 }, responseDialogue = "That's... disappointing. But it's your career." }
                    }
                },

                // ─── Additional variety events ───
                new StoryEventData
                {
                    id = "fan_support_01",
                    type = StoryEventType.CoachFeedback,
                    triggerCondition = "reputation_above_40",
                    speakerName = "Coach",
                    dialogue = "The fans are really behind you. They love the way you play. Keep giving them something to cheer about.",
                    cooldownWeeks = 6,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "I play for them as much as for myself.", effects = new ChoiceEffects { morale = 8, reputation = 5 }, responseDialogue = "That's the spirit of this club." },
                        new EventChoice { text = "I just focus on my game.", effects = new ChoiceEffects { morale = 3 }, responseDialogue = "Professional. I can respect that." }
                    }
                },
                new StoryEventData
                {
                    id = "youth_mentor_01",
                    type = StoryEventType.TeammateInteraction,
                    triggerCondition = "role_key_player",
                    speakerName = "Young Teammate",
                    dialogue = "Can I ask you for advice? I'm struggling to break into the team. How did you do it?",
                    cooldownWeeks = 8,
                    choices = new List<EventChoice>
                    {
                        new EventChoice { text = "Work hard every day. The chance will come.", effects = new ChoiceEffects { morale = 5, coachTrust = 3 }, responseDialogue = "Thanks. That means a lot coming from you." },
                        new EventChoice { text = "Talk to the coach. Show him what you've got.", effects = new ChoiceEffects { coachTrust = 5 }, responseDialogue = "Good idea. I'll do that." }
                    }
                },
            };
        }
    }
}
