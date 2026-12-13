using System.Windows;
using System.Windows.Controls.Primitives;

namespace WhateverDotNet.TestApp.Components.Controls;

public class DarkModeToggleButton : ToggleButton
{
    static DarkModeToggleButton()
    {
        DefaultStyleKeyProperty
            .OverrideMetadata(
                typeof(DarkModeToggleButton),
                new FrameworkPropertyMetadata(typeof(DarkModeToggleButton)));
    }
}
