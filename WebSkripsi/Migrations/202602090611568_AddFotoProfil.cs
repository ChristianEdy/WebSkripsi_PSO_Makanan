namespace WebSkripsi.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFotoProfil : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "fotoprofil", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "fotoprofil");
        }
    }
}
