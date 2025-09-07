using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 4)
        {
            Console.WriteLine("Error: Insufficient arguments provided.");
            Console.WriteLine("It is needed: sourceFolderPath replicaFolderPath intervalInSeconds logFilePath");
            return;
        }

        string sourcePath = args[0];
        string replicaPath = args[1];
        if (!int.TryParse(args[2], out int interval) || interval <= 0)
        {
            Console.WriteLine($"Error: Invalid synchronization interval '{args[2]}'.");
            return;
        }
        string logFilePath = args[3];

        if (!Directory.Exists(sourcePath))
        {
            Console.WriteLine($"Error: Source folder not found at '{sourcePath}'.");
            return;
        }

        if (!Directory.Exists(replicaPath))
        {
            try
            {
                Directory.CreateDirectory(replicaPath);
                Console.WriteLine($"Created replica folder at '{replicaPath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: Could not create replica folder. {ex.Message}");
                return;
            }
        }

        Console.WriteLine($"Starting synchronization between '{sourcePath}' and '{replicaPath}' every {interval} seconds. Log file: '{logFilePath}'");
        var synchronizer = new FolderSynchronizer(sourcePath, replicaPath, logFilePath);
        while (true)
        {
            synchronizer.Synchronize();
            Thread.Sleep(interval * 1000);
        }
    }
}