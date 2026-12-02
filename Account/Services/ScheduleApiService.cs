using Account.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace Account.Services;

public class ScheduleApiService(HttpClient httpClient)
{
    public async Task<List<LessonDto>> GetSchedule(Dictionary<string, string> filterParams)
    {
        var requestUri = QueryHelpers.AddQueryString("Schedule", filterParams);
        Console.WriteLine(requestUri);
        return await httpClient.GetFromJsonAsync<List<LessonDto>>(requestUri) ?? [];
    }
}
