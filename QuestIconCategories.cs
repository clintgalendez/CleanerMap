namespace CleanerMap;

internal static class QuestIconCategories
{
    private static readonly HashSet<uint> MsqQuestIcons =
    [
        70901, 70902, 70903, 70904, 70905, 70906,
        70911, 70912, 70913, 70914, 70915, 70916,
        71001, 71002, 71003, 71004, 71005, 71006,
        71011, 71012, 71013, 71014, 71015, 71016,
    ];

    private static readonly HashSet<uint> FeatureQuestIcons =
    [
        71041, 71042, 71043, 71045, 71046,
        71051, 71052, 71053, 71055, 71056,
        71141, 71142, 71143, 71145, 71146,
        71151, 71152, 71153, 71155, 71156,
    ];

    private static readonly HashSet<uint> SideQuestIcons =
    [
        70921, 70922, 70923, 70924, 70925, 70926,
        70931, 70932, 70933, 70934, 70935, 70936,
        71021, 71022, 71023, 71024, 71025, 71026,
        71031, 71032, 71033, 71034, 71035, 71036,
    ];

    public static bool IsMsqOrFeature(uint iconId) =>
        MsqQuestIcons.Contains(iconId) || FeatureQuestIcons.Contains(iconId);

    public static bool IsSideQuest(uint iconId) => SideQuestIcons.Contains(iconId);
}