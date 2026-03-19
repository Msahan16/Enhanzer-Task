using Microsoft.AspNetCore.Mvc;
using EnhanzerAPI.Data;
using EnhanzerAPI.Models;
using System.Net.Http;
using System.Text.Json;

namespace EnhanzerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly EnhanzerDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AuthController> _logger;

        public AuthController(EnhanzerDbContext context, IHttpClientFactory httpClientFactory, ILogger<AuthController> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiUrl = "https://ez-staging-api.azurewebsites.net/api/External_Api/POS_Api/Invoke";
                
                var apiRequest = new
                {
                    API_Action = "GetLoginData",
                    Device_Id = "D001",
                    Sync_Time = "",
                    Company_Code = loginRequest.Email,
                    API_Body = new
                    {
                        Username = loginRequest.Email,
                        Pw = loginRequest.Password
                    }
                };

                var jsonContent = new StringContent(
                    JsonSerializer.Serialize(apiRequest),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await client.PostAsync(apiUrl, jsonContent);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var jsonDoc = JsonDocument.Parse(responseContent);
                    var root = jsonDoc.RootElement;

                    if (root.TryGetProperty("User_Locations", out var locationsElement))
                    {
                        // Clear existing locations for this user
                        _context.LocationDetails.RemoveRange(_context.LocationDetails);
                        await _context.SaveChangesAsync();

                        // Save new locations
                        foreach (var location in locationsElement.EnumerateArray())
                        {
                            var locationDetail = new LocationDetail
                            {
                                LocationCode = location.GetProperty("Location_Code").GetString() ?? string.Empty,
                                LocationName = location.GetProperty("Location_Name").GetString() ?? string.Empty
                            };
                            _context.LocationDetails.Add(locationDetail);
                        }

                        await _context.SaveChangesAsync();

                        return Ok(new { success = true, message = "Login successful" });
                    }
                }

                return Unauthorized(new { success = false, message = "Invalid credentials" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login error: {ex.Message}");
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
