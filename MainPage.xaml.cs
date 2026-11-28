namespace CV2FocusCrash;

public partial class MainPage : ContentPage
{
	int _generation;

	public MainPage()
	{
		InitializeComponent();
		ItemsList.ItemsSource = CreateItems();
	}

	List<string> CreateItems()
	{
		_generation++;
		return Enumerable.Range(1, 20).Select(i => $"Item {i} (list {_generation})").ToList();
	}

	void OnReproClicked(object? sender, EventArgs e)
	{
#if WINDOWS
		// 1. Keyboard focus enters the CollectionView, as when the user presses Tab.
		//    ItemsViewAccessibilityHelper.OnGettingFocus cancels this focus change and calls
		//    QueueFocus, which enqueues a DispatcherQueue callback that reads cts.Token.
		var itemsView = (Microsoft.UI.Xaml.Controls.Control)ItemsList.Handler!.PlatformView!;
		itemsView.Focus(Microsoft.UI.Xaml.FocusState.Keyboard);
#endif

		// 2. ItemsSource changes before that callback runs. CollectionViewHandler2.UpdateItemsSource
		//    calls CancelPendingAccessibilityFocus, which cancels and disposes the CancellationTokenSource.
		//    The callback then throws ObjectDisposedException and WinUI fail-fasts the process.
		ItemsList.ItemsSource = CreateItems();
	}
}
