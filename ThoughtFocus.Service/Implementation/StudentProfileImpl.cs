using CSULB_COE.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.xmp.impl;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Nancy;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Tls.Crypto.Impl.BC;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ThoughtFocus.Common.Utilities.Interfaces;
using ThoughtFocus.DataAccess.DBHelper;
using ThoughtFocus.DataAccess.Models;
using ThoughtFocus.Domain.Enumeration;
using ThoughtFocus.Domain.Request.FieldWork;
using ThoughtFocus.Domain.Request.InitialCredentialProgram;
using ThoughtFocus.Domain.Request.StudentProfile;
using ThoughtFocus.Domain.Request.StudentTeachingMilestone;
using ThoughtFocus.Domain.Response;
using ThoughtFocus.Domain.Response.Application;
using ThoughtFocus.Domain.Response.FieldWork;
using ThoughtFocus.Domain.Response.GraduateProgram;
using ThoughtFocus.Domain.Response.InitialCredentialProgram;
using ThoughtFocus.Domain.Response.SearchApplication;
using ThoughtFocus.Domain.Response.StudentProfile;
using ThoughtFocus.Domain.Response.StudentTeachingMilestone;
using ThoughtFocus.Service.Interfaces;


namespace ThoughtFocus.Service.Implementation
{
    public class StudentProfileImpl : IStudentProfile
    {
        private readonly ISqlDBUtility _helper;
        private readonly IConfiguration _configuration;
        private readonly ISendMail _sendMail;
        public ILogger<SearchApplicationImpl> _logger;
        private readonly ICommonUtils _utils;
        public StudentProfileImpl(ISqlDBUtility helper
                                         , IConfiguration configuration
                                         , ISendMail sendMail
                                         , ILogger<SearchApplicationImpl> logger
                                         , ICommonUtils utils)
        {
            _helper = helper;
            _configuration = configuration;
            _sendMail = sendMail;
            _logger = logger;
            _utils = utils;
        }


        public StudentProfileResponse GetStudentProfileData(string CsuldId, int UserID, int formID, int roleID)
        {
            StudentProfileResponse obj = new StudentProfileResponse();
            string csulbIDsStaff = String.Empty;
            var jsonObj = JObject.Parse(File.ReadAllText(@"SupportFiles/MycedConfigurations/CSULBCEDConfig.json"));
            csulbIDsStaff = jsonObj["CSULBIDStaffSP"]?.ToString();

            SqlParameter[] parameters = {
                                          new SqlParameter("@csulbid", SqlDbType.VarChar, 50) { Value = CsuldId },
                                          new SqlParameter("@UserID", SqlDbType.VarChar, 50) { Value = UserID },
                                          new SqlParameter("@CSULBIDStaffSP", SqlDbType.NVarChar, -1) { Value = csulbIDsStaff },
                                          new SqlParameter("@FormID", SqlDbType.NVarChar, -1) { Value = formID },
                                          new SqlParameter("@LoggedInRole", SqlDbType.NVarChar, -1) { Value = roleID }

                                        };

            DataSet dtStudentProfile = _helper.GetDataSet("[dbo].[GetStudentProfile]", parameters);
            try
            {
                if (dtStudentProfile.Tables.Count > 0)
                {
                    obj.studentProfile = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfile
                    {
                        CSULBID = Convert.ToString(row["CSULBID"]),
                        FirstName = Convert.ToString(row["FirstName"]),
                        MiddleName = Convert.ToString(row["MiddleName"]),
                        LastName = Convert.ToString(row["LastName"]),
                        PreferredName = Convert.ToString(row["PreferredName"]),
                        AlternateName = Convert.ToString(row["AlternateName"]),
                        MailingAddress1 = Convert.ToString(row["MailingAddress1"]),
                        MailingAddress2 = Convert.ToString(row["MailingAddress2"]),
                        MailingAddress3 = Convert.ToString(row["MailingAddress3"]),
                        MailingAddress4 = Convert.ToString(row["MailingAddress4"]),
                        MailingCity = Convert.ToString(row["MailingCity"]),
                        MailingState = Convert.ToString(row["MailingState"]),
                        MailingPostal = Convert.ToString(row["MailingPostal"]),
                        Phone = Regex.Replace(Convert.ToString(row["Phone"]).Replace("/", "").Replace("-", ""), @"(\d{3})(\d{3})(\d{0,4})", "($1)-$2-$3"),
                        csulbemail = Convert.ToString(row["CSULBEmail"]),
                        AlternateEmail = Convert.ToString(row["AlternateEmail"]),
                        AcademicPlan = Convert.ToString(row["AcademicPlan"]),
                        AcademicSubPlan = Convert.ToString(row["AcademicSubPlan"]),
                        AdditionalPlan = Convert.ToString(row["AdditionalPlan"]),
                        ProgramStatusDesc = Convert.ToString(row["ProgramStatusDesc"]),
                        GraduationFillingStatusDesc = Convert.ToString(row["GraduationFilingStatusDescr"]),
                        CurrentCsulbGpa = Convert.ToString(row["CurrentCSULBGPA"]),
                        CumulativeGpa = Convert.ToString(row["CumulativeGPA"]),
                        MajorGpa = Convert.ToString(row["MajorGPA"]),
                        AcademicStanding = Convert.ToString(row["AcademicStanding"]),
                        BachelorDegreeMajor = Convert.ToString(row["BachelorDegreeMajor"]),
                        AdmitTerm = Convert.ToString(row["AdmitTerm"]),
                        ActiveTerm = Convert.ToString(row["ActiveTerm"]),
                        GraduationFillingTerm = Convert.ToString(row["GraduationFillingTerm"]),
                        EducationalLeaveTerm = Convert.ToString(row["EducationalLeaveTerm"]),
                        Credential = Convert.ToString(row["Credential"]),
                        Certificate = Convert.ToString(row["Certificate"]),
                        DateOfBirth = Convert.ToDateTime(row["DateOfBirth"] == DBNull.Value ? null : row["DateOfBirth"]),
                        SSNNumber = Convert.ToString(row["SSNNumber"] == DBNull.Value ? null : row["SSNNumber"]),
                        AcademicIntegrityStatement = Convert.ToString(row["AcademicIntegrityStatement"] == DBNull.Value ? null : row["AcademicIntegrityStatement"]),
                        SubmittedDate = Convert.ToDateTime(row["SubmittedDate"] == DBNull.Value ? null : row["SubmittedDate"]),
                        IsAgreed = Convert.ToBoolean(row["IsAgreed"] == DBNull.Value ? null : row["IsAgreed"]),
                        AgreedDate = row["AgreedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["AgreedDate"]) : null,
                        BachelorDegreeMajorSP = Convert.ToString(row["BachelorDegreeMajorSP"]),
                        ConsolidatedAddress = Convert.ToString(row["ConsolidatedAddress"]),
                        UserID = Convert.ToInt32(row["UserID"]),
                        isStaff = Convert.ToBoolean(row["isStaff"]),
                        CredentialProgram = Convert.ToString(row["CredentialProgram"]),
                        CredentialPathway = Convert.ToString(row["CredentialPathway"]),
                        TermCode = Convert.ToString(row["TermCode"]),
                        isYellowFlagEnabled = Convert.ToBoolean(row["isYellowFlagEnabled"] == DBNull.Value ? null : row["isYellowFlagEnabled"]),
                        Semester = Convert.ToString(row["Semester"]),

                    }).FirstOrDefault();


                    obj.FormSubSectionResponseSMC = dtStudentProfile.Tables.Count > 1 && dtStudentProfile.Tables[1] != null
    ? dtStudentProfile.Tables[1].AsEnumerable().Select(row =>
        new FormSubSectionResponseSMC
        {
            FormSubSectionID = row["FormSubSectionID"] != DBNull.Value
                ? Convert.ToInt32(row["FormSubSectionID"])
                : 0,

            FormID = row["FormID"] != DBNull.Value
                ? Convert.ToInt32(row["FormID"])
                : 0,

            SubSectionIdentifiers = row["SubSectionIdentifiers"] != DBNull.Value
                ? Convert.ToString(row["SubSectionIdentifiers"])
                : string.Empty,

            SubSectionForm = row["SubSectionForm"] != DBNull.Value
                ? Convert.ToString(row["SubSectionForm"])
                : string.Empty,

            TermCode = row["LatestTermCode"] != DBNull.Value
                ? Convert.ToString(row["LatestTermCode"])
                : string.Empty,
        }).FirstOrDefault()
    : null;

                    obj.FormSectionAttachmentListSMC = dtStudentProfile.Tables.Count > 2 && dtStudentProfile.Tables[2] != null
                        ? dtStudentProfile.Tables[2].AsEnumerable().Select(row =>
                            new FormSectionAttachmentListSMC
                            {
                                FormSubSectionAttachmentID = row["FormSubSectionAttachmentID"] != DBNull.Value
                                    ? Convert.ToInt32(row["FormSubSectionAttachmentID"])
                                    : 0,

                                FormID = row["FormID"] != DBNull.Value
                                    ? Convert.ToInt32(row["FormID"])
                                    : 0,

                                FormSubSectionID = row["FormSubSectionID"] != DBNull.Value
                                    ? Convert.ToInt32(row["FormSubSectionID"])
                                    : 0,

                                SubSectionIdentifiers = row["SubSectionIdentifiers"] != DBNull.Value
                                    ? Convert.ToString(row["SubSectionIdentifiers"])
                                    : string.Empty,

                                FileName = row["FileName"] != DBNull.Value
                                    ? Convert.ToString(row["FileName"])
                                    : string.Empty,

                                FileExtn = row["FileExtn"] != DBNull.Value
                                    ? Convert.ToString(row["FileExtn"])
                                    : string.Empty
                            }).ToList()
                        : new List<FormSectionAttachmentListSMC>();

                    obj.FormSubSectionResponseGPA = dtStudentProfile.Tables.Count > 3 && dtStudentProfile.Tables[3] != null
                        ? dtStudentProfile.Tables[3].AsEnumerable().Select(row =>
                            new FormSubSectionResponseGPA
                            {
                                FormSubSectionIDGPA = row["FormSubSectionIDGPA"] != DBNull.Value
                                    ? Convert.ToInt32(row["FormSubSectionIDGPA"])
                                    : 0,

                                FormIDGPA = row["FormIDGPA"] != DBNull.Value
                                    ? Convert.ToInt32(row["FormIDGPA"])
                                    : 0,

                                SubSectionIdentifiersGPA = row["SubSectionIdentifiersGPA"] != DBNull.Value
                                    ? Convert.ToString(row["SubSectionIdentifiersGPA"])
                                    : string.Empty,

                                SubSectionFormGPA = row["SubSectionFormGPA"] != DBNull.Value
                                    ? Convert.ToString(row["SubSectionFormGPA"])
                                    : string.Empty
                            }).FirstOrDefault()
                        : null;

                    obj.admitDecision = dtStudentProfile.Tables.Count > 4 && dtStudentProfile.Tables[4] != null
                        ? dtStudentProfile.Tables[4].AsEnumerable().Select(row =>
                            new AdmitDecision
                            {
                                FinalDecisionDate = row["FinalDecisionDate"] != DBNull.Value
                                    ? Convert.ToDateTime(row["FinalDecisionDate"])
                                    : DateTime.MinValue,

                                FinalDecision = row["FinalDecision"] != DBNull.Value
                                    ? Convert.ToString(row["FinalDecision"])
                                    : string.Empty,

                                LatestApplicationTypeID = row["LatestApplicationTypeID"] != DBNull.Value
                                    ? Convert.ToInt32(row["LatestApplicationTypeID"])
                                    : 0,

                                LatestProgramID = row["LatestProgramID"] != DBNull.Value
                                    ? Convert.ToInt32(row["LatestProgramID"])
                                    : 0
                            }).FirstOrDefault()
                        : null;

                    obj.StudentProfileRoleHandler = dtStudentProfile.Tables.Count > 5
                   && dtStudentProfile.Tables[5] != null
                   && dtStudentProfile.Tables[5].Rows.Count > 0
                   ? new StudentProfileRoleHandler
                   {
                       StudentProfileControls =
                           dtStudentProfile.Tables[5].Rows[0]["StudentProfileRoleHandler"] != DBNull.Value
                           ? Newtonsoft.Json.JsonConvert.DeserializeObject(
                               Convert.ToString(
                                   dtStudentProfile.Tables[5].Rows[0]["StudentProfileRoleHandler"]))
                           : new { }

                   }
                   : null;
                    obj.StudentProfileStateHandler = dtStudentProfile.Tables[6].AsEnumerable().Select(row =>
                                                       new StudentProfileStateHandler
                                                       {
                                                           StateHandler = Convert.ToString(row["StateHandler"])

                                                       }).FirstOrDefault();
                    obj.CertificateAttachmentsInformation = dtStudentProfile != null && dtStudentProfile.Tables.Count > 1 && dtStudentProfile.Tables[7].Rows.Count > 0
                    ? dtStudentProfile.Tables[7].AsEnumerable()
                        .Select(row => new CertificateAttachmentsInformation
                        {
                            ID = row["ID"] != DBNull.Value
                                ? Convert.ToInt32(row["ID"])
                                : 0,

                            DocumentID = row["DocumentID"] != DBNull.Value
                                ? Convert.ToInt32(row["DocumentID"])
                                : 0,

                            DocumentName = row["DocumentName"] != DBNull.Value
                                ? Convert.ToString(row["DocumentName"])
                                : null,

                            FileName = row["FileName"] != DBNull.Value
                                ? Convert.ToString(row["FileName"])
                                : null,

                            FileExtn = row["FileExtn"] != DBNull.Value
                                ? Convert.ToString(row["FileExtn"])
                                : null,

                            UniqueID = row["UniqueID"] != DBNull.Value &&
                                       !string.IsNullOrWhiteSpace(Convert.ToString(row["UniqueID"]))
                                ? Guid.Parse(Convert.ToString(row["UniqueID"]))
                                : Guid.Empty,

                            FolderName = row["FolderName"] != DBNull.Value
                                ? Convert.ToString(row["FolderName"])
                                : null
                        }).ToList()
                    : new List<CertificateAttachmentsInformation>();

                    if (!string.IsNullOrEmpty(obj.studentProfile.SSNNumber) && obj.studentProfile.SSNNumber != null)
                    {
                        //IsApproved = Convert.ToBoolean(row["IsApproved"] == DBNull.Value ? null : row["IsApproved"]),
                        obj.studentProfile.SSNNumber = DecryptSSNNumber(obj.studentProfile.SSNNumber);
                    }
                    obj.IsSuccess = true;
                    obj.Message = "Data retrieved succesfully ";
                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }

            return obj;
        }
        public StudentProfileSearchResponse GetStudentProfileSearchData(string searchString, string identifier, string LoggedInCSULBID, int roleID)
        {
            StudentProfileSearchResponse obj = new StudentProfileSearchResponse();
            SqlParameter[] parameters =
                                     {
                                          new SqlParameter("@searchString", SqlDbType.NVarChar,100) { Value = searchString },
                                          new SqlParameter("@Identifier", SqlDbType.NVarChar,50) { Value = identifier },
                                          new SqlParameter("@LoggedInCSULBID", SqlDbType.NVarChar,50) { Value = LoggedInCSULBID },
                                          new SqlParameter("@RoleID", SqlDbType.BigInt) { Value = roleID }

                                     };
            DataTable dtResponse = _helper.GetDataTable("[dbo].[SearchStudentProfile]", parameters);
            if (dtResponse.Rows.Count > 0)
            {
                obj.studentProfileSearch = dtResponse.AsEnumerable().Select(row =>
                                              new StudentProfileSearch
                                              {
                                                  ID = Convert.ToInt32(row["ID"]),
                                                  FirstName = Convert.ToString(row["FirstName"]),
                                                  LastName = Convert.ToString(row["LastName"]),
                                                  EMAIL = Convert.ToString(row["EMAIL"]),
                                                  CSULBID = Convert.ToString(row["CSULBID"]),
                                                  Type = Convert.ToString(row["Type"]),
                                                  UserID = Convert.ToInt32(row["UserID"]),
                                                  TermCode = row["TermCode"] == DBNull.Value ? "" : Convert.ToString(row["TermCode"]),
                                                  ProgramID = row["ProgramID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ProgramID"]),
                                                  ApplicationTypeID = Convert.ToInt32(row["ApplicationTypeID"]),
                                                  ProgramName = Convert.ToString(row["ProgramName"]),
                                                  Term = Convert.ToString(row["Term"]),
                                                  Status = Convert.ToString(row["Status"]),
                                                  ProgramPlannerState = row["ProgramPlannerState"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["ProgramPlannerState"]),
                                                  STMilestoneStateName = row["STMilestoneStateName"] == DBNull.Value ? "" : Convert.ToString(row["STMilestoneStateName"]),
                                                  STMilestoneStateID = row["STMilestoneStateID"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["STMilestoneStateID"]),
                                                  AlternateEmail = row["AlternateEmail"] == DBNull.Value ? "" : Convert.ToString(row["AlternateEmail"]),
                                                  CredentialProgram = row["CredentialProgram"] == DBNull.Value ? "" : Convert.ToString(row["CredentialProgram"]),
                                                  CredentialPathway = row["CredentialPathway"] == DBNull.Value ? "" : Convert.ToString(row["CredentialPathway"]),
                                                  CredentilAreaPathway = row["CredentilAreaPathway"] == DBNull.Value ? "" : Convert.ToString(row["CredentilAreaPathway"]),
                                                  PursuingBILA = row["PursuingBILA"] == DBNull.Value ? "" : Convert.ToString(row["PursuingBILA"]),
                                                  CTCDocumentNumber = row["CTCDocumentNumber"] == DBNull.Value ? "" : Convert.ToString(row["CTCDocumentNumber"]),
                                                  StudentTeachingStatus = row["StudentTeachingStatus"] == DBNull.Value ? "" : Convert.ToString(row["StudentTeachingStatus"]),
                                                  PossibleInternship = row["PossibleInternship"] == DBNull.Value ? "" : Convert.ToString(row["PossibleInternship"]),
                                                  RelativeLocalSchool = row["RelativeLocalSchool"] == DBNull.Value ? "" : Convert.ToString(row["RelativeLocalSchool"]),
                                                  TransportationMethod = row["TransportationMethod"] == DBNull.Value ? "" : Convert.ToString(row["TransportationMethod"]),
                                                  SpecialConsiderations = row["SpecialConsiderations"] == DBNull.Value ? "" : Convert.ToString(row["SpecialConsiderations"]),
                                                  DistrictPreference1 = row["DistrictPreference1"] == DBNull.Value ? "" : Convert.ToString(row["DistrictPreference1"]),
                                                  DistrictPreference2 = row["DistrictPreference2"] == DBNull.Value ? "" : Convert.ToString(row["DistrictPreference2"]),
                                                  DistrictPreference3 = row["DistrictPreference3"] == DBNull.Value ? "" : Convert.ToString(row["DistrictPreference3"]),
                                                  PhysicalAddress = row["PhysicalAddress"] == DBNull.Value ? "" : Convert.ToString(row["PhysicalAddress"]),
                                                  Address = row["Address"] == DBNull.Value ? "" : Convert.ToString(row["Address"]),
                                                  City = row["City"] == DBNull.Value ? "" : Convert.ToString(row["City"]),
                                                  Zip = row["Zip"] == DBNull.Value ? "" : Convert.ToString(row["Zip"]),
                                                  Phone = row["Phone"] == DBNull.Value ? "" : Convert.ToString(row["Phone"])
                                              }).ToList();
                obj.IsSuccess = true;
                obj.Message = "Data retrieved succesfully ";

            }
            else
            {
                obj.IsSuccess = false;
                obj.Message = "No data matching this search criteria";
            }
            return obj;

        }
        public StudentProfileMessageBoardResponse GetStudentProfileMessageBoard(string CsulbId, string MessageBoardIdentifier)
        {
            StudentProfileMessageBoardResponse obj = new StudentProfileMessageBoardResponse();
            SqlParameter[] parameters =
                                     {
                                          new SqlParameter("@CSULBID", SqlDbType.NVarChar,25) { Value = CsulbId },
                                          new SqlParameter("@MessageBoardIdentifier", SqlDbType.NVarChar,20) { Value = MessageBoardIdentifier}
                                     };
            DataTable dtResponse = _helper.GetDataTable("[dbo].[GetStudentProfileMessageBoard]", parameters);
            if (dtResponse.Rows.Count > 0)
            {
                obj.studentProfileMessageBoards = dtResponse.AsEnumerable().Select(row =>
                                              new StudentProfileMessageBoard
                                              {
                                                  MessageBoard = Convert.ToString(row["MessageBoard"]),
                                                  CSULBID = Convert.ToString(row["CSULBID"]),

                                              }).FirstOrDefault();
                obj.IsSuccess = true;
                obj.Message = "Data retrieved succesfully ";

            }
            else
            {
                obj.IsSuccess = false;
                obj.Message = "No data matching this search criteria";
            }
            return obj;

        }
        public BaseResponse UpdateStudentProfileMessageBoard(UpdateStudentProfileMessageBoardRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@CSULBID", SqlDbType.NVarChar,25) { Value = input.CSULBID },
                                          new SqlParameter("@MessageBoardIdentifier", SqlDbType.NVarChar,20) { Value = input.MessageBoardIdentifier },
                                          new SqlParameter("@MessageBoard", SqlDbType.VarChar,-1) { Value = input.MessageBoard }
                                        };

