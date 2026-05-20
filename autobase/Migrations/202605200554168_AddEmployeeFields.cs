namespace autobase.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddEmployeeFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Employees", "MobileNumber", c => c.String());
            AddColumn("dbo.Employees", "Designation", c => c.String());
            AddColumn("dbo.Employees", "Department", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Employees", "Department");
            DropColumn("dbo.Employees", "Designation");
            DropColumn("dbo.Employees", "MobileNumber");
        }
    }
}
