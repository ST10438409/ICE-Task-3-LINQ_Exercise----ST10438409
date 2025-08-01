using LinqExercise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Dylan Shortt
// C# LINQ Exercise
// This program demonstrates various LINQ operations on a list of posts.
// ST-10438409

namespace LINQ_Exercise
{
    internal class Program
    {

        static void Main(string[] args)
        {
            // Sample posts for demonstration
            List<Post> posts = PostRepository.GetSamplePosts();

            // Displaying the total number of posts
            Console.WriteLine($"📌 Total Posts: {Post.CountPosts(posts)}");

            // Displaying the most liked post
            var mostLikedPost = Post.GetMostLikedPost(posts);
            Console.WriteLine($"\n🔥 Most Liked Post:\n{mostLikedPost}");

            // Displaying posts containing the word "morning"
            var morningPosts = Post.GetMorningPosts(posts);
            Console.WriteLine("\n🌅 Posts Containing 'morning':");
            morningPosts.ForEach(post => Console.WriteLine(post));

            // Displaying the average number of likes
            Console.WriteLine($"\n📊 Average Likes: {Post.GetAverageLikes(posts):F2}");

            // Displaying the top 3 most liked posts
            var top3Posts = Post.GetTop3Posts(posts);
            Console.WriteLine("\n🏆 Top 3 Most Liked Posts:");
            top3Posts.ForEach(post => Console.WriteLine(post));
        }
    }
}
