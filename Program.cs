using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Note
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
}

class Program
{
    static string filePath = "notes.json";
    static List<Note> notes = new List<Note>();

    static void Main()
    {
        LoadNotes();

        while (true)
        {
            Console.WriteLine("\n===== NOTEBOOK APPLICATION =====");
            Console.WriteLine("1. Add Note");
            Console.WriteLine("2. List Notes");
            Console.WriteLine("3. Update Note");
            Console.WriteLine("4. Delete Note");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddNote();
                    break;

                case "2":
                    ListNotes();
                    break;

                case "3":
                    UpdateNote();
                    break;

                case "4":
                    DeleteNote();
                    break;

                case "5":
                    SaveNotes();
                    Console.WriteLine("Exiting the program...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void AddNote()
    {
        Console.Write("Enter note title: ");
        string title = Console.ReadLine();

        Console.Write("Enter note content: ");
        string content = Console.ReadLine();

        int newId = notes.Count > 0 ? notes[notes.Count - 1].Id + 1 : 1;

        Note note = new Note
        {
            Id = newId,
            Title = title,
            Content = content,
            CreatedAt = DateTime.Now
        };

        notes.Add(note);
        SaveNotes();

        Console.WriteLine("Note added successfully.");
    }

    static void ListNotes()
    {
        if (notes.Count == 0)
        {
            Console.WriteLine("There are no saved notes.");
            return;
        }

        Console.WriteLine("\n===== SAVED NOTES =====");

        foreach (Note note in notes)
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine("ID: " + note.Id);
            Console.WriteLine("Title: " + note.Title);
            Console.WriteLine("Content: " + note.Content);
            Console.WriteLine("Created At: " + note.CreatedAt);
        }
    }

    static void UpdateNote()
    {
        Console.Write("Enter the ID of the note to update: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Note note = notes.Find(n => n.Id == id);

        if (note == null)
        {
            Console.WriteLine("No note found with this ID.");
            return;
        }

        Console.Write("Enter new title: ");
        note.Title = Console.ReadLine();

        Console.Write("Enter new content: ");
        note.Content = Console.ReadLine();

        SaveNotes();

        Console.WriteLine("Note updated successfully.");
    }

    static void DeleteNote()
    {
        Console.Write("Enter the ID of the note to delete: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Note note = notes.Find(n => n.Id == id);

        if (note == null)
        {
            Console.WriteLine("No note found with this ID.");
            return;
        }

        notes.Remove(note);
        SaveNotes();

        Console.WriteLine("Note deleted successfully.");
    }

    static void SaveNotes()
    {
        string json = JsonSerializer.Serialize(notes, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }

    static void LoadNotes()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            if (!string.IsNullOrWhiteSpace(json))
            {
                notes = JsonSerializer.Deserialize<List<Note>>(json);
            }
        }
    }
}