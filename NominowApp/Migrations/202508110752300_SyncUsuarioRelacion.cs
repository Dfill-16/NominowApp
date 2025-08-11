namespace NominowApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SyncUsuarioRelacion : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Empleados", "Correo", unique: true, name: "IndexCorreo");
            CreateIndex("dbo.Empleados", "Usuario_id");
            CreateIndex("dbo.Usuarios", "Celular", unique: true, name: "IndexCelular");
            AddForeignKey("dbo.Empleados", "Usuario_id", "dbo.Usuarios", "LoginId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Empleados", "Usuario_id", "dbo.Usuarios");
            DropIndex("dbo.Usuarios", "IndexCelular");
            DropIndex("dbo.Empleados", new[] { "Usuario_id" });
            DropIndex("dbo.Empleados", "IndexCorreo");
        }
    }
}
