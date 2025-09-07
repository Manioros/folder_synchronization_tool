using System.Security.Cryptography;

class FolderSynchronizer
{
    private readonly string _sourcePath;
    private readonly string _replicaPath;
    private readonly string _logFilePath;

    public FolderSynchronizer(string sourcePath, string replicaPath, string logFilePath)
    {
        _sourcePath = sourcePath;
        _replicaPath = replicaPath;
        _logFilePath = logFilePath;
    }

    public void Synchronize()
    {
        Log("Starting synchronization...");
        SynchronizeFolders(_sourcePath, _replicaPath);
        CleanUpReplica(_sourcePath, _replicaPath);
        Log("Synchronization complete.");
    }

    private void SynchronizeFolders(string source, string replica)
    {
        SynchronizeFiles(source, replica);
        SynchronizeSubdirectories(source, replica);
    }

    private void SynchronizeFiles(string source, string replica)
    {
        foreach (var sourceFile in Directory.GetFiles(source))
        {
            string fileName = Path.GetFileName(sourceFile);
            string replicaFile = Path.Combine(replica, fileName);
            try
            {
                if (!File.Exists(replicaFile) || !FilesAreEqual(sourceFile, replicaFile))
                {
                    File.Copy(sourceFile, replicaFile, true);
                    Log($"Copied/updated file: {sourceFile} to {replicaFile}");
                }
            }
            catch (Exception ex)
            {
                Log($"Error: Could not synchronize file '{sourceFile}'. {ex.Message}");
            }
        }
    }

    private void SynchronizeSubdirectories(string source, string replica)
    {
        foreach (var sourceDir in Directory.GetDirectories(source))
        {
            string dirName = Path.GetFileName(sourceDir);
            string replicaDir = Path.Combine(replica, dirName);
            try
            {
                if (!Directory.Exists(replicaDir))
                {
                    Directory.CreateDirectory(replicaDir);
                    Log($"Created directory: {replicaDir}");
                }
                SynchronizeFolders(sourceDir, replicaDir);
            }
            catch (Exception ex)
            {
                Log($"Error: Could not synchronize directory '{sourceDir}'. {ex.Message}");
            }
        }
    }

    private void CleanUpReplica(string source, string replica)
    {
        CleanUpReplicaFiles(source, replica);
        CleanUpReplicaDirectories(source, replica);
    }

    private void CleanUpReplicaFiles(string source, string replica)
    {
        foreach (var replicaFile in Directory.GetFiles(replica))
        {
            string fileName = Path.GetFileName(replicaFile);
            string sourceFile = Path.Combine(source, fileName);
            try
            {
                if (!File.Exists(sourceFile))
                {
                    File.Delete(replicaFile);
                    Log($"Removed file: {replicaFile}");
                }
            }
            catch (Exception ex)
            {
                Log($"Error: Could not remove file '{replicaFile}'. {ex.Message}");
            }
        }
    }

    private void CleanUpReplicaDirectories(string source, string replica)
    {
        foreach (var replicaDir in Directory.GetDirectories(replica))
        {
            string dirName = Path.GetFileName(replicaDir);
            string sourceDir = Path.Combine(source, dirName);
            try
            {
                if (!Directory.Exists(sourceDir))
                {
                    Directory.Delete(replicaDir, true);
                    Log($"Removed directory: {replicaDir}");
                }
                else
                {
                    CleanUpReplica(sourceDir, replicaDir);
                }
            }
            catch (Exception ex)
            {
                Log($"Error: Could not remove directory '{replicaDir}'. {ex.Message}");
            }
        }
    }

    private  bool FilesAreEqual(string file1, string file2)
    {
        if (new FileInfo(file1).Length != new FileInfo(file2).Length)
        {
            return false;
        }

        try
        {
            using var md5 = MD5.Create();
            using var stream1 = File.OpenRead(file1);
            using var stream2 = File.OpenRead(file2);
            var hash1 = md5.ComputeHash(stream1);
            var hash2 = md5.ComputeHash(stream2);
            for (int i = 0; i < hash1.Length; i++)
            {
                if (hash1[i] != hash2[i])
                {
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            Log($"Error: An error occurred while comparing files '{file1}' and '{file2}'. {ex.Message}");
            return false;
        }
    }

    private void Log(string message)
    {
        string logEntry = $"{DateTime.Now}: {message}";
        Console.WriteLine(logEntry);
        try
        {
            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: A critical error occurred while writing to the log file. {ex.Message}");
        }
    }
}