using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionDeStock.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumTel = table.Column<int>(type: "int", nullable: false),
                    TypeUtilisateur = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Caissier_CodeAuth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodeAuth = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Demandes",
                columns: table => new
                {
                    IdDemande = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdCaissier = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Demandes", x => x.IdDemande);
                    table.ForeignKey(
                        name: "FK_Demandes_Utilisateurs_IdCaissier",
                        column: x => x.IdCaissier,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    IdProduit = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Prix = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GestionnaireDeStockId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.IdProduit);
                    table.ForeignKey(
                        name: "FK_Produits_Utilisateurs_GestionnaireDeStockId",
                        column: x => x.GestionnaireDeStockId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Ventes",
                columns: table => new
                {
                    IdVente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateHeure = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Prix = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IdClient = table.Column<int>(type: "int", nullable: false),
                    IdCaissier = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventes", x => x.IdVente);
                    table.ForeignKey(
                        name: "FK_Ventes_Utilisateurs_IdCaissier",
                        column: x => x.IdCaissier,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ventes_Utilisateurs_IdClient",
                        column: x => x.IdClient,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VenteProduits",
                columns: table => new
                {
                    IdVente = table.Column<int>(type: "int", nullable: false),
                    IdProduit = table.Column<int>(type: "int", nullable: false),
                    Quantite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenteProduits", x => new { x.IdVente, x.IdProduit });
                    table.ForeignKey(
                        name: "FK_VenteProduits_Produits_IdProduit",
                        column: x => x.IdProduit,
                        principalTable: "Produits",
                        principalColumn: "IdProduit",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VenteProduits_Ventes_IdVente",
                        column: x => x.IdVente,
                        principalTable: "Ventes",
                        principalColumn: "IdVente",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Produits",
                columns: new[] { "IdProduit", "Description", "GestionnaireDeStockId", "Name", "Prix", "Stock" },
                values: new object[,]
                {
                    { 1, "Laptop 15 pouces, 16GB RAM", null, "Ordinateur Portable", 2500m, 10 },
                    { 2, "Souris ergonomique Bluetooth", null, "Souris sans fil", 45m, 50 },
                    { 3, "Clavier rétroéclairé RGB", null, "Clavier mécanique", 180m, 30 },
                    { 4, "Moniteur Full HD IPS", null, "Écran 24\"", 750m, 15 },
                    { 5, "Casque Bluetooth avec réduction de bruit", null, "Casque audio", 320m, 25 }
                });

            migrationBuilder.InsertData(
                table: "Utilisateurs",
                columns: new[] { "Id", "Caissier_CodeAuth", "Nom", "NumTel", "Prenom", "TypeUtilisateur" },
                values: new object[,]
                {
                    { 1, "C001", "Daggaz", 24489782, "Yassine", "Caissier" },
                    { 2, "C002", "Daggaz", 24489783, "Rayen", "Caissier" }
                });

            migrationBuilder.InsertData(
                table: "Utilisateurs",
                columns: new[] { "Id", "CodeAuth", "Nom", "NumTel", "Prenom", "TypeUtilisateur" },
                values: new object[] { 3, "A001", "Admin", 99999999, "Stock", "Gestionnaire" });

            migrationBuilder.CreateIndex(
                name: "IX_Demandes_IdCaissier",
                table: "Demandes",
                column: "IdCaissier");

            migrationBuilder.CreateIndex(
                name: "IX_Produits_GestionnaireDeStockId",
                table: "Produits",
                column: "GestionnaireDeStockId");

            migrationBuilder.CreateIndex(
                name: "IX_VenteProduits_IdProduit",
                table: "VenteProduits",
                column: "IdProduit");

            migrationBuilder.CreateIndex(
                name: "IX_Ventes_IdCaissier",
                table: "Ventes",
                column: "IdCaissier");

            migrationBuilder.CreateIndex(
                name: "IX_Ventes_IdClient",
                table: "Ventes",
                column: "IdClient");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Demandes");

            migrationBuilder.DropTable(
                name: "VenteProduits");

            migrationBuilder.DropTable(
                name: "Produits");

            migrationBuilder.DropTable(
                name: "Ventes");

            migrationBuilder.DropTable(
                name: "Utilisateurs");
        }
    }
}
