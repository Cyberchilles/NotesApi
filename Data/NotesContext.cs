using Microsoft.EntityFrameworkCore;
using NotesApi.Models;

namespace NotesApi.Data;

public class NotesContext(DbContextOptions<NotesContext> options) : DbContext(options)
{
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>().HasIndex(user => user.Email).IsUnique();
        modelBuilder.Entity<Note>().HasOne<UserAccount>().WithMany().HasForeignKey(note => note.UserId);
    }
}
