namespace AIS.WebApi.Services;

public class GreetingService
{
    public string GetGreeting(DateTime? now = null)
    {
        var time = now ?? DateTime.Now;
        var minutes = time.Hour * 60 + time.Minute;

        if (minutes >= 8 * 60 + 30 && minutes < 12 * 60) return "Доброе утро";
        if (minutes >= 12 * 60 && minutes < 18 * 60) return "Добрый день";
        if (minutes >= 18 * 60 && minutes <= 19 * 60 + 50) return "Добрый вечер";
        return "Здравствуйте";
    }
}
