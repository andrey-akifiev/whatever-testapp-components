namespace WhateverDotNet.TestApp.Components.Controls;

/// <summary>
/// Row that can supply a cell object for a <see cref="TableColumn"/> name.
/// <see cref="TableCellHost"/> shows that object with the caller's cell template.
/// </summary>
public interface IEditableTableRow
{
    object? GetCell(string columnName);
}
