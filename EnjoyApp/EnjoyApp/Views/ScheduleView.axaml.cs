using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using EnjoyApp.Controls;
using EnjoyApp.Models;
using EnjoyApp.Services;
using EnjoyApp.ViewModels;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace EnjoyApp.Views
{
    public partial class ScheduleView : UserControl
    {
        public event EventHandler<DateOnly>? AddTaskRequested;
        public event EventHandler<TaskItem>? EditTaskRequested;

        private TaskItem? _taskPendingDeletion;

        private readonly DispatcherTimer _timelineTimer = new()
        {
            Interval = TimeSpan.FromSeconds(30)
        };

        public ScheduleView(TaskService taskService)
        {
            InitializeComponent();

            var vm = new ScheduleViewModel(taskService);

            DataContext = vm;

            vm.PropertyChanged += OnViewModelPropertyChanged;
            vm.TimelineChanged += (_, _) => RenderTimeline();

            _timelineTimer.Tick += (_, _) =>
            {
                if (IsVisible &&
                    DataContext is ScheduleViewModel currentVm &&
                    currentVm.SelectedDate?.Date == DateTime.Today)
                {
                    RenderTimeline();
                }
            };

            Loaded += (_, _) => _timelineTimer.Start();
            Unloaded += (_, _) => _timelineTimer.Stop();
        }

        public ScheduleView()
            : this(new TaskService(new TaskStorage()))
        {
        }

        private void DateStrip_OnLoaded(
            object? sender,
            RoutedEventArgs e)
        {
            ScrollToSelectedDate();
        }

        private void OnViewModelPropertyChanged(
    object? sender,
    PropertyChangedEventArgs e)
        {
            if (e.PropertyName ==
                nameof(ScheduleViewModel.SelectedDateItem))
            {
                Dispatcher.UIThread.Post(() =>
                {
                    ScrollToSelectedDate();

                    if (DataContext is not ScheduleViewModel vm)
                        return;

                    if (vm.SelectedDate?.Date == DateTime.Today)
                    {
                        ScrollToCurrentTime(TimeLineScrollViewer);
                    }
                    else
                    {
                        ScrollToFirstTask(TimeLineScrollViewer);
                    }

                }, DispatcherPriority.Loaded);
            }
        }

        private void ScrollToSelectedDate()
        {
            if (DataContext is ScheduleViewModel vm &&
                vm.SelectedDateItem is not null)
            {
                DateStrip.ScrollIntoView(vm.SelectedDateItem);
            }
        }

        private void OpenCalendar_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
                vm.OpenCalendar();
        }

        private void CloseCalendar_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
                vm.CloseCalendar();
        }

        private void PreviousCalendarMonth_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
                vm.ChangeCalendarMonth(-1);
        }

        private void NextCalendarMonth_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
                vm.ChangeCalendarMonth(1);
        }

        private void PreviousYear_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
                vm.ChangeCalendarMonth(-12);
        }

        private void NextYear_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
                vm.ChangeCalendarMonth(12);
        }

        private void CalendarDay_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is not ScheduleViewModel vm)
                return;

            if (sender is Button button &&
                button.DataContext is ScheduleCalendarDay day &&
                day.Date.HasValue)
            {
                vm.SelectCalendarDate(day.Date.Value);
            }
        }

        private void AddTask_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is not ScheduleViewModel vm)
                return;

            DateOnly selectedDate = DateOnly.FromDateTime(
                vm.SelectedDate?.Date ?? DateTime.Today);

            AddTaskRequested?.Invoke(this, selectedDate);
        }

        private void EditTask_Click(
            object? sender, RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.DataContext is TaskItem selectedTask)
            {
                EditTaskRequested?.Invoke(this, selectedTask);
            }
        }

        private void DeleteTask_Click(
            object? sender, RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not TaskItem task)
                return;

            _taskPendingDeletion = task;
            DeleteConfirmationOverlay.IsVisible = true;
        }

        private void CancelDelete_Click(
            object? sender, RoutedEventArgs e)
        {
            _taskPendingDeletion = null;
            DeleteConfirmationOverlay.IsVisible = false;
        }

        private void ConfirmDelete_Click(
            object? sender, RoutedEventArgs e)
        {
            if (_taskPendingDeletion is not null &&
                DataContext is ScheduleViewModel vm)
            {
                vm.DeleteTask(_taskPendingDeletion);
            }

            _taskPendingDeletion = null;
            DeleteConfirmationOverlay.IsVisible = false;
        }

        private void TaskCompleted_Click(
            object? sender, RoutedEventArgs e)
        {
            if (sender is not EnjoyCheckBox checkBox ||
                checkBox.DataContext is not TaskItem task ||
                DataContext is not ScheduleViewModel vm)
                return;

            vm.SetTaskCompleted(task, checkBox.IsChecked);
        }

        private void TimelineCanvas_Loaded(
            object? sender, RoutedEventArgs e)
        {
            TimelineCanvas.Height =
                24 * 60 * ScheduleViewModel.PixelsPerMinute;

            if (DataContext is ScheduleViewModel vm)
            {
                vm.TasksForSelectedDate.CollectionChanged -=
                    TimelineTasksChanged;

                vm.TasksForSelectedDate.CollectionChanged +=
                    TimelineTasksChanged;
            }

            RenderTimeline();
        }

        private void TimelineScrollViewer_Loaded(
    object? sender, RoutedEventArgs e)
        {
            if (DataContext is not ScheduleViewModel vm)
            {
                return;
            }
            bool isToday = vm.SelectedDate?.Date == DateTime.Today;

            if (sender is not ScrollViewer scrollViewer)
                return;

            Dispatcher.UIThread.Post(() =>
            {
                if (isToday)
                {
                    ScrollToCurrentTime(scrollViewer);
                }

                else
                {
                    ScrollToFirstTask(scrollViewer);
                }


            }, DispatcherPriority.Loaded);
        }

        private void ScrollToCurrentTime(ScrollViewer scrollViewer)
        {
            double currentMinutes = DateTime.Now.TimeOfDay.TotalMinutes;

            double targetMinutes = Math.Max(0, currentMinutes - 30);

            double offset = targetMinutes * ScheduleViewModel.PixelsPerMinute;

            scrollViewer.Offset = new Avalonia.Vector(0, offset);
        }



        private void GoToToday_Click(
            object? sender, RoutedEventArgs e)
        {
            if (DataContext is not ScheduleViewModel vm)
                return;

            vm.SelectCalendarDate(DateTime.Today);
        }

        private void TimelineCanvas_SizeChanged(
            object? sender, SizeChangedEventArgs e)
        {
            if (e.WidthChanged)
                RenderTimeline();
        }

        private void TimelineTasksChanged(
            object? sender, NotifyCollectionChangedEventArgs e)
        {
            RenderTimeline();
        }

        private void RenderTimeline()
        {
            if (DataContext is not ScheduleViewModel vm)
                return;

            DateTime now = DateTime.Now;

            bool isToday =
                vm.SelectedDate?.Date == now.Date;

            TimelineCanvas.Children.Clear();

            double width = Math.Max(230, TimelineCanvas.Bounds.Width);

            for (int hour = 0; hour < 24; hour++)
            {
                double y =
                    hour * 60 * ScheduleViewModel.PixelsPerMinute;

                var label = new TextBlock
                {
                    Text = $"{hour:00}:00"
                };

                label.Classes.Add("timeline-hour");

                Canvas.SetLeft(label, 0);
                Canvas.SetTop(label, y);

                TimelineCanvas.Children.Add(label);

                var line = new Border
                {
                    Width = width - 58,
                    Height = 1
                };

                line.Classes.Add("timeline-line");

                Canvas.SetLeft(line, 54);
                Canvas.SetTop(line, y + 8);

                TimelineCanvas.Children.Add(line);
            }

            var groups = vm.GetTimelineGroups();

            foreach (var group in groups)
            {
                var columns = vm.GetTimelineColumns(group);

                if (columns.Count == 0)
                    continue;

                double availableWidth = width - 58;

                double columnGap = columns.Count > 1
                    ? Math.Min(4, availableWidth / (2 * columns.Count))
                    : 0;

                double columnWidth =
                    (availableWidth - columnGap * (columns.Count - 1))
                    / columns.Count;
                bool isNarrow = columnWidth < 120;
                for (int i = 0; i < columns.Count; i++)
                {
                    foreach (var task in columns[i])
                    {
                        if (task.StartTime is not TimeOnly start ||
                            task.EndTime is not TimeOnly end)
                            continue;

                        double top = vm.GetTimeOffset(start);

                        double duration =
                            (end.ToTimeSpan() -
                             start.ToTimeSpan()).TotalMinutes;

                        if (duration <= 0)
                            continue;

                        int columnSpacing = 0;
                        if (!isNarrow)
                        {
                            columnSpacing = 8;
                        }
                        var content = new Grid
                        {
                            ColumnDefinitions =
                                new ColumnDefinitions("*, Auto"),

                            ColumnSpacing = columnSpacing
                        };

                        int size;

                        if (duration < 15)
                        {
                            size = 12;
                        }
                        else if (duration < 30)
                        {
                            size = 14;
                        }
                        else if (duration < 60)
                        {
                            size = 16;
                        }
                        else
                        {
                            size = 18;
                        }

                        size = isNarrow ? Math.Min(size, 14) : size;
                        TextAlignment textAlignment = isNarrow ? TextAlignment.Center : TextAlignment.Left;
                        int maxLines = duration < 30 ? 1 : 2;

                        var title = new TextBlock
                        {
                            VerticalAlignment =
                                Avalonia.Layout.VerticalAlignment.Center,
                            TextWrapping = TextWrapping.Wrap,
                            MaxLines = maxLines,
                            Text = task.Name,
                            TextAlignment = textAlignment,
                            FontSize = size,
                            FontWeight = FontWeight.SemiBold,
                            TextTrimming =
                                TextTrimming.CharacterEllipsis
                        };

                        Grid.SetColumn(title, 0);

                        content.Children.Add(title);

                        bool isVisible = true;
                        if (isNarrow)
                        {
                            isVisible = false;
                        }
                        var time = new TextBlock
                        {
                            VerticalAlignment =
                                Avalonia.Layout.VerticalAlignment.Center,
                            IsVisible = isVisible,
                            Text = task.TimeRangeText,
                            FontSize = 11
                        };

                        Grid.SetColumn(time, 1);

                        content.Children.Add(time);
                        int padding = 8;
                        if (isNarrow)
                        {
                            padding = 4;
                        }

                        var button = new Button
                        {
                            Content = content,

                            Width = columnWidth,

                            Height = Math.Max(
                                23,
                                duration *
                                ScheduleViewModel.PixelsPerMinute - 4),

                            Padding = new Avalonia.Thickness(padding, 1),

                            HorizontalContentAlignment =
                                Avalonia.Layout.HorizontalAlignment.Stretch,

                            VerticalContentAlignment =
                                Avalonia.Layout.VerticalAlignment.Center,

                            ClipToBounds = true
                        };

                        ToolTip.SetTip(
                            button,
                            $"{task.Name}\n{task.TimeRangeText}");

                        button.Classes.Add("timeline-task");

                        if (task.IsCompleted)
                        {
                            button.Classes.Add("completed");
                        }

                        if (isToday &&
                            !task.IsCompleted &&
                            TimeIntervalHelper.IsActiveAt(
                                start.ToTimeSpan(),
                                end.ToTimeSpan(),
                                now.TimeOfDay))
                        {
                            button.Classes.Add("active");
                        }

                        button.Click += (_, _) =>
                            EditTaskRequested?.Invoke(this, task);

                        double left =
                            54 + i * (columnWidth + columnGap);

                        Canvas.SetLeft(button, left);
                        Canvas.SetTop(button, top + 8);

                        TimelineCanvas.Children.Add(button);
                    }
                }
            }

            if (isToday)
            {
                double currentY = vm.GetTimeOffset(
                    TimeOnly.FromDateTime(now)) + 8;

                var currentTimeLine = new Border
                {
                    Width = width - 4,
                    Height = 2,

                    CornerRadius =
                        new Avalonia.CornerRadius(1),

                    IsHitTestVisible = false
                };

                currentTimeLine.Classes.Add("current-time-line");

                Canvas.SetLeft(currentTimeLine, 0);
                Canvas.SetTop(currentTimeLine, currentY);

                TimelineCanvas.Children.Add(currentTimeLine);

                var timeLabel = new TextBlock
                {
                    Text = now.ToString("HH:mm"),
                    FontSize = 11,
                    FontWeight = FontWeight.SemiBold,
                    IsHitTestVisible = false
                };

                timeLabel.Classes.Add("current-time-label");

                Canvas.SetLeft(timeLabel, 0);
                Canvas.SetTop(timeLabel, currentY - 9);

                TimelineCanvas.Children.Add(timeLabel);
            }
        }
        private void ScrollToNow_Click(
    object? sender, RoutedEventArgs e)
        {
            if (DataContext is ScheduleViewModel vm)
            {
                vm.SelectCalendarDate(DateTime.Today);
                ScrollToCurrentTime(TimeLineScrollViewer);
            }
        }
        private void ScrollToFirstTask(ScrollViewer scrollViewer)
        {
            if (DataContext is not ScheduleViewModel vm)
                return;

            var firstTask = vm.TasksForSelectedDate
                .Where(task => task.StartTime.HasValue)
                .OrderBy(task => task.StartTime)
                .FirstOrDefault();

            double targetMinutes = 8 * 60;

            if (firstTask?.StartTime is TimeOnly start)
            {
                targetMinutes = Math.Max(
                    0, start.ToTimeSpan().TotalMinutes - 30);
            }

            double offset =
                targetMinutes * ScheduleViewModel.PixelsPerMinute;

            scrollViewer.Offset = new Avalonia.Vector(0, offset);
        }
    }
}