-- One-off helper: promote an EXISTING account to Admin.
-- (A brand-new admin is created automatically from the SeedAdmin settings; see MERGE-NOTES.md.)
UPDATE Users SET Role = 'Admin' WHERE Email = '<admin-email-here>';
