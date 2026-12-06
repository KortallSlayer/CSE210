
using System;
using System.Collections.Generic;
public class Comment
{
    public string Name { get; set; }
    public string Text { get; set; }

    public Comment(string name, string text)
    {
        Name = name;
        Text = text;
    }
}
class Program
{
    static void Main(string[] args)
    {
        // Create video 1
        Video video1 = new Video("Funny Cat Videos", "John Smith", 300);

        video1.AddComment(new Comment("Sarah", "This video is hilarious!"));
        video1.AddComment(new Comment("Mike", "I love cats!"));
        video1.AddComment(new Comment("Emily", "Made my day!"));

        // Create video 2
        Video video2 = new Video("How to Make Pancakes", "Cooking With Alex", 600);

        video2.AddComment(new Comment("Jessica", "These look delicious!"));
        video2.AddComment(new Comment("David", "Great recipe!"));
        video2.AddComment(new Comment("Ashley", "I made these for breakfast."));

        // Create video 3
        Video video3 = new Video("Top 10 Travel Destinations", "Travel Adventures", 900);

        video3.AddComment(new Comment("Chris", "I want to visit all of these places!"));
        video3.AddComment(new Comment("Taylor", "Beautiful locations!"));
        video3.AddComment(new Comment("Jordan", "Thanks for sharing!"));

        // Create video 4
        Video video4 = new Video("Best Gaming Moments", "Gamer World", 450);

        video4.AddComment(new Comment("Alex", "That was awesome!"));
        video4.AddComment(new Comment("Sam", "I love this game!"));
        video4.AddComment(new Comment("Jordan", "Post more videos like this!"));

        // Put all videos into a list
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Loop through each video and display information
        foreach (Video video in videos)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.Length} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");

            Console.WriteLine("Comments:");
            video.DisplayComments();

            Console.WriteLine();
        }
    }
}
