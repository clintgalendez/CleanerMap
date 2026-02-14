using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace CleanerMap;

internal static unsafe class MapMarkerFilter
{
    private const byte HiddenFlag = 1;

    public static void Apply(AgentMap* agentMap, bool hideSidequests)
    {
        var first = agentMap->EventMarkers.First;
        var last = agentMap->EventMarkers.Last;

        while (first != last)
        {
            var iconId = first->IconId;

            if (QuestIconCategories.IsMsqOrFeature(iconId))
            {
                first->Flags = (byte)(first->Flags & ~HiddenFlag);
            }
            else if (QuestIconCategories.IsSideQuest(iconId))
            {
                if (hideSidequests)
                {
                    first->Flags = (byte)(first->Flags | HiddenFlag);
                }
                else
                {
                    first->Flags = (byte)(first->Flags & ~HiddenFlag);
                }
            }

            first++;
        }
    }
}