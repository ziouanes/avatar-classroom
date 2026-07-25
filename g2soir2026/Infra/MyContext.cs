using g2soir2026.Models;
using Microsoft.EntityFrameworkCore;

namespace g2soir2026.Infra
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Formation> Formations { get; set; }
        public DbSet<Sessionf> Sessions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AiSession> AiSessions { get; set; }

        // Pédagogie : modules -> modalités -> questions -> choix.
        public DbSet<Module> Modules { get; set; }
        public DbSet<Modalite> Modalites { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Choix> Choix { get; set; }

        // Apprenants et inscriptions.
        public DbSet<Apprenant> Apprenants { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Tentative> Tentatives { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Formation 1 --- * Sessions
            modelBuilder.Entity<Sessionf>()
                .HasOne(s => s.Formation)
                .WithMany(f => f.Sessions)
                .HasForeignKey(s => s.FormationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Categorie 1 --- * Formations
            modelBuilder.Entity<Formation>()
                .HasOne(f => f.Categorie)
                .WithMany(c => c.Formations)
                .HasForeignKey(f => f.CategorieId)
                .OnDelete(DeleteBehavior.SetNull);

            // AiSession * --- 1 Formation
            modelBuilder.Entity<AiSession>()
                .HasOne(a => a.Formation)
                .WithMany()
                .HasForeignKey(a => a.FormationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Formation 1 --- * Modules
            modelBuilder.Entity<Module>()
                .HasOne(m => m.Formation)
                .WithMany()
                .HasForeignKey(m => m.FormationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Module 1 --- * Modalites
            modelBuilder.Entity<Modalite>()
                .HasOne(md => md.Module)
                .WithMany(m => m.Modalites)
                .HasForeignKey(md => md.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Le type pédagogique est stocké en texte (lisible en base).
            modelBuilder.Entity<Modalite>()
                .Property(md => md.Type)
                .HasConversion<string>();

            // Modalite 1 --- * Questions
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Modalite)
                .WithMany(md => md.Questions)
                .HasForeignKey(q => q.ModaliteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Question 1 --- * Choix
            modelBuilder.Entity<Choix>()
                .HasOne(c => c.Question)
                .WithMany(q => q.Choix)
                .HasForeignKey(c => c.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Apprenant 1 --- * Inscriptions
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Apprenant)
                .WithMany(a => a.Inscriptions)
                .HasForeignKey(i => i.ApprenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Formation 1 --- * Inscriptions
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Formation)
                .WithMany()
                .HasForeignKey(i => i.FormationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Tentative * --- 1 Apprenant
            modelBuilder.Entity<Tentative>()
                .HasOne(t => t.Apprenant)
                .WithMany()
                .HasForeignKey(t => t.ApprenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Tentative * --- 1 Modalite
            modelBuilder.Entity<Tentative>()
                .HasOne(t => t.Modalite)
                .WithMany()
                .HasForeignKey(t => t.ModaliteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Données initiales (seed).
            modelBuilder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Développement", Description = "Formations en développement logiciel" },
                new Categorie { Id = 2, Nom = "Réseaux & Systèmes", Description = "Formations réseaux, systèmes et cloud" }
            );

            // Formations d'exemple pour que la liste ne soit pas vide.
            modelBuilder.Entity<Formation>().HasData(
                new Formation
                {
                    Id = 1,
                    Titre = "Introduction au C#",
                    Description = "Découvrez les bases du C# : types, classes, LINQ et fondamentaux .NET.",
                    Contenu = "1. Le C# est un langage à typage statique qui s'exécute sur .NET. "
                        + "2. Les types valeur (int, bool, struct) contiennent directement les données ; les types référence (class, string) contiennent une référence. "
                        + "3. Une classe regroupe des données (champs/propriétés) et des comportements (méthodes). "
                        + "4. LINQ permet d'interroger des collections : items.Where(x => x > 0).Select(x => x * 2). "
                        + "5. async/await exécute les entrées/sorties sans bloquer le thread.",
                    Prix = 199.99m,
                    DureeHeures = 20,
                    CategorieId = 1
                },
                new Formation
                {
                    Id = 2,
                    Titre = "Fondamentaux des réseaux",
                    Description = "TCP/IP, routage, DNS et bases des réseaux cloud.",
                    Contenu = "1. Une adresse IP identifie un hôte ; un masque de sous-réseau sépare les bits réseau des bits hôte. "
                        + "2. TCP est fiable et ordonné ; UDP est rapide et sans connexion. "
                        + "3. Le DNS résout les noms comme exemple.com en adresses IP. "
                        + "4. Un routeur transmet les paquets entre les réseaux à l'aide d'une table de routage. "
                        + "5. Les ports (80 HTTP, 443 HTTPS) permettent à un hôte d'exécuter plusieurs services.",
                    Prix = 149.50m,
                    DureeHeures = 15,
                    CategorieId = 2
                },
                new Formation
                {
                    Id = 3,
                    Titre = "Maîtriser React.js",
                    Description = "Créez des interfaces utilisateurs modernes et réactives avec React et les Hooks.",
                    Contenu = "1. React est une bibliothèque JavaScript pour créer des interfaces utilisateurs. "
                        + "2. Les composants permettent de découper l'UI en éléments réutilisables. "
                        + "3. Les hooks (useState, useEffect) gèrent l'état et le cycle de vie dans les composants fonctionnels. "
                        + "4. Le Virtual DOM permet de mettre à jour le navigateur efficacement. "
                        + "5. React Router gère la navigation dans une application monopage (SPA).",
                    Prix = 129.99m,
                    DureeHeures = 25,
                    CategorieId = 1
                }
            );

            // Un module d'exemple sur la formation C# avec un cours + un quiz.
            modelBuilder.Entity<Module>().HasData(
                new Module
                {
                    Id = 1,
                    Titre = "Les bases du C#",
                    Description = "Types, classes et LINQ.",
                    Ordre = 1,
                    FormationId = 1
                },
                new Module
                {
                    Id = 2,
                    Titre = "Fondamentaux des réseaux",
                    Description = "TCP/IP, routage, DNS et bases des réseaux cloud.",
                    Ordre = 1,
                    FormationId = 2
                },
                new Module
                {
                    Id = 3,
                    Titre = "Maîtriser React.js",
                    Description = "Créez des interfaces utilisateurs modernes et réactives avec React et les Hooks.",
                    Ordre = 1,
                    FormationId = 3
                }
            );

            modelBuilder.Entity<Modalite>().HasData(
                // ── Module 1 : C# ──
                new Modalite
                {
                    Id = 1,
                    Titre = "Leçon : fondamentaux du C#",
                    Type = ModaliteType.Cours,
                    Contenu = "1. Le C# est un langage à typage statique qui s'exécute sur .NET. "
                        + "2. Les types valeur contiennent directement les données ; les types référence contiennent une référence. "
                        + "3. Une classe regroupe des données et des comportements. "
                        + "4. LINQ interroge les collections avec Where/Select. "
                        + "5. async/await exécute les entrées/sorties sans bloquer.",
                    Ordre = 1,
                    ModuleId = 1
                },
                new Modalite
                {
                    Id = 2,
                    Titre = "Quiz : les bases du C#",
                    Type = ModaliteType.Quiz,
                    Contenu = "Vérifiez votre compréhension des fondamentaux du C#.",
                    Ordre = 2,
                    ModuleId = 1
                },
                // ── Module 2 : Réseaux ──
                new Modalite
                {
                    Id = 4,
                    Titre = "Leçon : fondamentaux des réseaux",
                    Type = ModaliteType.Cours,
                    Contenu = "1. Une adresse IP identifie un hôte ; un masque de sous-réseau sépare les bits réseau des bits hôte. "
                        + "2. TCP est fiable et ordonné ; UDP est rapide et sans connexion. "
                        + "3. Le DNS résout les noms comme exemple.com en adresses IP. "
                        + "4. Un routeur transmet les paquets entre les réseaux à l'aide d'une table de routage. "
                        + "5. Les ports (80 HTTP, 443 HTTPS) permettent à un hôte d'exécuter plusieurs services.",
                    Ordre = 1,
                    ModuleId = 2
                },
                new Modalite
                {
                    Id = 5,
                    Titre = "Quiz : les bases des réseaux",
                    Type = ModaliteType.Quiz,
                    Contenu = "Vérifiez votre compréhension des fondamentaux des réseaux.",
                    Ordre = 2,
                    ModuleId = 2
                },
                // ── Module 3 : React ──
                new Modalite
                {
                    Id = 3,
                    Titre = "Leçon : Introduction à React",
                    Type = ModaliteType.Cours,
                    Contenu = "1. React est une bibliothèque JavaScript pour créer des interfaces utilisateurs. "
                        + "2. Les composants permettent de découper l'UI en éléments réutilisables. "
                        + "3. Les hooks (useState, useEffect) gèrent l'état et le cycle de vie dans les composants fonctionnels. "
                        + "4. Le Virtual DOM permet de mettre à jour le navigateur efficacement. "
                        + "5. React Router gère la navigation dans une application monopage (SPA).",
                    Ordre = 1,
                    ModuleId = 3
                },
                new Modalite
                {
                    Id = 6,
                    Titre = "Quiz : les bases de React",
                    Type = ModaliteType.Quiz,
                    Contenu = "Vérifiez votre compréhension des fondamentaux de React.",
                    Ordre = 2,
                    ModuleId = 3
                }
            );

            modelBuilder.Entity<Question>().HasData(
                // Quiz C# (ModaliteId = 2)
                new Question { Id = 1, Enonce = "Quel mot-clé définit un type valeur ?", Ordre = 1, ModaliteId = 2 },
                new Question { Id = 2, Enonce = "Sur quoi LINQ opère-t-il ?", Ordre = 2, ModaliteId = 2 },
                // Quiz Réseaux (ModaliteId = 5)
                new Question { Id = 3, Enonce = "Quel protocole est fiable et ordonné ?", Ordre = 1, ModaliteId = 5 },
                new Question { Id = 4, Enonce = "Quel service résout les noms de domaine en adresses IP ?", Ordre = 2, ModaliteId = 5 },
                // Quiz React (ModaliteId = 6)
                new Question { Id = 5, Enonce = "Quel hook gère l'état local d'un composant React ?", Ordre = 1, ModaliteId = 6 },
                new Question { Id = 6, Enonce = "Que fait le Virtual DOM dans React ?", Ordre = 2, ModaliteId = 6 }
            );

            modelBuilder.Entity<Choix>().HasData(
                // Q1 – C# (struct)
                new Choix { Id = 1, Texte = "struct", EstCorrecte = true, QuestionId = 1 },
                new Choix { Id = 2, Texte = "class", EstCorrecte = false, QuestionId = 1 },
                new Choix { Id = 3, Texte = "interface", EstCorrecte = false, QuestionId = 1 },
                // Q2 – C# (LINQ → collections)
                new Choix { Id = 4, Texte = "Les collections", EstCorrecte = true, QuestionId = 2 },
                new Choix { Id = 5, Texte = "Les fichiers uniquement", EstCorrecte = false, QuestionId = 2 },
                new Choix { Id = 6, Texte = "Les threads", EstCorrecte = false, QuestionId = 2 },
                // Q3 – Réseaux (TCP)
                new Choix { Id = 7, Texte = "TCP", EstCorrecte = true, QuestionId = 3 },
                new Choix { Id = 8, Texte = "UDP", EstCorrecte = false, QuestionId = 3 },
                new Choix { Id = 9, Texte = "ICMP", EstCorrecte = false, QuestionId = 3 },
                // Q4 – Réseaux (DNS)
                new Choix { Id = 10, Texte = "DNS", EstCorrecte = true, QuestionId = 4 },
                new Choix { Id = 11, Texte = "DHCP", EstCorrecte = false, QuestionId = 4 },
                new Choix { Id = 12, Texte = "FTP", EstCorrecte = false, QuestionId = 4 },
                // Q5 – React (useState)
                new Choix { Id = 13, Texte = "useState", EstCorrecte = true, QuestionId = 5 },
                new Choix { Id = 14, Texte = "useEffect", EstCorrecte = false, QuestionId = 5 },
                new Choix { Id = 15, Texte = "useRef", EstCorrecte = false, QuestionId = 5 },
                // Q6 – React (Virtual DOM)
                new Choix { Id = 16, Texte = "Il met à jour le navigateur efficacement", EstCorrecte = true, QuestionId = 6 },
                new Choix { Id = 17, Texte = "Il compile le JavaScript", EstCorrecte = false, QuestionId = 6 },
                new Choix { Id = 18, Texte = "Il stocke les données utilisateur", EstCorrecte = false, QuestionId = 6 }
            );
        }
    }
}
