using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace snakeGuardBackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_auth",
                columns: table => new
                {
                    uid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    utype = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    regdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_auth", x => x.uid);
                });

            migrationBuilder.CreateTable(
                name: "tbl_catcher_doc",
                columns: table => new
                {
                    docid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cid = table.Column<int>(type: "int", nullable: false),
                    idproof = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    certificate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_catcher_doc", x => x.docid);
                });

            migrationBuilder.CreateTable(
                name: "tbl_catcher_status",
                columns: table => new
                {
                    sid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cid = table.Column<int>(type: "int", nullable: false),
                    lat = table.Column<decimal>(type: "decimal(18,10)", nullable: false),
                    @long = table.Column<decimal>(name: "long", type: "decimal(18,10)", nullable: false),
                    availability = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_catcher_status", x => x.sid);
                });

            migrationBuilder.CreateTable(
                name: "tbl_hospital_dtl",
                columns: table => new
                {
                    hid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lat = table.Column<decimal>(type: "decimal(18,10)", nullable: false),
                    @long = table.Column<decimal>(name: "long", type: "decimal(18,10)", nullable: false),
                    phone1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phone2 = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_hospital_dtl", x => x.hid);
                });

            migrationBuilder.CreateTable(
                name: "tbl_rescue",
                columns: table => new
                {
                    rid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    uid = table.Column<int>(type: "int", nullable: false),
                    cid = table.Column<int>(type: "int", nullable: false),
                    location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    siteimg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bookingdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    bookingtime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    snakename = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reqdt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    contactnumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_rescue", x => x.rid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_auth");

            migrationBuilder.DropTable(
                name: "tbl_catcher_doc");

            migrationBuilder.DropTable(
                name: "tbl_catcher_status");

            migrationBuilder.DropTable(
                name: "tbl_hospital_dtl");

            migrationBuilder.DropTable(
                name: "tbl_rescue");
        }
    }
}
