using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionCreditAndUpdateCredit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Mois",
                table: "AmortissementMensuels");

            migrationBuilder.RenameColumn(
                name: "TauxInteret",
                table: "Credits",
                newName: "TauxInteretAnnuel");

            migrationBuilder.RenameColumn(
                name: "DuréeMois",
                table: "Credits",
                newName: "Score");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateValidation",
                table: "Credits",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Commentaire",
                table: "Credits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDemande",
                table: "Credits",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DureeMois",
                table: "Credits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Mensualite",
                table: "Credits",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReponseDate",
                table: "Credits",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateEcheance",
                table: "AmortissementMensuels",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "TransactionCredits",
                columns: table => new
                {
                    TransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreditId = table.Column<int>(type: "int", nullable: false),
                    MontantADecaisser = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CompteBancaire = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateDecaissement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MessageErreur = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionCredits", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_TransactionCredits_Credits_CreditId",
                        column: x => x.CreditId,
                        principalTable: "Credits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionCredits_CreditId",
                table: "TransactionCredits",
                column: "CreditId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionCredits");

            migrationBuilder.DropColumn(
                name: "Commentaire",
                table: "Credits");

            migrationBuilder.DropColumn(
                name: "DateDemande",
                table: "Credits");

            migrationBuilder.DropColumn(
                name: "DureeMois",
                table: "Credits");

            migrationBuilder.DropColumn(
                name: "Mensualite",
                table: "Credits");

            migrationBuilder.DropColumn(
                name: "ReponseDate",
                table: "Credits");

            migrationBuilder.DropColumn(
                name: "DateEcheance",
                table: "AmortissementMensuels");

            migrationBuilder.RenameColumn(
                name: "TauxInteretAnnuel",
                table: "Credits",
                newName: "TauxInteret");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "Credits",
                newName: "DuréeMois");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateValidation",
                table: "Credits",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "Mois",
                table: "AmortissementMensuels",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
