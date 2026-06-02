using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiakadKeuanganApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Keuangans",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    MahasiswaId = table.Column<string>(type: "text", nullable: false),
                    NilaiUKT = table.Column<decimal>(type: "numeric", nullable: false),
                    StatusTagihan = table.Column<string>(type: "text", nullable: false),
                    RiwayatPembayaran = table.Column<string>(type: "text", nullable: false),
                    TanggalTagihan = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Keuangans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mahasiswas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    ProgramStudi = table.Column<string>(type: "text", nullable: false),
                    MataKuliah = table.Column<string>(type: "text", nullable: false),
                    StatusAkademik = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mahasiswas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Keuangans");

            migrationBuilder.DropTable(
                name: "Mahasiswas");
        }
    }
}
