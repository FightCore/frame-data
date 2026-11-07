using FightCore.Models;
using Microsoft.EntityFrameworkCore;

namespace FightCore.FrameData
{
    public class FrameDataContext : DbContext
    {
        public FrameDataContext(DbContextOptions<FrameDataContext> options) : base(options)
        {
        }

        public DbSet<Character> Characters { get; set; }

        public DbSet<Move> Moves { get; set; }

        public DbSet<Hit> Hits { get; set; }

        public DbSet<Hitbox> Hitboxes { get; set; }

        public DbSet<CharacterMiscInfo> CharactersMiscInfos { get; set; }

        public DbSet<CharacterStatistics> CharacterStatistics { get; set; }

        public DbSet<Source> Sources { get; set; }

        public DbSet<AlternativeAnimation> AlternativeAnimations { get; set; }
        
        public DbSet<AnimationCredit> AnimationCredits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
	        base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AlternativeAnimation>().HasOne(animation => animation.Move).WithMany(move => move.AlternativeAnimations).HasForeignKey(animation => animation.MoveId);
            modelBuilder.Entity<Move>().HasOne(move => move.Character).WithMany(character => character.Moves).HasForeignKey(move => move.CharacterId);
            modelBuilder.Entity<Move>().HasMany(move => move.Hits).WithOne().HasForeignKey(hit => hit.MoveId);
            modelBuilder.Entity<Hit>().HasMany(hit => hit.Hitboxes).WithOne(hitbox => hitbox.Hit).HasForeignKey(hitbox => hitbox.HitId);
            modelBuilder.Entity<AlternativeAnimation>().HasOne(alternativeAnimation => alternativeAnimation.Credit).WithMany().HasForeignKey(alternativeAnimation => alternativeAnimation.CreditId);
            modelBuilder.Entity<Move>().HasOne(move => move.AnimationCredit).WithMany().HasForeignKey(move => move.AnimationCreditId);
        }
    }
}
