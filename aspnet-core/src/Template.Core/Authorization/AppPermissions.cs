namespace Template.Authorization
{
    /// <summary>
    /// Defines string constants for application's permission names.
    /// <see cref="AppAuthorizationProvider"/> for permission definitions.
    /// </summary>
    public static class AppPermissions
    {
        public const string Pages = "Pages";

        public const string Pages_Tenants = "Pages.Tenants";
        public const string Pages_Tenants_Create = "Pages.Tenants.Create";
        public const string Pages_Tenants_Edit = "Pages.Tenants.Edit";
        public const string Pages_Tenants_Delete = "Pages.Tenants.Delete";

        public const string Pages_Administration = "Pages.Administration";

        public const string Pages_Administration_Users = "Pages.Administration.Users";
        public const string Pages_Administration_Users_Create = "Pages.Administration.Users.Create";
        public const string Pages_Administration_Users_Edit = "Pages.Administration.Users.Edit";
        public const string Pages_Administration_Users_Delete = "Pages.Administration.Users.Delete";
        public const string Pages_Administration_Users_ChangePermissions = "Pages.Administration.Users.ChangePermissions";
        public const string Pages_Administration_Users_Impersonation = "Pages.Administration.Users.Impersonation";
        public const string Pages_Administration_Users_Unlock = "Pages.Administration.Users.Unlock";

        public const string Pages_Administration_Roles = "Pages.Administration.Roles";
        public const string Pages_Administration_Roles_Create = "Pages.Administration.Roles.Create";
        public const string Pages_Administration_Roles_Edit = "Pages.Administration.Roles.Edit";
        public const string Pages_Administration_Roles_Delete = "Pages.Administration.Roles.Delete";

        public const string Pages_Administration_OrganizationUnits = "Pages.Administration.OrganizationUnits";
        public const string Pages_Administration_OrganizationUnits_ManageOrganizationTree = "Pages.Administration.OrganizationUnits.ManageOrganizationTree";
        public const string Pages_Administration_OrganizationUnits_ManageMembers = "Pages.Administration.OrganizationUnits.ManageMembers";
        public const string Pages_Administration_OrganizationUnits_ManageRoles = "Pages.Administration.OrganizationUnits.ManageRoles";

        public const string Pages_Administration_HangfireDashboard = "Pages.Administration.HangfireDashboard";

        public const string Pages_Administration_ExternalParties = "Pages.Administration.ExternalParties";
        public const string Pages_Administration_ExternalParties_Create = "Pages.Administration.ExternalParties.Create";
        public const string Pages_Administration_ExternalParties_Edit = "Pages.Administration.ExternalParties.Edit";
        public const string Pages_Administration_ExternalParties_Delete = "Pages.Administration.ExternalParties.Delete";

        public const string Pages_Administration_AuditLogs = "Pages.Administration.AuditLogs";
        public const string Pages_Administration_Host_Maintenance = "Pages.Administration.Host.Maintenance";

        public const string Pages_EmployeeAssetsRecords = "Pages.EmployeeAssetsRecord";

        public const string Pages_EmployeeAssetsRecord_AssetSources = "Pages.EmployeeAssetsRecord.AssetSources";
        public const string Pages_EmployeeAssetsRecord_AssetSources_Create = "Pages.EmployeeAssetsRecord.AssetSource.Create";
        public const string Pages_EmployeeAssetsRecord_AssetSources_Edit = "Pages.EmployeeAssetsRecord.AssetSource.Edit";
        public const string Pages_EmployeeAssetsRecord_AssetSources_Delete = "Pages.EmployeeAssetsRecord.AssetSource.Delete";
                                  
        public const string Pages_EmployeeAssetsRecord_AssetTypes = "Pages.EmployeeAssetsRecord.AssetTypes";
        public const string Pages_EmployeeAssetsRecord_AssetTypes_Create = "Pages.EmployeeAssetsRecord.AssetType.Create";
        public const string Pages_EmployeeAssetsRecord_AssetTypes_Edit = "Pages.EmployeeAssetsRecord.AssetType.Edit";
        public const string Pages_EmployeeAssetsRecord_AssetTypes_Delete = "Pages.EmployeeAssetsRecord.AssetType.Delete";
                                  
        public const string Pages_EmployeeAssetsRecord_AssetModels = "Pages.EmployeeAssetsRecord.AssetModels";
        public const string Pages_EmployeeAssetsRecord_AssetModels_Create = "Pages.EmployeeAssetsRecord.AssetModel.Create";
        public const string Pages_EmployeeAssetsRecord_AssetModels_Edit = "Pages.EmployeeAssetsRecord.AssetModel.Edit";
        public const string Pages_EmployeeAssetsRecord_AssetModels_Delete = "Pages.EmployeeAssetsRecord.AssetModel.Delete";
                                  
        public const string Pages_EmployeeAssetsRecord_AssetAttributes = "Pages.EmployeeAssetsRecord.AssetAttributes";
        public const string Pages_EmployeeAssetsRecord_AssetAttributes_Create = "Pages.EmployeeAssetsRecord.AssetAttribute.Create";
        public const string Pages_EmployeeAssetsRecord_AssetAttributes_Edit = "Pages.EmployeeAssetsRecord.AssetAttribute.Edit";
        public const string Pages_EmployeeAssetsRecord_AssetAttributes_Delete = "Pages.EmployeeAssetsRecord.AssetAttribute.Delete";
                                  
        public const string Pages_EmployeeAssetsRecord_AssetAttributeValues = "Pages.EmployeeAssetsRecord.AssetAttributeValues";
        public const string Pages_EmployeeAssetsRecord_AssetAttributeValues_Create = "Pages.EmployeeAssetsRecord.AssetAttributeValue.Create";
        public const string Pages_EmployeeAssetsRecord_AssetAttributeValues_Edit = "Pages.EmployeeAssetsRecord.AssetAttributeValue.Edit";
        public const string Pages_EmployeeAssetsRecord_AssetAttributeValues_Delete = "Pages.EmployeeAssetsRecord.AssetAttributeValue.Delete";

        public const string Pages_HumanResources = "Pages.HumanResources";
        
        public const string Pages_Template = "Pages.Template";


        #region TENANT-ADMINISTRATION PERMISSIONS
        //public const string Pages_Tenant_Dashboard = "Pages.Tenant.Dashboard";
        public const string Pages_Administration_Tenant_Settings = "Pages.Administration.Tenant.Settings";
        //public const string Pages_Administration_Tenant_SubscriptionManagement = "Pages.Administration.Tenant.SubscriptionManagement";
        #endregion

    }
}
