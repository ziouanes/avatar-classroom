using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g2soir2026.Migrations
{
    /// <inheritdoc />
    public partial class AddReactModuleAndLesson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Modules",
                columns: new[] { "Id", "Description", "FormationId", "Ordre", "Titre" },
                values: new object[] { 2, "Composants, JSX et Hooks.", 3, 1, "Maîtriser React.js" });

            migrationBuilder.InsertData(
                table: "Modalites",
                columns: new[] { "Id", "Contenu", "ModuleId", "Ordre", "ReponseReference", "Titre", "Type" },
                values: new object[] { 3, "1. React est une bibliothèque JS pour les UI. 2. Les composants découpent l'interface. 3. Les Hooks permettent d'utiliser le state.", 2, 1, null, "Leçon : Introduction à React", "Cours" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Modalites",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Modules",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
