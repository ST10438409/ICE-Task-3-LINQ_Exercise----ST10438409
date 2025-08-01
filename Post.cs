using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Exercise
{
    public class Post
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int Likes { get; set; }
        public override string ToString()
        {
            return $"Post ID: {Id}, Content: \"{Content}\", Likes: {Likes}";
        }

        // Use LINQ to count the total number of posts
        public static int CountPosts(List<Post> posts)
        {
            return posts.Count();
        }

        // Use LINQ to find the post with the most likes
        public static Post GetMostLikedPost(List<Post> posts)
        {
            return posts.OrderByDescending(p => p.Likes).FirstOrDefault();
        }

        // Use LINQ to find all posts that contain the word "morning".
        public static List<Post> GetMorningPosts(List<Post> posts)
        {
            return posts.Where(p => p.Content.ToLower().Contains("morning".ToLower())).ToList();
        }


        // Use LINQ to find the average number of likes per post
        public static double GetAverageLikes(List<Post> posts)
        {
            return posts.Average(p => p.Likes);
        }

        // Use LINQ to find the top 3 posts and print them in descending order
        public static List<Post> GetTop3Posts(List<Post> posts)
        {
            return posts.OrderByDescending(p => p.Likes).Take(3).ToList();
        }
    }
}
