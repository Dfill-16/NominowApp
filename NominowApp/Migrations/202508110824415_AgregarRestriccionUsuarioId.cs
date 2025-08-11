namespace NominowApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgregarRestriccionUsuarioId : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Empleados", "Usuario_id", unique: true, name: "UX_Empleados_Usuario_id");
            AddForeignKey("dbo.Empleados", "Usuario_id", "dbo.Usuarios", "LoginId");
        }

        public override void Down()
        {
            DropForeignKey("dbo.Empleados", "Usuario_id", "dbo.Usuarios");
            DropIndex("dbo.Empleados", "UX_Empleados_Usuario_id");
        }
    }
}
