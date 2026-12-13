using System.Windows;

namespace WhateverDotNet.TestApp.Components.Controls;

public class ShuffleIconButton : BaseIconButton
{
    static ShuffleIconButton()
    {
        DefaultStyleKeyProperty
            .OverrideMetadata(
                typeof(ShuffleIconButton),
                new FrameworkPropertyMetadata(typeof(ShuffleIconButton)));
    }
}
