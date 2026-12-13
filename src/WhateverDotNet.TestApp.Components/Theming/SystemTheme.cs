using Microsoft.Win32;

namespace WhateverDotNet.TestApp.Components.Theming;

public static class SystemTheme
{
    public static bool PrefersDarkMode()
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        using var key = Registry.CurrentUser.OpenSubKey(
            @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return key?.GetValue("AppsUseLightTheme") is int useLightTheme && useLightTheme == 0;
    }
}
