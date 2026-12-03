using IndieVault.Models;
using IndieVault.Repositories.Write.Implementations;
using IndieVault.Tests.TestHelpers;

namespace IndieVault.Tests.Repositories
{
    // Exercises the generic WriteRepository<T> (EF Core create/update/delete) through a concrete
    // entity (Genre). Reads moved to the Dapper-backed read repositories and are covered there.
    public class WriteRepositoryTests
    {
        [Fact]
        public async Task CreateAsync_PersistsEntityAndAssignsId()
        {
            using var context = InMemoryContext.Create();
            var repository = new WriteRepository<Genre>(context);

            var created = await repository.CreateAsync(new Genre { Name = "Action" });

            Assert.True(created.Id > 0);
            Assert.Single(context.Genres);
        }

        [Fact]
        public async Task UpdateAsync_SavesChanges()
        {
            var dbName = Guid.NewGuid().ToString();
            int id;
            using (var context = InMemoryContext.Create(dbName))
            {
                var repository = new WriteRepository<Genre>(context);
                var genre = await repository.CreateAsync(new Genre { Name = "Racng" });
                genre.Name = "Racing";
                await repository.UpdateAsync(genre);
                id = genre.Id;
            }

            using var verify = InMemoryContext.Create(dbName);
            Assert.Equal("Racing", (await verify.Genres.FindAsync(id))!.Name);
        }

        [Fact]
        public async Task DeleteAsync_RemovesEntity()
        {
            using var context = InMemoryContext.Create();
            var repository = new WriteRepository<Genre>(context);
            var genre = await repository.CreateAsync(new Genre { Name = "Horror" });

            await repository.DeleteAsync(genre.Id);

            Assert.Empty(context.Genres);
        }

        [Fact]
        public async Task DeleteAsync_Throws_WhenEntityMissing()
        {
            using var context = InMemoryContext.Create();
            var repository = new WriteRepository<Genre>(context);

            var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => repository.DeleteAsync(42));
            Assert.Contains("Genre", ex.Message);
        }
    }
}
