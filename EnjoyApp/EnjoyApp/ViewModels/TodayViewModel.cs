using Avalonia.Platform;
using Avalonia.Threading;
using EnjoyApp.Models;
using EnjoyApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
namespace EnjoyApp.ViewModels

{
    public class TodayViewModel : INotifyPropertyChanged
    {

        private readonly TaskService taskService;
        public string UserName { get; } = "Gleb";
        private TaskItem? displayedTask;
        public string Greeting => DateTime.Now.Hour switch
        {
            >= 5 and < 12 => "Good morning,",
            >= 12 and < 18 => "Good afternoon,",
            >= 18 and < 23 => "Good evening,",
            _ => "Good night,"
        };

        public TimeOnly WakeUpTime { get; } = new TimeOnly(8, 0);
        public TimeOnly BedTime { get; } = new TimeOnly(0, 0);

        public bool HasCurrentTask => CurrentTask != null;
        public bool HasNoNextTask => !HasNextTask;
        static DateTime date = DateTime.Now;

        public string Date { get; } = date.ToString("dddd, d MMMM", new CultureInfo("en-US"));
        public int CompletedHabitsCount => habitService.Habits.Count(habit => habit.IsCompletedOnDate(DateOnly.FromDateTime(DateTime.Today)));
        public int TotalHabitsCount => habitService.Habits.Count;
        private readonly HabitService habitService;

        public TaskItem? NextTask
        {
            get
            {
                var now = DateTime.Now;
                var today = DateOnly.FromDateTime(now);
                var currentTime = TimeOnly.FromDateTime(now);

                return Tasks
                    .Where(task =>
                        task.Date == today &&
                        !task.IsCompleted &&
                        task.StartTime.HasValue &&
                        task.StartTime.Value > currentTime)
                    .OrderBy(task => task.StartTime)
                    .FirstOrDefault();
            }
        }

        public bool HasNextTask => NextTask != null;

