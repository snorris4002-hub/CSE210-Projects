using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video(
            "Why Sand is a great replacement for salt.", "R0ckE4t3r5667", 1000);

        video1.AddComment(new Comment(
            "JuanGonzalez2005", "Guys, how do it type?"));
        video1.AddComment(new Comment(
            "TexasW0mbat", "Thanks, Im now in the hospital because of this video."));
        video1.AddComment(new Comment(
            "The Home Depot Toilet Tester", "I have early access to Garrys Mod."));

        Video video2 = new Video(
            "The Mr Beast situation is crazy", "Generic Drama Channel", 1803890);

        video2.AddComment(new Comment(
            "Normie", "Oh my Gosh, Mr Best is over now."));
        video2.AddComment(new Comment(
            "Gulible", "SMH Mr Beast cant keep getting away with this..."));
        video2.AddComment(new Comment(
            "Clearly a Bot", "The Video was informative. Its a shame that Seals have to go through life like this."));

        Video video3 = new Video(
            "AI genrated Short of Big Chungus smocking Weed", "uvygsdnuwnf.-15nf.7s", 30);

        video3.AddComment(new Comment(
            "Clearly a 10 yr old", "LOl Tat was very funnee."));
        video3.AddComment(new Comment(
            "A Bot", "Thank you for showing this video david."));
        video3.AddComment(new Comment(
            "Paint sniffer", "Man that gas station AI really hits different now."));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}