using System.Windows;

namespace WhateverDotNet.TestApp.Components.Theming;

public enum ComponentTheme
{
    Light,
    Dark,
}

public static class ComponentThemes
{
    public static void Apply(Application application, ComponentTheme theme)
    {
        var dictionaries = application.Resources.MergedDictionaries;
        var replacement = new ResourceDictionary
        {
            Source = ThemeUri(theme),
        };

        for (var index = 0; index < dictionaries.Count; index++)
        {
            if (IsThemeDictionary(dictionaries[index]))
            {
                dictionaries[index] = replacement;
                return;
            }
        }

        dictionaries.Add(replacement);
    }

    private static bool IsThemeDictionary(ResourceDictionary dictionary)
    {
        var source = dictionary.Source?.OriginalString;
        if (string.IsNullOrEmpty(source))
        {
            return false;
        }

        return source.EndsWith("Light.xaml", StringComparison.OrdinalIgnoreCase)
            || source.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase);
    }

    private static Uri ThemeUri(ComponentTheme theme)
    {
        var file = theme == ComponentTheme.Dark ? "Dark.xaml" : "Light.xaml";
        return new Uri(
            $"pack://application:,,,/WhateverDotNet.TestApp.Components;component/Assets/Styles/{file}",
            UriKind.Absolute);
    }
}
