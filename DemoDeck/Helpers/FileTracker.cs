using System.IO;

namespace DemoDeck.Helpers
{
    // Only deletes files it has been told about, so anything else kept in the same folders is left alone.
    public class FileTracker
    {
        private readonly HashSet<string> _files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _unusedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public void Add(string path)
        {
            lock (_files)
            {
                _files.Add(path);
                _unusedFiles.Remove(path);
            }
        }

        public void Keep(string path)
        {
            lock (_files)
            {
                _unusedFiles.Remove(path);
            }
        }

        public Task DeleteUnusedAsync(IReadOnlySet<string> usedFiles)
        {
            List<string> unusedFiles;
            lock (_files)
            {
                _files.UnionWith(usedFiles);
                _unusedFiles.Clear();
                _unusedFiles.UnionWith(_files.Where(f => usedFiles.Contains(f) == false));
                unusedFiles = _unusedFiles.ToList();
            }
            return Task.Run(() => unusedFiles.ForEach(DeleteWhenReleased));
        }

        private void DeleteWhenReleased(string path)
        {
            try
            {
                RetryHelper.Run(() => Delete(path));
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Tried again the next time unused files are deleted.
            }
        }

        // The file may have been chosen again while waiting for it to be released.
        private void Delete(string path)
        {
            lock (_files)
            {
                if (_unusedFiles.Contains(path))
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                    _unusedFiles.Remove(path);
                    _files.Remove(path);
                }
            }
        }
    }
}
