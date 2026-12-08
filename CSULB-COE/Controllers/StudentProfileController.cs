using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using ThoughtFocus.Domain.Request.FieldWork;
using ThoughtFocus.Domain.Request.InitialCredentialProgram;
using ThoughtFocus.Domain.Request.StudentProfile;
using ThoughtFocus.Domain.Request.StudentTeachingMilestone;
using ThoughtFocus.Domain.Response;
using ThoughtFocus.Domain.Response.Application;
using ThoughtFocus.Domain.Response.FieldWork;
using ThoughtFocus.Domain.Response.InitialCredentialProgram;
using ThoughtFocus.Domain.Response.StudentProfile;
using ThoughtFocus.Domain.Response.StudentTeachingMilestone;
using ThoughtFocus.Service.Implementation;
using ThoughtFocus.Service.Interfaces;

namespace CSULB_COE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentProfileController : ControllerBase
    {
        public ILogger<StudentProfileController> _logger;
        public IStudentProfile _studentProfileService;
        private readonly IConfiguration _configuration;
        public StudentProfileController(IStudentProfile studentProfileService,
              ILogger<StudentProfileController> logger
            , IConfiguration configuration)
        {
            _logger = logger;
            _studentProfileService = studentProfileService;
            _configuration = configuration;
        }
        //feches student profile data
        [HttpGet("GetStudentProfileData")]
        public StudentProfileResponse GetStudentProfileData(string CsulbId,int UserID, int formID, int roleID)
        {
            try
            {
                StudentProfileResponse response = _studentProfileService.GetStudentProfileData(CsulbId, UserID,formID, roleID);
                return response;
            }
            catch (Exception ex)
            {
                StudentProfileResponse response = new StudentProfileResponse();
                response.IsSuccess = false;
                response.Message = "Failed to fetch student profile data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        //Student profile search
        [HttpGet("GetStudentProfileSearchData")]
        public StudentProfileSearchResponse GetStudentProfileSearchData(string searchString,string identifier, string LoggedInCSULBID, int roleID)
        {
            try
            {
                StudentProfileSearchResponse response = _studentProfileService.GetStudentProfileSearchData(searchString,identifier, LoggedInCSULBID, roleID);
                return response;
            }
            catch (Exception ex)
            {
                StudentProfileSearchResponse response = new StudentProfileSearchResponse();
                response.IsSuccess = false;
                response.Message = "Failed to search profile data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetStudentProfileMessageBoard")]
        public StudentProfileMessageBoardResponse GetStudentProfileMessageBoard(string CsulbId,string MessageBoardIdentifier)
        {
            try
            {
                StudentProfileMessageBoardResponse response = _studentProfileService.GetStudentProfileMessageBoard(CsulbId, MessageBoardIdentifier);
                return response;
            }
            catch (Exception ex)
            {
                StudentProfileMessageBoardResponse response = new StudentProfileMessageBoardResponse();
                response.IsSuccess = false;
                response.Message = "Failed to fetch student profile message board data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpPost("UpdateStudentProfileMessageBoard")]
        public BaseResponse UpdateStudentProfileMessageBoard(UpdateStudentProfileMessageBoardRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.UpdateStudentProfileMessageBoard(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpPost("SaveStudentProfileData")]
        public BaseResponse SaveStudentProfileData(SaveStudentProfileDataRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.SaveStudentProfileData(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetApplicationList")]
        public IActionResult GetApplicationList(int userId,string identifier,int roleID)
        {
            try
            {
                List<ApplicationList> response = _studentProfileService.GetApplications(userId,identifier,roleID);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }

        }
        [HttpGet("GetSemesterTermList")]
        public SemesterTermListResponse GetSemesterTermList(int applicationId)
        { 
            try
            {
                SemesterTermListResponse response = _studentProfileService.GetSemesterList(applicationId);
                return response;
            }
            catch (Exception ex)
            {
                SemesterTermListResponse response = new SemesterTermListResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetApplicationProgramList")]
        public ApplicationProgramListResponse GetApplicationProgramList(int userID, int applicationTypeID, string termCode,int roleID)
        {
            try
            {
                ApplicationProgramListResponse response = _studentProfileService.GetApplicationProgramList(userID, applicationTypeID, termCode,roleID);
                return response;
            }
            catch (Exception ex)
            {
                ApplicationProgramListResponse response = new ApplicationProgramListResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetStudentAppliedFormsByPrograms")]
        public StudentAppliedFormsByProgramsResponse GetStudentAppliedFormsByPrograms( int programID, string termCode,string CSULBID,string identifier)
        {
            try
            {
                StudentAppliedFormsByProgramsResponse response = _studentProfileService.GetStudentAppliedFormsByPrograms( programID, termCode,CSULBID, identifier);
                return response;
            }
            catch (Exception ex)
            {
                StudentAppliedFormsByProgramsResponse response = new StudentAppliedFormsByProgramsResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpPost("UpsertProfileAttachment")]
        public UpsertProfileAttachmentResponse UpsertProfileAttachment(UpsertProfileDocumentRequest input)
        {
            try
            {
                UpsertProfileAttachmentResponse response = new UpsertProfileAttachmentResponse();

                //#region to get the file content from local
                //byte[] fileContent = null;
                ////string filepath = "D:\\CSULB\\GitHub\\Documents\\test3.pdf";
                //string filepath = "D:\\ExcelDoc\\Screenshot 2024-10-15 123100.png";
                //System.IO.FileStream fs = new System.IO.FileStream(filepath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                //System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
                //long byteLength = new System.IO.FileInfo(filepath).Length;
                //fileContent = binaryReader.ReadBytes((Int32)byteLength);
                //fs.Close();
                //fs.Dispose();
                //binaryReader.Close();
                //Byte[] InputStream = null;
                //input.FileContent = fileContent;
                //#endregion

                response = _studentProfileService.UpsertProfileAttachment(input);
                return response;
            }
            catch (Exception ex)
            {
                UpsertProfileAttachmentResponse response = new UpsertProfileAttachmentResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("DownloadProfileAttachment")]
        public IActionResult DownloadProfileAttachment(Guid UniqueID)
        {
            try
            {
                byte[] inputStream = null;
                string fileType = string.Empty;
                string fileName = string.Empty;
                DownloadProfileAttachmentResponse obj = _studentProfileService.DownloadProfileAttachment(UniqueID);
                fileName = obj.FileName;
                inputStream = obj.FileContent;
                string[] fileSplit = fileName.Split('.');
                string fileextension = fileName.Split('.').Last();
                fileType = GetFileType(fileextension);
                return File(inputStream, fileType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetProfileAttachmentDetails")]
        public ProfileAttachmentDetailsResponse GetProfileAttachmentDetails(string CSULBID)
        {
            try
            {
                ProfileAttachmentDetailsResponse response = _studentProfileService.GetProfileAttachmentDetails(CSULBID);
                return response;
            }
            catch (Exception ex)
            {
                ProfileAttachmentDetailsResponse response = new ProfileAttachmentDetailsResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpPost("DeleteProfileAttachment")]
        public BaseResponse DeleteProfileAttachment(DeleteProfileAttachmentRequest input)
        {
            try
            {
                BaseResponse response = _studentProfileService.DeleteProfileAttachment(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to delete data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        private string GetFileType(string fileExt)
        {
            string contentType = string.Empty;
            switch (fileExt.ToUpper())
            {
                case "PDF":
                    contentType = "application/pdf";
                    break;
                case "DOCX":
                    contentType = "Application/msword";
                    break;
                case "DOC":
                    contentType = "Application/msword";
                    break;
                case "XLSX":
                    contentType = "Application/x-msexcel";
                    break;
                case "XLS":
                    contentType = "Application/x-msexcel";
                    break;
                case "JPG":
                    contentType = "image/jpeg";
                    break;
                case "JPEG":
                    contentType = "image/jpeg";
                    break;

            }
            return contentType;
        }
        [HttpPost("SaveStudentProfilePersonalInfoData")]
        public BaseResponse SaveStudentProfilePersonalInfoData(SaveStudentProfilePersonalInfoDataRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.SaveStudentProfilePersonalInfoData(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetProgramPlannerCourseList")]
        public ProgramPlannerCourseListResponse GetProgramPlannerCourseList(string CSULBID, int ProgramID, string TermCode)
        {
            try
            {
                ProgramPlannerCourseListResponse response = _studentProfileService.GetProgramPlannerCourseList(CSULBID, ProgramID, TermCode);
                return response;
            }
            catch (Exception ex)
            {
                ProgramPlannerCourseListResponse response = new ProgramPlannerCourseListResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [HttpPost("UpsertProgramPlannerCourseDetails")]
        public BaseResponse UpsertYREG(ProgramPlannerInput input)
        {
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(input.ProgramPlannerCourseJSON);
            BaseResponse response = _studentProfileService.UpsertCourseDetails(json);
            return response;
        }
        
        [HttpGet("GetProgramChecklistCoursesTerm")]
        public ProgramCheckListCourseResponse GetProgramChecklistCoursesTerm(string CSULBID, int ProgramID, string TermCode, int FormID)
        {
            try
            {
                ProgramCheckListCourseResponse response = _studentProfileService.GetProgramChecklistCoursesTerm(CSULBID, ProgramID, TermCode, FormID);
                return response;

            }
            catch (Exception ex)
            {
                ProgramCheckListCourseResponse response = new ProgramCheckListCourseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [HttpPost("SaveProgramChecklistData")]
        public BaseResponse SaveProgramChecklistData(ProgramChecklistInput input)
        {
            string json = JsonConvert.SerializeObject(input);
            BaseResponse response = _studentProfileService.UpsertProgramChecklistData(json);
            return response;
        }

        [HttpPost("UpsertTeachingEvaluation")]
        public BaseResponse UpsertTeachingEvaluation(TeachingEvaluationRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.UpsertTeachingEvaluation(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetTeachingEvaluationByFieldWorkID")]
        public TeachingEvaluationByIDResponse GetTeachingEvaluationByFieldWorkID(int UserID, int FieldWorkID, int ProgramID, string TermCode,int FormID)
        {
            try
            {
                TeachingEvaluationByIDResponse response = _studentProfileService.GetTeachingEvaluationByFieldWorkID(UserID, FieldWorkID, ProgramID, TermCode,FormID);
                return response;

            }
            catch (Exception ex)
            {
                TeachingEvaluationByIDResponse response = new TeachingEvaluationByIDResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [AllowAnonymous]
        [HttpPost("UpdateTeachingEvaluationJSON")]
        public BaseResponse UpdateTeachingEvaluationJSON(UpdateTeachingEvaluationJSONRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.UpdateTeachingEvaluationJSON(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [AllowAnonymous]
        [HttpGet("GetTeachingEvaluationByIdentifier")]
        public TeachingEvaluationByIdentifierResponse GetTeachingEvaluationByIdentifier(string evaluationIdentifier)
        {
            try
            {

                TeachingEvaluationByIdentifierResponse response = _studentProfileService.GetTeachingEvaluationByIdentifier(evaluationIdentifier);
                return response;
            }
            catch (Exception ex)
            {
                TeachingEvaluationByIdentifierResponse response = new TeachingEvaluationByIdentifierResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        
        [HttpGet("GetStudentTeachingObservations")]
        public StudentTeachingObservationResponse GetStudentTeachingObservations(int fieldworkID, int formID, string CSULBID, int ProgramID)
        {
            try
            {

                StudentTeachingObservationResponse response = _studentProfileService.GetStudentTeachingObservations(fieldworkID, formID, CSULBID, ProgramID);
                return response;
            }
            catch (Exception ex)
            {
                StudentTeachingObservationResponse response = new StudentTeachingObservationResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [HttpPost("SaveStudentTeachingObservations")]
        public BaseResponse SaveStudentTeachingObservations(StudentTeachingObservationRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.SaveStudentTeachingObservations(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [HttpGet("DownloadStudentTeachingObservationAttachments")]
        public IActionResult DownloadStudentTeachingObservationAttachments(int formID, int fieldworkID, string csulbid,string observationDocument, Guid UniqueID)
        {
            try
            {
                byte[] inputStream = null;
                string fileType = string.Empty;
                string fileName = string.Empty;
                DownloadStudentTeachingObservationAttachmentsResponse obj = _studentProfileService.DownloadStudentTeachingObservationAttachments(formID, fieldworkID, csulbid, observationDocument, UniqueID);
                fileName = obj.FileName;
                inputStream = obj.FileContent;
                string[] fileSplit = fileName.Split('.');
                string fileextension = fileName.Split('.').Last();
                fileType = GetFileType(fileextension);
                return File(inputStream, fileType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("DeleteStudentTeachingObservationAttachments")]
        public BaseResponse DeleteStudentTeachingObservationAttachments(DeleteStudentTeachingObservationRequest input)
        {
            try
            {
                BaseResponse response = _studentProfileService.DeleteStudentTeachingObservationAttachments(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to delete data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpPost("UpsertExitSurveyAttachement")]
        public ExitSurveyAttachmentResponse UpsertExitSurveyAttachement(UpsertExitSurveyAttachementRequest input)
        {
            try
            {
                ExitSurveyAttachmentResponse response = new ExitSurveyAttachmentResponse();

                //#region to get the file content from local
                //byte[] fileContent = null;
                ////string filepath = "D:\\CSULB\\GitHub\\Documents\\test3.pdf";
                //string filepath = "D:\\ExcelDoc\\Mileage-Report-1775048340024.pdf";
                //System.IO.FileStream fs = new System.IO.FileStream(filepath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                //System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
                //long byteLength = new System.IO.FileInfo(filepath).Length;
                //fileContent = binaryReader.ReadBytes((Int32)byteLength);
                //fs.Close();
                //fs.Dispose();
                //binaryReader.Close();
                //Byte[] InputStream = null;
                //input.FileContent = fileContent;
                //#endregion

                response = _studentProfileService.UpsertExitSurveyAttachement(input);
                return response;
            }
            catch (Exception ex)
            {
                ExitSurveyAttachmentResponse response = new ExitSurveyAttachmentResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetExitSurveyAttachementDetails")]
        public ExitSurveyAttachementDetailsResponse GetExitSurveyAttachementDetails(string formID,string roleID)
        {
            try
            {
                ExitSurveyAttachementDetailsResponse response = _studentProfileService.GetExitSurveyAttachementDetails(formID,roleID);
                return response;
            }
            catch (Exception ex)
            {
                ExitSurveyAttachementDetailsResponse response = new ExitSurveyAttachementDetailsResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("DownloadExitSurveyAttachement")]
        public IActionResult DownloadExitSurveyAttachement(Guid UniqueID)
        {
            try
            {
                byte[] inputStream = null;
                string fileType = string.Empty;
                string fileName = string.Empty;
                DownloadExitSurveyAttachementResponse obj = _studentProfileService.DownloadExitSurveyAttachement(UniqueID);
                fileName = obj.FileName;
                inputStream = obj.FileContent;
                string[] fileSplit = fileName.Split('.');
                string fileextension = fileName.Split('.').Last();
                fileType = GetFileType(fileextension);
                return File(inputStream, fileType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("DeleteExitSurveyAttachement")]
        public BaseResponse DeleteExitSurveyAttachement(DeleteExitSurveyAttachementRequest input)
        {
            try
            {
                BaseResponse response = _studentProfileService.DeleteExitSurveyAttachement(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to delete data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [HttpPost("SaveStudentProfileCertificationsData")]
        public BaseResponse SaveStudentProfileCertificationsData(StudentProfileCertificationsRequest input)
        {
            try
            {
                BaseResponse response = new BaseResponse();

                response = _studentProfileService.SaveStudentProfileCertificationsData(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("GetStudentProfileCertificationsData")]
        public StudentProfileCertificationsResponse GetStudentProfileCertificationsData(string CSULBID, int UserID, int formID)
        {
            try
            {

                StudentProfileCertificationsResponse response = _studentProfileService.GetStudentProfileCertificationsData(CSULBID, UserID, formID);
                return response;
            }
            catch (Exception ex)
            {
                StudentProfileCertificationsResponse response = new StudentProfileCertificationsResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }

        [HttpGet("GetStudentProfileCertificationsDropDowns")]
        public StudentProfileCertificationsDropDownResponse GetStudentProfileCertificationsDropDowns(string Identifier)
        {
            try
            {

                StudentProfileCertificationsDropDownResponse response = _studentProfileService.GetStudentProfileCertificationsDropDowns(Identifier);
                return response;
            }
            catch (Exception ex)
            {
                StudentProfileCertificationsDropDownResponse response = new StudentProfileCertificationsDropDownResponse();
                response.IsSuccess = false;
                response.Message = "Failed to retrieve data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpPost("UpsertAttachement")]
        public AttachmentResponse UpsertAttachement(UpsertAttachments input)
        {
            try
            {
                AttachmentResponse response = new AttachmentResponse();

                //#region to get the file content from local
                //byte[] fileContent = null;
                ////string filepath = "D:\\CSULB\\GitHub\\Documents\\test3.pdf";
                //string filepath = "D:\\ExcelDoc\\Mileage-Report-1775048340024.pdf";
                //System.IO.FileStream fs = new System.IO.FileStream(filepath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                //System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
                //long byteLength = new System.IO.FileInfo(filepath).Length;
                //fileContent = binaryReader.ReadBytes((Int32)byteLength);
                //fs.Close();
                //fs.Dispose();
                //binaryReader.Close();
                //Byte[] InputStream = null;
                //input.FileContent = fileContent;
                //#endregion

                response = _studentProfileService.UpsertAttachement(input);
                return response;
            }
            catch (Exception ex)
            {
                AttachmentResponse response = new AttachmentResponse();
                response.IsSuccess = false;
                response.Message = "Failed to save data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
        [HttpGet("DownloadAttachement")]
        public IActionResult DownloadAttachement(Guid UniqueID)
        {
            try
            {
                byte[] inputStream = null;
                string fileType = string.Empty;
                string fileName = string.Empty;
                DownloadAttachementResponse obj = _studentProfileService.DownloadAttachement(UniqueID);
                fileName = obj.FileName;
                inputStream = obj.FileContent;
                string[] fileSplit = fileName.Split('.');
                string fileextension = fileName.Split('.').Last();
                fileType = GetFileType(fileextension);
                return File(inputStream, fileType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("DeleteAttachement")]
        public BaseResponse DeleteAttachement(DeleteAttachementRequest input)
        {
            try
            {
                BaseResponse response = _studentProfileService.DeleteAttachement(input);
                return response;
            }
            catch (Exception ex)
            {
                BaseResponse response = new BaseResponse();
                response.IsSuccess = false;
                response.Message = "Failed to delete data , please try after sometime";
                response.StackTrace = ex.Message;
                _logger.LogError(ex, ex.Message);
                return response;
            }
        }
    }
}
