using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Newtonsoft.Json;

namespace TextRedactor.Models
{
    [Serializable]
    public class Settings
    {
        // Настройки окна
        public int WindowWidth { get; set; } = 800;
        public int WindowHeight { get; set; } = 600;
        public bool IsMaximized { get; set; } = false;

        // Настройки текста
        public string FontName { get; set; } = "Consolas";
        public float FontSize { get; set; } = 12f;
        public int FontStyleValue { get; set; } = (int)FontStyle.Regular;
        
        [JsonIgnore]
        public FontStyle FontStyle
        {
            get { return (FontStyle)FontStyleValue; }
            set { FontStyleValue = (int)value; }
        }

        public string TextColorHex { get; set; } = "#000000";
        public string BackColorHex { get; set; } = "#FFFFFF";

        [JsonIgnore]
        public Color TextColor
        {
            get { return ColorTranslator.FromHtml(TextColorHex); }
            set { TextColorHex = ColorTranslator.ToHtml(value); }
        }

        [JsonIgnore]
        public Color BackColor
        {
            get { return ColorTranslator.FromHtml(BackColorHex); }
            set { BackColorHex = ColorTranslator.ToHtml(value); }
        }

        public bool WordWrap { get; set; } = true;

        // Настройки интерфейса
        public bool ShowToolbar { get; set; } = true;
        public bool ShowStatusBar { get; set; } = true;
        public bool AutoSave { get; set; } = false;
        public int AutoSaveInterval { get; set; } = 5; // минут

        // Последние файлы
        public List<string> RecentFiles { get; set; } = new List<string>();
        public int MaxRecentFiles { get; set; } = 10;

        // Методы для работы с настройками
        public void Save()
        {
            try
            {
                string json = JsonConvert.SerializeObject(this, Formatting.Indented);
                string settingsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "TextRedactor",
                    "settings.json");

                Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));
                File.WriteAllText(settingsPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
            }
        }

        public static Settings Load()
        {
            try
            {
                string settingsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "TextRedactor",
                    "settings.json");

                if (File.Exists(settingsPath))
                {
                    string json = File.ReadAllText(settingsPath);
                    return JsonConvert.DeserializeObject<Settings>(json);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
            }

            return new Settings();
        }

        public void AddRecentFile(string filePath)
        {
            if (RecentFiles.Contains(filePath))
                RecentFiles.Remove(filePath);

            RecentFiles.Insert(0, filePath);

            if (RecentFiles.Count > MaxRecentFiles)
                RecentFiles.RemoveAt(RecentFiles.Count - 1);
        }
    }
}
