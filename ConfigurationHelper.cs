using System;
using System.IO;
using System.Text.Json;

namespace Hotel_Management_System
{
    /// <summary>
    /// Helper class for managing application configuration
    /// </summary>
    public static class ConfigurationHelper
    {
        private static AppSettings? _settings;
        private static readonly object _lock = new object();

        /// <summary>
        /// Gets the application settings
        /// </summary>
        public static AppSettings Settings
        {
            get
            {
                if (_settings == null)
                {
                    lock (_lock)
                    {
                        if (_settings == null)
                        {
                            _settings = LoadSettings();
                        }
                    }
                }
                return _settings;
            }
        }

        /// <summary>
        /// Loads settings from appsettings.json
        /// </summary>
        private static AppSettings LoadSettings()
        {
            try
            {
                // Try to load from environment-specific file first
                string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
                string fileName = $"appsettings.{environment}.json";
                
                if (!File.Exists(fileName))
                {
                    fileName = "appsettings.json";
                }

                if (File.Exists(fileName))
                {
                    string json = File.ReadAllText(fileName);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    return JsonSerializer.Deserialize<AppSettings>(json, options) ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                // Log error and return default settings
                System.Diagnostics.Debug.WriteLine($"Error loading configuration: {ex.Message}");
            }

            // Return default settings if file loading fails
            return new AppSettings();
        }

        /// <summary>
        /// Gets the connection string
        /// </summary>
        public static string GetConnectionString()
        {
            return Settings.ConnectionStrings?.DefaultConnection ?? 
                   "Data Source=localhost;Initial Catalog=hoteldb;Integrated Security=True;TrustServerCertificate=True";
        }

        /// <summary>
        /// Gets admin credentials
        /// </summary>
        public static (string username, string password) GetAdminCredentials()
        {
            return (Settings.Authentication?.AdminUsername ?? "admin", 
                    Settings.Authentication?.AdminPassword ?? "admin");
        }

        /// <summary>
        /// Gets base price for bookings
        /// </summary>
        public static decimal GetBasePrice()
        {
            return Settings.Application?.BasePrice ?? 20;
        }
    }

    /// <summary>
    /// Application settings model
    /// </summary>
    public class AppSettings
    {
        public ConnectionStrings? ConnectionStrings { get; set; }
        public Authentication? Authentication { get; set; }
        public Database? Database { get; set; }
        public Application? Application { get; set; }
    }

    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; } = string.Empty;
    }

    public class Authentication
    {
        public string AdminUsername { get; set; } = string.Empty;
        public string AdminPassword { get; set; } = string.Empty;
    }

    public class Database
    {
        public string Name { get; set; } = string.Empty;
        public string Server { get; set; } = string.Empty;
    }

    public class Application
    {
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public decimal BasePrice { get; set; } = 20;
    }
}
