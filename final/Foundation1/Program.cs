using System;
using System.ComponentModel.DataAnnotations;
using System.Net;

class Program
{

    static void Main(string[] args)
    {
        List<Comment> comments1 = new List<Comment>();
        comments1.Add(new Comment("Sarah Miller", "This was actually really helpful! I finally understand how to pick computer parts."));
        comments1.Add(new Comment("David Chen", "You should have spent a little more on the graphics card."));
        comments1.Add(new Comment("Emily Johnson", "Great video! I'd love to see a $1,000 build next."));
        comments1.Add(new Comment("Michael Brown", "That budget is impressive. Nice work!"));

        List<Comment> comments2 = new List<Comment>();
        comments2.Add(new Comment("James Wilson", "The waterproof matches trick is genius!"));
        comments2.Add(new Comment("Olivia Davis", "I've been camping for years and never thought of some of these."));
        comments2.Add(new Comment("Ryan Thompson", "Please make more videos like this!"));
        comments2.Add(new Comment("Sophia Garcia", "Definitely trying the sleeping bag trick on my next trip."));

        List<Comment> comments3 = new List<Comment>();
        comments3.Add(new Comment("Noah Martinez", "I've made this recipe three times already. Absolutely delicious!"));
        comments3.Add(new Comment("Ava Robinson", "What temperature do you recommend for a pizza stone?"));
        comments3.Add(new Comment("Ethan Clark", "The homemade sauce makes all the difference."));
        comments3.Add(new Comment("Mia Lewis", "My family loved this recipe. Thank you"));



        List<Video> videos = new List<Video>();
        videos.Add(new Video("I Tried Building a Gaming PC for $500", "TechWithJake", 845, comments1));
        videos.Add(new Video("10 Amazing Camping Hacks You Need to Know", "OutdoorAdventures", 632, comments2));
        videos.Add(new Video("How to Make the Perfect Homemade Pizza", "CookingWithEmma", 720, comments3));
        
        foreach (Video video in videos)
        {
            Console.WriteLine("");
            video.DisplayVideo();
        }
    }
    

}