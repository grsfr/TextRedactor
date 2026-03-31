using System;
using System.IO;

namespace TextRedactor.Models
{
    public class Document
    {
        public string FilePath { get; set; }
        public string Content { get; set; }
        public bool IsModified { get; set; }
        public DateTime LastModified { get; set; }

        public Document()
        {
            Content = "";
            IsModified = false;
            LastModified = DateTime.Now;
        }

        public string FileName
        {
            get
            {
                if (string.IsNullOrEmpty(FilePath))
                    return "Новый документ";
                return Path.GetFileName(FilePath);
            }
        }

        public string FileExtension
        {
            get
            {
                if (string.IsNullOrEmpty(FilePath))
                    return ".txt";
                return Path.GetExtension(FilePath);
            }
        }

        public void MarkAsModified()
        {
            IsModified = true;
            LastModified = DateTime.Now;
        }

        public void MarkAsSaved()
        {
            IsModified = false;
        }

        public void Clear()
        {
            Content = "";
            FilePath = null;
            IsModified = false;
        }
    }
}
