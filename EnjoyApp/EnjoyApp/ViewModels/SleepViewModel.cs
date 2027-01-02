using Avalonia.Controls;
using Avalonia.Controls.Platform;
using EnjoyApp.Models;
using EnjoyApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;

namespace EnjoyApp.ViewModels
{
    public class SleepViewModel : INotifyPropertyChanged
    {
        private SleepService sleepService;
        public ObservableCollection<SleepItem> SleepItems { get; }

        public TimeSpan AverageSleepDuration
        {
            get
            {
                if (SleepItems.Count == 0)
                    return TimeSpan.Zero;

                return TimeSpan.FromMinutes(
                    SleepItems.Average(x => x.Duration.TotalMinutes));
            }
        }

        public TimeSpan LastSleepDuration
        {
            get
            {
                if (SleepItems.Count == 0)
                {
                    return TimeSpan.Zero;
                }
                SleepItems.OrderByDescending(x => x.SleepEnd);

                return SleepItems
                    .OrderByDescending(x => x.SleepEnd)
                    .First()
                    .Duration;
            }
        }

        public SleepViewModel(SleepService sleepService)
        {
            this.sleepService = sleepService;
            SleepItems = sleepService.SleepItems;
        }




        public event PropertyChangedEventHandler? PropertyChanged;
    }









}