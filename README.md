Folder Synchronization Tool

This is a console-based application written in C# that synchronizes a source folder with a replica folder. 
The tool is designed to be resilient, handling file and directory operations with robust error handling and logging.

The synchronization process performs the following operations at a user-defined interval:

Copies/Updates Files: All files from the source folder that are not present in the replica, or have a different content, are copied.

Creates Directories: Any subdirectories in the source folder that are not present in the replica are created.

Deletes Redundant Items: Files and directories in the replica that no longer exist in the source folder are removed.

How to Use

To build the program you need to provide the following command:

dotnet build

To run the program, you need to provide four command-line arguments in the following order:

source_folder_path replica_folder_path synchronization_interval_in_seconds log_file_path

Example:
To synchronize a folder named /Users/user/source with /Users/user/replica every 100 seconds and log the output to sync.txt, use the following command:

dotnet run /Useers/user/source /Users/user/replica 100 /User/user/sync.txt

Key Features
Continuous Synchronization: The program runs indefinitely, performing synchronization at the specified interval.

Detailed Logging: All actions, including file copies, deletions, and any errors, are logged to a text file for auditing and troubleshooting.

Resilient Design: The application handles individual file and directory errors gracefully. 
If a specific file operation fails (e.g., due to permissions), the program logs the error and continues to the next item instead of crashing.

Project Structure
Program.cs: Contains the application's entry point, handles command-line argument parsing, and manages the main synchronization loop.

FolderSynchronizer.cs: Encapsulates the core synchronization logic, including the methods for copying, updating, and cleaning up files and directories.