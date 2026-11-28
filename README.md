# CV2FocusCrash

Minimal repro of a Windows crash in .NET MAUI 11.0.10's `CollectionViewHandler2`.

1. Run the app on Windows: in Visual Studio choose **Windows Machine**, or build with
   `dotnet build -f net11.0-windows10.0.19041.0` and start
   `bin\Debug\net11.0-windows10.0.19041.0\win-x64\CV2FocusCrash.exe`.
2. Click **Focus the list, then replace ItemsSource**.

The app terminates with `0xC000027B`: an `ObjectDisposedException` in
`ItemsViewAccessibilityHelper.<QueueFocus>b__0`, thrown from a `DispatcherQueue` callback.

Set `CV2_USE_LEGACY_HANDLER=1` before starting the app to use the previous Windows CollectionView
handler; the same click then replaces the list without a crash.

Only `MainPage.xaml`, `MainPage.xaml.cs` and `MauiProgram.cs` differ from `dotnet new maui`, and
`Microsoft.Maui.Controls` is pinned to 11.0.10.
