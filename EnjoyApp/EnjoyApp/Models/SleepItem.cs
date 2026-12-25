using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace EnjoyApp.Models
{
    public class SleepItem : INotifyPropertyChanged
    {
        private Guid id;
        public Guid Id
        {
            get { return id; }
            set { id = value; }
        }

        private DateTime sleepStart;
        public DateTime SleepStart
        {
            get { return sleepStart; }
            set
            {
                if (sleepStart != value)
                {
                    sleepStart = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(SleepStart))
                    );
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(Duration))
                    );

                }
            }
        }

        private DateTime sleepEnd;
        public DateTime SleepEnd
        {
            get { return sleepEnd; }
            set
            {
                if (sleepEnd != value)
                {
                    sleepEnd = value;
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(SleepEnd))
                    );
                    PropertyChanged?.Invoke(
                        this,
                        new PropertyChangedEventArgs(nameof(Duration))
                    );

                }
            }
        }

        public TimeSpan Duration => SleepEnd - SleepStart;



        public event PropertyChangedEventHandler? PropertyChanged;
    }
}