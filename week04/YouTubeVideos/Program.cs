using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("10 Minute Morning Stretch Routine", "FitWithMaya", 615);
        video1.AddComment(new Comment("SarahJenkins", "This really helped my lower back pain!"));
        video1.AddComment(new Comment("Mark_T", "Love the yoga mat you're using, what brand is it?"));
        video1.AddComment(new Comment("ElenaG", "Doing this every day before work now."));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Unboxing the New UltraBook Pro X", "TechInsiderDaily", 840);
        video2.AddComment(new Comment("DevGuru99", "The battery life on this thing looks insane."));
        video2.AddComment(new Comment("ChrisP", "Finally a laptop with enough USB-C ports."));
        video2.AddComment(new Comment("AudioFanatic", "How loud do the fans get under heavy load?"));
        video2.AddComment(new Comment("NadiaK", "Ordered mine yesterday after watching your review!"));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("How to Brew Café-Quality Pour Over Coffee", "BeanCraft", 495);
        video3.AddComment(new Comment("MorningJoe", "That gooseneck kettle makes such a huge difference."));
        video3.AddComment(new Comment("BaristaSam", "Great explanation of bloom time and water temperature."));
        video3.AddComment(new Comment("Tolu_A", "Tried this ratio this morning—best cup I've ever made."));
        videos.Add(video3);

        // Video 4
        Video video4 = new Video("Building a Minimalist Desk Setup on a Budget", "WorkspaceVibes", 730);
        video4.AddComment(new Comment("DesignStudent", "Where did you get that monitor light bar?"));
        video4.AddComment(new Comment("KemiO", "So clean! Cable management is 10/10."));
        video4.AddComment(new Comment("AlexM", "Bookmarking this for when I move into my new apartment."));
        videos.Add(video4);

        // Iterate through the list of videos and display details
        Console.Clear();
        Console.WriteLine("=== YOUTUBE PRODUCT AWARENESS VIDEO REPORT ===\n");

        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
        }
    }
}
