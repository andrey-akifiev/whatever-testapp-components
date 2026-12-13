using System.Windows;

namespace WhateverDotNet.TestApp.Components.Controls;

public class OpenIconButton : BaseIconButton
{
    static OpenIconButton()
    {
        DefaultStyleKeyProperty
            .OverrideMetadata(
                typeof(OpenIconButton),
                new FrameworkPropertyMetadata(typeof(OpenIconButton)));
    }
}
