using Avalonia.Controls;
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


        private bool HasOverlap(SleepItem item)
        {
            return SleepItems.Any(x =>
                x.SleepStart < item.SleepEnd &&
                x.SleepEnd > item.SleepStart);
        }
        public bool AddSleepItem(SleepItem item)
        {
            if (item.SleepEnd <= item.SleepStart || HasOverlap(item))
            {
                return false;
            }
            SleepItems.Add(item);
            Save();
            return true;
        }

        public bool EditSleepItem(
    Guid id, DateTime newStart, DateTime newEnd)
        {
            if (newEnd <= newStart || SleepItems.Any(x =>
                x.Id != id &&
                x.SleepStart < newEnd &&
                x.SleepEnd > newStart))
            {
                return false;
            }
            SleepItem? item = SleepItems.FirstOrDefault(x => x.Id == id);
            if (item is null)
                return false;

            item.SleepStart = newStart;
            item.SleepEnd = newEnd;
            Save();
            return true;

        }




    }
}
