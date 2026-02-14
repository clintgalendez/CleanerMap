namespace CleanerMap;

internal static class QuestIconCategories
{
    private static readonly HashSet<uint> MsqQuestIcons =
    [
        71001, 71002, 71003, 71004, 71005, 71006,
        71011, 71012, 71013, 71014, 71015, 71016,
    ];

    private static readonly HashSet<uint> FeatureQuestIcons =
    [
        71141, 71142, 71143, 71145, 71146,
        71151, 71152, 71153, 71155, 71156,
    ];

    private static readonly HashSet<uint> SideQuestIcons =
    [
        71021, 71022, 71023, 71024, 71025, 71026,
        71031, 71032, 71033, 71034, 71035, 71036,
    ];

    public static bool IsMsqOrFeature(uint iconId) =>
        MsqQuestIcons.Contains(iconId) || FeatureQuestIcons.Contains(iconId);

    public static bool IsSideQuest(uint iconId) => SideQuestIcons.Contains(iconId);
}