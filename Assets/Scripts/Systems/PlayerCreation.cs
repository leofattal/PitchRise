using PitchRise.Models;

namespace PitchRise.Systems
{
    public static class PlayerCreation
    {
        public struct ArchetypeTemplate
        {
            public Position position;
            public int pace, shooting, passing, dribbling, defending, physical;
            public string description;
        }

        public static ArchetypeTemplate GetTemplate(Archetype archetype)
        {
            switch (archetype)
            {
                case Archetype.GoalPoacher:
                    return new ArchetypeTemplate
                    {
                        position = Position.ST,
                        pace = 62, shooting = 65, passing = 50, dribbling = 58, defending = 35, physical = 55,
                        description = "Clinical finisher who lives in the box. High shooting, low passing."
                    };
                case Archetype.Playmaker:
                    return new ArchetypeTemplate
                    {
                        position = Position.CAM,
                        pace = 58, shooting = 55, passing = 65, dribbling = 63, defending = 40, physical = 48,
                        description = "Creative maestro who dictates the game. High passing and vision."
                    };
                case Archetype.BoxToBox:
                    return new ArchetypeTemplate
                    {
                        position = Position.CM,
                        pace = 58, shooting = 55, passing = 58, dribbling = 55, defending = 58, physical = 58,
                        description = "Tireless engine who covers every blade of grass. Balanced stats."
                    };
                case Archetype.Speedster:
                    return new ArchetypeTemplate
                    {
                        position = Position.CAM,
                        pace = 70, shooting = 52, passing = 52, dribbling = 60, defending = 35, physical = 50,
                        description = "Lightning-fast winger who terrorizes defenders. High pace."
                    };
                case Archetype.Rock:
                    return new ArchetypeTemplate
                    {
                        position = Position.CB,
                        pace = 50, shooting = 35, passing = 48, dribbling = 40, defending = 65, physical = 65,
                        description = "Unbreakable wall at the back. High defending and strength."
                    };
                case Archetype.ShotStopper:
                    return new ArchetypeTemplate
                    {
                        position = Position.GK,
                        pace = 45, shooting = 30, passing = 45, dribbling = 35, defending = 65, physical = 60,
                        description = "Cat-like reflexes between the posts. Commanding keeper."
                    };
                default:
                    return GetTemplate(Archetype.BoxToBox);
            }
        }

        public static PlayerData CreatePlayer(string name, int age, Archetype archetype, int[] bonusPoints)
        {
            var template = GetTemplate(archetype);
            var player = new PlayerData
            {
                playerName = name,
                age = age,
                position = template.position,
                archetype = archetype,
                pace = template.pace + Clamp(bonusPoints[0], 0, 3),
                shooting = template.shooting + Clamp(bonusPoints[1], 0, 3),
                passing = template.passing + Clamp(bonusPoints[2], 0, 3),
                dribbling = template.dribbling + Clamp(bonusPoints[3], 0, 3),
                defending = template.defending + Clamp(bonusPoints[4], 0, 3),
                physical = template.physical + Clamp(bonusPoints[5], 0, 3),
            };

            return player;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
