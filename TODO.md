# TODO: Implement Permissions Management Module in Web Project

## Overview
This TODO tracks the steps to implement the permissions management features as per the approved plan. Steps are broken down logically for iterative completion. Mark [x] as completed.

## Steps

1. [x] **Prepare Environment**
   - Stop the running 'dotnet run' terminal (user to press Ctrl+C).
   - Ensure Identity Server and API are stopped if running (cd ../Identity && kill process; cd ../Api && kill process).
   - Run 'dotnet clean' and 'dotnet restore' to ensure clean state.

2. [x] **Remove Unused Local Login Form**
   - Delete Views/Account/Login.cshtml (unused demo form causing confusion).
   - Update AccountController.cs if any references (none expected).

3. [x] **Update Program.cs for Authorization Policies**
   - Keep OIDC setup but add authorization policies (e.g., "OwnerPermission", "CanManageUsers", "CanManageRoles").
   - Register custom AuthorizationHandler for dynamic permission checks based on claims (profile, role, permissions).
   - Add session services for profile switching.

4. [x] **Extend Models for Profiles and Permissions**
   - Edit Shared/Models.cs: Add ProfileDto (Type: enum Individual/Corporate, Roles: List<RoleDto>), extend RoleDto with Type (Owner/Agent/POA/Custom), PermissionDto with Name/Description.
   - Add enums: ProfileType, RoleType.

5. [x] **Update AccountController.cs for Profile Switching**
   - Add POST /Account/SwitchProfile: Validate via API call (/api/users/{id}/profiles), update session with new profile claims, redirect to dashboard.
   - Ensure GET /Account/Login remains OIDC challenge.

6. [x] **Update UsersController.cs for Permissions**
   - Add [Authorize(Policy = "CanManageUsers")] to actions.
   - Integrate profile context in API calls (e.g., /api/profiles/{profileId}/users).
   - Enforce role restrictions (e.g., Owner has comprehensive access; Agent limited).

7. [ ] **Update RolesController.cs for Permissions**
   - Add [Authorize(Policy = "CanManageRoles")] to actions.
   - Support profile-specific roles: Predefined for Individual (Owner/Agent/POA), dynamic for Corporate from DB.
   - Add permissions assignment: Comprehensive for Owner/Admin, defined by owner for others.

8. [ ] **Extend ProfilesController.cs**
   - Add actions for managing profiles (create/view for Individual/Corporate).
   - Integrate role/permission logic per profile type.
   - Add profile switching UI in views.

9. [ ] **Update Services/ApiClient.cs**
   - Add methods: GetProfilesAsync, SwitchProfileAsync, GetPermissionsForRoleAsync, AssignPermissionAsync.
   - Ensure all methods accept/use token from HttpContext for Bearer auth.

10. [ ] **Make Views Dynamic**
    - Edit Views/Shared/_Layout.cshtml: Dynamic sidebar – show/hide menu items based on User.Claims (e.g., if has "permission:ManageUsers", show Users link). Add profile switcher dropdown.
    - Edit Views/Home/Index.cshtml: Conditional dashboard content (e.g., if authenticated and Owner, show manage buttons; else, restricted view). Add profile indicator.
    - Add new views if needed (e.g., Views/Profiles/Index.cshtml for profile management).

11. [ ] **Update appsettings.json**
    - Keep existing configs; add any new (e.g., "Permissions:DefaultRole" = "Owner").

12. [ ] **Build and Verify**
    - Run 'dotnet build' – fix any compilation errors.
    - Start dependencies: cd ../Identity && dotnet run (port 5000); cd ../Api && dotnet run (port 5003).
    - cd Web && dotnet run (port 5111).

13. [ ] **Testing**
    - Login via OIDC (use demo credentials: e.g., admin@example.com / password).
    - Verify dynamic menu: Owner sees all options; Agent sees limited.
    - Switch profiles, check restrictions (e.g., POA can't assign roles).
    - Access protected actions: Success for permitted, 403 for denied.
    - API calls succeed with token.
    - Logout and session end.

14. [ ] **Proof of Restricted Functionality**
    - Document screenshots/logs of restricted access (e.g., non-Owner can't edit roles).
    - Ensure no local form errors; all via OIDC.

## Notes
- Demo credentials: Assume Identity has admin@example.com / password; adjust if provided.
- If API lacks endpoints (e.g., /api/profiles), add stubs in Api project or use hardcoded for demo.
- Mobile/MAUI out of scope; focus on Web.
- Update this TODO as steps complete.
