using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipesApi.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RecipeImageId",
                table: "RecipeImages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecipeImages_RecipeImageId",
                table: "RecipeImages",
                column: "RecipeImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeImages_RecipeImages_RecipeImageId",
                table: "RecipeImages",
                column: "RecipeImageId",
                principalTable: "RecipeImages",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeImages_RecipeImages_RecipeImageId",
                table: "RecipeImages");

            migrationBuilder.DropIndex(
                name: "IX_RecipeImages_RecipeImageId",
                table: "RecipeImages");

            migrationBuilder.DropColumn(
                name: "RecipeImageId",
                table: "RecipeImages");
        }
    }
}
