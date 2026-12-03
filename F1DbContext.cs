using Microsoft.EntityFrameworkCore;
using F1_Webservice.Models;

namespace F1_Webservice;

public class F1DbContext(DbContextOptions<F1DbContext> options) : DbContext(options)
{
    public DbSet<StoredRace> Races => Set<StoredRace>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<RaceResult> Results => Set<RaceResult>();
    public DbSet<DriverStanding> DriverStandings => Set<DriverStanding>();
    public DbSet<TeamStanding> TeamStandings => Set<TeamStanding>();

    public DbSet<QuizUser> QuizUsers => Set<QuizUser>();

    // Map the existing tables without changing the database or Vue's JSON fields.
    protected override void OnModelCreating(ModelBuilder model)
    {
        var quizUser = model.Entity<QuizUser>();
        quizUser.ToTable("quiz_user");
        quizUser.HasKey(u => u.user_id);
        quizUser.Property(u => u.user_id).ValueGeneratedOnAdd();
        quizUser.Property(u => u.username).HasMaxLength(50).IsRequired();
        quizUser.HasIndex(u => u.username).IsUnique();
        quizUser.Property(u => u.quiz_score).HasDefaultValue(0);

        var race = model.Entity<StoredRace>();
        race.ToTable("f1_races");
        race.HasKey(r => r.session_key);
        race.Property(r => r.session_key).ValueGeneratedNever();
        race.Property(r => r.meeting_name).HasColumnName("race_name");
        race.Property(r => r.circuit_short_name).HasColumnName("circuit");
        race.Property(r => r.country_name).HasColumnName("country");
        race.Property(r => r.date_start).HasColumnName("race_date");
        race.Ignore(r => r.round);
        race.Ignore(r => r.drivers);
        race.Ignore(r => r.results);

        model.Entity<Driver>().ToTable("f1_drivers").HasKey(d => new { d.session_key, d.driver_number });

        var result = model.Entity<RaceResult>();
        result.ToTable("f1_results");
        result.HasKey(r => new { r.session_key, r.driver_number });
        result.Property(r => r.number_of_laps).HasColumnName("laps");

        var driverStanding = model.Entity<DriverStanding>();
        driverStanding.ToTable("f1_driver_standings");
        driverStanding.HasKey(s => new { s.session_key, s.driver_number });
        driverStanding.Property(s => s.position_current).HasColumnName("position");
        driverStanding.Property(s => s.points_current).HasColumnName("points").HasPrecision(7, 2);

        var teamStanding = model.Entity<TeamStanding>();
        teamStanding.ToTable("f1_team_standings");
        teamStanding.HasKey(s => new { s.session_key, s.team_name });
        teamStanding.Property(s => s.team_name).HasMaxLength(100);
        teamStanding.Property(s => s.position_current).HasColumnName("position");
        teamStanding.Property(s => s.points_current).HasColumnName("points").HasPrecision(7, 2);
    }
}
