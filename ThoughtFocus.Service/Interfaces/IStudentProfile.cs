using System;
using System.Collections.Generic;
using System.Text;
using ThoughtFocus.DataAccess.Models;
using ThoughtFocus.Domain.Request.StudentProfile;
using ThoughtFocus.Domain.Response;
using ThoughtFocus.Domain.Response.Application;
using ThoughtFocus.Domain.Response.FieldWork;
using ThoughtFocus.Domain.Response.StudentProfile;
using ThoughtFocus.Domain.Request.StudentTeachingMilestone;
using ThoughtFocus.Domain.Response.StudentTeachingMilestone;

namespace ThoughtFocus.Service.Interfaces
{
    public interface IStudentProfile
    {
        StudentProfileResponse GetStudentProfileData(string CsuldId, int UserID, int formID, int roleID);
        StudentProfileSearchResponse GetStudentProfileSearchData(string searchString, string identifier, string LoggedInCSULBID, int roleID);
        StudentProfileMessageBoardResponse GetStudentProfileMessageBoard(string CsulbId, string MessageBoardIdentifier);
        BaseResponse UpdateStudentProfileMessageBoard(UpdateStudentProfileMessageBoardRequest input);
        BaseResponse SaveStudentProfileData(SaveStudentProfileDataRequest input);
        List<ApplicationList> GetApplications(int userId, string identifier, int roleID);
        SemesterTermListResponse GetSemesterList(int applicationId);
        ApplicationProgramListResponse GetApplicationProgramList(int userID, int applicationTypeID, string termCode,int roleID);
        StudentAppliedFormsByProgramsResponse GetStudentAppliedFormsByPrograms(int programID, string termCode, string CSULBID,string identifier);
        BaseResponse SaveStudentAggrement(SaveStudentAggrementRequest input);
        UpsertProfileAttachmentResponse UpsertProfileAttachment(UpsertProfileDocumentRequest input);
        DownloadProfileAttachmentResponse DownloadProfileAttachment(Guid UniqueID);
        ProfileAttachmentDetailsResponse GetProfileAttachmentDetails(string CSULBID);
        BaseResponse DeleteProfileAttachment(DeleteProfileAttachmentRequest input);
        BaseResponse SaveStudentProfilePersonalInfoData(SaveStudentProfilePersonalInfoDataRequest input);
        ProgramPlannerCourseListResponse GetProgramPlannerCourseList(string CSULBID, int ProgramID, string TermCode);
        BaseResponse UpsertCourseDetails(string JSONString);
        ProgramCheckListCourseResponse GetProgramChecklistCoursesTerm(string CSULBID, int ProgramID, string TermCode, int FormID);
        BaseResponse UpsertProgramChecklistData(string JSONString);
        BaseResponse UpsertTeachingEvaluation(TeachingEvaluationRequest input);
        TeachingEvaluationByIDResponse GetTeachingEvaluationByFieldWorkID(int UserID, int FieldWorkID, int ProgramID, string TermCode, int FormID);
        BaseResponse UpdateTeachingEvaluationJSON(UpdateTeachingEvaluationJSONRequest input);
        TeachingEvaluationByIdentifierResponse GetTeachingEvaluationByIdentifier(string evaluationIdentifier);
        StudentTeachingObservationResponse GetStudentTeachingObservations(int fieldworkID, int formID, string CSULBID, int ProgramID);
        BaseResponse SaveStudentTeachingObservations(StudentTeachingObservationRequest input);
        DownloadStudentTeachingObservationAttachmentsResponse DownloadStudentTeachingObservationAttachments(int formID, int fieldworkID, string csulbid, string observationDocument, Guid UniqueID);
        BaseResponse DeleteStudentTeachingObservationAttachments(DeleteStudentTeachingObservationRequest input);
        ExitSurveyAttachmentResponse UpsertExitSurveyAttachement(UpsertExitSurveyAttachementRequest input);
        ExitSurveyAttachementDetailsResponse GetExitSurveyAttachementDetails(string formID, string roleID);
        DownloadExitSurveyAttachementResponse DownloadExitSurveyAttachement(Guid UniqueID);
        BaseResponse DeleteExitSurveyAttachement(DeleteExitSurveyAttachementRequest input);
        BaseResponse SaveStudentProfileCertificationsData(StudentProfileCertificationsRequest input);
        StudentProfileCertificationsResponse GetStudentProfileCertificationsData(string CSULBID, int UserID, int formID);
        StudentProfileCertificationsDropDownResponse GetStudentProfileCertificationsDropDowns(string Identifier);
        AttachmentResponse UpsertAttachement(UpsertAttachments input);
        DownloadAttachementResponse DownloadAttachement(Guid UniqueID);
        BaseResponse DeleteAttachement(DeleteAttachementRequest input);

    }
}
