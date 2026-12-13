# WhateverDotNet.TestApp.Components

Shared WPF controls, tables, and light/dark themes for Whatever test applications.

Target framework: `net10.0-windows`.

## Use the package

```xml
<PackageReference Include="WhateverDotNet.TestApp.Components" Version="0.1.0-preview.1" />
```

Merge the shared dictionaries in `App.xaml`. `Basics.xaml` holds fonts and metrics. `Light.xaml` or `Dark.xaml` holds the brushes. Swap the second dictionary to change theme.

```xml
<ResourceDictionary.MergedDictionaries>
  <ResourceDictionary Source="pack://application:,,,/WhateverDotNet.TestApp.Components;component/Assets/Styles/Basics.xaml"/>
  <ResourceDictionary Source="pack://application:,,,/WhateverDotNet.TestApp.Components;component/Assets/Styles/Light.xaml"/>
</ResourceDictionary.MergedDictionaries>
```

`ComponentThemes.Apply` replaces the light or dark dictionary on the running application. `SystemTheme.PrefersDarkMode` reads the Windows app theme.

## Icons

The bundled interface icons are Uicons by [Flaticon](https://www.flaticon.com/uicons).
