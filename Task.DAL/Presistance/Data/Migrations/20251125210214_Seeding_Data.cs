using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Task.DAL.Presistance.Data.Migrations
{
    /// <inheritdoc />
    public partial class Seeding_Data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Clinics",
                columns: new[] { "ID", "CreatedBY", "IsDeleted", "LastModifiedBy", "Name" },
                values: new object[] { 1, 0, false, 0, "Healthy Life Clinic" });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "ID", "CreatedBY", "DateOfBirth", "IsDeleted", "LastModifiedBy", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, 0, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 0, "Ali Ali", "01114123748" },
                    { 2, 0, new DateTime(2003, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 0, "Ebrahim Ebrahim", "0102127487" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "ID", "ClinicID", "CreatedBY", "IsDeleted", "LastModifiedBy", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, 1, 0, false, 0, "Mostafa Hamed", "Cardiologist" },
                    { 2, 1, 0, false, 0, "Ahemd Hamed", "Dermatologist" },
                    { 3, 1, 0, false, 0, "Mahmoud Hamed", "Dentist" },
                    { 4, 1, 0, false, 0, "Youssef Hamed", "Pediatrician" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "ID", "AppointmentDate", "CreatedBY", "DoctorID", "IsDeleted", "LastModifiedBy", "PatientID", "StartTime", "VisitLength" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 26, 0, 0, 0, 0, DateTimeKind.Local), 0, 1, false, 0, 1, new TimeSpan(0, 8, 0, 0, 0), 30 },
                    { 2, new DateTime(2025, 11, 27, 0, 0, 0, 0, DateTimeKind.Local), 0, 2, false, 0, 2, new TimeSpan(0, 10, 0, 0, 0), 30 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clinics",
                keyColumn: "ID",
                keyValue: 1);
        }
    }
}
