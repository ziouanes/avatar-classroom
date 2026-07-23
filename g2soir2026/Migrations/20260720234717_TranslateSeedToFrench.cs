using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g2soir2026.Migrations
{
    /// <inheritdoc />
    public partial class TranslateSeedToFrench : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 4,
                column: "Texte",
                value: "Les collections");

            migrationBuilder.UpdateData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 5,
                column: "Texte",
                value: "Les fichiers uniquement");

            migrationBuilder.UpdateData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 6,
                column: "Texte",
                value: "Les threads");

            migrationBuilder.UpdateData(
                table: "Formations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Contenu", "Description", "Titre" },
                values: new object[] { "1. Le C# est un langage à typage statique qui s'exécute sur .NET. 2. Les types valeur (int, bool, struct) contiennent directement les données ; les types référence (class, string) contiennent une référence. 3. Une classe regroupe des données (champs/propriétés) et des comportements (méthodes). 4. LINQ permet d'interroger des collections : items.Where(x => x > 0).Select(x => x * 2). 5. async/await exécute les entrées/sorties sans bloquer le thread.", "Découvrez les bases du C# : types, classes, LINQ et fondamentaux .NET.", "Introduction au C#" });

            migrationBuilder.UpdateData(
                table: "Formations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Contenu", "Description", "Titre" },
                values: new object[] { "1. Une adresse IP identifie un hôte ; un masque de sous-réseau sépare les bits réseau des bits hôte. 2. TCP est fiable et ordonné ; UDP est rapide et sans connexion. 3. Le DNS résout les noms comme exemple.com en adresses IP. 4. Un routeur transmet les paquets entre les réseaux à l'aide d'une table de routage. 5. Les ports (80 HTTP, 443 HTTPS) permettent à un hôte d'exécuter plusieurs services.", "TCP/IP, routage, DNS et bases des réseaux cloud.", "Fondamentaux des réseaux" });

            migrationBuilder.UpdateData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Contenu", "Titre" },
                values: new object[] { "1. Le C# est un langage à typage statique qui s'exécute sur .NET. 2. Les types valeur contiennent directement les données ; les types référence contiennent une référence. 3. Une classe regroupe des données et des comportements. 4. LINQ interroge les collections avec Where/Select. 5. async/await exécute les entrées/sorties sans bloquer.", "Leçon : fondamentaux du C#" });

            migrationBuilder.UpdateData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Contenu", "Titre" },
                values: new object[] { "Vérifiez votre compréhension des fondamentaux du C#.", "Quiz : les bases du C#" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Titre" },
                values: new object[] { "Types, classes et LINQ.", "Les bases du C#" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Enonce",
                value: "Quel mot-clé définit un type valeur ?");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Enonce",
                value: "Sur quoi LINQ opère-t-il ?");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 4,
                column: "Texte",
                value: "Collections");

            migrationBuilder.UpdateData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 5,
                column: "Texte",
                value: "Files only");

            migrationBuilder.UpdateData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 6,
                column: "Texte",
                value: "Threads");

            migrationBuilder.UpdateData(
                table: "Formations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Contenu", "Description", "Titre" },
                values: new object[] { "1. C# is a statically-typed language that runs on .NET. 2. Value types (int, bool, struct) hold data directly; reference types (class, string) hold a reference. 3. A class groups data (fields/properties) and behavior (methods). 4. LINQ lets you query collections: items.Where(x => x > 0).Select(x => x * 2). 5. async/await runs I/O without blocking the thread.", "Learn C# basics: types, classes, LINQ and .NET fundamentals.", "Introduction to C#" });

            migrationBuilder.UpdateData(
                table: "Formations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Contenu", "Description", "Titre" },
                values: new object[] { "1. An IP address identifies a host; a subnet mask splits network from host bits. 2. TCP is reliable and ordered; UDP is fast and connectionless. 3. DNS resolves names like example.com into IP addresses. 4. A router forwards packets between networks using a routing table. 5. Ports (80 HTTP, 443 HTTPS) let one host run many services.", "TCP/IP, routing, DNS and cloud networking essentials.", "Networking Fundamentals" });

            migrationBuilder.UpdateData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Contenu", "Titre" },
                values: new object[] { "1. C# is a statically-typed language that runs on .NET. 2. Value types hold data directly; reference types hold a reference. 3. A class groups data and behavior. 4. LINQ queries collections with Where/Select. 5. async/await runs I/O without blocking.", "Lesson: C# fundamentals" });

            migrationBuilder.UpdateData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Contenu", "Titre" },
                values: new object[] { "Check your understanding of C# fundamentals.", "Quiz: C# basics" });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Titre" },
                values: new object[] { "Types, classes and LINQ.", "C# Basics" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Enonce",
                value: "Which keyword defines a value type?");

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Enonce",
                value: "What does LINQ operate on?");
        }
    }
}
