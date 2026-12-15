namespace DnDGen.DungeonGen.Tables
{
    internal static class DataIndexConstants
    {
        internal static class DoorData
        {
            public const int Descriptions = 0;
            public const int HasTrap = 1;
            public const int StuckDC = 2;
            public const int LockedDC = 3;
            public const int IsSpecial = 4;
            public const int DcBonus = 5;
            public const int WoodenMagicReinforcementDc = 6;
            public const int NonWoodenMagicReinforcementDc = 7;
        }

        internal static class StairsData
        {
            public const int Descriptions = 0;
            public const int HasChamber = 1;
            public const int LevelChange = 2;
            public const int DeadEndChance = 3;
            public const int ChuteLevels = 4;
        }

        internal static class AreaContentsData
        {
            public const int Contents = 0;
            public const int HasFeatures = 1;
        }

        internal static class FeatureQuantityData
        {
            public const int MinorFeatureQuantity = 0;
            public const int MajorFeatureQuantity = 1;
        }

        internal static class ExitData
        {
            public const int Type = 0;
            public const int AreaSizeThreshold = 1;
            public const int Quantity = 2;
        }

        internal static class SpecialAreaSizeData
        {
            public const int Size = 0;
            public const int RollAgain = 1;
        }

        internal static class CaveData
        {
            public const int Contents = 0;
            public const int Length = 1;
            public const int Width = 2;
            public const int HasSecondCavern = 3;
            public const int SecondCavernLength = 4;
            public const int SecondCavernWidth = 5;
            public const int SecondCavernContents = 6;
        }

        internal static class AreaData
        {
            public const int Type = 0;
            public const int Descriptions = 1;
            public const int Contents = 2;
            public const int Length = 3;
            public const int Width = 4;
        }

        internal static class TrapData
        {
            public const int Name = 0;
            public const int Descriptions = 1;
            public const int ChallengeRating = 2;
            public const int SearchDC = 3;
            public const int DisableDeviceDC = 4;
        }
    }
}
