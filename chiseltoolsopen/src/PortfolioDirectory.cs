using System;
using System.IO;
using System.Linq;

namespace chisel.src
{
    // separate filesystem state from the client dialog.
    internal class PortfolioDirectory
    {
        public string RootPath { get; }
        public string CurrentPath { get; private set; }
        public bool IncludeSubfolders { get; set; }
        public string RelativePath => Path.GetRelativePath(RootPath, CurrentPath);

        public PortfolioDirectory(string rootPath)
        {
            RootPath = Path.GetFullPath(rootPath);
            CurrentPath = RootPath;
        }

        public void Refresh()
        {
            if (!Directory.Exists(CurrentPath)) { CurrentPath = RootPath; }
        }

        public string[] GetSubfolders()
        {
            Refresh();
            return Directory.GetDirectories(CurrentPath, "*", Options(false))
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        public string[] GetFiles(string pattern)
        {
            Refresh();
            // search pattern must never change the directory being searched.
            pattern = (pattern ?? "").Replace("\\", "").Replace("/", "");
            if (pattern.Length == 0) { pattern = "*"; }
            return Directory.GetFiles(CurrentPath, pattern, Options(IncludeSubfolders))
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        public void OpenSubfolder(string path)
        {
            if (GetSubfolders().Contains(path)) { CurrentPath = path; }
        }

        public void GoUp()
        {
            Refresh();
            if (RelativePath != ".") { CurrentPath = Path.GetDirectoryName(CurrentPath); }
        }

        public void GoToRoot()
        {
            CurrentPath = RootPath;
        }

        public string GetSaveFilename(string filename)
        {
            Refresh();
            filename = Path.GetFileName(filename.Replace('\\', '/'));
            return RelativePath == "." ? filename : Path.Combine(RelativePath, filename);
        }

        private static EnumerationOptions Options(bool recursive)
        {
            return new EnumerationOptions
            {
                RecurseSubdirectories = recursive,
                IgnoreInaccessible = true,
                // ignore symlinks outside the portfolio or into loops
                AttributesToSkip = FileAttributes.ReparsePoint,
                MatchType = MatchType.Win32
            };
        }
    }
}
