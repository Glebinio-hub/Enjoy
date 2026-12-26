using EnjoyApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace EnjoyApp.Services
{
    public class SleepStorage
    {
        private readonly string PathToSFolder;
        private readonly string AppFolder;
        private readonly string PathToFile;

        private readonly JsonSerializerOptions jsonOptions = new()
        {
            WriteIndented = true
        };

        public SleepStorage()
        {
            PathToSFolder = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

            AppFolder = Path.Combine(PathToSFolder, "EnjoyApp");

            Directory.CreateDirectory(AppFolder);

            PathToFile = Path.Combine(AppFolder, "sleep.json");

            System.Diagnostics.Debug.WriteLine(PathToFile);
        }

        public void Save(List<SleepItem> sleepItems)
        {
            string json = JsonSerializer.Serialize(
                sleepItems, jsonOptions);

            File.WriteAllText(PathToFile, json);
        }

        public List<SleepItem> Load()
        {
            if (!File.Exists(PathToFile))
                return new List<SleepItem>();

            string json = File.ReadAllText(PathToFile);

            return JsonSerializer.Deserialize<List<SleepItem>>(
                json, jsonOptions) ?? new List<SleepItem>();
        }
    }
}