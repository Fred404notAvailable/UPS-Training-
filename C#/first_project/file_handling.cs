using System;
using System.IO;

public class Folder {

    private string folderPath;
    private string filePath;

    public Folder(string filename) {
        folderPath = Directory.GetCurrentDirectory();
        filePath = Path.Combine(folderPath, filename);
    }

    public void CreateDir() {
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);
        else
            Console.WriteLine("Directory already exists: " + folderPath);
    }

    public void CreateFile() {
        if (!File.Exists(filePath)) {
            File.Create(filePath).Close();
            Console.WriteLine("File created: " + filePath);
        } else {
            Console.WriteLine("File already exists: " + filePath);
        }
    }

    public void WriteFile(string text) {
        File.WriteAllText(filePath, text);
        Console.WriteLine("Content written to: " + filePath);
    }

    public void ReadFile() {
        if (File.Exists(filePath)) {
            Console.WriteLine("--- File Contents ---");
            Console.WriteLine(File.ReadAllText(filePath));
            Console.WriteLine("---------------------");
        } else {
            Console.WriteLine("File not found: " + filePath);
        }
    }

    public string GetFilePath() {
        return filePath;
    }

    public static void Main(string[] args) {
        Console.WriteLine("--- File Handling ---\n");

        Console.Write("Enter filename (e.g. notes.txt): ");
        string filename = Console.ReadLine();

        Folder folder = new Folder(filename);

        while (true) {
            Console.WriteLine("1. Create File");
            Console.WriteLine("2. Write to File");
            Console.WriteLine("3. Read File");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1") {
                folder.CreateFile();

            } else if (choice == "2") {
                Console.Write("Enter text to write: ");
                string text = Console.ReadLine();
                folder.WriteFile(text);

            } else if (choice == "3") {
                folder.ReadFile();

            } else if (choice == "4") {
                break;

            } else {
                Console.WriteLine("Invalid option. Please choose 1-4.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("File handling process has ended.");
    }
}
