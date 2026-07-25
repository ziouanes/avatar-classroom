using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g2soir2026.Migrations
{
    /// <inheritdoc />
    public partial class AddReactCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Formations",
                columns: new[] { "Id", "CategorieId", "Contenu", "Description", "DureeHeures", "Prix", "Titre" },
                values: new object[] { 3, 1, "1. React est une bibliothèque JavaScript pour créer des interfaces utilisateurs. 2. Les composants permettent de découper l'UI en éléments réutilisables. 3. Les hooks (useState, useEffect) gèrent l'état et le cycle de vie dans les composants fonctionnels. 4. Le Virtual DOM permet de mettre à jour le navigateur efficacement. 5. React Router gère la navigation dans une application monopage (SPA).", "Créez des interfaces utilisateurs modernes et réactives avec React et les Hooks.", 25, 129.99m, "Maîtriser React.js" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Formations",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
