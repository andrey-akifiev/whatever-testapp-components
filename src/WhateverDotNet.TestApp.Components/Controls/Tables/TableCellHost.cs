using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace WhateverDotNet.TestApp.Components.Controls;

/// <summary>
/// Presents the cell object for the current <see cref="EditableTable"/> column.
/// Place it in <see cref="EditableTable.DefaultCellTemplate"/>. Its data context is the row,
/// and <see cref="CellTemplate"/> is applied to the object returned by <see cref="IEditableTableRow.GetCell"/>.
/// </summary>
public class TableCellHost : ContentControl
{
    public static readonly DependencyProperty CellTemplateProperty =
        DependencyProperty.Register(
            nameof(CellTemplate),
            typeof(DataTemplate),
            typeof(TableCellHost),
            new PropertyMetadata(null, OnInputsChanged));

    private static readonly DependencyProperty ColumnSourceProperty =
        DependencyProperty.Register(
            nameof(ColumnSource),
            typeof(TableColumn),
            typeof(TableCellHost),
            new PropertyMetadata(null, OnInputsChanged));

    public TableCellHost()
    {
        SetBinding(ColumnSourceProperty, new Binding
        {
            Path = new PropertyPath("(0)", EditableTable.ColumnProperty),
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(ContentPresenter), 1),
        });
        Loaded += (_, _) => Refresh();
        DataContextChanged += (_, _) => Refresh();
    }

    public DataTemplate? CellTemplate
    {
        get => GetValue(CellTemplateProperty) as DataTemplate;
        set => SetValue(CellTemplateProperty, value);
    }

    private TableColumn? ColumnSource
    {
        get => GetValue(ColumnSourceProperty) as TableColumn;
    }

    private static void OnInputsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((TableCellHost)d).Refresh();
    }

    private void Refresh()
    {
        var column = ColumnSource;
        if (column == null || string.IsNullOrEmpty(column.Name) || DataContext is not IEditableTableRow row)
        {
            Content = null;
            ContentTemplate = null;
            return;
        }

        Content = row.GetCell(column.Name);
        ContentTemplate = CellTemplate;
    }
}
