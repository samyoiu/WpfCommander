using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using WpfCommander.Models;

namespace WpfCommander.Services
{
    public class FileManagerService
    {
        public ObservableCollection<string> GetLogicalDrives()
        {
            return new ObservableCollection<string>(
                DriveInfo.GetDrives()
                         .Select(d => d.RootDirectory.FullName)
                         .OrderBy(x => x));
        }

        public ObservableCollection<FileSystemItem> GetDirectoryItems(string path)
        {
            var items = new ObservableCollection<FileSystemItem>();

            var parent = Directory.GetParent(path);
            if (parent != null)
            {
                items.Add(new FileSystemItem
                {
                    Name = "..",
                    Type = "Переход",
                    Size = null,
                    DateModified = DateTime.Now,
                    FullPath = parent.FullName,
                    IsDirectory = true,
                    IsParentItem = true
                });
            }

            var directories = Directory.GetDirectories(path).OrderBy(x => x);
            foreach (var dir in directories)
            {
                var di = new DirectoryInfo(dir);
                items.Add(new FileSystemItem
                {
                    Name = di.Name,
                    Type = "Папка",
                    Size = null,
                    DateModified = di.LastWriteTime,
                    FullPath = di.FullName,
                    IsDirectory = true,
                    IsParentItem = false
                });
            }

            var files = Directory.GetFiles(path).OrderBy(x => x);
            foreach (var file in files)
            {
                var fi = new FileInfo(file);
                items.Add(new FileSystemItem
                {
                    Name = fi.Name,
                    Type = string.IsNullOrWhiteSpace(fi.Extension) ? "Файл" : fi.Extension,
                    Size = fi.Length,
                    DateModified = fi.LastWriteTime,
                    FullPath = fi.FullName,
                    IsDirectory = false,
                    IsParentItem = false
                });
            }

            return items;
        }

        public void CopyItem(FileSystemItem source, string destinationDirectory)
        {
            ValidateSource(source);
            EnsureDirectoryExists(destinationDirectory);

            var destinationPath = Path.Combine(destinationDirectory, source.Name);
            EnsureNoConflict(destinationPath);

            if (source.IsDirectory)
            {
                CopyDirectoryRecursive(source.FullPath, destinationPath);
            }
            else
            {
                File.Copy(source.FullPath, destinationPath);
            }
        }

        public void MoveItem(FileSystemItem source, string destinationDirectory)
        {
            ValidateSource(source);
            EnsureDirectoryExists(destinationDirectory);

            var destinationPath = Path.Combine(destinationDirectory, source.Name);
            EnsureNoConflict(destinationPath);

            if (source.IsDirectory)
            {
                CopyDirectoryRecursive(source.FullPath, destinationPath);
                Directory.Delete(source.FullPath, true);
            }
            else
            {
                File.Copy(source.FullPath, destinationPath);
                File.Delete(source.FullPath);
            }
        }

        public void CreateFolder(string parentDirectory, string folderName)
        {
            EnsureDirectoryExists(parentDirectory);

            if (string.IsNullOrWhiteSpace(folderName))
                throw new IOException("Имя папки не может быть пустым.");

            foreach (var c in Path.GetInvalidFileNameChars())
            {
                if (folderName.Contains(c))
                    throw new IOException("Некорректное имя папки.");
            }

            var newFolderPath = Path.Combine(parentDirectory, folderName);
            EnsureNoConflict(newFolderPath);

            Directory.CreateDirectory(newFolderPath);
        }

        public void DeleteItem(FileSystemItem source)
        {
            ValidateSource(source);

            if (File.Exists(source.FullPath))
            {
                File.Delete(source.FullPath);
                return;
            }

            if (Directory.Exists(source.FullPath))
            {
                Directory.Delete(source.FullPath, true);
                return;
            }

            throw new IOException("Объект не найден.");
        }

        private static void CopyDirectoryRecursive(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var destFile = Path.Combine(targetDir, Path.GetFileName(file));
                File.Copy(file, destFile);
            }

            foreach (var directory in Directory.GetDirectories(sourceDir))
            {
                var destSubDir = Path.Combine(targetDir, Path.GetFileName(directory));
                CopyDirectoryRecursive(directory, destSubDir);
            }
        }

        private static void ValidateSource(FileSystemItem source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (string.IsNullOrWhiteSpace(source.FullPath))
                throw new IOException("Путь не задан.");

            if (!File.Exists(source.FullPath) && !Directory.Exists(source.FullPath))
                throw new IOException("Исходный объект не найден.");
        }

        private static void EnsureDirectoryExists(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                throw new IOException("Целевая директория не найдена.");
        }

        private static void EnsureNoConflict(string path)
        {
            if (File.Exists(path) || Directory.Exists(path))
                throw new IOException("Конфликт имен: объект с таким именем уже существует.");
        }
    }
}