using AdventureGame;

public class Program
{
    public static void Main()
    {
        Room entrance = new Room("Entrance", "Daylight reaches the doorway.");
        Room gallery  = new Room("Gallery", "Faded banners hang on the walls.");
        Room clone    = new Room("Gallery", "Faded banners hang on the walls.");
        Room alias    = gallery;

        alias.Description = "A skylight now illuminates the Gallery.";

        Console.WriteLine($"{entrance.Name}: {entrance.Description}");
        Console.WriteLine($"{gallery.Name}: {gallery.Description}");
        Console.WriteLine($"{alias.Name}: {alias.Description}");
        Console.WriteLine($"{clone.Name}: {clone.Description}");
        Console.WriteLine();
        Console.WriteLine($"Alias points to the same instance as Gallery: {ReferenceEquals(alias, gallery)}");
        Console.WriteLine($"Clone points to the same instance as Gallery: {ReferenceEquals(clone, gallery)}");
    }
}
