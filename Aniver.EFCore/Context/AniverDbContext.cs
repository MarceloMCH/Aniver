using Aniver.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aniver.EFCore.Context
{
    public class AniverDbContext: DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                AppConfig.GetConnectionString(),
                ServerVersion.AutoDetect(AppConfig.GetConnectionString())
            );
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(b => b.Cpf)
                .HasMaxLength(15)
                .IsRequired();
                entity.HasIndex(b => b.Cpf)
                .IsUnique();
                entity.Property(b => b.FullName)
                .HasMaxLength(200)
                .IsRequired();

                entity.Property(b => b.Email)
                .HasMaxLength(250)
                .IsRequired();
                entity.HasIndex(b => b.Email)
                .IsUnique();

                entity.Property(b => b.Phone)
                .HasMaxLength(200)
                .IsRequired();
                entity.HasIndex(c => c.Phone)
                .IsUnique();

                entity.Property(b => b.Password)
                .HasMaxLength(200)
                .IsRequired();

                entity.Property(b => b.Notification)
                .IsRequired();
                
                entity.Property(b => b.BirthData)
                .IsRequired();


                entity.HasData(
                    new User { UserId = 1, Cpf = "1111111", FullName = "Marcelo teste", Email = "Teste2gmail", Notification = true, BirthData = new DateTime(1998, 3, 4), Password = "1234", Phone = "dsadsadsa"  });


            });


            modelBuilder.Entity<Hobbies>(entity =>
            {
                entity.Property(c => c.Label)
                .HasMaxLength(400)
                .IsRequired();

                entity.HasData(
                    new Hobbies { HobbiesId = 1, Label = "Esportes" },
                    new Hobbies { HobbiesId = 2, Label = "Leitura" },
                    new Hobbies { HobbiesId = 3, Label = "Jogos" },
                    new Hobbies { HobbiesId = 4, Label = "Culinária" },
                    new Hobbies { HobbiesId = 5, Label = "Música" }
                    );
            });
            
        }

    }
}
