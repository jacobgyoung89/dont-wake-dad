public enum Remark { Stir, Suspect, Rise, Investigate, Search, Alarm, Chase, Lost, Empty, Return, Caught, Television }

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class DadLines
{
    public const int Count = 25;
    public static readonly string[] Text = {
        "Mmm... what?", "Was that the cat?", // Stir
        "I swear I heard something.", "That had better be the pipes.", // Suspect
        "You've gotta be kidding me.", "Oh, my knees.", // Rise
        "Somebody better not be downstairs.", "Who's up?", // Investigate
        "I know I heard something.", "Come on. Show yourself.", // Search
        "Who needs a microwave at three?", "Was that the microwave?", // Alarm
        "Hold it right there!", "Back to bed. Now.", // Chase
        "Where'd you go?", "You were right here.", // Lost
        "Must be the house settling.", "Great. Now I need a snack.", // Empty
        "I've gotta be up in four hours.", "I'm too old for this.", // Return
        "Tomorrow, you're mowing the lawn.", "Nice try. You're grounded.", "Cookies? At three? Seriously?", // Caught
        "Is that the television?", "Somebody better not be playing video games."
    };
}
