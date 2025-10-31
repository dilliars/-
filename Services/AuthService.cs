using System.Net.Http.Json;
using System.Net.Http.Headers;
using DanceStudioBlazor.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace DanceStudioBlazor.Services;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task LogoutAsync();
    Task InitializeAsync();
    bool IsAuthenticated { get; }
    ApplicationUser? CurrentUser { get; }
    event Action? OnAuthenticationStateChanged;
}

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private readonly string _baseUrl = "https://localhost:7027/api"; // Замените на ваш URL API
    
    private const string TokenKey = "auth_token";
    private const string UserKey = "auth_user";
    
    public bool IsAuthenticated { get; private set; }
    public ApplicationUser? CurrentUser { get; private set; }
    public event Action? OnAuthenticationStateChanged;

    public AuthService(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);
            var userJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", UserKey);
            
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(userJson))
            {
                var user = JsonSerializer.Deserialize<ApplicationUser>(userJson);
                if (user != null)
                {
                    IsAuthenticated = true;
                    CurrentUser = user;
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", token);
                    OnAuthenticationStateChanged?.Invoke();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при инициализации авторизации: {ex.Message}");
        }
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/auth/login", request);
            
            if (response.IsSuccessStatusCode)
            {
                // Десериализуем ответ API (AuthResponseDto) в плоскую структуру
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiAuthResponseDto>();
                if (apiResponse != null)
                {
                    // Преобразуем в ApplicationUser
                    var user = new ApplicationUser
                    {
                        Email = apiResponse.Email,
                        FirstName = apiResponse.FirstName,
                        LastName = apiResponse.LastName,
                        Role = apiResponse.Role,
                        UserName = apiResponse.Email // Используем email как UserName
                    };
                    
                    // Сохраняем токен и пользователя в localStorage
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, apiResponse.Token);
                    var userJson = JsonSerializer.Serialize(user);
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserKey, userJson);
                    
                    // Устанавливаем состояние
                    IsAuthenticated = true;
                    CurrentUser = user;
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", apiResponse.Token);
                    
                    OnAuthenticationStateChanged?.Invoke();
                    
                    return new AuthResponse
                    {
                        Token = apiResponse.Token,
                        User = user,
                        ExpiresAt = DateTime.UtcNow.AddHours(1) // Примерное время истечения
                    };
                }
            }
            
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при входе: {ex.Message}");
            return null;
        }
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/auth/register", request);
            
            if (response.IsSuccessStatusCode)
            {
                // Десериализуем ответ API (AuthResponseDto) в плоскую структуру
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiAuthResponseDto>();
                if (apiResponse != null)
                {
                    // Преобразуем в ApplicationUser
                    var user = new ApplicationUser
                    {
                        Email = apiResponse.Email,
                        FirstName = apiResponse.FirstName,
                        LastName = apiResponse.LastName,
                        Role = apiResponse.Role, // Используем роль из ответа API
                        UserName = apiResponse.Email // Используем email как UserName
                    };
                    
                    // Сохраняем токен и пользователя в localStorage
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, apiResponse.Token);
                    var userJson = JsonSerializer.Serialize(user);
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserKey, userJson);
                    
                    // Устанавливаем состояние
                    IsAuthenticated = true;
                    CurrentUser = user;
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", apiResponse.Token);
                    
                    OnAuthenticationStateChanged?.Invoke();
                    
                    return new AuthResponse
                    {
                        Token = apiResponse.Token,
                        User = user,
                        ExpiresAt = DateTime.UtcNow.AddHours(1) // Примерное время истечения
                    };
                }
            }
            
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при регистрации: {ex.Message}");
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await _httpClient.PostAsync($"{_baseUrl}/auth/logout", null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при выходе: {ex.Message}");
        }
        finally
        {
            // Удаляем данные из localStorage
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserKey);
            
            // Очищаем состояние
            IsAuthenticated = false;
            CurrentUser = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
            
            OnAuthenticationStateChanged?.Invoke();
        }
    }
}

// DTOs для API
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; } = false;
}

public class RegisterRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string Role { get; set; } = "Ученик";
}

// DTO для ответа от API (соответствует AuthResponseDto на сервере)
public class ApiAuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

// Клиентский AuthResponse с преобразованным User
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = new();
    public DateTime ExpiresAt { get; set; }
}





