using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Learning C# Basics", "Code Academy", 600);

        video1.AddComment(new Comment("John", "Great explanation!"));
        video1.AddComment(new Comment("Sarah", "This helped me a lot."));
        video1.AddComment(new Comment("Mike", "Very easy to understand."));

        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Top 10 Soccer Goals", "Soccer World", 480);

        video2.AddComment(new Comment("Lucas", "Amazing goals!"));
        video2.AddComment(new Comment("David", "The last goal was incredible."));
        video2.AddComment(new Comment("Anna", "I love soccer!"));

        videos.Add(video2);

        // Video 3
        Video video3 = new Video("How to Cook Pasta", "Cooking with Emma", 720);

        video3.AddComment(new Comment("Emily", "Looks delicious!"));
        video3.AddComment(new Comment("James", "I will try this recipe."));
        video3.AddComment(new Comment("Sophia", "Thank you for sharing!"));

        videos.Add(video3);

        // Video 4
        Video video4 = new Video("Exploring Chicago", "Travel Adventures", 900);

        video4.AddComment(new Comment("Daniel", "Chicago is beautiful!"));
        video4.AddComment(new Comment("Olivia", "I want to visit someday."));
        video4.AddComment(new Comment("Chris", "Great video!"));

        videos.Add(video4);

        // Display all videos
        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}
