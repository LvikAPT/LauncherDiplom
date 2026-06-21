using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Launcher.Models;

public partial class GameDbContext : DbContext
{
    public GameDbContext()
    {
    }

    public GameDbContext(DbContextOptions<GameDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Achievement> Achievements { get; set; }

    public virtual DbSet<EquipmentSlot> EquipmentSlots { get; set; }

    public virtual DbSet<ItemInstance> ItemInstances { get; set; }

    public virtual DbSet<ItemTemplate> ItemTemplates { get; set; }

    public virtual DbSet<Safe> Saves { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAchievement> UserAchievements { get; set; }

    public virtual DbSet<UserSession> UserSessions { get; set; }

    public virtual DbSet<UserSetting> UserSettings { get; set; }

    public virtual DbSet<UserSkill> UserSkills { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=gameDB;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<Achievement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("achievements_pkey");

            entity.ToTable("achievements");

            entity.HasIndex(e => e.Code, "achievements_code_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.RequiredProgress)
                .HasDefaultValue(1)
                .HasColumnName("required_progress");
        });

        modelBuilder.Entity<EquipmentSlot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_slots_pkey");

            entity.ToTable("equipment_slots");

            entity.HasIndex(e => e.SlotName, "equipment_slots_slot_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SlotName)
                .HasMaxLength(50)
                .HasColumnName("slot_name");
        });

        modelBuilder.Entity<ItemInstance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_instances_pkey");

            entity.ToTable("item_instances");

            entity.HasIndex(e => new { e.UserId, e.SaveId }, "idx_item_instances_user_save");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcquiredAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("acquired_at");
            entity.Property(e => e.Equipped)
                .HasDefaultValue(false)
                .HasColumnName("equipped");
            entity.Property(e => e.EquippedSlotId).HasColumnName("equipped_slot_id");
            entity.Property(e => e.SaveId).HasColumnName("save_id");
            entity.Property(e => e.TemplateId).HasColumnName("template_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.EquippedSlot).WithMany(p => p.ItemInstances)
                .HasForeignKey(d => d.EquippedSlotId)
                .HasConstraintName("item_instances_equipped_slot_id_fkey");

            entity.HasOne(d => d.Save).WithMany(p => p.ItemInstances)
                .HasForeignKey(d => d.SaveId)
                .HasConstraintName("item_instances_save_id_fkey");

            entity.HasOne(d => d.Template).WithMany(p => p.ItemInstances)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("item_instances_template_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.ItemInstances)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("item_instances_user_id_fkey");
        });

        modelBuilder.Entity<ItemTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("item_templates_pkey");

            entity.ToTable("item_templates");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IconPath)
                .HasMaxLength(255)
                .HasColumnName("icon_path");
            entity.Property(e => e.IsEquippable)
                .HasDefaultValue(false)
                .HasColumnName("is_equippable");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SlotId).HasColumnName("slot_id");
            entity.Property(e => e.Stats)
                .HasColumnType("jsonb")
                .HasColumnName("stats");

            entity.HasOne(d => d.Slot).WithMany(p => p.ItemTemplates)
                .HasForeignKey(d => d.SlotId)
                .HasConstraintName("item_templates_slot_id_fkey");
        });

        modelBuilder.Entity<Safe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("saves_pkey");

            entity.ToTable("saves");

            entity.HasIndex(e => new { e.UserId, e.SlotNumber }, "idx_saves_user_slot").IsUnique();

            entity.HasIndex(e => new { e.UserId, e.SlotNumber }, "saves_user_id_slot_number_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CharacterLevel)
                .HasDefaultValue(1)
                .HasColumnName("character_level");
            entity.Property(e => e.CurrentHealth)
                .HasDefaultValue(100)
                .HasColumnName("current_health");
            entity.Property(e => e.Experience)
                .HasDefaultValue(0)
                .HasColumnName("experience");
            entity.Property(e => e.Gold)
                .HasDefaultValue(0)
                .HasColumnName("gold");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .HasDefaultValueSql("'StartZone'::character varying")
                .HasColumnName("location");
            entity.Property(e => e.MaxHealth)
                .HasDefaultValue(100)
                .HasColumnName("max_health");
            entity.Property(e => e.PositionX)
                .HasDefaultValue(0.0)
                .HasColumnName("position_x");
            entity.Property(e => e.PositionY)
                .HasDefaultValue(0.0)
                .HasColumnName("position_y");
            entity.Property(e => e.SlotNumber).HasColumnName("slot_number");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Saves)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("saves_user_id_fkey");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("skills_pkey");

            entity.ToTable("skills");

            entity.HasIndex(e => e.Name, "skills_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.MaxLevel)
                .HasDefaultValue(10)
                .HasColumnName("max_level");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.LastLogin)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("last_login");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
        });

        modelBuilder.Entity<UserAchievement>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.SaveId, e.AchievementId }).HasName("user_achievements_pkey");

            entity.ToTable("user_achievements");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.SaveId).HasColumnName("save_id");
            entity.Property(e => e.AchievementId).HasColumnName("achievement_id");
            entity.Property(e => e.CurrentProgress)
                .HasDefaultValue(0)
                .HasColumnName("current_progress");
            entity.Property(e => e.Unlocked)
                .HasDefaultValue(false)
                .HasColumnName("unlocked");
            entity.Property(e => e.UnlockedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("unlocked_at");

            entity.HasOne(d => d.Achievement).WithMany(p => p.UserAchievements)
                .HasForeignKey(d => d.AchievementId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_achievements_achievement_id_fkey");

            entity.HasOne(d => d.Save).WithMany(p => p.UserAchievements)
                .HasForeignKey(d => d.SaveId)
                .HasConstraintName("user_achievements_save_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserAchievements)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_achievements_user_id_fkey");
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_sessions_pkey");

            entity.ToTable("user_sessions");

            entity.HasIndex(e => e.SessionToken, "user_sessions_session_token_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LoginTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("login_time");
            entity.Property(e => e.LogoutTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("logout_time");
            entity.Property(e => e.SessionToken)
                .HasMaxLength(255)
                .HasColumnName("session_token");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserSessions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("user_sessions_user_id_fkey");
        });

        modelBuilder.Entity<UserSetting>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("user_settings_pkey");

            entity.ToTable("user_settings");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.Fullscreen)
                .HasDefaultValue(true)
                .HasColumnName("fullscreen");
            entity.Property(e => e.ResolutionHeight)
                .HasDefaultValue(1080)
                .HasColumnName("resolution_height");
            entity.Property(e => e.ResolutionWidth)
                .HasDefaultValue(1920)
                .HasColumnName("resolution_width");
            entity.Property(e => e.Volume)
                .HasDefaultValue(0.80000000000000004)
                .HasColumnName("volume");

            entity.HasOne(d => d.User).WithOne(p => p.UserSetting)
                .HasForeignKey<UserSetting>(d => d.UserId)
                .HasConstraintName("user_settings_user_id_fkey");
        });

        modelBuilder.Entity<UserSkill>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.SaveId, e.SkillId }).HasName("user_skills_pkey");

            entity.ToTable("user_skills");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.SaveId).HasColumnName("save_id");
            entity.Property(e => e.SkillId).HasColumnName("skill_id");
            entity.Property(e => e.CurrentLevel)
                .HasDefaultValue(0)
                .HasColumnName("current_level");

            entity.HasOne(d => d.Save).WithMany(p => p.UserSkills)
                .HasForeignKey(d => d.SaveId)
                .HasConstraintName("user_skills_save_id_fkey");

            entity.HasOne(d => d.Skill).WithMany(p => p.UserSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_skills_skill_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserSkills)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_skills_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
