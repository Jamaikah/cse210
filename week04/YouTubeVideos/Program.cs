using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Learning Guitar - Beginner Fingerstyle Tutorial", "Guitar Sessions", 600);
        video1._comments.Add(new Comment("Patrick", "I've been trying to learn fingerstyle, and this tutorial actually helped me understand the basics!"));
        video1._comments.Add(new Comment("Suzanne", "The sound of an acoustic guitar is just so relaxing."));
        video1._comments.Add(new Comment("Giorjia", "I've been playing guitar for two years, but there's still so much to learn."));
        videos.Add(video1);

        Video video2 = new Video("Capturing Beautiful Moments", "Lakbay Buhay", 300);
        video2._comments.Add(new Comment("Khriza", "I love how a simple photo can capture so many memories."));
        video2._comments.Add(new Comment("Iris", "The scenery is beautiful! What camera did you use?"));
        video2._comments.Add(new Comment("Arns", "Photography makes me appreciate the little details around me."));
        videos.Add(video2);

        Video video3 = new Video("Frieren Beyond Journey's End - Why This Anime Is Special", "Aniverse PH", 420);
        video3._comments.Add(new Comment("Maureen", "This anime reminds me to appreciate the little moments in life."));
        video3._comments.Add(new Comment("Mai", "The storytelling is beautiful. Can't wait for the manga to finish."));
        video3._comments.Add(new Comment("Jana", "Frieren is one of those anime that makes you reflect on life."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine();
            Console.WriteLine($"Title: {video._title}");
            Console.WriteLine($"Author: {video._author}");
            Console.WriteLine($"Length: {video._length} seconds");
            Console.WriteLine($"Number of Comments: {video.GetNumberOfComments()}");
            Console.WriteLine($"Comments:");

            foreach (Comment comment in video._comments)
            {
                Console.WriteLine($"    {comment._name}: {comment._text}");
            }

            Console.WriteLine();
        }

    }
}