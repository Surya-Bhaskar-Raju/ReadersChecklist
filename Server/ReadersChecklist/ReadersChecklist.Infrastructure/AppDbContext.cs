using Microsoft.EntityFrameworkCore;
using ReadersChecklist.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadersChecklist.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Genre> Genres { get; set; } = null!;
        public DbSet<Trope> Tropes { get; set; } = null!;
        public DbSet<Series> Series { get; set; } = null!;
            public DbSet<Author> Authors { get; set; }= null!;
        public DbSet<User> Users { get; set; } = null!; 
        public DbSet<BookGenre> BookGenres { get; set; } = null!;
        public DbSet<BookTrope> BookTropes { get; set; } = null!;
        public DbSet<Journal> Journals { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Book>()
                .Property(b=>b.Status)
                .HasConversion<int>();

            modelBuilder.Entity<BookGenre>()
                .HasKey(bg => new { bg.BookId, bg.GenreId });

            modelBuilder.Entity<BookGenre>()
                .HasOne(bg => bg.Book)
                .WithMany(b => b.BookGenres)
                .HasForeignKey(bg => bg.BookId);

            modelBuilder.Entity<BookGenre>()
                .HasOne(bg => bg.Genre)
                .WithMany(g => g.BookGenres)
                .HasForeignKey(bg => bg.GenreId);

            modelBuilder.Entity<BookTrope>()
            .HasKey(bt => new { bt.BookId, bt.TropeId });

            modelBuilder.Entity<BookTrope>()
                .HasOne(bt => bt.Book)
                .WithMany(b => b.BookTropes)
                .HasForeignKey(bt => bt.BookId);

            modelBuilder.Entity<BookTrope>()
                .HasOne(bt => bt.Trope)
                .WithMany(t => t.BookTropes)
                .HasForeignKey(bt => bt.TropeId);

            modelBuilder.Entity<Book>()
            .HasIndex(b => b.Title);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Status);

            modelBuilder.Entity<Author>()
                .HasIndex(a => a.Name);

            modelBuilder.Entity<Genre>()
                .HasIndex(g => g.Name);

            modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Series)
                .WithMany(s => s.Books)
                .HasForeignKey(b => b.SeriesId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Journal>()
                .HasOne(j => j.Book)
                .WithMany(b => b.Journals)
                .HasForeignKey(j => j.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }



    }
}
