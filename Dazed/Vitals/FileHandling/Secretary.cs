using System;
using System.Collections.Generic;
using System.Text;
using Dazed.Vitals.Operations;

namespace Dazed.Vitals.FileHandling
{
    /// <summary>
    /// Provides safe IO operations, catching errors and preventing them
    /// </summary>
    public static class Secretary
    {
        private static readonly LoggingDomain logDom = new("Secretary", "SIN");

        /// <summary>
        /// </summary>
        /// <param name="folder">The path of the directory / folder</param>
        /// <param name="file">The file name and extension</param>
        /// <param name="forceFolderCreation">Whether a folder should be created if the path provided doesn't exist</param>
        /// <returns>
        /// The content of the file, if it exists. If the file or the folder doesn't exists (or an unexpected exception was thrown) then a null string is returned.
        /// </returns>
        public static string? ReadContent(string folder, string file, bool forceFolderCreation = true, bool filePathIsAbsolute = false)
        {
            if (string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(file))
            {
                Scriptorium.Warn($"Either folder <{folder}> or file <{file}> path is empty / null", logDom);
                return null;
            }
            try
            {
                if (!CanUseFolder(folder, forceFolderCreation))
                    return null;
                var filePath = filePathIsAbsolute ? file : Path.Combine(folder, file);
                if (!CanUseFile(false, filePath))
                    return null;
                return File.ReadAllText(filePath);
            }
            catch(Exception ex)
            {
                Scriptorium.LogException(ex, logDom);
            }
            return null;
        }
        public static OpsResultSimple SaveContent(string folder, string file, string data, bool forceFolderCreation = true, bool forceFileCreation = true)
        {
            if (string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(file))
            {
                string message = $"Either folder <{folder}> or file <{file}> path is empty / null";
                Scriptorium.Error(message, logDom);
                return OpsResultSimple.FailedResult(message);
            }
            try
            {
                OpsResultSimple folderOps = CanUseFolder(folder, forceFolderCreation);
                if (!folderOps)
                    return folderOps;
                var filePath = Path.Combine(folder, file);
                OpsResultSimple fileOps = CanUseFile(forceFileCreation, filePath);
                if (!fileOps)
                    return fileOps;
                File.WriteAllText(filePath, data);
                return OpsResultSimple.SuccessfulResult();
            }
            catch(Exception ex)
            {
                Scriptorium.LogException(ex, logDom);
                return OpsResultSimple.FailedResult(ex.Message);
            }
        }
        public static OpsResultSimple SaveContent(string path, string data, bool forceFolderCreation = true, bool forceFileCreation = true)
        {
            if (string.IsNullOrEmpty(path))
            {
                string message = $"<{path}> path is empty / null";
                Scriptorium.Error(message, logDom);
                return OpsResultSimple.FailedResult(message);
            }
            try
            {
                OpsResultSimple folderOps = CanUseFolder(path, forceFolderCreation);
                if (!folderOps)
                    return folderOps;
                OpsResultSimple fileOps = CanUseFile(forceFileCreation, path);
                if (!fileOps)
                    return fileOps;
                File.WriteAllText(path, data);
                return OpsResultSimple.SuccessfulResult();
            }
            catch(Exception ex)
            {
                Scriptorium.LogException(ex, logDom);
                return OpsResultSimple.FailedResult(ex.Message);
            }
        }

        public static OpsResultSimple CreateNewFile(string path, bool crucialOperation = false)
        {
            if (File.Exists(path))
                return OpsResultSimple.SuccessfulResult();
            try
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(path, nameof(path));
                var ops = TryCreateFolder(path);
                if (!ops)
                    return ops;
                using var f = File.Create(path);
                f.Dispose();
                return OpsResultSimple.SuccessfulResult();
            }
            catch (Exception ex)
            {
                if (crucialOperation)
                    throw ex;
                // Scriptorium.Error("[SECRETARY] File creation operation failed with following exception: ");
                Scriptorium.LogException(ex, logDom);
                return OpsResultSimple.FailedResult("Failed with exception: " + ex.Message);
            }
        }

        private static OpsResultSimple TryCreateFolder(string path)
        {
            try
            {
                string directory = Path.GetDirectoryName(path)!;
                Directory.CreateDirectory(directory);
            }
            catch (Exception ex)
            {
                return OpsResultSimple.FailedResult(ex.Message);
            }
            return OpsResultSimple.SuccessfulResult();
        }

        private static OpsResultSimple CanUseFile(bool forceFileCreation, string filePath)
        {
            if (!File.Exists(filePath))
                if (forceFileCreation)
                {
                    var f = File.Create(filePath);
                    f.Dispose();
                }
                else
                {
                    string message = $"File <{filePath}> can not be used / created, as it doesn't exist and won't be created by command";
                    Scriptorium.Error(message, logDom);
                    return OpsResultSimple.FailedResult(message);
                }
            return OpsResultSimple.SuccessfulResult();
        }

        private static OpsResultSimple CanUseFolder(string folder, bool forceFolderCreation)
        {
            //Checking if folder path is actually a file path
            if (folder.Contains('.'))
                folder = Path.GetPathRoot(folder)!;
            if (!Directory.Exists(folder))
                if (forceFolderCreation)
                    Directory.CreateDirectory(folder);
                else
                {
                    string message = $"Content could not be saved or loaded, as the folder <{folder}> doesn't exists and is not forced to be created";
                    Scriptorium.Error(message, logDom);
                    return OpsResultSimple.FailedResult(message);
                }

            return OpsResultSimple.SuccessfulResult();
        }
    }
}
