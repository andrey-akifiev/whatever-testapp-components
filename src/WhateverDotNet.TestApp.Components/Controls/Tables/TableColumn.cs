using System.ComponentModel;

namespace WhateverDotNet.TestApp.Components.Controls;

public class TableColumn : INotifyPropertyChanged
{
    private string? _displayName;
    private string? _subtitle;
    private double _width;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name { get; init; }

    public string DisplayName
    {
        get => _displayName ?? Name;
        set
        {
            if (_displayName == value)
            {
                return;
            }

            _displayName = value;
            OnPropertyChanged(nameof(DisplayName));
        }
    }

    /// <summary>
    /// Optional second line under <see cref="DisplayName"/>. Hidden when null or empty.
    /// </summary>
    public string? Subtitle
    {
        get => _subtitle;
        set
        {
            if (_subtitle == value)
            {
                return;
            }

            _subtitle = value;
            OnPropertyChanged(nameof(Subtitle));
        }
    }

    /// <summary>
    /// Calculated width for this column, set by EditableTable.
    /// </summary>
    public double Width
    {
        get => _width;
        set
        {
            if (Equals(_width, value))
            {
                return;
            }

            _width = value;
            OnPropertyChanged(nameof(Width));
        }
    }

    private void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}