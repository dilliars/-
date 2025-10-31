using System.Net.Http.Json;
using System.Net.Http.Headers;
using DanceStudioBlazor.Models;
using Microsoft.JSInterop;

namespace DanceStudioBlazor.Services;

public interface IAdminService
{
    // DanceStyles
    Task<bool> CreateDanceStyleAsync(DanceStyle style);
    Task<bool> UpdateDanceStyleAsync(DanceStyle style);
    Task<bool> DeleteDanceStyleAsync(int id);
    Task<List<DanceStyle>> GetAllDanceStylesAsync();
    
    // Tariffs
    Task<bool> CreateTariffAsync(Tariff tariff);
    Task<bool> UpdateTariffAsync(Tariff tariff);
    Task<bool> DeleteTariffAsync(int id);
    Task<List<Tariff>> GetAllTariffsAsync();
    
    // Promotions
    Task<bool> CreatePromotionAsync(Promotion promotion);
    Task<bool> UpdatePromotionAsync(Promotion promotion);
    Task<bool> DeletePromotionAsync(int id);
    Task<List<Promotion>> GetAllPromotionsAsync();
    
    // ScheduleItems
    Task<bool> CreateScheduleItemAsync(ScheduleItem item);
    Task<bool> UpdateScheduleItemAsync(ScheduleItem item);
    Task<bool> DeleteScheduleItemAsync(int id);
    Task<List<ScheduleItem>> GetAllScheduleItemsAsync();
    
    // Users
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(string id);
    Task<bool> CreateUserAsync(CreateUserRequest request);
    Task<bool> UpdateUserAsync(string id, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(string id);
    Task<bool> ResetUserPasswordAsync(string id, string newPassword);
}

public class AdminService : IAdminService
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private readonly string _baseUrl = "https://localhost:7027/api";
    private const string TokenKey = "auth_token";

    public AdminService(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
    }

    private async Task SetAuthorizationHeaderAsync()
    {
        try
        {
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }
        catch
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }

    // DanceStyles CRUD
    public async Task<List<DanceStyle>> GetAllDanceStylesAsync()
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.GetAsync($"{_baseUrl}/dancestyles");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<DanceStyle>>() ?? new List<DanceStyle>();
            }
            return new List<DanceStyle>();
        }
        catch
        {
            return new List<DanceStyle>();
        }
    }

    public async Task<bool> CreateDanceStyleAsync(DanceStyle style)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/dancestyles", style);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateDanceStyleAsync(DanceStyle style)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/dancestyles/{style.Id}", style);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteDanceStyleAsync(int id)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/dancestyles/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // Tariffs CRUD
    public async Task<List<Tariff>> GetAllTariffsAsync()
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.GetAsync($"{_baseUrl}/tariffs");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Tariff>>() ?? new List<Tariff>();
            }
            return new List<Tariff>();
        }
        catch
        {
            return new List<Tariff>();
        }
    }

    public async Task<bool> CreateTariffAsync(Tariff tariff)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/tariffs", tariff);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateTariffAsync(Tariff tariff)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/tariffs/{tariff.Id}", tariff);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteTariffAsync(int id)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/tariffs/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // Promotions CRUD
    public async Task<List<Promotion>> GetAllPromotionsAsync()
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.GetAsync($"{_baseUrl}/promotions/all");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Promotion>>() ?? new List<Promotion>();
            }
            return new List<Promotion>();
        }
        catch
        {
            return new List<Promotion>();
        }
    }

    public async Task<bool> CreatePromotionAsync(Promotion promotion)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/promotions", promotion);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdatePromotionAsync(Promotion promotion)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/promotions/{promotion.Id}", promotion);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeletePromotionAsync(int id)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/promotions/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // ScheduleItems CRUD
    public async Task<List<ScheduleItem>> GetAllScheduleItemsAsync()
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.GetAsync($"{_baseUrl}/scheduleitems");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ScheduleItem>>() ?? new List<ScheduleItem>();
            }
            return new List<ScheduleItem>();
        }
        catch
        {
            return new List<ScheduleItem>();
        }
    }

    public async Task<bool> CreateScheduleItemAsync(ScheduleItem item)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/scheduleitems", item);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка создания расписания: {response.StatusCode} - {errorContent}");
            }
            
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Исключение при создании расписания: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateScheduleItemAsync(ScheduleItem item)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/scheduleitems/{item.Id}", item);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка обновления расписания: {response.StatusCode} - {errorContent}");
            }
            
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Исключение при обновлении расписания: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteScheduleItemAsync(int id)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/scheduleitems/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // Users CRUD
    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.GetAsync($"{_baseUrl}/users");
            
            if (response.IsSuccessStatusCode)
            {
                var users = await response.Content.ReadFromJsonAsync<List<UserDto>>() ?? new List<UserDto>();
                Console.WriteLine($"Загружено пользователей: {users.Count}");
                return users;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка загрузки пользователей: {response.StatusCode} - {errorContent}");
            }
            
            return new List<UserDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Исключение при загрузке пользователей: {ex.Message}");
            return new List<UserDto>();
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(string id)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.GetAsync($"{_baseUrl}/users/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserDto>();
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateUserAsync(CreateUserRequest request)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/users", request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(string id, UpdateUserRequest request)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/users/{id}", request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/users/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ResetUserPasswordAsync(string id, string newPassword)
    {
        try
        {
            await SetAuthorizationHeaderAsync();
            var request = new { NewPassword = newPassword };
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/users/{id}/reset-password", request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "Ученик";
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "Ученик";
}

public class UpdateUserRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
}


