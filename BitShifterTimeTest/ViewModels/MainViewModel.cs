using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BitShifterTimeTest.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private const int _chunkSize = 100000;
    public ObservableCollection<BenchmarkResults> ResultHistory { get; } = new ObservableCollection<BenchmarkResults>();
    [ObservableProperty]
    private int _trial;
    [ObservableProperty] 
    private TimeSpan _timer1;
    [ObservableProperty]
    private TimeSpan _timer2;
    [ObservableProperty]
    private TimeSpan _timer3;
    [ObservableProperty]
    private TimeSpan _timer4;
    [ObservableProperty]
    private TimeSpan _currentTime;
    [ObservableProperty]
    private long _elements;
    [ObservableProperty]
    private string _statusText;
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [RelayCommand]
    private async Task ExecuteTest()
    {
        Trial++;
        Dispatcher.UIThread.Post(() => StatusText = "Currently multiplying by 2"); 
        await ExecuteMultiple(Elements);
        Dispatcher.UIThread.Post(() =>
        {
            CurrentTime = new TimeSpan(0);
            StatusText = "Currently dividing by 2";
        }); 
        await ExecuteDivide(Elements);
        Dispatcher.UIThread.Post(() =>
        {
            CurrentTime = new TimeSpan(0);
            StatusText = "Currently bit shifting left by 1";
        }); 
        await ExecuteBitShiftingLeft(Elements);
        Dispatcher.UIThread.Post(() =>
        {
            CurrentTime = new TimeSpan(0);
            StatusText = "Currently bit shifting right by 1";
        }); 
        await ExecuteBitShiftingRight(Elements);
        var result = new BenchmarkResults(Trial, Elements, Timer1, Timer2, Timer3, Timer4, DateTime.Now);
        ResultHistory.Insert(0,result);
        Dispatcher.UIThread.Post(() =>
        {
            CurrentTime = new TimeSpan(0);
            StatusText = "Done";
        });
    }

    [RelayCommand]
    private async Task ExecuteMultiple(long elements)
    {
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (s, e) => CurrentTime = stopwatch.Elapsed;
        timer.Start();
        long result = 1;
        for (int i = 0; i < elements; i++)
        {
            result = result * 2;
            if (i % _chunkSize == 0)
                await Task.Delay(1);
        }
        stopwatch.Stop();
        timer.Stop();
        Timer1 = stopwatch.Elapsed;
    }

    [RelayCommand]
    private async Task ExecuteDivide(long elements)
    {
        Stopwatch stopwatch = new Stopwatch();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (s, e) => CurrentTime = stopwatch.Elapsed;
        stopwatch.Start();
        timer.Start();
        long result = 1000;
        for (int i = 0; i < elements; i++)
        {
            result = result / 2;
            if (i % _chunkSize == 0)
                await Task.Delay(1);
        }
        stopwatch.Stop();
        timer.Stop();
        Timer2 = stopwatch.Elapsed;
    }
    [RelayCommand]
    private async Task ExecuteBitShiftingLeft(long elements)
    {
        Stopwatch stopwatch = new Stopwatch();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (s, e) => CurrentTime = stopwatch.Elapsed;
        stopwatch.Start();
        timer.Start();
        long result = 1;
        for (int i = 0; i < elements; i++)
        {
            result = result << 1;
            if (i % _chunkSize == 0)
                await Task.Delay(1);
        }
        stopwatch.Stop();
        timer.Stop();
        Timer3 = stopwatch.Elapsed;
    }

    [RelayCommand]
    private async Task ExecuteBitShiftingRight(long elements)
    {
        Stopwatch stopwatch = new Stopwatch();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (s, e) => CurrentTime = stopwatch.Elapsed;
        stopwatch.Start();
        timer.Start();
        long result = 1000;
        for (int i = 0; i < elements; i++)
        {
            result = result >> 1;
            if (i % _chunkSize == 0)
                await Task.Delay(1);
        }
        stopwatch.Stop();
        timer.Stop();
        Timer4 = stopwatch.Elapsed;
    }
}