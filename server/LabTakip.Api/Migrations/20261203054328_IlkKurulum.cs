using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LabTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AdSoyad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    OkulNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Eposta = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ParolaHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bildirimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    Baslik = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Icerik = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Okundu = table.Column<bool>(type: "boolean", nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bildirimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CihazTokenlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CihazTokenlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CihazTokenlari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Laboratuvarlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Konum = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    SorumluId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laboratuvarlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Laboratuvarlar_Kullanicilar_SorumluId",
                        column: x => x.SorumluId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ekipmanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LaboratuvarId = table.Column<int>(type: "integer", nullable: false),
                    Ad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Tur = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SeriNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekipmanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ekipmanlar_Laboratuvarlar_LaboratuvarId",
                        column: x => x.LaboratuvarId,
                        principalTable: "Laboratuvarlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArizaKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    BildirenId = table.Column<int>(type: "integer", nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Oncelik = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    BildirimTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArizaKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArizaKayitlari_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArizaKayitlari_Kullanicilar_BildirenId",
                        column: x => x.BildirenId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rezervasyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Bitis = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervasyonlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervasyonlar_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervasyonlar_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BakimKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    ArizaKaydiId = table.Column<int>(type: "integer", nullable: true),
                    YapanId = table.Column<int>(type: "integer", nullable: false),
                    PlanlananTarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Not = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_ArizaKayitlari_ArizaKaydiId",
                        column: x => x.ArizaKaydiId,
                        principalTable: "ArizaKayitlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Kullanicilar_YapanId",
                        column: x => x.YapanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArizaKayitlari_BildirenId",
                table: "ArizaKayitlari",
                column: "BildirenId");

            migrationBuilder.CreateIndex(
                name: "IX_ArizaKayitlari_EkipmanId",
                table: "ArizaKayitlari",
                column: "EkipmanId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_ArizaKaydiId",
                table: "BakimKayitlari",
                column: "ArizaKaydiId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_EkipmanId",
                table: "BakimKayitlari",
                column: "EkipmanId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_YapanId",
                table: "BakimKayitlari",
                column: "YapanId");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_KullaniciId",
                table: "Bildirimler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_CihazTokenlari_KullaniciId",
                table: "CihazTokenlari",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_CihazTokenlari_Token",
                table: "CihazTokenlari",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ekipmanlar_LaboratuvarId",
                table: "Ekipmanlar",
                column: "LaboratuvarId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_OkulNo",
                table: "Kullanicilar",
                column: "OkulNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Laboratuvarlar_SorumluId",
                table: "Laboratuvarlar",
                column: "SorumluId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyonlar_EkipmanId",
                table: "Rezervasyonlar",
                column: "EkipmanId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyonlar_KullaniciId",
                table: "Rezervasyonlar",
                column: "KullaniciId");

            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
            migrationBuilder.Sql("""
                ALTER TABLE "Rezervasyonlar"
                ADD CONSTRAINT "CK_Rezervasyon_SaatGecerli"
                CHECK ("Bitis" > "Baslangic");
                """);
            migrationBuilder.Sql("""
                ALTER TABLE "Rezervasyonlar"
                ADD CONSTRAINT "CK_Rezervasyon_CakismaYok"
                EXCLUDE USING gist (
                    "EkipmanId" WITH =,
                    tstzrange("Baslangic", "Bitis", '[)') WITH &&
                )
                WHERE ("Durum" = 'Aktif');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Rezervasyonlar"
                DROP CONSTRAINT IF EXISTS "CK_Rezervasyon_CakismaYok";
                ALTER TABLE "Rezervasyonlar"
                DROP CONSTRAINT IF EXISTS "CK_Rezervasyon_SaatGecerli";
                """);

            migrationBuilder.DropTable(
                name: "BakimKayitlari");

            migrationBuilder.DropTable(
                name: "Bildirimler");

            migrationBuilder.DropTable(
                name: "CihazTokenlari");

            migrationBuilder.DropTable(
                name: "Rezervasyonlar");

            migrationBuilder.DropTable(
                name: "ArizaKayitlari");

            migrationBuilder.DropTable(
                name: "Ekipmanlar");

            migrationBuilder.DropTable(
                name: "Laboratuvarlar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}
