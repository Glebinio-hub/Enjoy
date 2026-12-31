using EnjoyApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EnjoyApp.Services
{
    public class SleepService
    {
        private SleepStorage storage;
        public ObservableCollection<SleepItem> SleepItems { get; }

        public SleepService(SleepStorage _storage)
        {
            storage = _storage;
            SleepItems = new ObservableCollection<SleepItem>(storage.Load());
        }

        private void Save()
        {
            storage.Save(SleepItems.ToList());
        }

        public void DeleteSleepItem(SleepItem item)
        {
            bool remove = SleepItems.Remove(item);
            if (remove)
            {
                Save();
            }
        }

        public bool AddSleepItem(SleepItem item)
        {
            if (item.SleepEnd <= item.SleepStart)
            {
                return false;
            }
            SleepItems.Add(item);
            Save();
            return true;
        }
    }
}