        public string NextTaskCountdown
        {
            get
            {
                if (NextTask?.StartTime is not TimeOnly start)
                    return string.Empty;

                var remaining = start.ToTimeSpan()
                    - DateTime.Now.TimeOfDay;

                if (remaining.TotalHours >= 1)
                    return $"In {(int)remaining.TotalHours}h {remaining.Minutes}m";

                return $"In {Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes))} min";
            }
        }
        public TaskItem? DisplayedTask
        {
            get => displayedTask;
            private set
            {
                if (ReferenceEquals(displayedTask, value))
                    return;

                displayedTask = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(DisplayedTask)));
            }
        }

        public double TasksProgress
        {
            get
            {
                var (planned, completed) = taskService.GetDailyTaskSummary(DateOnly.FromDateTime(DateTime.Today));

                if (planned == 0)
                {
                    return 0;
                }

                return (double)completed / planned * 220;
            }
        }

        public string RemainingTasksText
        {
            get
            {
                var (planned, completed) = taskService.GetDailyTaskSummary(DateOnly.FromDateTime(DateTime.Today));
                int remaining = planned - completed;

                if (planned == 0)
                {
                    return "Твой день — чистый лист ✨";
                }

                if (completed == planned)
                {
                    return "На сегодня всё! ✓\n Ты разобрался с запланированным. Можно выдохнуть.";
                }

                return remaining switch
                {
                    1 => "Осталась 1 задача",
                    2 or 3 or 4 => $"Осталось {remaining} задачи",
                    _ => $"Осталось {remaining} задач"
                };
            }
        }

        public int DayProgress
        {
            get
            {
                TimeSpan now = DateTime.Now.TimeOfDay;

                TimeSpan dayLength;

                if (BedTime <= WakeUpTime)
                {
                    dayLength =
                        (TimeSpan.FromDays(1) - WakeUpTime.ToTimeSpan())
                        + BedTime.ToTimeSpan();
                }
                else
                {
                    dayLength =
                        BedTime.ToTimeSpan()
                        - WakeUpTime.ToTimeSpan();
                }

                TimeSpan elapsed;

                if (now >= WakeUpTime.ToTimeSpan())
                {
                    elapsed = now - WakeUpTime.ToTimeSpan();
                }
                else
                {
                    elapsed =
                        (TimeSpan.FromDays(1) - WakeUpTime.ToTimeSpan())
                        + now;
                }

                if (elapsed >= dayLength)
                {
                    return 100;
                }

                return (int)(
                    elapsed.TotalMinutes
                    / dayLength.TotalMinutes
                    * 100
                );
            }
        }


        public string Quote { get; } = "The best way to get started is to quit talking and begin doing.";

        public TaskItem? CurrentTask
        {
            get
            {
                TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);

                return (Tasks.Where(task => (task.Date == DateOnly.FromDateTime(DateTime.Today)) && task.StartTime <= now && task.EndTime >= now && !task.IsCompleted)).OrderBy(task => task.EndTime).FirstOrDefault();
            }
        }

        private readonly DispatcherTimer timer;

        public ObservableCollection<TaskItem> Tasks => taskService.Tasks;

        public string CompletedTasksText
        {
            get
            {
                var (planned, completed) = taskService.GetDailyTaskSummary(DateOnly.FromDateTime(DateTime.Today));

                if (planned != 0)
                {
                    return $"Выполнено: {completed} из {planned} задач";
                }
                else
                {
                    return "У вас еще нет активных задач на сегодня!";
                }

            }
        }

        public TodayViewModel(TaskService taskService, HabitService habitService)
        {

            this.taskService = taskService;
            this.habitService = habitService;
            habitService.HabitCompletionChanged += OnHabitCompletionChanged;
            habitService.Habits.CollectionChanged += OnHabitsCollectionChanged;
            DisplayedTask = CurrentTask;
            foreach (var task in taskService.Tasks)
            {
                task.PropertyChanged += OnTaskPropertyChanged;
            }
            taskService.Tasks.CollectionChanged += OnTasksCollectionChanged;

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            timer.Tick += (_, _) =>
            {
                RefreshTasks();

                OnPropertyChanged(nameof(DayProgress));
                OnPropertyChanged(nameof(Greeting));
                OnPropertyChanged(nameof(CompletedHabitsCount));
            };

            timer.Start();
        }

        private void OnHabitCompletionChanged(object? sender, EventArgs e)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(CompletedHabitsCount)));

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(TotalHabitsCount)));
        }

        private void OnHabitsCollectionChanged(
object? sender,
NotifyCollectionChangedEventArgs e)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(CompletedHabitsCount))
            );

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(TotalHabitsCount))
            );
        }

        public void AddTask(TaskItem task)
        {
            taskService.AddTask(task);

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(CurrentTask))
                );
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(HasCurrentTask))
                );
            PropertyChanged?.Invoke(
               this,
               new PropertyChangedEventArgs(nameof(CompletedTasksText))
               );
        }

        public void DeleteTask(TaskItem task)
        {
            taskService.DeleteTask(task);

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(CurrentTask))
                );
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(HasCurrentTask))
                );
            PropertyChanged?.Invoke(
               this,
               new PropertyChangedEventArgs(nameof(CompletedTasksText))
               );
            PropertyChanged?.Invoke(
               this,
               new PropertyChangedEventArgs(nameof(TasksProgress))
);

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(RemainingTasksText))
            );

        }

        public void CompleteTask(TaskItem task)
        {
            taskService.SetCompleted(task, true);
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(CurrentTask))
                );

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(HasCurrentTask))
                );
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(CompletedTasksText))
                );

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(TasksProgress))
                );

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(RemainingTasksText))
            );

        }

        public void RefreshTasks()
        {
            OnPropertyChanged(nameof(NextTask));
            OnPropertyChanged(nameof(HasNextTask));
            OnPropertyChanged(nameof(HasNoNextTask));
            OnPropertyChanged(nameof(NextTaskCountdown));

            OnPropertyChanged(nameof(CurrentTask));
            OnPropertyChanged(nameof(HasCurrentTask));

            OnPropertyChanged(nameof(CompletedTasksText));
            OnPropertyChanged(nameof(TasksProgress));
            OnPropertyChanged(nameof(RemainingTasksText));
        }


        private void OnTaskPropertyChanged(
    object? sender,
    PropertyChangedEventArgs e)
        {
            RefreshTasks();
        }

        private void OnTasksCollectionChanged(
    object? sender,
    NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (TaskItem newTask in e.NewItems)
                {
                    newTask.PropertyChanged += OnTaskPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (TaskItem oldTask in e.OldItems)
                {
                    oldTask.PropertyChanged -= OnTaskPropertyChanged;
                }
            }

            RefreshTasks();
        }

        public void UpdateDisplayedTask()
        {
            DisplayedTask = CurrentTask;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        public event PropertyChangedEventHandler? PropertyChanged;

    }
}
