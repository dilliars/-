using System.Net.Http.Json;
using DanceStudioBlazor.Models;

namespace DanceStudioBlazor.Services;

public interface IDanceStyleService
{
    Task<List<DanceStyle>> GetDanceStylesAsync();
    Task<DanceStyle?> GetDanceStyleByIdAsync(int id);
}

public class DanceStyleService : IDanceStyleService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "https://localhost:7027/api";

    public DanceStyleService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        // Если HttpClient не имеет BaseAddress, используем полный URL
        if (_httpClient.BaseAddress == null && !string.IsNullOrEmpty(_baseUrl))
        {
            // Используем _baseUrl напрямую в методах
        }
    }

    public async Task<List<DanceStyle>> GetDanceStylesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/dancestyles");
            
            if (response.IsSuccessStatusCode)
            {
                var styles = await response.Content.ReadFromJsonAsync<List<DanceStyle>>();
                return styles ?? new List<DanceStyle>();
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка API при получении стилей танцев: {response.StatusCode} - {errorContent}");
                return new List<DanceStyle>();
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Ошибка HTTP при получении стилей танцев: {ex.Message}");
            throw new Exception($"Не удалось подключиться к серверу. Проверьте, что API запущен на {_baseUrl}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении стилей танцев: {ex.Message}");
            throw new Exception($"Произошла ошибка при загрузке данных: {ex.Message}");
        }
    }

    public async Task<DanceStyle?> GetDanceStyleByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<DanceStyle>($"{_baseUrl}/dancestyles/{id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении стиля танца: {ex.Message}");
            return null;
        }
    }
}





