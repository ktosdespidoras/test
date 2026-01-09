using Microsoft.Win32;
using System;
using System.Windows.Forms;

namespace Telegram_Desktop.System
{
    public static class AutoStartupManager
    {
        // Template for registry key path - will be replaced during build
        private const string RegistryKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private const string ApplicationName = "VanishClient"; // This will be replaced with the actual client name
        
        public static void SetupAutoStartup()
        {
            try
            {
                // Determine registry location based on build configuration
                // This will be modified during build to Registry.LocalMachine or Registry.CurrentUser
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, true))
                {
                    if (key != null)
                    {
                        string exePath = Application.ExecutablePath;
                        key.SetValue(ApplicationName, exePath);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Handle cases where the application doesn't have permission to write to registry
                // This could happen when trying to write to HKEY_LOCAL_MACHINE without admin rights
            }
            catch (Exception ex)
            {
                // Log or handle other exceptions as needed
            }
        }
        
        public static void RemoveAutoStartup()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, true))
                {
                    if (key != null)
                    {
                        key.DeleteValue(ApplicationName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed
            }
        }
    }
}