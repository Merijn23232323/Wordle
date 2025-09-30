using Wordle.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace Wordle.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {

            using (var context = new WordleContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<WordleContext>>()))
            {
                // Look for any words.
                if (context.Wordcs.Any())
                {
                    return;   // DB has been seeded
                }
                context.Wordcs.AddRange(
                    new Wordcs
                    {
                        Letters = "apple",
                        Length = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Wordcs
                    {
                        Letters = "grape",
                        Length = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Wordcs
                    {
                        Letters = "peach",
                        Length = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Wordcs
                    {
                        Letters = "mango",
                        Length = 5,
                        CreatedAt = DateTime.Now
                    },
                    new Wordcs
                    {
                        Letters = "berry",
                        Length = 5,
                        CreatedAt = DateTime.Now
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
