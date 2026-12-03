using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class KisitDuzeltmeleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Ekipmanlar_SeriNo",
                table: "Ekipmanlar",
                column: "SeriNo",
                unique: true);

            migrationBuilder.Sql("""
                ALTER TABLE "Rezervasyonlar"
                DROP CONSTRAINT IF EXISTS "CK_Rezervasyon_CakismaYok";
                ALTER TABLE "Rezervasyonlar"
                ADD CONSTRAINT "CK_Rezervasyon_CakismaYok"
                EXCLUDE USING gist (
                    "EkipmanId" WITH =,
                    tstzrange("Baslangic", "Bitis", '[)') WITH &&
                )
                WHERE ("Durum" IN ('Aktif', 'TeslimAlindi'));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Rezervasyonlar"
                DROP CONSTRAINT IF EXISTS "CK_Rezervasyon_CakismaYok";
                ALTER TABLE "Rezervasyonlar"
                ADD CONSTRAINT "CK_Rezervasyon_CakismaYok"
                EXCLUDE USING gist (
                    "EkipmanId" WITH =,
                    tstzrange("Baslangic", "Bitis", '[)') WITH &&
                )
                WHERE ("Durum" = 'Aktif');
                """);

            migrationBuilder.DropIndex(
                name: "IX_Ekipmanlar_SeriNo",
                table: "Ekipmanlar");
        }
    }
}
