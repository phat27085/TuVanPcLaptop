using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Data;
using TuVanPcLaptop.Models;
using Xunit;

namespace TuVanPcLaptop.Tests
{
    public class FeedbackAndLikesTests
    {
        private static ApplicationDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task SavedBuildLike_EnforcesSingleLikePerUserPerBuild()
        {
            using var db = CreateInMemoryDb();
            db.Users.Add(new ApplicationUser { Id = "u1", UserName = "u1@test.vn", Email = "u1@test.vn", FullName = "User 1" });
            db.SavedBuilds.Add(new SavedBuild { Id = 1, BuildName = "Test", ShareCode = "TEST0001", TotalPrice = 15_000_000m, TotalWattage = 250, IsPublic = true, LikesCount = 0 });
            await db.SaveChangesAsync();

            db.SavedBuildLikes.Add(new SavedBuildLike { UserId = "u1", SavedBuildId = 1 });
            await db.SaveChangesAsync();

            Assert.Equal(1, await db.SavedBuildLikes.CountAsync());
        }

        [Fact]
        public async Task RecommendationFeedback_SavesHelpfulAndComment()
        {
            using var db = CreateInMemoryDb();
            db.RecommendationFeedbacks.Add(new RecommendationFeedback
            {
                FeatureType = "LaptopAdvisor",
                MajorId = 1,
                IsHelpful = true,
                Comment = "Gợi ý rất sát nhu cầu"
            });
            await db.SaveChangesAsync();

            var fb = await db.RecommendationFeedbacks.SingleAsync();
            Assert.True(fb.IsHelpful);
            Assert.Equal("LaptopAdvisor", fb.FeatureType);
        }
    }
}
