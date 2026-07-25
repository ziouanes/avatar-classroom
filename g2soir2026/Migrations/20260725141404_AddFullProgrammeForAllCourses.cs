using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace g2soir2026.Migrations
{
    /// <inheritdoc />
    public partial class AddFullProgrammeForAllCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Update Module 2 (Réseaux) first
            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "FormationId", "Titre" },
                values: new object[] { "TCP/IP, routage, DNS et bases des réseaux cloud.", 2, "Fondamentaux des réseaux" });

            // 2. Insert Module 3 (React) – must exist before Modalites reference it
            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Description", "FormationId", "Ordre", "Titre" },
                values: new object[] { 3, "Créez des interfaces utilisateurs modernes et réactives avec React et les Hooks.", 3, 1, "Maîtriser React.js" });

            // 3. Now update Modalite 3 to point to Module 3
            migrationBuilder.UpdateData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Contenu", "ModuleId" },
                values: new object[] { "1. React est une bibliothèque JavaScript pour créer des interfaces utilisateurs. 2. Les composants permettent de découper l'UI en éléments réutilisables. 3. Les hooks (useState, useEffect) gèrent l'état et le cycle de vie dans les composants fonctionnels. 4. Le Virtual DOM permet de mettre à jour le navigateur efficacement. 5. React Router gère la navigation dans une application monopage (SPA).", 3 });

            // 4. Insert Modalites for Réseaux (Module 2)
            migrationBuilder.InsertData(
                table: "Modalites",
                columns: new[] { "Id", "Contenu", "ModuleId", "Ordre", "ReponseReference", "Titre", "Type" },
                values: new object[,]
                {
                    { 4, "1. Une adresse IP identifie un hôte ; un masque de sous-réseau sépare les bits réseau des bits hôte. 2. TCP est fiable et ordonné ; UDP est rapide et sans connexion. 3. Le DNS résout les noms comme exemple.com en adresses IP. 4. Un routeur transmet les paquets entre les réseaux à l'aide d'une table de routage. 5. Les ports (80 HTTP, 443 HTTPS) permettent à un hôte d'exécuter plusieurs services.", 2, 1, null, "Leçon : fondamentaux des réseaux", "Cours" },
                    { 5, "Vérifiez votre compréhension des fondamentaux des réseaux.", 2, 2, null, "Quiz : les bases des réseaux", "Quiz" }
                });

            // 5. Insert Modalite Quiz for React (Module 3)
            migrationBuilder.InsertData(
                table: "Modalites",
                columns: new[] { "Id", "Contenu", "ModuleId", "Ordre", "ReponseReference", "Titre", "Type" },
                values: new object[] { 6, "Vérifiez votre compréhension des fondamentaux de React.", 3, 2, null, "Quiz : les bases de React", "Quiz" });

            // 6. Insert Questions for Réseaux quiz
            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Enonce", "ModaliteId", "Ordre" },
                values: new object[,]
                {
                    { 3, "Quel protocole est fiable et ordonné ?", 5, 1 },
                    { 4, "Quel service résout les noms de domaine en adresses IP ?", 5, 2 }
                });

            // 7. Insert Questions for React quiz
            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Enonce", "ModaliteId", "Ordre" },
                values: new object[,]
                {
                    { 5, "Quel hook gère l'état local d'un composant React ?", 6, 1 },
                    { 6, "Que fait le Virtual DOM dans React ?", 6, 2 }
                });

            // 8. Insert Choix for Réseaux questions
            migrationBuilder.InsertData(
                table: "Choix",
                columns: new[] { "Id", "EstCorrecte", "QuestionId", "Texte" },
                values: new object[,]
                {
                    { 7, true, 3, "TCP" },
                    { 8, false, 3, "UDP" },
                    { 9, false, 3, "ICMP" },
                    { 10, true, 4, "DNS" },
                    { 11, false, 4, "DHCP" },
                    { 12, false, 4, "FTP" }
                });

            // 9. Insert Choix for React questions
            migrationBuilder.InsertData(
                table: "Choix",
                columns: new[] { "Id", "EstCorrecte", "QuestionId", "Texte" },
                values: new object[,]
                {
                    { 13, true, 5, "useState" },
                    { 14, false, 5, "useEffect" },
                    { 15, false, 5, "useRef" },
                    { 16, true, 6, "Il met à jour le navigateur efficacement" },
                    { 17, false, 6, "Il compile le JavaScript" },
                    { 18, false, 6, "Il stocke les données utilisateur" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Choix",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Contenu", "ModuleId" },
                values: new object[] { "1. React est une bibliothèque JS pour les UI. 2. Les composants découpent l'interface. 3. Les Hooks permettent d'utiliser le state.", 2 });

            migrationBuilder.UpdateData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "FormationId", "Titre" },
                values: new object[] { "Composants, JSX et Hooks.", 3, "Fondamentaux de React" });
        }
    }
}
