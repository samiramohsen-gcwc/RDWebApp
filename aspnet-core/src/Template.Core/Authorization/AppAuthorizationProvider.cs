using App.Authorization;
using App.Configuration.Startup;
using App.Localization;
using App.MultiTenancy;
using Template.EmployeeAssetsRecord;

namespace Template.Authorization
{
    public class AppAuthorizationProvider : AuthorizationProvider
    {
        private readonly bool _isMultiTenancyEnabled;

        public AppAuthorizationProvider(bool isMultiTenancyEnabled)
        {
            _isMultiTenancyEnabled = isMultiTenancyEnabled;
        }

        public AppAuthorizationProvider(IMultiTenancyConfig multiTenancyConfig)
        {
            _isMultiTenancyEnabled = multiTenancyConfig.IsEnabled;
        }
        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            var pages = context.GetPermissionOrNull(AppPermissions.Pages) ?? context.CreatePermission(AppPermissions.Pages, L("Pages"));

            var administration = pages.CreateChildPermission(AppPermissions.Pages_Administration, L("Administration"));

            var employeeAssetsRecord = pages.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecords, L("EmployeeAssetsRecord"));

            var assetSources = employeeAssetsRecord.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetSources, L("AssetSources"));
            assetSources.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetSources_Create, L("CreatingNewAssetSources"));
            assetSources.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetSources_Edit, L("EditingAssetSources"));
            assetSources.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetSources_Delete, L("DeletingAssetSources"));

            var assetTypes = employeeAssetsRecord.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetTypes, L("AssetTypes"));
            assetTypes.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetTypes_Create, L("CreatingNewAssetTypes"));
            assetTypes.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetTypes_Edit, L("EditingAssetTypes"));
            assetTypes.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetTypes_Delete, L("DeletingAssetTypes"));

            var assetModels = employeeAssetsRecord.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetModels, L("AssetModels"));
            assetModels.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetModels_Create, L("CreatingNewAssetModel"));
            assetModels.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetModels_Edit, L("EditingAssetModel"));
            assetModels.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetModels_Delete, L("DeletingAssetModel"));

            var assetAttributes = employeeAssetsRecord.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributes, L("AssetAttributes"));
            assetAttributes.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributes_Create, L("CreatingNewAssetAttribute"));
            assetAttributes.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributes_Edit, L("EditingAssetAttribute"));
            assetAttributes.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributes_Delete, L("DeletingAssetAttribute"));

            var assetAttributeValues = employeeAssetsRecord.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributeValues, L("AssetAttributeValues"));
            assetAttributeValues.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributeValues_Create, L("CreatingNewAssetAttributeValue"));
            assetAttributeValues.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributeValues_Edit, L("EditingAssetAttributeValue"));
            assetAttributeValues.CreateChildPermission(AppPermissions.Pages_EmployeeAssetsRecord_AssetAttributeValues_Delete, L("DeletingAssetAttributeValue"));

            var organizationUnits = administration.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits, L("OrganizationUnits"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree, L("ManagingOrganizationTree"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers, L("ManagingMembers"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles, L("ManagingRoles"));

            var users = administration.CreateChildPermission(AppPermissions.Pages_Administration_Users, L("Users"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Create, L("CreatingNewUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Edit, L("EditingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Delete, L("DeletingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_ChangePermissions, L("ChangingPermissions"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Impersonation, L("LoginForUsers"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Unlock, L("Unlock"));

            var roles = administration.CreateChildPermission(AppPermissions.Pages_Administration_Roles, L("Roles"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Create, L("CreatingNewRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Edit, L("EditingRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Delete, L("DeletingRole"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_AuditLogs, L("AuditLogs"));
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Maintenance, L("Maintenance"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_HangfireDashboard, L("HangfireDashboard"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);

            var tenants = pages.CreateChildPermission(AppPermissions.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Create, L("CreatingNewTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Edit, L("EditingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Delete, L("DeletingTenant"), multiTenancySides: MultiTenancySides.Host);




            var template = pages.CreateChildPermission(AppPermissions.Pages_Template, L("ViolationsManagement"));


        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, TemplateConsts.LocalizationSourceName);
        }
    }
}
