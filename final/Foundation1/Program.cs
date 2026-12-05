using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Learn C# Basics", "Code Academy", 600);
        video1.AddComment(new Comment("Alex", "This was very helpful!"));
        video1.AddComment(new Comment("Jamie", "I learned a lot."));
        video1.AddComment(new Comment("Taylor", "Great explanation."));
        videos.Add(video1);

        Video video2 = new Video("Cooking a Perfect Steak", "Food Channel", 480);
        video2.AddComment(new Comment("Morgan", "That looks delicious."));
        video2.AddComment(new Comment("Chris", "I will try this recipe."));
        video2.AddComment(new Comment("Jordan", "Very clear instructions."));
        videos.Add(video2);

        Video video3 = new Video("Top Travel Destinations", "Travel World", 720);
        video3.AddComment(new Comment("Sam", "These places look amazing."));
        video3.AddComment(new Comment("Casey", "I want to visit them."));
        video3.AddComment(new Comment("Riley", "Great video!"));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    
    }
}