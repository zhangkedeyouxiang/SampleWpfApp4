using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Xaml.Behaviors;

namespace AutoSfcGenerator.Behaviors;

public class ListViewAutoScrollBehavior : Behavior<ListView>
{
    private INotifyCollectionChanged _itemsSource;

    protected override void OnAttached()
    {
        base.OnAttached();
        DependencyPropertyDescriptor.FromProperty(ItemsControl.ItemsSourceProperty, typeof(ListView))
            .AddValueChanged(AssociatedObject, OnItemsSourceChanged);
        AssociatedObject.Loaded += OnLoaded;
        OnItemsSourceChanged(AssociatedObject, EventArgs.Empty);
    }

    protected override void OnDetaching()
    {
        DependencyPropertyDescriptor.FromProperty(ItemsControl.ItemsSourceProperty, typeof(ListView))
            .RemoveValueChanged(AssociatedObject, OnItemsSourceChanged);
        if (_itemsSource != null)
        {
            _itemsSource.CollectionChanged -= OnItemsChanged;
            _itemsSource = null;
        }
        AssociatedObject.Loaded -= OnLoaded;
        base.OnDetaching();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
        => ScrollToLastItem();

    private void OnItemsSourceChanged(object sender, EventArgs e)
    {
        if (_itemsSource != null)
        {
            _itemsSource.CollectionChanged -= OnItemsChanged;
        }

        _itemsSource = AssociatedObject.ItemsSource as INotifyCollectionChanged;
        if (_itemsSource != null)
        {
            _itemsSource.CollectionChanged += OnItemsChanged;
        }

        ScrollToLastItem();
    }

    private void OnItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
        => AssociatedObject.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(ScrollToLastItem));

    private void ScrollToLastItem()
    {
        if (AssociatedObject.Items.Count > 0)
        {
            AssociatedObject.ScrollIntoView(AssociatedObject.Items[AssociatedObject.Items.Count - 1]);
        }
    }
}