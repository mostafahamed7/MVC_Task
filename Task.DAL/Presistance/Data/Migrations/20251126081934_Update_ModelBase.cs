using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task.DAL.Presistance.Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_ModelBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastModifiedOn",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "LastModifiedOn",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "LastModifiedOn",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "LastModifiedOn",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "CreatedBY",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "CreatedBY",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "LastModifiedOn",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "CreatedBY",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "CreatedBY",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Clinics");

            migrationBuilder.DropColumn(
                name: "CreatedBY",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Appointments");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "EndTime",
                table: "Appointments",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "AppointmentDate", "EndTime" },
                values: new object[] { new DateTime(2025, 11, 27, 0, 0, 0, 0, DateTimeKind.Local), new TimeSpan(0, 8, 30, 0, 0) });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "AppointmentDate", "EndTime" },
                values: new object[] { new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Local), new TimeSpan(0, 10, 30, 0, 0) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "Appointments");

            migrationBuilder.AddColumn<int>(
                name: "CreatedBY",
                table: "Patients",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Patients",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Patients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LastModifiedBy",
                table: "Patients",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBY",
                table: "DoctorSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "DoctorSchedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DoctorSchedules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LastModifiedBy",
                table: "DoctorSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedOn",
                table: "DoctorSchedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBY",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Doctors",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Doctors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LastModifiedBy",
                table: "Doctors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBY",
                table: "Clinics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Clinics",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Clinics",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LastModifiedBy",
                table: "Clinics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBY",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Appointments",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Appointments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LastModifiedBy",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedOn",
                table: "Patients",
                type: "datetime2",
                nullable: false,
                computedColumnSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedOn",
                table: "Doctors",
                type: "datetime2",
                nullable: false,
                computedColumnSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedOn",
                table: "Clinics",
                type: "datetime2",
                nullable: false,
                computedColumnSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedOn",
                table: "Appointments",
                type: "datetime2",
                nullable: false,
                computedColumnSql: "GETDATE()");

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "AppointmentDate", "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { new DateTime(2025, 11, 26, 0, 0, 0, 0, DateTimeKind.Local), 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "AppointmentDate", "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { new DateTime(2025, 11, 27, 0, 0, 0, 0, DateTimeKind.Local), 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedBY", "IsDeleted", "LastModifiedBy" },
                values: new object[] { 0, false, 0 });
        }
    }
}
