using System.Net.Http.Json;
using DanceStudioBlazor.Models;

namespace DanceStudioBlazor.Services;

public interface IBookingService
{
    Task<List<Booking>> GetMyBookingsAsync();
    Task<Booking?> GetBookingByIdAsync(int id);
    Task<bool> CreateBookingAsync(int scheduleItemId);
    Task<bool> CancelBookingAsync(int bookingId);
}

public class BookingService : IBookingService
{
    private readonly HttpClient _httpClient;
    private readonly IAuthService _authService;
    private readonly string _baseUrl = "https://localhost:7027/api";

    public BookingService(HttpClient httpClient, IAuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<Booking>> GetMyBookingsAsync()
    {
        try
        {
            // Используем HttpClient, который уже настроен с токеном авторизации
            // Токен должен быть установлен в AuthService при входе
            var response = await _httpClient.GetAsync($"{_baseUrl}/bookings");
            
            if (response.IsSuccessStatusCode)
            {
                var bookings = await response.Content.ReadFromJsonAsync<List<Booking>>();
                return bookings ?? new List<Booking>();
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка API при получении бронирований: {response.StatusCode} - {errorContent}");
                return new List<Booking>();
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Ошибка HTTP при получении бронирований: {ex.Message}");
            throw new Exception($"Не удалось подключиться к серверу. Проверьте, что API запущен на {_baseUrl}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении бронирований: {ex.Message}");
            throw new Exception($"Произошла ошибка при загрузке данных: {ex.Message}");
        }
    }

    public async Task<Booking?> GetBookingByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<Booking>($"{_baseUrl}/bookings/{id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении бронирования: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> CreateBookingAsync(int scheduleItemId)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/bookings", new { ScheduleItemId = scheduleItemId });
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при создании бронирования: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> CancelBookingAsync(int bookingId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/bookings/{bookingId}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при отмене бронирования: {ex.Message}");
            return false;
        }
    }
}

