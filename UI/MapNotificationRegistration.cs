using ArenaOverhaul.Data;

using SandBox.View.Map;

using TaleWorlds.ScreenSystem;

namespace ArenaOverhaul.UI;

// AOR-FEATURE: Grand / Kingdom Tournament popups on the map | gate: always | Event: ScreenManager.OnPushScreen, tells the game's map notification list about the mod's popup
// The game adds the pending notifications of a save only after the map screen was pushed (SandBoxGameManager.OnLoadFinished), so the type is known in time.
// Every campaign and every loaded save has a new map screen with a new type list: never register only once.
internal static class MapNotificationRegistration
{
    internal static void Enable()
    {
        ScreenManager.OnPushScreen += OnPushScreen;
    }

    internal static void Disable()
    {
        ScreenManager.OnPushScreen -= OnPushScreen;
    }

    private static void OnPushScreen(ScreenBase pushedScreen)
    {
        if (pushedScreen is not MapScreen { MapNotificationView: { } view }) return;
        view.RegisterMapNotificationType(typeof(GrandTournamentMapNotification), typeof(GrandTournamentMapNotificationVM));
    }
}
