namespace ChemLens.Shared;

public static class Permissions
{
    public const string ContentReadPublished = "content.read_published";
    public const string ContentReadDrafts = "content.read_drafts";
    public const string ContentWrite = "content.write";
    public const string ContentPublish = "content.publish";
    public const string ContentDelete = "content.delete";
    public const string QuizTakePractice = "quiz.take_practice";
    public const string QuizTakeOfficial = "quiz.take_official";
    public const string ProgressReadOwn = "progress.read_own";
    public const string SurveySubmit = "survey.submit";
    public const string AnalyticsViewPublic = "analytics.view_public";
    public const string AnalyticsViewSkkn = "analytics.view_skkn";
    public const string AnalyticsExportCsv = "analytics.export_csv";
    public const string UsersProvisionStudent = "users.provision_student";
    public const string UsersManageStaff = "users.manage_staff";
    public const string PermissionsManage = "permissions.manage";

    public static readonly string[] All =
    [
        ContentReadPublished,
        ContentReadDrafts,
        ContentWrite,
        ContentPublish,
        ContentDelete,
        QuizTakePractice,
        QuizTakeOfficial,
        ProgressReadOwn,
        SurveySubmit,
        AnalyticsViewPublic,
        AnalyticsViewSkkn,
        AnalyticsExportCsv,
        UsersProvisionStudent,
        UsersManageStaff,
        PermissionsManage
    ];
}
