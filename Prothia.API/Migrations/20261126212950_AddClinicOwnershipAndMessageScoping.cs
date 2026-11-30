using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prothia.API.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicOwnershipAndMessageScoping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "created_by_user_id",
                table: "users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "prostheses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "patients",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "mechanical_alerts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "maintenance_schedules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "electronic_invoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "clinical_messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "patient_id",
                table: "clinical_messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "clinical_professional_id",
                table: "clinic_subscriptions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "i_x_users_created_by_user_id",
                table: "users",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "i_x_prostheses_clinical_professional_id",
                table: "prostheses",
                column: "clinical_professional_id");

            migrationBuilder.CreateIndex(
                name: "i_x_patients_clinical_professional_id",
                table: "patients",
                column: "clinical_professional_id");

            migrationBuilder.CreateIndex(
                name: "i_x_mechanical_alerts_clinical_professional_id",
                table: "mechanical_alerts",
                column: "clinical_professional_id");

            migrationBuilder.CreateIndex(
                name: "i_x_maintenance_schedules_clinical_professional_id",
                table: "maintenance_schedules",
                column: "clinical_professional_id");

            migrationBuilder.CreateIndex(
                name: "i_x_electronic_invoices_clinical_professional_id",
                table: "electronic_invoices",
                column: "clinical_professional_id");

            migrationBuilder.CreateIndex(
                name: "i_x_clinical_messages_clinical_professional_id",
                table: "clinical_messages",
                column: "clinical_professional_id");

            migrationBuilder.CreateIndex(
                name: "i_x_clinical_messages_patient_id",
                table: "clinical_messages",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "i_x_clinic_subscriptions_clinical_professional_id",
                table: "clinic_subscriptions",
                column: "clinical_professional_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "i_x_users_created_by_user_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "i_x_prostheses_clinical_professional_id",
                table: "prostheses");

            migrationBuilder.DropIndex(
                name: "i_x_patients_clinical_professional_id",
                table: "patients");

            migrationBuilder.DropIndex(
                name: "i_x_mechanical_alerts_clinical_professional_id",
                table: "mechanical_alerts");

            migrationBuilder.DropIndex(
                name: "i_x_maintenance_schedules_clinical_professional_id",
                table: "maintenance_schedules");

            migrationBuilder.DropIndex(
                name: "i_x_electronic_invoices_clinical_professional_id",
                table: "electronic_invoices");

            migrationBuilder.DropIndex(
                name: "i_x_clinical_messages_clinical_professional_id",
                table: "clinical_messages");

            migrationBuilder.DropIndex(
                name: "i_x_clinical_messages_patient_id",
                table: "clinical_messages");

            migrationBuilder.DropIndex(
                name: "i_x_clinic_subscriptions_clinical_professional_id",
                table: "clinic_subscriptions");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "prostheses");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "mechanical_alerts");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "maintenance_schedules");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "electronic_invoices");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "clinical_messages");

            migrationBuilder.DropColumn(
                name: "patient_id",
                table: "clinical_messages");

            migrationBuilder.DropColumn(
                name: "clinical_professional_id",
                table: "clinic_subscriptions");
        }
    }
}
