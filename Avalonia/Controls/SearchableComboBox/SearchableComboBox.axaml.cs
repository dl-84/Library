using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Controls.SearchableComboBox.Utils;

namespace Controls.SearchableComboBox;

/// <inheritdoc/>
public partial class SearchableComboBox : ComboBox
{
    private TextBox? _searchBox;
    private Border? _searchClearButton;
    private Path? _searchIcon;

    public SearchableComboBox()
    {
        InitializeComponent();
        AddHandler(KeyDownEvent, OnTunnelKeyDown, RoutingStrategies.Tunnel);
        DropDownOpened += OnDropDownOpened;
    }

    public Func<object, string>? SearchTextSelector { get; set; }

    protected override Type StyleKeyOverride => typeof(ComboBox);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _searchBox = e.NameScope.Find<TextBox>(Constants.SearchBoxName);
        _searchClearButton = e.NameScope.Find<Border>(Constants.SearchClearButtonName);
        _searchIcon = e.NameScope.Find<Path>(Constants.SearchIconName);

        if (_searchBox is not null)
        {
            _searchBox.KeyDown += OnSearchKeyDown;
            _searchBox.TextChanged += OnSearchTextChanged;
        }

        if (_searchClearButton is not null)
        {
            _searchClearButton.PointerPressed += OnSearchClearPressed;
        }
    }

    private void ApplyFilter()
    {
        string filter = _searchBox?.Text ?? string.Empty;
        int index = 0;

        foreach (object? item in Items)
        {
            if (item is not null && ContainerFromIndex(index) is { } container)
            {
                container.IsVisible = MatchesSearch(item, filter);
            }

            index++;
        }
    }

    private ComboBoxItem? GetFirstVisibleContainer()
    {
        for (int index = 0; index < ItemCount; index++)
        {
            if (ContainerFromIndex(index) is ComboBoxItem { IsVisible: true } container)
            {
                return container;
            }
        }

        return null;
    }

    private bool MatchesSearch(object item, string filter)
    {
        string text = SearchTextSelector?.Invoke(item) ?? item.ToString() ?? string.Empty;

        return filter
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .All(token => text.Contains(token, StringComparison.OrdinalIgnoreCase));
    }

    private void OnDropDownOpened(object? sender, EventArgs e)
    {
        TextBox? searchBox = _searchBox;

        if (searchBox is null)
        {
            return;
        }

        searchBox.Text = string.Empty;
        ApplyFilter();
        Dispatcher.UIThread.Post(() => searchBox.Focus(), DispatcherPriority.Input);
    }

    private void OnSearchClearPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_searchBox is null)
        {
            return;
        }

        _searchBox.Text = string.Empty;
        _searchBox.Focus();
        e.Handled = true;
    }

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        ComboBoxItem? firstVisible = GetFirstVisibleContainer();

        if (e.Key == Key.Down && firstVisible is not null)
        {
            firstVisible.Focus(NavigationMethod.Directional);
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && firstVisible?.DataContext is { } item)
        {
            SelectedItem = item;
            IsDropDownOpen = false;
            e.Handled = true;
        }
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        bool hasText = !string.IsNullOrEmpty(_searchBox?.Text);

        _searchIcon?.IsVisible = !hasText;
        _searchClearButton?.IsVisible = hasText;

        ApplyFilter();
    }

    private void OnTunnelKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Up && IsDropDownOpen && e.Source is ComboBoxItem item && item == GetFirstVisibleContainer())
        {
            _searchBox?.Focus();
            e.Handled = true;
        }
    }
}