            DataTable recomDetails = _helper.GetDataTable("[dbo].[UpdateStudentProfileMessageBoard]", parameters);
            response.Message = "Updated the student profile message board successfully";
            response.IsSuccess = true;
            return response;
        }
        public BaseResponse SaveStudentProfileData(SaveStudentProfileDataRequest input)
        {
            BaseResponse response = new BaseResponse();
            if (!string.IsNullOrEmpty(input.SSNNumber) && input.SSNNumber != null)
            {
                input.SSNNumber = EncryptSSNNumber(input.SSNNumber);
            }

            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@CSULBID", SqlDbType.NVarChar,25) { Value = input.CSULBID  },
                                          new SqlParameter("@DateOfBirth", SqlDbType.DateTime) { Value = input.DateOfBirth  },
                                          new SqlParameter("@SSNNumber", SqlDbType.VarChar,-1) { Value = input.SSNNumber },
                                          new SqlParameter("@AcademicIntegrityStatement", SqlDbType.VarChar,-1) { Value = input.AcademicIntegrityStatement },
                                          new SqlParameter("@SubmittedDate", SqlDbType.DateTime) { Value = input.SubmittedDate }
                                        };

            int id = _helper.InsertTable("[dbo].[SaveStudentProfile]", parameters);
            response.Message = "Student profile data saved successfully";
            response.IsSuccess = true;
            return response;
        }
        public List<ApplicationList> GetApplications(int userId, string identifier, int roleID)
        {
            // gets the list of applications
            List<ApplicationList> obj = new List<ApplicationList>();

            SqlParameter[] parameters =
                                  {
                                    new SqlParameter("@UserID", SqlDbType.NVarChar, 255) { Value = userId},
                                    new SqlParameter("@RoleID", SqlDbType.BigInt) { Value = roleID}
                                  };

            DataTable dtApplications = _helper.GetDataTable("[dbo].[GetApplications]", parameters);
            if (dtApplications.Rows.Count > 0)
            {
                if (identifier == "Drop Down")
                {
                    //get only ICP/GPA/Field Work applications
                    obj = dtApplications.AsEnumerable().Where(row => row.Field<long>("ID") == 1 || row.Field<long>("ID") == 2 || row.Field<long>("ID") == 4)
                                                       .Select(row =>
                                                             new ApplicationList
                                                             {
                                                                 ApplicationId = Convert.ToInt32(row["ID"]),
                                                                 ApplicationName = Convert.ToString(row["Name"])
                                                             }).ToList();
                }
                else
                {
                    //get only ICP/GPA/Doctoral applications
                    obj = dtApplications.AsEnumerable().Where(row => row.Field<long>("ID") == 1 || row.Field<long>("ID") == 2 || row.Field<long>("ID") == 3)
                                                       .Select(row =>
                                                             new ApplicationList
                                                             {
                                                                 ApplicationId = Convert.ToInt32(row["ID"]),
                                                                 ApplicationName = Convert.ToString(row["Name"])
                                                             }).ToList();
                }
            }

            return obj;
        }
        public SemesterTermListResponse GetSemesterList(int applicationId)
        {
            SemesterTermListResponse obj = new SemesterTermListResponse();


            SqlParameter[] parameters = { };

            DataTable dtSemesters = _helper.GetDataTable("[dbo].[GetSemesterList]", parameters);
            try
            {
                if (dtSemesters.Rows.Count > 0)
                {


                    obj.SemesterTerms = dtSemesters.AsEnumerable().Where(row => row.Field<long>("ApplicationTypeID") == applicationId)
                                                                  .Select(row =>
                                                                              new SemesterTerm
                                                                              {
                                                                                  TermCode = Convert.ToString(row["TermCode"]),
                                                                                  TermName = Convert.ToString(row["Name"])
                                                                              }).ToList();


                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
                else
                {
                    obj.IsSuccess = false;
                    obj.Message = "No Data Present";
                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;
        }
        public ApplicationProgramListResponse GetApplicationProgramList(int userID, int applicationTypeID, string termCode,int roleID)
        {
            ApplicationProgramListResponse obj = new ApplicationProgramListResponse();


            SqlParameter[] parameters =
                                        {
                                          new SqlParameter("@UserId", SqlDbType.Int, 50) { Value = userID },
                                          new SqlParameter("@ApplicationTypeID", SqlDbType.Int, 50) { Value = applicationTypeID },
                                          new SqlParameter("@TermCode", SqlDbType.VarChar, 10) { Value = termCode },
                                          new SqlParameter("@RoleID", SqlDbType.BigInt) { Value = roleID }
                                        };

            DataSet dtApplicationPrograms = _helper.GetDataSet("[dbo].[GetApplicationPrograms]", parameters);
            try
            {
                if (dtApplicationPrograms.Tables.Count > 0)
                {


                    obj.ApplicationProgramList = dtApplicationPrograms.Tables[0].AsEnumerable().Select(row =>
                                              new ApplicationProgramList
                                              {
                                                  programID = Convert.ToInt32(row["ID"]),
                                                  programName = Convert.ToString(row["Name"]),
                                                  semester = Convert.ToString(row["Semester"]),
                                                  TermCode = Convert.ToString(row["TermCode"])
                                              }).ToList();
                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;
        }
        public StudentAppliedFormsByProgramsResponse GetStudentAppliedFormsByPrograms(int programID, string termCode, string CSULBID, string identifier)
        {
            StudentAppliedFormsByProgramsResponse obj = new StudentAppliedFormsByProgramsResponse();


            SqlParameter[] parameters =
                                        {
                                          new SqlParameter("@ProgramID", SqlDbType.Int, 50) { Value = programID },
                                          new SqlParameter("@TermCode", SqlDbType.NVarChar, 10) { Value = termCode },
                                          new SqlParameter("@CSULBID", SqlDbType.NVarChar, 25) { Value = CSULBID },
                                          new SqlParameter("@Identifier", SqlDbType.NVarChar, 25) { Value = identifier }
                                        };

            DataTable dsStudentAppliedFormsByProgram = _helper.GetDataTable("[dbo].[StudentProfileSearch]", parameters);
            try
            {

                if (dsStudentAppliedFormsByProgram.Rows.Count > 0)
                {
                    obj.StudentAppliedFormsByPrograms = dsStudentAppliedFormsByProgram.AsEnumerable().Select(row =>
                                          new StudentAppliedFormsByPrograms
                                          {
                                              FormID = Convert.ToInt32(row["ID"]),
                                              StudentFirstName = Convert.ToString(row["FirstName"]),
                                              StudentLastName = Convert.ToString(row["LastName"]),
                                              Email = Convert.ToString(row["EMAIL"]),
                                              UserID = Convert.ToInt32(row["UserID"]),
                                              ProgramID = Convert.ToInt32(row["ProgramID"]),
                                              ProgramName = Convert.ToString(row["ProgramName"]),
                                              Semester = Convert.ToString(row["Term"]),
                                              TermCode = Convert.ToString(row["TermCode"]),
                                              CSULBID = Convert.ToString(row["CSULBID"]),
                                              ApplicationTypeName = Convert.ToString(row["Type"]),
                                              ApplicantTypeID = Convert.ToInt32(row["ApplicationTypeID"]),
                                              Status = Convert.ToString(row["Status"]),
                                              DOB = Convert.ToDateTime(row["DOB"] == DBNull.Value ? null : row["DOB"]),
                                              SSN = Convert.ToString(row["SSN"] == DBNull.Value ? null : row["SSN"])
                                          }).ToList();
                    foreach (var studentForm in obj.StudentAppliedFormsByPrograms)
                    {
                        if (!string.IsNullOrEmpty(studentForm.SSN) && studentForm.SSN != null)
                        {
                            studentForm.SSN = DecryptSSNNumber(studentForm.SSN);
                        }
                    }
                    int SSNtimeoutInSeconds = Convert.ToInt32(_configuration["ApplicationKeys:SSNTimeout"]);
                    int SSNtimeoutInMilliseconds = SSNtimeoutInSeconds * 1000;
                    obj.SSNSessionTimeOut = SSNtimeoutInMilliseconds;
                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";
                }
                else
                {
                    obj.IsSuccess = false;
                    obj.Message = "No Data Present";
                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;
        }
        public BaseResponse SaveStudentAggrement(SaveStudentAggrementRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@csulbId", SqlDbType.VarChar,9) { Value = input.CSULBID  },
                                          new SqlParameter("@IsAgreed", SqlDbType.Bit) { Value = input.IsAgreed },
                                          new SqlParameter("@AgreedDate", SqlDbType.DateTime) { Value = input.AgreedDate }
                                        };

            int id = _helper.InsertTable("[dbo].[SaveStudentAggrement]", parameters);
            response.Message = "Student Aggrement saved successfully";
            response.IsSuccess = true;
            return response;
        }
        public UpsertProfileAttachmentResponse UpsertProfileAttachment(UpsertProfileDocumentRequest input)
        {
            UpsertProfileAttachmentResponse response = new UpsertProfileAttachmentResponse();
            if (input.FileContent != null && input.FileContent.Length > 0)
            {
                string fileName = string.Empty;
                string fileExtension = string.Empty;
                string fileExtensionWord = string.Empty;
                string userFolderName = string.Empty;
                string savedFileName = string.Empty;
                string subSectionName = string.Empty;
                bool isNotPDFExtension = false;
                var fileRepoPath = _configuration["ApplicationKeys:FileRepository"];

                var workingFolderPath = Path.Combine(fileRepoPath, "WorkingFolder");
                if (input.FileName != string.Empty)
                {
                    AttachmentFileDetails fileDetails = GetAttachedFileSplitValues(input.FileName);
                    fileExtension = fileDetails.FileExtension;
                    fileName = input.FileName;
                    if (fileExtension.ToUpper() == "PNG" || fileExtension.ToUpper() == "JPG" || fileExtension.ToUpper() == "JPEG")
                    {
                        // isNotPDFExtension = true;
                        // logic to convert png to pdf 
                        byte[] imageContent = null;
                        imageContent = GetImageFilecontent(input.FileContent);
                        input.FileContent = null;
                        input.FileContent = imageContent;
                        fileExtension = "pdf";
                    }
                    //if (fileExtension.ToUpper() == "DOC" || fileExtension.ToUpper() == "DOCX")
                    //{
                    //    isNotPDFExtension = true;
                    //    bool isFileSaved = SaveWordFileInTempFolder(input.FileContent, fileName, fileExtension, workingFolderPath);
                    //    fileExtensionWord = fileExtension;
                    //    fileExtension = "pdf";
                    //}


                }

                SqlParameter[] parameters =
                                         {
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID },
                                          new SqlParameter("@FileName", SqlDbType.NVarChar, 200) { Value = fileName },
                                          new SqlParameter("@FileExtn", SqlDbType.NVarChar, 20) { Value = fileExtension },
                                          new SqlParameter("@CSULBID", SqlDbType.NVarChar, 20) { Value = input.CSULBID},
                                          new SqlParameter("@CreatedBy", SqlDbType.BigInt) { Value = input.CreatedBy }
                                          //new SqlParameter("@ProfileAttachmentComments", SqlDbType.NVarChar, -1) { Value = input.ProfileAttachmentComments}
                                        };
                DataTable dtFormAttachment = _helper.GetDataTable("[dbo].[UpsertProfileAttachment]", parameters);
                if (dtFormAttachment.Rows.Count > 0 && input.FileName != string.Empty)
                {
                    string[] folderSplit = dtFormAttachment.Rows[0]["FolderName"].ToString().Split('~');
                    userFolderName = folderSplit[0].ToString();
                    string dirUserFolderPath = Path.Combine(fileRepoPath, userFolderName);
                    if (Directory.Exists(dirUserFolderPath))
                    {

                        string dirForm = Path.Combine(dirUserFolderPath, "Form");
                        if (Directory.Exists(dirForm))
                        {
                            if (isNotPDFExtension)
                            {
                                byte[] inputStr = word2PDF(Path.Combine(workingFolderPath, fileName + "." + fileExtensionWord), Path.Combine(dirForm, fileName + "." + fileExtension));
                            }
                            else
                            {
                                File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + fileExtension), input.FileContent);
                            }
                        }
                        else
                        {
                            Directory.CreateDirectory(dirForm);
                            if (isNotPDFExtension)
                            {
                                byte[] inputStr = word2PDF(Path.Combine(workingFolderPath, fileName + "." + fileExtensionWord), Path.Combine(dirForm, fileName + "." + fileExtension));
                            }
                            else
                            {
                                File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + fileExtension), input.FileContent);
                            }
                        }
                    }
                    else
                    {
                        string dirForm = Path.Combine(dirUserFolderPath, "Form");
                        DirectoryInfo dirUserFolder = System.IO.Directory.CreateDirectory(dirUserFolderPath);
                        DirectoryInfo dirFieldWorkFolder = System.IO.Directory.CreateDirectory(dirForm);
                        DirectorySecurity dSecurity = dirFieldWorkFolder.GetAccessControl();
                        dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
                        dirFieldWorkFolder.SetAccessControl(dSecurity);
                        if (isNotPDFExtension)
                        {
                            byte[] inputStr = word2PDF(Path.Combine(workingFolderPath, fileName + "." + fileExtensionWord), Path.Combine(dirForm, fileName + "." + fileExtension));
                        }
                        else
                        {
                            File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + fileExtension), input.FileContent);
                        }
                    }
                    response.FileName = Convert.ToString(dtFormAttachment.Rows[0]["FileName"]);
                    response.FileExtn = Convert.ToString(dtFormAttachment.Rows[0]["FileExtn"]);
                    response.UniqueID = (Guid)(dtFormAttachment.Rows[0]["UniqueID"]);
                    response.ProfileDocumentID = Convert.ToInt32(dtFormAttachment.Rows[0]["ProfileDocumentID"]);
                    response.UserID = Convert.ToInt32(dtFormAttachment.Rows[0]["UserID"]);
                    response.IsSuccess = true;
                    response.Message = "Attachment Uploaded Successfully";
                }
                return response;
            }
            else
            {
                response.IsSuccess = true;
                response.Message = "No Attachment to upload";
                return response;
            }
        }
        public DownloadProfileAttachmentResponse DownloadProfileAttachment(Guid UniqueID)
        {
            DownloadProfileAttachmentResponse obj = new DownloadProfileAttachmentResponse();

            SqlParameter[] parameters =
                                     {
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = UniqueID }
                                     };
            DataTable dtAttachments = _helper.GetDataTable("[dbo].[GetProfileAttachment]", parameters);
            obj = dtAttachments.AsEnumerable().Select(row =>
                                          new DownloadProfileAttachmentResponse
                                          {
                                              ProfileDocumentID = Convert.ToInt32(row["ProfileDocumentID"]),
                                              UserID = Convert.ToInt32(row["UserID"]),
                                              UniqueID = Guid.Parse(row["UniqueID"].ToString()),
                                              FileName = Convert.ToString(row["FileName"]) + "." + Convert.ToString(row["FileExtn"]),
                                              FolderName = Convert.ToString(row["FolderName"]),
                                              CreatedBy = Convert.ToInt32(row["CreatedBy"]),
                                              CreatedDate = Convert.ToDateTime(row["CreatedDate"] == DBNull.Value ? null : row["CreatedDate"]),
                                              FileContent = row["FileName"] == DBNull.Value || Convert.ToString(row["FileName"]) == string.Empty ? null : GetProfileAttachmentFileContent(_utils.GetAttachmentsFolderName(row["FolderName"].ToString()), _utils.GetAttachmentsSavedFileName(row["FolderName"].ToString()) + "." + Convert.ToString(row["FileExtn"]))
                                          }).FirstOrDefault();
            obj.IsSuccess = true;
            obj.Message = "Attachment retrieved Successfully";

            return obj;
        }
        public ProfileAttachmentDetailsResponse GetProfileAttachmentDetails(string CSULBID)
        {
            ProfileAttachmentDetailsResponse obj = new ProfileAttachmentDetailsResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar,20) { Value = CSULBID }
                                     };
            DataTable dtProfileAttachmentDetails = _helper.GetDataTable("[dbo].[GetProfileAttachmentDetails]", parameters);
            try
            {
                if (dtProfileAttachmentDetails.Rows.Count > 0)
                {
                    obj.ProfileAttachmentDetails = dtProfileAttachmentDetails.AsEnumerable().Select(row =>
                                              new ProfileAttachmentDetails
                                              {
                                                  ProfileDocumentID = Convert.ToInt32(row["ProfileDocumentID"]),
                                                  UserID = Convert.ToInt32(row["UserID"]),
                                                  FileName = Convert.ToString(row["FileName"] == DBNull.Value ? null : row["FileName"]),
                                                  FileExtn = Convert.ToString(row["FileExtn"] == DBNull.Value ? null : row["FileExtn"]),
                                                  FolderName = Convert.ToString(row["FolderName"] == DBNull.Value ? null : row["FolderName"]),
                                                  CreatedBy = Convert.ToInt32(row["CreatedBy"] == DBNull.Value ? null : row["CreatedBy"]),
                                                  CreatedDate = Convert.ToDateTime(row["CreatedDate"] == DBNull.Value ? null : row["CreatedDate"]),
                                                  CanView = Convert.ToString(row["CanView"]),
                                                  UniqueID = Guid.Parse(row["UniqueID"].ToString()),
                                                  CreatedByUsername = Convert.ToString(row["CreatedByUsername"])
                                              }).ToList();


                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
                obj.IsSuccess = true;
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;
        }
        public BaseResponse DeleteProfileAttachment(DeleteProfileAttachmentRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                    {
                                           new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID }
                                     };
            try
            {
                DataTable dtAttachment = _helper.GetDataTable("[dbo].[DeleteProfileAttachment]", parameters);
                if (dtAttachment.Rows.Count > 0)
                {
                    if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "SUCCESS")
                    {
                        response.Message = "Attachment Deleted Successfully";
                        response.IsSuccess = true;
                    }
                    else if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "FAILURE")
                    {
                        response.Message = "Failed to Delete Attachment";
                        response.IsSuccess = true;
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Data Retrieval Failed , Please contact site admin ";
                response.StackTrace = ex.Message;
            }
            return response;
        }
        private AttachmentFileDetails GetAttachedFileSplitValues(string filename)
        {
            AttachmentFileDetails fileObject = new AttachmentFileDetails();
            string uploadedFileName = filename;
            string[] splitter = uploadedFileName.Split('.');
            StringBuilder fileNameAppender = new StringBuilder();
            string fileExtension = uploadedFileName.Split('.').Last();
            int length = splitter.Length;
            for (int i = 0; i < splitter.Length; i++)
            {
                if (i == length - 2 && length > 2)
                    fileNameAppender.Append(splitter[i]);
                else if (length == 2)
                {
                    fileNameAppender.Append(splitter[i]);
                    break;
                }
                else
                {
                    if (i != length - 1)
                        fileNameAppender.Append(splitter[i] + ".");
                }
            }
            fileObject.FileName = fileNameAppender.ToString();
            fileObject.FileExtension = fileExtension;
            return fileObject;
        }
        private byte[] GetImageFilecontent(byte[] fileContent)
        {
            byte[] inputStream = null;
            string documentName = string.Empty;
            using (MemoryStream stream = new System.IO.MemoryStream())
            {
                //Initialize the PDF document object.
                using (iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4, 10f, 10f, 10f, 10f))
                {
                    PdfWriter.GetInstance(pdfDoc, stream).SetFullCompression();
                    pdfDoc.Open();

                    //Add the Image file to the PDF document object.
                    iTextSharp.text.Image pic = iTextSharp.text.Image.GetInstance(fileContent);

                    //Scaling the image
                    if (pic.Height > pic.Width)
                    {
                        float percentage = 0.0f;
                        percentage = 700 / pic.Height;
                        pic.ScalePercent(percentage * 100);
                    }
                    else
                    {
                        float percentage = 0.0f;
                        percentage = 540 / pic.Width;
                        pic.ScalePercent(percentage * 100);
                    }
                    pdfDoc.Add(pic);
                    pdfDoc.Close();
                    inputStream = stream.ToArray();
                }
            }
            return inputStream;
        }
        private byte[] word2PDF(object Source, object Target)
        {
            Microsoft.Office.Interop.Word.ApplicationClass MSdoc;
            Byte[] InputStream = null;
            //Use for the parameter whose type are not known or say Missing
            object Unknown = Type.Missing;
            //Creating the instance of Word Application
            MSdoc = new Microsoft.Office.Interop.Word.ApplicationClass();

            try
            {
                MSdoc.Visible = false;
                MSdoc.Documents.Open(ref Source, ref Unknown,
                     ref Unknown, ref Unknown, ref Unknown,
                     ref Unknown, ref Unknown, ref Unknown,
                     ref Unknown, ref Unknown, ref Unknown,
                     ref Unknown, ref Unknown, ref Unknown, ref Unknown, ref Unknown);
                MSdoc.Application.Visible = false;
                MSdoc.WindowState = Microsoft.Office.Interop.Word.WdWindowState.wdWindowStateMinimize;

                object format = Microsoft.Office.Interop.Word.WdSaveFormat.wdFormatPDF;

                MSdoc.ActiveDocument.SaveAs(ref Target, ref format,
                        ref Unknown, ref Unknown, ref Unknown,
                        ref Unknown, ref Unknown, ref Unknown,
                        ref Unknown, ref Unknown, ref Unknown,
                        ref Unknown, ref Unknown, ref Unknown,
                       ref Unknown, ref Unknown);
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.Message);
            }
            finally
            {
                if (MSdoc != null)
                {
                    MSdoc.Documents.Close(ref Unknown, ref Unknown, ref Unknown);
                    //WordDoc.Application.Quit(ref Unknown, ref Unknown, ref Unknown);
                }
                // for closing the application
                MSdoc.Quit(ref Unknown, ref Unknown, ref Unknown);
                // read the file stream 
                System.IO.FileStream fsPDF = new System.IO.FileStream(Target.ToString(), System.IO.FileMode.Open, System.IO.FileAccess.Read);
                System.IO.BinaryReader binaryReaderPDF = new System.IO.BinaryReader(fsPDF);
                long byteLengthPDF = new System.IO.FileInfo(Target.ToString()).Length;
                InputStream = binaryReaderPDF.ReadBytes((Int32)byteLengthPDF);
                fsPDF.Close();
                fsPDF.Dispose();
                binaryReaderPDF.Close();
                // delete the source word file 
                File.Delete(Source.ToString());

            }
            return InputStream;
        }
        private bool SaveWordFileInTempFolder(byte[] fileContent, string fileName, string fileExtension, string workingFolderPath)
        {
            bool isFileSaved = false;
            if (Directory.Exists(workingFolderPath))
            {
                File.WriteAllBytes(Path.Combine(workingFolderPath, fileName + "." + fileExtension), fileContent);
                isFileSaved = true;
            }
            else
            {
                System.IO.Directory.CreateDirectory(workingFolderPath);
                File.WriteAllBytes(Path.Combine(workingFolderPath, fileName + "." + fileExtension), fileContent);
                isFileSaved = true;
            }
            return isFileSaved;
        }
        private string EncryptSSNNumber(string clearText)
        {
            string encryptionKey = _configuration["ApplicationKeys:EncryptionKey"];
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }

            return clearText;
        }
        private string DecryptSSNNumber(string cipherText)
        {
            string encryptionKey = _configuration["ApplicationKeys:EncryptionKey"];
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }

            return cipherText;
        }
        public byte[] GetProfileAttachmentFileContent(string userFolderPath, string fileName)
        {
            var fileRepoPath = _configuration["ApplicationKeys:FileRepository"];
            string userPath = Path.Combine(fileRepoPath, Path.Combine(userFolderPath, "Form"));
            string filepath = Path.Combine(userPath, fileName);
            byte[] fileContent = null;
            System.IO.FileStream fs = new System.IO.FileStream(filepath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
            System.IO.BinaryReader binaryReader = new System.IO.BinaryReader(fs);
            long byteLength = new System.IO.FileInfo(filepath).Length;
            fileContent = binaryReader.ReadBytes((Int32)byteLength);
            fs.Close();
            fs.Dispose();
            binaryReader.Close();
            return fileContent;
        }
        public BaseResponse SaveStudentProfilePersonalInfoData(SaveStudentProfilePersonalInfoDataRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar,9) { Value = input.CSULBID  },
                                          new SqlParameter("@BachelorDegreeMajorSP", SqlDbType.NVarChar,255) { Value = input.BachelorDegreeMajorSP  },
                                          new SqlParameter("@CredentialProgram", SqlDbType.NVarChar,255) { Value = input.CredentialProgram },
                                          new SqlParameter("@CredentialPathway", SqlDbType.NVarChar,255) { Value = input.CredentialPathway },
                                          new SqlParameter("@Certificate", SqlDbType.NVarChar,255) { Value = input.Certificate },
                                        };

            int id = _helper.InsertTable("[dbo].[SaveStudentProfilePersonalInfo]", parameters);
            response.Message = "Student profile data saved successfully";
            response.IsSuccess = true;
            return response;
        }
        public ProgramPlannerCourseListResponse GetProgramPlannerCourseList(string CSULBID, int ProgramID, string TermCode)
        {
            ProgramPlannerCourseListResponse obj = new ProgramPlannerCourseListResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@StudentID", SqlDbType.VarChar,20) { Value = CSULBID },
                                          new SqlParameter("@ProgramID", SqlDbType.Int) { Value = ProgramID },
                                          new SqlParameter("@TermCode", SqlDbType.VarChar,20) { Value = TermCode }
                                     };
            DataSet dtProgramPlannerCourseList = _helper.GetDataSet("[dbo].[GetProgramPlannerCourses]", parameters);
            try
            {
                if (dtProgramPlannerCourseList.Tables.Count > 0)
                {
                    obj.ProgramPlannerCourseList =
                    dtProgramPlannerCourseList.Tables.Count > 0
                    ? dtProgramPlannerCourseList.Tables[0]
                        .AsEnumerable()
                        .Select(row => new ProgramPlannerCourseList
                        {
                            MasterID = row["MasterID"] == DBNull.Value ? 0 : Convert.ToInt32(row["MasterID"]),
                            DetailID = row["DetailID"] == DBNull.Value ? 0 : Convert.ToInt32(row["DetailID"]),
                            CourseName = row["CourseName"] == DBNull.Value ? null : Convert.ToString(row["CourseName"]),
                            TermCode = row["TermCode"] == DBNull.Value ? null : Convert.ToString(row["TermCode"]),
                            Term = row["Term"] == DBNull.Value ? null : Convert.ToString(row["Term"]),
                            Year = row["Year"] == DBNull.Value ? null : Convert.ToString(row["Year"]),
                            Notes = row["Notes"] == DBNull.Value ? null : Convert.ToString(row["Notes"]),
                            CSULBID = row["StudentID"] == DBNull.Value ? null : Convert.ToString(row["StudentID"])
                        })
                        .ToList()
                    : new List<ProgramPlannerCourseList>();


                    obj.StateHandler =
                        dtProgramPlannerCourseList.Tables.Count > 1 &&
                        dtProgramPlannerCourseList.Tables[1].Rows.Count > 0 &&
                        dtProgramPlannerCourseList.Tables[1].Columns.Contains("StateID")
                        ? dtProgramPlannerCourseList.Tables[1]
                            .AsEnumerable()
                            .Select(row => new ProgramPlannerStateHandler
                            {
                                StateID = row["StateID"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(row["StateID"])
                            })
                            .FirstOrDefault()
                        : new ProgramPlannerStateHandler
                        {
                            StateID = 0
                        };

                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
                obj.IsSuccess = true;
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;
        }
        public ProgramCheckListCourseResponse GetProgramChecklistCoursesTerm(string CSULBID, int ProgramID, string TermCode, int FormID)
        {
            ProgramCheckListCourseResponse obj = new ProgramCheckListCourseResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@StudentID", SqlDbType.VarChar,20) { Value = CSULBID },
                                          new SqlParameter("@ProgramID", SqlDbType.Int) { Value = ProgramID },
                                          new SqlParameter("@TermCode", SqlDbType.VarChar,10) { Value = TermCode },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = FormID }

                                     };
            DataSet dtProgramPlannerCourseList = _helper.GetDataSet("[dbo].[GetProgramChecklistCourses&Term]", parameters);
            try
            {
                if (dtProgramPlannerCourseList != null & dtProgramPlannerCourseList.Tables.Count > 0)
                {
                    obj.ProgramCheckListCourse =
                    dtProgramPlannerCourseList.Tables.Count > 0
                    ? dtProgramPlannerCourseList.Tables[0]
                        .AsEnumerable()
                        .Select(row => new ProgramCheckListCourse
                        {
                            CourseName = row["CourseName"] == DBNull.Value ? null : Convert.ToString(row["CourseName"]),
                            TermCode = row["TermCode"] == DBNull.Value ? null : Convert.ToString(row["TermCode"]),
                            Grade = row["Grade"] == DBNull.Value ? null : Convert.ToString(row["Grade"]),
                            SPCMID = row["SPCMID"] == DBNull.Value ? 0 : Convert.ToInt32(row["SPCMID"]),
                            CourseNotes = row["CourseNotes"] == DBNull.Value ? null : Convert.ToString(row["CourseNotes"]),
                            fieldWorkEvaluation = Convert.ToString(row["EvaluationDetails"])

                        })
                        .ToList()
                    : new List<ProgramCheckListCourse>();
                    obj.programEvaluationDetails = dtProgramPlannerCourseList.Tables[1].AsEnumerable().Select(row =>
                    new ProgramEvaluationDetails
                    {
                        LetterOfRecommendationJSON = Convert.ToString(row["LetterOfRecommendationJSON"]),
                        FileLink = Convert.ToString(row["FileLink"]),
                        ApplicationType = Convert.ToString(row["ApplicationType"])
                    }).ToList();

                    obj.BILARequirementDetails = dtProgramPlannerCourseList.Tables[2]
                    .AsEnumerable()
                    .Select(row => new BILARequirementDetails
                    {
                        CSETSubset = Convert.ToString(row["CSETSubset"]),
                        CultureRequirement = Convert.ToString(row["CultureRequirement"]),
                        MethodologyRequirement = Convert.ToString(row["MethodologyRequirement"]),
                        DatePassed = row["DatePassed"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(row["DatePassed"])
                    })
                    .FirstOrDefault();

                    obj.CPR = dtProgramPlannerCourseList.Tables[2]
                    .AsEnumerable()
                    .Select(row => new CPRRequirementDetails
                    {
                        Notes = Convert.ToString(row["Notes"]),
                        MetBy = Convert.ToString(row["MetBy"]),
                        ExpiryDate = row["ExpiryDate"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(row["ExpiryDate"])
                    })
                    .FirstOrDefault();

                    obj.candidateStatusDetails = dtProgramPlannerCourseList.Tables[2]
                    .AsEnumerable()
                    .Select(row => new CandidateStatusDetails
                    {
                        ProgramStatus = Convert.ToString(row["ProgramStatus"]),
                        StudentTeachingStatus = Convert.ToString(row["StudentTeachingStatus"]),
                        CertificationStatus = Convert.ToString(row["CertificationStatus"]),
                        ConstitutionRequirementOption = Convert.ToString(row["ConstitutionRequirementOption"]),
                        ConstitutionRequirementCourseExam = Convert.ToString(row["ConstitutionRequirementCourseExam"]),
                        TPAFinalPassDate = row["TPAFinalPassDate"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(row["TPAFinalPassDate"])
                    })
                    .FirstOrDefault();

                    obj.TPADetails = dtProgramPlannerCourseList.Tables[3]
                    .AsEnumerable()
                    .Select(row => new TPADetails
                    {
                        CycleID = Convert.ToString(row["CycleID"]),
                        TPARecordID = Convert.ToString(row["TPARecordID"]),
                        TPAType = Convert.ToString(row["TPAType"]),
                        Score = Convert.ToString(row["Score"]),
                        TaskName = Convert.ToString(row["TaskName"]),
                        ReleaseDate = row["ReleaseDate"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(row["ReleaseDate"])
                    })
                    .ToList();

                    obj.studentProfileCourseMaster = dtProgramPlannerCourseList.Tables[4]
                    .AsEnumerable()
                    .Select(row => new ProgramCheckListCourse
                    {
                        CourseName = row["CourseName"] == DBNull.Value ? null : Convert.ToString(row["CourseName"]),
                        TermCode = row["TermCode"] == DBNull.Value ? null : Convert.ToString(row["TermCode"]),
                        Grade = row["Grade"] == DBNull.Value ? null : Convert.ToString(row["Grade"]),
                        SPCMID = row["SPCMID"] == DBNull.Value ? 0 : Convert.ToInt32(row["SPCMID"]),
                        CourseNotes = row["CourseNotes"] == DBNull.Value ? null : Convert.ToString(row["CourseNotes"]),
                        fieldWorkEvaluation = Convert.ToString(row["EvaluationDetails"])
                    })
                    .ToList();

                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
                obj.IsSuccess = true;
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;

        }
        public BaseResponse UpsertProgramChecklistData(string JSONString)
        {
            BaseResponse obj = new BaseResponse();
            try
            {
                SqlParameter[] parameters =
                                   {
                                          new SqlParameter("@Json", SqlDbType.NVarChar, -1) { Value = JSONString }
                                   };
                DataSet dt = _helper.GetDataSet("[dbo].[SaveStudentProfileCourseNotes]", parameters);

                if (dt != null && dt.Tables.Count > 0)
                {
                    obj.IsSuccess = true;
                    obj.Message = "Data updated Successfully";
                }
                else
                {
                    obj.IsSuccess = false;
                    obj.Message = "No data returned from stored procedure";
                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data update Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
                _logger.LogInformation("Error Message : " + ex.Message + " Stack Trace : " + ex.StackTrace);
            }

            return obj;
        }
        public BaseResponse UpsertCourseDetails(string JSONString)
        {
            BaseResponse obj = new BaseResponse();
            try
            {
                SqlParameter[] parameters =
                                   {
                                          new SqlParameter("@Json", SqlDbType.NVarChar, -1) { Value = JSONString }
                                   };
                DataTable SPCDID = _helper.GetDataTable("[dbo].[SaveStudentProfileCourseDetails]", parameters);

                if (SPCDID.Rows.Count > 0)
                {
                    obj.IsSuccess = true;
                    obj.Message = "Data updated Successfully";
                }
                else
                {
                    obj.IsSuccess = false;
                    obj.Message = "Failed to save data";
                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data update Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
                _logger.LogInformation("Error Message : " + ex.Message + " Stack Trace : " + ex.StackTrace);
            }

            return obj;
        }
        public BaseResponse UpsertTeachingEvaluation(TeachingEvaluationRequest input)
        {
            BaseResponse response = new BaseResponse();
            
                SqlParameter[] parameters =
                                   {
                                          new SqlParameter("@ID", SqlDbType.BigInt) { Value = input.evaluationID  },
                                          new SqlParameter("@FieldWorkId", SqlDbType.BigInt) { Value = input.FieldWorkID },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = input.FormID },
                                          new SqlParameter("@UserID", SqlDbType.BigInt) { Value = input.UserID },
                                          new SqlParameter("@CooperatingTeacherName", SqlDbType.NVarChar,  200) { Value = input.CooperatingTeacherName },
                                          new SqlParameter("@CooperatingTeacherEmail", SqlDbType.NVarChar,  200) { Value = input.CooperatingTeacherEmail },
                                          new SqlParameter("@EvaluationType", SqlDbType.NVarChar,  200) { Value = input.EvaluationType },
                                          new SqlParameter("@ProgramID", SqlDbType.BigInt) { Value = input.ProgramID }
                                   };
                DataSet evaluationDetails = _helper.GetDataSet("[dbo].[SaveStudentTeachingEvaluation]", parameters);

                string logoText = "cid:myImageID";
                string evaluatorName = string.Empty;
                string evaluatorEmail = string.Empty;
                string evaluationURL = string.Empty;
                string evaluationIdentifier = string.Empty;
                string applicantName = string.Empty;
                string body = string.Empty;
                string link = string.Empty;
                string programName = string.Empty;
                bool isFinaltermMailSent = false;
                bool isMidtermMailSent = false;
                bool isMailSent = false;
                int programID = 0;
                string subject = string.Empty;
                try
                {
                    if (evaluationDetails!= null && evaluationDetails.Tables[1].Rows.Count > 0)
                    {
                        if (Convert.ToString(evaluationDetails.Tables[1].Rows[0]["Status"]) == "FAILURE")
                        {
                            response.Message = Convert.ToString(evaluationDetails.Tables[1].Rows[0]["Message"]);
                            response.IsSuccess = false;
                        }
                        else
                        {
                            if (evaluationDetails.Tables[0].Rows.Count > 0)
                            {

                            DataRow row = evaluationDetails.Tables[0].Rows[0];

                            evaluatorName = row["CooperatingTeacherName"] != DBNull.Value
                                ? Convert.ToString(row["CooperatingTeacherName"])
                                : string.Empty;

                            evaluatorEmail = row["CooperatingTeacherEmail"] != DBNull.Value
                                ? Convert.ToString(row["CooperatingTeacherEmail"])
                                : string.Empty;

                            evaluationURL = row["CooperatingTeacherURL"] != DBNull.Value
                                ? Convert.ToString(row["CooperatingTeacherURL"])
                                : string.Empty;

                            evaluationIdentifier = row["CooperatingTeacherIdentifier"] != DBNull.Value
                                ? Convert.ToString(row["CooperatingTeacherIdentifier"])
                                : string.Empty;

                            programID = row["ProgramID"] != DBNull.Value
                                ? Convert.ToInt32(row["ProgramID"])
                                : 0;

                            if (input.EvaluationType == "MidTerm")
                            {
                                link = _configuration["ApplicationKeys:TeachingEvaluationURLMidTerm"] + evaluationIdentifier;
                            }
                            else
                            {
                                link = _configuration["ApplicationKeys:TeachingEvaluationURLFinalTerm"] + evaluationIdentifier;
                            }

                            if (programID == 1)
                            {
                                subject = "CSULB ESCP Teaching Evaluation Form";
                                programName = "ESCP";
                            }
                            if (programID == 2)
                            {
                                subject = "CSULB MSCP Teaching Evaluation Form";
                                programName = "MSCP";
                            }
                            else if (programID == 3)
                            {
                                subject = "CSULB PK3 Teaching Evaluation Form";
                                programName = "PK3";
                            }
                            else if (programID == 4)
                            {
                                subject = "CSULB SSCP Teaching Evaluation Form";
                                programName = "SSCP";
                            }
                            else if (programID == 6)
                            {
                                subject = "CSULB UDCP Teaching Evaluation Form";
                                programName = "UDCP";
                            }
                            else
                            {
                                subject = "CSULB Teaching Evaluation Form";
                            }

                            //get evaluation mail body
                            SqlParameter[] parameters1 ={
                                            new SqlParameter("@ApplicationTypeID", SqlDbType.BigInt) { Value = 1 },
                                            new SqlParameter("@ProgramID", SqlDbType.BigInt) { Value = 0 },
                                            new SqlParameter("@Identifier", SqlDbType.NVarChar,50) { Value = "Evaluation Mail"}
                                       };
                                DataTable dtEval = _helper.GetDataTable("[Application].[GetEvaluatorEmail]", parameters1);
                                if (dtEval.Rows.Count > 0)
                                {
                                    if (dtEval.Rows[0]["EvaluatorMailBody"] != DBNull.Value)
                                    {
                                        body = Convert.ToString(dtEval.Rows[0]["EvaluatorMailBody"]);

                                        string beforeBody = string.Empty;
                                        string afterBody = string.Empty;
                                    string facultySupervisorEmail = evaluationDetails.Tables[1].Rows[0]["FacultySupervisorEmail"] != DBNull.Value
                                        ? Convert.ToString(evaluationDetails.Tables[1].Rows[0]["FacultySupervisorEmail"])
                                        : string.Empty;
                                    isMidtermMailSent = evaluationDetails?.Tables.Count >= 1 && evaluationDetails.Tables[1].Rows.Count > 0 &&
                                        evaluationDetails.Tables[1].Columns.Contains("isMidtermMailSent") ? Convert.ToBoolean(evaluationDetails.Tables[1].Rows[0]["isMidtermMailSent"]) : false;
                                    
                                    isFinaltermMailSent = evaluationDetails?.Tables.Count >= 1 && evaluationDetails.Tables[1].Rows.Count > 0 &&
                                    evaluationDetails.Tables[1].Columns.Contains("isFinaltermMailSent") ? Convert.ToBoolean(evaluationDetails.Tables[1].Rows[0]["isFinaltermMailSent"]) : false;
                                   
                                    beforeBody = "<html><body><div><img alt=\"logo\" src=[[logoPath]] style=\"width:300px; height:auto;\" /></div>";
                                        afterBody = "</body></html>";
                                        body = $"{beforeBody}{body}{afterBody}";
                                    body = body.Replace("[[logoPath]]", logoText)
                                        .Replace("[[applicantname]]", applicantName)
                                        .Replace("[[programName]]", programName);
                                           
                                    if (((isMidtermMailSent == false && input.EvaluationType == "MidTerm") || (input.EvaluationType == "FinalTerm" && isFinaltermMailSent == false)) && input.evaluationID == 0)
                                    {
                                        string bodyUM = body;
                                        body = body.Replace("[[recipient]]", "Cooperating Teacher")
                                                   .Replace("[[link]]", link);
                                        _sendMail.SendEmail(evaluatorEmail, "", "COMMON", subject, body, "");

                                        //body = body.Replace("Cooperating Teacher", "University Mentor");
                                        //replace university mentor link
                                        string univerityMentorLink = "";
                                        if (input.EvaluationType == "MidTerm")
                                        {
                                            univerityMentorLink = _configuration["ApplicationKeys:UniversityMentorEvaluationURLMidTerm"] + evaluationIdentifier;
                                        }
                                        else
                                        {
                                            univerityMentorLink = _configuration["ApplicationKeys:UniversityMentorEvaluationURLFinalTerm"] + evaluationIdentifier;
                                        }
                                        bodyUM = bodyUM.Replace("[[link]]", univerityMentorLink)
                                                     .Replace("[[recipient]]", "University Mentor");
                                        _sendMail.SendEmail(facultySupervisorEmail, "", "COMMON", subject, bodyUM, "");
                                        isMailSent = true;
                                    }
                                    else
                                    {
                                        body = body.Replace("[[recipient]]", "Cooperating Teacher")
                                                   .Replace("[[link]]", link);
                                        _sendMail.SendEmail(evaluatorEmail, "", "COMMON", subject, body, "");
                                        isMailSent = true;
                                    }
                                    if (input.EvaluationType == "MidTerm" && isMailSent == true)
                                    {
                                        isMidtermMailSent = true;
                                    }
                                    else if(input.EvaluationType == "FinalTerm" && isMailSent == true)
                                    {
                                        isFinaltermMailSent = true;
                                    }
                                    SqlParameter[] parmeter1 =
                                    {
                                        new SqlParameter("@EvaluationIdentifier", SqlDbType.UniqueIdentifier) { Value = new Guid(evaluationIdentifier) }
                                    };
                                    DataTable evalDetails = _helper.GetDataTable("[dbo].[GetTeachingEvaluationByIdentifier]", parmeter1);
                                    string id = evalDetails.Rows[0]["EvaluationID"].ToString();
                                    UpdateEvaluationMailSent(input, isFinaltermMailSent, isMidtermMailSent, id);
                                }
                                }
                            }
                            response.Message = "Evaluation added and mail sent successfully";
                            response.IsSuccess = true;
                        }
                    }

                }

                catch (Exception ex)
                {
                    response.IsSuccess = false;
                    response.Message = "Data update Failed , Please contact site admin ";
                    response.StackTrace = ex.Message;
                    _logger.LogInformation("Error Message : " + ex.Message + " Stack Trace : " + ex.StackTrace);
                }

                return response;
            }
        private void UpdateEvaluationMailSent(TeachingEvaluationRequest input, bool isFinaltermMailSent, bool isMidtermMailSent,  string id)
        {
            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@EvaluationID", SqlDbType.BigInt) { Value = id},
                                          new SqlParameter("@UserID", SqlDbType.BigInt) { Value = input.UserID },
                                          new SqlParameter("@FieldWorkID", SqlDbType.BigInt) { Value = input.FieldWorkID },
                                          new SqlParameter("@ProgramID", SqlDbType.BigInt) { Value = input.ProgramID },
                                          new SqlParameter("@TermCode", SqlDbType.VarChar, 10) { Value = input.TermCode },
                                          new SqlParameter("@IsMidtermMailSent", SqlDbType.Bit) { Value = isMidtermMailSent},
                                          new SqlParameter("@IsFinaltermMailSent", SqlDbType.Bit) { Value = isFinaltermMailSent}
                                        };

            int ID = _helper.InsertTable("[dbo].[UpdateTeachingEvaluationMailSent]", parameters);

        }
        public TeachingEvaluationByIDResponse GetTeachingEvaluationByFieldWorkID(int UserID, int FieldWorkID, int ProgramID, string TermCode,int FormID)
        {
            TeachingEvaluationByIDResponse obj = new TeachingEvaluationByIDResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@UserID", SqlDbType.BigInt) { Value = UserID },
                                          new SqlParameter("@FieldWorkID", SqlDbType.BigInt) { Value = FieldWorkID },
                                          new SqlParameter("@ProgramID", SqlDbType.BigInt) { Value = ProgramID },
                                          new SqlParameter("@TermCode", SqlDbType.VarChar,10) { Value = TermCode },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = FormID }
                                     };
            DataTable evaluationDetails = _helper.GetDataTable("[FieldWork].[GetTeachingEvaluationByFieldWorkID]", parameters);
            try
            {
                if (evaluationDetails != null)
                {
                    if (evaluationDetails.Rows.Count > 0)
                    {
                            obj.teachingEvaluationByID = evaluationDetails.AsEnumerable().Select(row =>
                                                  new TeachingEvaluationByID
                                                  {
                                                      EvaluationID = Convert.ToInt32(row["EvaluationID"]),
                                                      FieldWorkId = Convert.ToInt32(row["FieldWorkId"]),
                                                      CooperatingTeacherName = Convert.ToString(row["CooperatingTeacherName"]),
                                                      CooperatingTeacherEmail = Convert.ToString(row["CooperatingTeacherEmail"]),
                                                      CreatedBy = Convert.ToInt16(row["CreatedBY"]),
                                                      CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                                                      CooperatingTeacherURL = Convert.ToString(row["CooperatingTeacherURL"]),
                                                      CooperatingTeacherIdentifier = Convert.ToString(row["CooperatingTeacherIdentifier"]),
                                                      isFinalMailSent = Convert.ToBoolean(row["isFinalMailSent"]),
                                                      isMidtermMailSent = Convert.ToBoolean(row["isMidtermMailSent"]),
                                                      CooperatingTeacherJSON = Convert.ToString(row["CooperatingTeacherJSON"] == DBNull.Value ? null : row["CooperatingTeacherJSON"]),
                                                      CanView = Convert.ToBoolean(row["CanView"]),
                                                      FileLink = Convert.ToString(row["FileLink"]),
                                                      ApplicationType = Convert.ToString(row["ApplicationType"]),
                                                      EvaluationType = Convert.ToString(row["EvaluationType"]),
                                                      ProgramID = Convert.ToInt32(row["ProgramID"]),
                                                      UniversityMentorName = Convert.ToString(row["UniversityMentorName"]),
                                                      UniversityMentorEmail = Convert.ToString(row["UniversityMentorEmail"]),
                                                      UniversityMentorJSON = Convert.ToString(row["UniversityMentorJSON"] == DBNull.Value ? null : row["UniversityMentorJSON"]),

                                                  }).ToList();

                    }
                    else
                    {
                        List<TeachingEvaluationByID> lstEvl = new List<TeachingEvaluationByID>();
                        TeachingEvaluationByID objEvl = new TeachingEvaluationByID();
                        objEvl.EvaluationID = 0;
                        objEvl.FieldWorkId = FieldWorkID;
                        objEvl.CooperatingTeacherName = string.Empty;
                        objEvl.CooperatingTeacherEmail = string.Empty;
                        lstEvl.Add(objEvl);
                        obj.teachingEvaluationByID = lstEvl;
                    }
                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;

        }
        public BaseResponse UpdateTeachingEvaluationJSON(UpdateTeachingEvaluationJSONRequest input)
        {
            BaseResponse response = new BaseResponse();
            string logoText = "cid:myImageID";
            string evaluatorEmail = string.Empty;
            string applicantName = string.Empty;
            string applicantEmail = string.Empty;
            string body = string.Empty;
            bool isMailSent = false;
            string subject = string.Empty;
            string beforeBody = string.Empty;
            string afterBody = string.Empty;
            string facultySupervisorEmail = string.Empty;
            string programName = string.Empty;

            int programID = 0;
            bool isFinaltermMailSent = false;
            bool isMidtermMailSent = false;
            TeachingEvaluationRequest upsertEvaluationRequest = new TeachingEvaluationRequest();
            //input.EvaluationJSON = "{\"personalInfo\":{\"date\":\"03/01/2025\",\"gradeLevelTaught\":\"Grade \",\"schoolDistrict\":\"School\",\"schoolName\":\"Name\",\"disposition\":[{\"Criteria\":\"Promptness: Timeliness in first contact; Punctuality in attendance\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Responsibility: Consistency in schedule and work\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Honoring school setting: Compliance with school policies; Displays legal and ethical conduct; and, observing confidentiality at all times\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Representing the university: Respectful in professional language, behavior, and appearance. No use of social media in the schooling context at any time.\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Communication Skills: University-level language in email, phone contact, and in person\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Working with Diverse Populations: Respect and demonstrates insightfulness for all students, various backgrounds, abilities, and orientations\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Collaboration: Willing contribution to classroom environment and learning opportunities\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"Knowledge: Application of course content and best practices; reflection on learning\",\"value\":\"Met (Performance Expectations)\"},{\"Criteria\":\"OVERALL FINAL EVAULATION\",\"value\":\"Met (Performance Expectations)\"}]},\"comments\":\"additional\",\"teacherName\":\"Chandana1\"}";

            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@EvaluationID", SqlDbType.BigInt) { Value = input.EvaluationID },
                                          new SqlParameter("@UserID", SqlDbType.BigInt) { Value = input.UserID },
                                          new SqlParameter("@FieldWorkID", SqlDbType.BigInt) { Value = input.FieldWorkID },
                                          new SqlParameter("@ProgramID", SqlDbType.BigInt) { Value = input.ProgramID },
                                          new SqlParameter("@TermCode", SqlDbType.VarChar, 10) { Value = input.TermCode },
                                          new SqlParameter("@EvaluationJSON", SqlDbType.VarChar, -1) { Value = input.EvaluationJSON },
                                          new SqlParameter("@UniversityMentorJSON", SqlDbType.NVarChar, -1) { Value = input.UniversityMentorJSON }
                                        };

            DataSet dtDLLOR = _helper.GetDataSet("[dbo].[UpdateTeachingEvaluationJSON]", parameters);

            if (dtDLLOR.Tables[0].Rows.Count > 0)
            {
                evaluatorEmail = dtDLLOR.Tables[0].Rows[0]["EvaluatorEmail"] != DBNull.Value ? Convert.ToString(dtDLLOR.Tables[0].Rows[0]["EvaluatorEmail"]) : "";
                applicantName = dtDLLOR.Tables[0].Rows[0]["ApplicantName"] != DBNull.Value ? Convert.ToString(dtDLLOR.Tables[0].Rows[0]["ApplicantName"]) : "";
                facultySupervisorEmail = dtDLLOR.Tables[0].Rows[0]["FacultySupervisorEmail"] != DBNull.Value ? Convert.ToString(dtDLLOR.Tables[0].Rows[0]["FacultySupervisorEmail"]) : "";
                programID = dtDLLOR.Tables[0].Rows[0]["ProgramID"] != DBNull.Value ? Convert.ToInt32(dtDLLOR.Tables[0].Rows[0]["ProgramID"]) : 0;
                applicantEmail = dtDLLOR.Tables[0].Rows[0]["ApplicantEmail"] != DBNull.Value ? Convert.ToString(dtDLLOR.Tables[0].Rows[0]["ApplicantEmail"]) : "";

            }

            upsertEvaluationRequest.evaluationID = input.EvaluationID;
            upsertEvaluationRequest.UserID = input.UserID;
            upsertEvaluationRequest.ProgramID = programID;
            upsertEvaluationRequest.TermCode = input.TermCode;
            upsertEvaluationRequest.FieldWorkID = input.FieldWorkID;

            if (programID == 1)
            {
                subject = "CSULB ESCP Teaching Evaluation Submitted";
                programName = "ESCP";
            }
            if (programID == 2)
            {
                subject = "CSULB MSCP Teaching Evaluation Submitted";
                programName = "MSCP";

            }
            else if (programID == 3)
            {
                subject = "CSULB PK3 Teaching Evaluation Submitted";
                programName = "PK3";

            }
            else if (programID == 4)
            {
                subject = "CSULB SSCP Teaching Evaluation Submitted";
                programName = "SSCP";

            }
            else if (programID == 6)
            {
                subject = "CSULB UDCP Teaching Evaluation Submitted";
                programName = "UDCP";
            }
            else
            {
                subject = "CSULB Teaching Evaluation Submitted";
            }

            SqlParameter[] parameters1 ={
                                            new SqlParameter("@ApplicationTypeID", SqlDbType.BigInt, 10) { Value = 1 },
                                            new SqlParameter("@ProgramId", SqlDbType.BigInt) { Value = 2 }, //update id after getting the email template
                                            new SqlParameter("@Identifier", SqlDbType.NVarChar) { Value = "Student Confirmation Mail" },
                                       };
            DataSet dtDL = _helper.GetDataSet("[Application].[GetEvaluatorEmail]", parameters1);
            if (dtDL.Tables[0].Rows.Count > 0)
            {
                if (dtDL.Tables[0].Rows[0]["EvaluatorMailBody"] != DBNull.Value)
                {
                    body = Convert.ToString(dtDL.Tables[0].Rows[0]["EvaluatorMailBody"]);
                    beforeBody = "<html><body><div><img alt=\"logo\" src=[[logoPath]] style=\"width:300px; height:auto;\" /></div>";
                    afterBody = "</body></html>";
                    body = $"{beforeBody}{body}{afterBody}";
                    body = body.Replace("[[logoPath]]", logoText)
                            .Replace("[[applicantname]]", applicantName)
                            .Replace("[[programName]]", programName);
                    
                    _sendMail.SendEmail(applicantEmail, "", "COMMON", subject, body, "");
                    isMailSent = true;
                    if (input.EvaluationType == "MidTerm")
                    {
                        isMidtermMailSent = true;
                    }
                    else
                    {
                        isFinaltermMailSent = true;
                    }
                    UpdateEvaluationMailSent(upsertEvaluationRequest, isFinaltermMailSent, isMidtermMailSent, Convert.ToString(input.EvaluationID));
                }
            }
            response.Message = "Data updated successfully";
            response.IsSuccess = true;
            return response;
        }
        public TeachingEvaluationByIdentifierResponse GetTeachingEvaluationByIdentifier(string evaluationIdentifier)
        {
            TeachingEvaluationByIdentifierResponse obj = new TeachingEvaluationByIdentifierResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@EvaluationIdentifier", SqlDbType.UniqueIdentifier) { Value = new Guid(evaluationIdentifier) }
                                     };
            DataSet evaluationDetails = _helper.GetDataSet("[dbo].[GetTeachingEvaluationByIdentifier]", parameters);
            if (evaluationDetails.Tables[0].Rows.Count > 0)
            {
                obj.evaluationByEvaluationIdentifier = evaluationDetails.Tables[0].AsEnumerable().AsEnumerable().Select(row =>
                                          new TeachingEvaluationByIdentifier
                                          {
                                              EvaluationID = Convert.ToInt32(row["EvaluationID"]),
                                              FieldWorkID = Convert.ToInt32(row["FieldWorkID"]),
                                              EvaluatorName = Convert.ToString(row["CooperatingTeacherName"]),
                                              EvaluationJSON = Convert.ToString(row["CooperatingTeacherJSON"] == DBNull.Value ? null : row["CooperatingTeacherJSON"]),
                                              StudentName = Convert.ToString(row["StudentName"]),
                                              StudentFirstName = Convert.ToString(row["StudentFirstName"]),
                                              StudentLastName = Convert.ToString(row["StudentLastName"]),
                                              CSULBID = Convert.ToString(row["CSULBID"]),
                                              StudentEmail = Convert.ToString(row["StudentEmail"]),
                                              CourseTitle = Convert.ToString(row["CourseTitle"]),
                                              TermName = Convert.ToString(row["TermName"]),
                                              ApplicationType = Convert.ToString(row["EvaluationType"]),
                                              CourseNameandNumber = Convert.ToString(row["CourseNameandNumber"]),
                                              UniversityMentorJSON = Convert.ToString(row["UniversityMentorJSON"] == DBNull.Value ? null : row["UniversityMentorJSON"]),
                                              UniversityMentorName = Convert.ToString(row["UniversityMentorName"])

                                          }).FirstOrDefault();
                obj.programDetails = evaluationDetails.Tables[1].AsEnumerable().AsEnumerable().Select(row =>
                                          new ProgramDetails
                                          {
                                              ProgramID = Convert.ToInt32(row["ProgramID"])
                                          }).FirstOrDefault();
                obj.IsSuccess = true;
                obj.Message = "Data Retrieved Successfully";

            }
            else
            {
                obj.IsSuccess = false;
                obj.Message = "The page you are trying to reach has either expired or is not valid.";
            }
            return obj;

        }

        public StudentTeachingObservationResponse GetStudentTeachingObservations(int fieldworkID, int formID, string CSULBID, int ProgramID)
        {
            StudentTeachingObservationResponse obj = new StudentTeachingObservationResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@FieldWorkID", SqlDbType.BigInt) { Value = fieldworkID },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = formID },
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar, 50) { Value = CSULBID },
                                          new SqlParameter("@ProgramID", SqlDbType.BigInt ) { Value = ProgramID }
            
        };
            DataTable evaluationDetails = _helper.GetDataTable("[dbo].[GetStudentTeachingObservations]", parameters);
            try
            {
                if (evaluationDetails != null && evaluationDetails.Rows.Count > 0)
                {
                    obj.studentTeachingObservation = evaluationDetails.AsEnumerable().Select(row =>
                                              new StudentTeachingObservation
                                              {
                                                  FieldWorkID = Convert.ToInt32(row["FieldWorkID"]),
                                                  FormID = Convert.ToInt32(row["FormID"]),
                                                  Observations = Convert.ToString(row["Observations"] == DBNull.Value ? null : row["Observations"]),
                                                  CSULBID = Convert.ToString(row["CSULBID"])
                                              }).FirstOrDefault();
                }
                obj.IsSuccess = true;
                obj.Message = "Data Retrieved Successfully";

            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;

        }


        //public BaseResponse SaveStudentTeachingObservations(StudentTeachingObservationRequest input)
        //{
        //    BaseResponse obj = new BaseResponse();
        //    try
        //    {

        //        SqlParameter[] parameters =
        //                           {
        //                                  new SqlParameter("@FieldWorkID", SqlDbType.BigInt) { Value = input.FieldWorkID },
        //                                  new SqlParameter("@FormID", SqlDbType.BigInt) { Value = input.FormID },
        //                                  new SqlParameter("@CSULBID", SqlDbType.VarChar, 50) { Value = input.CSULBID },
        //                                  new SqlParameter("@Observations", SqlDbType.NVarChar, -1) { Value = input.Observations }
        //                           };
        //        DataTable dt = _helper.GetDataTable("[dbo].[SaveStudentTeachingObservations]", parameters);

        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            obj.IsSuccess = true;
        //            obj.Message = "Data updated Successfully";
        //        }
        //        else
        //        {
        //            obj.IsSuccess = false;
        //            obj.Message = "No data returned from stored procedure";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        obj.IsSuccess = false;
        //        obj.Message = "Data update Failed , Please contact site admin ";
        //        obj.StackTrace = ex.Message;
        //        _logger.LogInformation("Error Message : " + ex.Message + " Stack Trace : " + ex.StackTrace);
        //    }

        //    return obj;
        //}

        public BaseResponse SaveStudentTeachingObservations(StudentTeachingObservationRequest input)
        {
            BaseResponse response = new BaseResponse();
            try
            {
                // Deserialize Observations JSON
                var observationRoot = JsonConvert.DeserializeObject<ObservationRoot>(
                input.Observations
            );

            if (observationRoot == null || observationRoot.Observations == null)
            {
                response.IsSuccess = false;
                response.Message = "Invalid observations JSON.";
                return response;
            }

            var documents = new List<ObservationDocument>();

            foreach (var observation in observationRoot.Observations)
            {
                    if (observation.ObservationDocumentName1 != null)
                    {
                        documents.Add(observation.ObservationDocumentName1);
                    }

                    if (observation.ObservationDocumentName2 != null)
                    {
                        documents.Add(observation.ObservationDocumentName2);
                    }

                    if (observation.ObservationDocumentName3 != null)
                    {
                        documents.Add(observation.ObservationDocumentName3);
                    }

                    if (observation.ObservationDocumentName4 != null)
                    {
                        documents.Add(observation.ObservationDocumentName4);
                    }

                    if (observation.ObservationDocumentName5 != null)
                    {
                        documents.Add(observation.ObservationDocumentName5);
                    }

                    if (observation.ObservationDocumentName6 != null)
                    {
                        documents.Add(observation.ObservationDocumentName6);
                    }
            }

            // Save observation JSON
            SqlParameter[] parameters =
            {
                new SqlParameter("@FieldWorkID", SqlDbType.BigInt){Value = input.FieldWorkID },
                new SqlParameter("@FormID", SqlDbType.BigInt){Value = input.FormID},
                new SqlParameter("@CSULBID", SqlDbType.VarChar, 50){Value = input.CSULBID},
                new SqlParameter("@Observations", SqlDbType.NVarChar, -1){Value = input.Observations},
                new SqlParameter("@ProgramID", SqlDbType.BigInt){Value = input.ProgramID},
            };

            DataTable dt = _helper.GetDataTable("[dbo].[SaveStudentTeachingObservations]", parameters);
                int studentUserID = 0;
                if (dt != null && dt.Rows.Count > 0)
                {
                    studentUserID = Convert.ToInt32(dt.Rows[0]["StudentUserID"]);
                }

            foreach (var document in documents)
            {
                if (string.IsNullOrWhiteSpace(document.FileContent))
                    continue;

                string fileName = document.FileName;
                string fileExtension = document.FileExt;

                byte[] fileContent;

                try
                {
                    fileContent = Convert.FromBase64String(document.FileContent);
                }
                catch
                {
                    response.IsSuccess = false;
                    response.Message =
                        $"Invalid file content for {fileName}. FileContent must be Base64.";
                    return response;
                }

                // Get file repository
                var fileRepoPath = _configuration["ApplicationKeys:FileRepository"];
                var workingFolderPath = Path.Combine(fileRepoPath, "WorkingFolder");

                string userFolderName = string.Empty;
                userFolderName =  Convert.ToString(studentUserID);

                // Create user folder
                string dirUserFolderPath =
                    Path.Combine(fileRepoPath, userFolderName);

                if (!Directory.Exists(dirUserFolderPath))
                {
                    Directory.CreateDirectory(dirUserFolderPath);
                }

                // Create Form folder
                string dirForm = Path.Combine(dirUserFolderPath, "Form");
                if (!Directory.Exists(dirForm))
                {
                    Directory.CreateDirectory(dirForm);
                }
                // Use FileNameStatic as physical file name if supplied
                string savedFileName = !string.IsNullOrWhiteSpace(document.FileNameStatic) ? document.FileNameStatic : Path.GetFileNameWithoutExtension(fileName);
                    //if (!string.IsNullOrWhiteSpace(savedFileName) && savedFileName.Contains("~"))
                    //{
                    //    savedFileName = $"{studentUserID}~{savedFileName.Substring(savedFileName.IndexOf('~') + 1)}";
                    //}
                    //int tildeIndex = savedFileName.IndexOf('~');

                    //if (tildeIndex >= 0)
                    //{
                    //    savedFileName = savedFileName.Substring(tildeIndex + 1);
                    //}

                    if (!string.IsNullOrWhiteSpace(savedFileName) && savedFileName.Contains("~"))
                    {
                        int tildeIndex = savedFileName.IndexOf('~');
                        string valueAfterTilde = savedFileName.Substring(tildeIndex + 1);

                        int underscoreIndex = valueAfterTilde.IndexOf('_');

                        if (underscoreIndex >= 0)
                        {
                            valueAfterTilde = valueAfterTilde.Substring(underscoreIndex + 1);
                        }

                        savedFileName = $"{valueAfterTilde}";
                    }

                    string savedFilePath = Path.Combine(dirForm, savedFileName + "." + fileExtension );
                    // Save physical file
                    File.WriteAllBytes(savedFilePath,fileContent);
                }
                response.IsSuccess = true;
                response.Message = "Data Retrieved Successfully";
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Data update Failed , Please contact site admin ";
                response.StackTrace = ex.Message;
                _logger.LogInformation("Error Message : " + ex.Message + " Stack Trace : " + ex.StackTrace);
            }

            return response;
        }

        public DownloadStudentTeachingObservationAttachmentsResponse DownloadStudentTeachingObservationAttachments(int formID, int fieldworkID, string csulbid, string observationDocument, Guid UniqueID)
        {
            DownloadStudentTeachingObservationAttachmentsResponse obj = new DownloadStudentTeachingObservationAttachmentsResponse();

            SqlParameter[] parameters =
                                     {
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = UniqueID },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = formID },
                                          new SqlParameter("@FieldworkID", SqlDbType.BigInt) { Value = fieldworkID },
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar, 50) { Value = csulbid },
                                          new SqlParameter("@ObservationDocumentName", SqlDbType.VarChar, 50) { Value = observationDocument }
                                     };
            DataTable dtAttachments = _helper.GetDataTable("[dbo].[GetStudentTeachingObservationAttachments]", parameters);
            obj = dtAttachments.AsEnumerable().Select(row =>
                                          new DownloadStudentTeachingObservationAttachmentsResponse
                                          {
                                              //UserID = Convert.ToInt32(row["UserID"]),
                                              UniqueID = Guid.Parse(row["UniqueID"].ToString()),
                                              FileName = Convert.ToString(row["FileName"]) + "." + Convert.ToString(row["FileExtn"]),
                                              FolderName = Convert.ToString(row["FolderName"]),
                                              //CreatedBy = Convert.ToInt32(row["CreatedBy"]),
                                              //CreatedDate = Convert.ToDateTime(row["CreatedDate"] == DBNull.Value ? null : row["CreatedDate"]),
                                              FileContent = row["FileName"] == DBNull.Value || Convert.ToString(row["FileName"]) == string.Empty ? null : GetProfileAttachmentFileContent(_utils.GetAttachmentsFolderName(row["FolderName"].ToString()), _utils.GetAttachmentsSavedFileName(row["FolderName"].ToString()) + "." + Convert.ToString(row["FileExtn"]))
                                          }).FirstOrDefault();
            obj.IsSuccess = true;
            obj.Message = "Attachment retrieved Successfully";

            return obj;

        }

        public BaseResponse DeleteStudentTeachingObservationAttachments(DeleteStudentTeachingObservationRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = input.FormID },
                                          new SqlParameter("@FieldworkID", SqlDbType.BigInt) { Value = input.FieldWorkID },
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar, 50) { Value = input.CSULBID },
                                          new SqlParameter("@ObservationDocumentName", SqlDbType.VarChar, 50) { Value = input.ObservationDocumentName }
                                     };
            try
            {
                DataTable dtAttachment = _helper.GetDataTable("[dbo].[DeleteStudentTeachingObservationAttachment]", parameters);
                if (dtAttachment.Rows.Count > 0)
                {
                    if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "SUCCESS")
                    {
                        response.Message = "Attachment Deleted Successfully";
                        response.IsSuccess = true;
                    }
                    else if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "FAILURE")
                    {
                        response.Message = "Failed to Delete Attachment";
                        response.IsSuccess = true;
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Data Retrieval Failed , Please contact site admin ";
                response.StackTrace = ex.Message;
            }
            return response;
        }
        public ExitSurveyAttachmentResponse UpsertExitSurveyAttachement(UpsertExitSurveyAttachementRequest input)
        {
            ExitSurveyAttachmentResponse response = new ExitSurveyAttachmentResponse();
            SqlParameter[] parameters =
                          {
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = input.FormID },
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID },
                                          new SqlParameter("@FileName", SqlDbType.NVarChar, 200) { Value = input.FileName },
                                          new SqlParameter("@FileExtn", SqlDbType.NVarChar, 20) { Value = input.FileExtn },
                                          new SqlParameter("@CSULBID", SqlDbType.NVarChar, 20) { Value = input.CSULBID},
                                          new SqlParameter("@CreatedBy", SqlDbType.BigInt) { Value = input.CreatedBy },
                                          new SqlParameter("@CSUExitSurveyMet", SqlDbType.NVarChar, 20) { Value = input.CSUExitSurveyMet },
                                          new SqlParameter("@CEDExitSurveyMet", SqlDbType.NVarChar, 20) { Value = input.CEDExitSurveyMet }
                                        };
            DataTable dtFormAttachment = _helper.GetDataTable("[dbo].[UpsertExitSurveyAttachements]", parameters);
            if (input.FileContent != null && input.FileContent.Length > 0)
            {
                string fileName = string.Empty;
                string fileExtension = string.Empty;
                string fileExtensionWord = string.Empty;
                string userFolderName = string.Empty;
                string savedFileName = string.Empty;
                string subSectionName = string.Empty;
                bool isNotPDFExtension = false;
                var fileRepoPath = _configuration["ApplicationKeys:FileRepository"];

                var workingFolderPath = Path.Combine(fileRepoPath, "WorkingFolder");
                if (input.FileName != string.Empty)
                {
                    //AttachmentFileDetails fileDetails = GetAttachedFileSplitValues(input.FileName);
                    //fileExtension = fileDetails.FileExtension;
                    //fileName = input.FileName;
                    if (fileExtension.ToUpper() == "PNG" || fileExtension.ToUpper() == "JPG" || fileExtension.ToUpper() == "JPEG")
                    {
                        // isNotPDFExtension = true;
                        // logic to convert png to pdf 
                        byte[] imageContent = null;
                        imageContent = GetImageFilecontent(input.FileContent);
                        input.FileContent = null;
                        input.FileContent = imageContent;
                        fileExtension = "pdf";
                    }
                }
                if (dtFormAttachment.Rows.Count > 0 && input.FileName != string.Empty)
                {
                    string[] folderSplit = dtFormAttachment.Rows[0]["FolderName"].ToString().Split('~');
                    userFolderName = folderSplit[0].ToString();
                    string dirUserFolderPath = Path.Combine(fileRepoPath, userFolderName);
                    fileName = input.FormID + "_" + input.FileName;
                    if (Directory.Exists(dirUserFolderPath))
                    {
                        string dirForm = Path.Combine(dirUserFolderPath, "Form");
                        if (Directory.Exists(dirForm))
                        {
                            File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + input.FileExtn), input.FileContent);

                        }
                        else
                        {
                            Directory.CreateDirectory(dirForm);
                            File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + input.FileExtn), input.FileContent);

                        }
                    }
                    else
                    {
                        string dirForm = Path.Combine(dirUserFolderPath, "Form");
                        DirectoryInfo dirUserFolder = System.IO.Directory.CreateDirectory(dirUserFolderPath);
                        DirectoryInfo dirFieldWorkFolder = System.IO.Directory.CreateDirectory(dirForm);
                        DirectorySecurity dSecurity = dirFieldWorkFolder.GetAccessControl();
                        dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
                        dirFieldWorkFolder.SetAccessControl(dSecurity);
                        File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + input.FileExtn), input.FileContent);

                    }
                    response.FileName = Convert.ToString(dtFormAttachment.Rows[0]["FileName"]);
                    response.FileExtn = Convert.ToString(dtFormAttachment.Rows[0]["FileExtn"]);
                    response.UniqueID = (Guid)(dtFormAttachment.Rows[0]["UniqueID"]);
                    response.SurveyAttachementID = Convert.ToInt32(dtFormAttachment.Rows[0]["SurveyAttachementID"]);
                    response.IsSuccess = true;
                    response.Message = "Attachment Uploaded Successfully";
                }
                return response;
            }
            else
            {
                response.IsSuccess = true;
                response.Message = "No Attachment to upload";
                return response;
            }
        }
        public ExitSurveyAttachementDetailsResponse GetExitSurveyAttachementDetails(string formID, string roleID)
        {
            ExitSurveyAttachementDetailsResponse obj = new ExitSurveyAttachementDetailsResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = formID },
                                          new SqlParameter("@RoleID", SqlDbType.BigInt) { Value = roleID }
                                     };
            DataTable dtAttachmentDetails = _helper.GetDataTable("[dbo].[GetExitSurveyAttachementDetails]", parameters);
            try
            {
                if (dtAttachmentDetails.Rows.Count > 0)
                {
                    obj.ExitSurveyAttachementDetails = dtAttachmentDetails.AsEnumerable().Select(row =>
                                              new ExitSurveyAttachementDetails
                                              {
                                                  SurveyAttachementID = Convert.ToInt32(row["SurveyAttachementID"]),
                                                  FileName = Convert.ToString(row["FileName"] == DBNull.Value ? null : row["FileName"]),
                                                  FileExtn = Convert.ToString(row["FileExtn"] == DBNull.Value ? null : row["FileExtn"]),
                                                  FolderName = Convert.ToString(row["FolderName"] == DBNull.Value ? null : row["FolderName"]),
                                                  CreatedBy = Convert.ToInt32(row["CreatedBy"] == DBNull.Value ? null : row["CreatedBy"]),
                                                  CreatedDate = Convert.ToDateTime(row["CreatedDate"] == DBNull.Value ? null : row["CreatedDate"]),
                                                  CanView = Convert.ToString(row["CanView"]),
                                                  UniqueID = Guid.Parse(row["UniqueID"].ToString()),
                                                  CSUExitSurveyMet = Convert.ToString(row["CSUExitSurveyMet"]),
                                                  CEDExitSurveyMet = Convert.ToString(row["CEDExitSurveyMet"])
                                              }).ToList();


                    obj.IsSuccess = true;
                    obj.Message = "Data Retrieved Successfully";

                }
                obj.IsSuccess = true;
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;
        }
        public DownloadExitSurveyAttachementResponse DownloadExitSurveyAttachement(Guid UniqueID)
        {
            DownloadExitSurveyAttachementResponse obj = new DownloadExitSurveyAttachementResponse();

            SqlParameter[] parameters =
                                     {
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = UniqueID }
                                     };
            DataTable dtAttachments = _helper.GetDataTable("[dbo].[GetExitSurveyAttachement]", parameters);
            obj = dtAttachments.AsEnumerable().Select(row =>
                                          new DownloadExitSurveyAttachementResponse
                                          {
                                              SurveyAttachementID = Convert.ToInt32(row["SurveyAttachementID"]),
                                              UniqueID = Guid.Parse(row["UniqueID"].ToString()),
                                              FileName = Convert.ToString(row["FileName"]) + "." + Convert.ToString(row["FileExtn"]),
                                              FolderName = Convert.ToString(row["FolderName"]),
                                              CreatedBy = Convert.ToInt32(row["CreatedBy"]),
                                              CreatedDate = Convert.ToDateTime(row["CreatedDate"] == DBNull.Value ? null : row["CreatedDate"]),
                                              FileContent = row["FileName"] == DBNull.Value || Convert.ToString(row["FileName"]) == string.Empty ? null : GetProfileAttachmentFileContent(_utils.GetAttachmentsFolderName(row["FolderName"].ToString()), _utils.GetAttachmentsSavedFileName(row["FolderName"].ToString()) + "." + Convert.ToString(row["FileExtn"]))
                                          }).FirstOrDefault();
            obj.IsSuccess = true;
            obj.Message = "Attachment retrieved Successfully";

            return obj;
        }
        public BaseResponse DeleteExitSurveyAttachement(DeleteExitSurveyAttachementRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                    {
                                           new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID }
                                     };
            try
            {
                DataTable dtAttachment = _helper.GetDataTable("[dbo].[DeleteExitSurveyAttachement]", parameters);
                if (dtAttachment.Rows.Count > 0)
                {
                    if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "SUCCESS")
                    {
                        response.Message = "Attachment Deleted Successfully";
                        response.IsSuccess = true;
                    }
                    else if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "FAILURE")
                    {
                        response.Message = "Failed to Delete Attachment";
                        response.IsSuccess = true;
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Data Retrieval Failed , Please contact site admin ";
                response.StackTrace = ex.Message;
            }
            return response;
        }
        public BaseResponse SaveStudentProfileCertificationsData(StudentProfileCertificationsRequest input)
        {
            BaseResponse response = new BaseResponse();
            string certificationsJSON = JsonConvert.SerializeObject(input.CertificationsJSON);

            SqlParameter[] parameters =
                                       {
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar,9) { Value = input.CSULBID  },
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = input.FormID  },
                                          new SqlParameter("@UserID", SqlDbType.BigInt) { Value = input.UserId },
                                          new SqlParameter("@CertificationsJSON", SqlDbType.VarChar,-1) { Value = JsonConvert.SerializeObject(input.CertificationsJSON) },
                                        };

            int id = _helper.InsertTable("[dbo].[SaveStudentProfileCertificationsData]", parameters);
            response.Message = "Student profile data saved successfully";
            response.IsSuccess = true;
            return response;
        }

        public StudentProfileCertificationsResponse GetStudentProfileCertificationsData(string CSULBID, int UserID, int formID)
        {
            StudentProfileCertificationsResponse obj = new StudentProfileCertificationsResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = formID },
                                          new SqlParameter("@CSULBID", SqlDbType.VarChar, 9) { Value = CSULBID },
                                           new SqlParameter("@UserID", SqlDbType.BigInt) { Value = UserID }

        };
            DataSet dtStudentProfile = _helper.GetDataSet("[dbo].[GetStudentProfileCertificationsData]", parameters);
            try
            {
                if (dtStudentProfile != null && dtStudentProfile.Tables.Count > 0)
                {
                    obj.studentProfileCertifications = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfileCertifications
                    {
                        CSULBID = Convert.ToString(row["CSULBID"]),
                        FormID =  Convert.ToInt32(row["FormID"]),
                        UserID =  Convert.ToInt32(row["UserID"]),
                        CredentialApplicationJSON = Convert.ToString(row["CredentialApplicationJSON"])

                    }).FirstOrDefault();

                    obj.studentProfileCredentialSubPanel = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfileCredentialSubPanel
                    {
                        CSULBID = Convert.ToString(row["CSULBID"]),
                        FormID = Convert.ToInt32(row["FormID"]),
                        UserID = Convert.ToInt32(row["UserID"]),
                        CredentialSubPanelJSON = Convert.ToString(row["CredentialSubPanelJSON"])

                    }).FirstOrDefault();

                    obj.studentProfileCertificationNotes = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfileCertificationNotes
                    {
                        CertificationNotesJSON = Convert.ToString(row["CertificationNotesJSON"])

                    }).FirstOrDefault();

                    obj.studentProfileOtherCredentials = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfileOtherCredentials
                    {
                        OtherCredentialsJSON = Convert.ToString(row["OtherCredentialsJSON"])

                    }).FirstOrDefault();

                    obj.studentProfileRenewalCodes = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfileRenewalCodes
                    {
                        RenewalCodesJSON = Convert.ToString(row["RenewalCodesJSON"])

                    }).FirstOrDefault();
                }
                obj.IsSuccess = true;
                obj.Message = "Data Retrieved Successfully";
                
            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;

        }

        public StudentProfileCertificationsDropDownResponse GetStudentProfileCertificationsDropDowns(string Identifier)
        {
            StudentProfileCertificationsDropDownResponse obj = new StudentProfileCertificationsDropDownResponse();
            SqlParameter[] parameters =
                                    {
                                          new SqlParameter("@Identifier", SqlDbType.VarChar, 255) { Value = Identifier }

        };
            DataSet dtStudentProfile = _helper.GetDataSet("[master].[GetSPCertificationApplicationDropDown]", parameters);
            try
            {
                if (dtStudentProfile.Tables.Count > 0)
                {
                    obj.studentProfileCertificationsDropDown = dtStudentProfile.Tables[0].AsEnumerable().Select(row => new StudentProfileCertificationsDropDown
                    {
                        Identifier = Convert.ToString(row["Identifier"]),
                        Name = Convert.ToString(row["Name"])

                    }).ToList();
                }
                obj.IsSuccess = true;
                obj.Message = "Data Retrieved Successfully";

            }
            catch (Exception ex)
            {
                obj.IsSuccess = false;
                obj.Message = "Data Retrieval Failed , Please contact site admin ";
                obj.StackTrace = ex.Message;
            }
            return obj;

        }
        public AttachmentResponse UpsertAttachement(UpsertAttachments input)
        {
            AttachmentResponse response = new AttachmentResponse();
            SqlParameter[] parameters =
                          {
                                          new SqlParameter("@FormID", SqlDbType.BigInt) { Value = input.FormID },
                                          new SqlParameter("@DocumentID", SqlDbType.BigInt) { Value = input.DocumentID },
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID },
                                          new SqlParameter("@FileName", SqlDbType.NVarChar, 200) { Value = input.FileName },
                                          new SqlParameter("@FileExtn", SqlDbType.NVarChar, 20) { Value = input.FileExtn },
                                          new SqlParameter("@CreatedBy", SqlDbType.BigInt) { Value = input.CreatedBy }
                                        };
            DataTable dtFormAttachment = _helper.GetDataTable("[dbo].[UpsertAttachements]", parameters);
            if (input.FileContent != null && input.FileContent.Length > 0)
            {
                string fileName = string.Empty;
                string fileExtension = string.Empty;
                string fileExtensionWord = string.Empty;
                string userFolderName = string.Empty;
                string savedFileName = string.Empty;
                string subSectionName = string.Empty;
                var fileRepoPath = _configuration["ApplicationKeys:FileRepository"];

                var workingFolderPath = Path.Combine(fileRepoPath, "WorkingFolder");
                if (input.FileName != string.Empty)
                {

                    if (fileExtension.ToUpper() == "PNG" || fileExtension.ToUpper() == "JPG" || fileExtension.ToUpper() == "JPEG")
                    {
                        // logic to convert png to pdf 
                        byte[] imageContent = null;
                        imageContent = GetImageFilecontent(input.FileContent);
                        input.FileContent = null;
                        input.FileContent = imageContent;
                        fileExtension = "pdf";
                    }
                }
                if (dtFormAttachment.Rows.Count > 0 && input.FileName != string.Empty)
                {
                    string[] folderSplit = dtFormAttachment.Rows[0]["FolderName"].ToString().Split('~');
                    userFolderName = folderSplit[0].ToString();
                    string dirUserFolderPath = Path.Combine(fileRepoPath, userFolderName);
                    fileName = input.FormID + "_" + input.FileName;
                    if (Directory.Exists(dirUserFolderPath))
                    {
                        string dirForm = Path.Combine(dirUserFolderPath, "Form");
                        if (Directory.Exists(dirForm))
                        {
                            File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + input.FileExtn), input.FileContent);

                        }
                        else
                        {
                            Directory.CreateDirectory(dirForm);
                            File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + input.FileExtn), input.FileContent);

                        }
                    }
                    else
                    {
                        string dirForm = Path.Combine(dirUserFolderPath, "Form");
                        DirectoryInfo dirUserFolder = System.IO.Directory.CreateDirectory(dirUserFolderPath);
                        DirectoryInfo dirFieldWorkFolder = System.IO.Directory.CreateDirectory(dirForm);
                        DirectorySecurity dSecurity = dirFieldWorkFolder.GetAccessControl();
                        dSecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow));
                        dirFieldWorkFolder.SetAccessControl(dSecurity);
                        File.WriteAllBytes(Path.Combine(dirForm, fileName + "." + input.FileExtn), input.FileContent);

                    }
                    response.FileName = Convert.ToString(dtFormAttachment.Rows[0]["FileName"]);
                    response.FileExtn = Convert.ToString(dtFormAttachment.Rows[0]["FileExtn"]);
                    response.UniqueID = (Guid)(dtFormAttachment.Rows[0]["UniqueID"]);
                    response.AttachementID = Convert.ToInt32(dtFormAttachment.Rows[0]["AttachementID"]);
                    response.IsSuccess = true;
                    response.Message = "Attachment Uploaded Successfully";
                }
                return response;
            }
            else
            {
                response.IsSuccess = true;
                response.Message = "No Attachment to upload";
                return response;
            }
        }
        public DownloadAttachementResponse DownloadAttachement(Guid UniqueID)
        {
            DownloadAttachementResponse obj = new DownloadAttachementResponse();

            SqlParameter[] parameters =
                                     {
                                          new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = UniqueID }
                                     };
            DataTable dtAttachments = _helper.GetDataTable("[dbo].[GetAttachement]", parameters);
            obj = dtAttachments.AsEnumerable().Select(row =>
                                          new DownloadAttachementResponse
                                          {
                                              ID = Convert.ToInt32(row["ID"]),
                                              UniqueID = Guid.Parse(row["UniqueID"].ToString()),
                                              FileName = Convert.ToString(row["FileName"]) + "." + Convert.ToString(row["FileExtn"]),
                                              FolderName = Convert.ToString(row["FolderName"]),
                                              CreatedBy = Convert.ToInt32(row["CreatedBy"]),
                                              CreatedDate = Convert.ToDateTime(row["CreatedDate"] == DBNull.Value ? null : row["CreatedDate"]),
                                              FileContent = row["FileName"] == DBNull.Value || Convert.ToString(row["FileName"]) == string.Empty ? null : GetProfileAttachmentFileContent(_utils.GetAttachmentsFolderName(row["FolderName"].ToString()), _utils.GetAttachmentsSavedFileName(row["FolderName"].ToString()) + "." + Convert.ToString(row["FileExtn"]))
                                          }).FirstOrDefault();
            obj.IsSuccess = true;
            obj.Message = "Attachment retrieved Successfully";

            return obj;
        }
        public BaseResponse DeleteAttachement(DeleteAttachementRequest input)
        {
            BaseResponse response = new BaseResponse();
            SqlParameter[] parameters =
                                    {
                                           new SqlParameter("@UniqueID", SqlDbType.UniqueIdentifier) { Value = input.UniqueID }
                                     };
            try
            {
                DataTable dtAttachment = _helper.GetDataTable("[dbo].[DeleteAttachement]", parameters);
                if (dtAttachment.Rows.Count > 0)
                {
                    if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "SUCCESS")
                    {
                        response.Message = "Attachment Deleted Successfully";
                        response.IsSuccess = true;
                    }
                    else if (Convert.ToString(dtAttachment.Rows[0]["RESULT"]) == "FAILURE")
                    {
                        response.Message = "Failed to Delete Attachment";
                        response.IsSuccess = true;
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Data Retrieval Failed , Please contact site admin ";
                response.StackTrace = ex.Message;
            }
            return response;
        }
    }
}
