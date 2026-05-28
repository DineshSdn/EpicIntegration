using static System.Net.WebRequestMethods;

namespace POC_EpicConnect.Model
{
    public class UrlConstant
    {
        public const string BaseClient = "DbAPIClient";

        public const string EpicAPIClient = "EpicAPIClient";

        //Access Token
        public const string GetAccessToken = "oauth2/token";

        //Payers
        public const string GetCoverages = "api/FHIR/R4/Coverage?patient={0}&beneficiary={1}";
        // public const string GetCoverageById = "api/FHIR/R4/Coverage/{0}";
        public const string GetCoverageById = "api/FHIR/STU3/Coverage/{0}";

        //Practitioner
        public const string GetPractitioner = "api/FHIR/STU3/Practitioner/{0}";

        //PractitionerRoleSeacrch
        public const string FindPractitionerRoleId = "api/FHIR/STU3/PractitionerRole?email={0}&identifier={1}&location={2}&phone={3}&practitioner={4}&specialty={5}&organization={6}&role={7}&telecom={8}";

        //Practitioner Role

        public const string GetPractitionerRole = "api/FHIR/R4/PractitionerRole/{0}";
        //public const string GetPractitionerRole = "api/FHIR/STU3/PractitionerRole/{0}}";

        //Location
        public const string GetLocation = "api/FHIR/STU3/Location/{0}";
        //public const string GetLocation = "api/FHIR/R4/Location?_id={0}";
        //Organization

        public const string GetOrganization = "api/FHIR//STU3/Organization/{0}";

        //Patients
        public const string GetPatientListR4 = "api/FHIR/R4/List?code=patients&identifier={0}";
        public const string CreatePatientSTU3 = "api/FHIR/STU3/Patient";
        //public const string GetPatientListR4 = "api/FHIR/R4/List/{0}";
        public const string GetPatientListSTU3 = "api/FHIR/STU3/List?code=patientlist&identifier=systemlist|{0}";
        public const string GetPatientDetailsR4 = "api/FHIR/R4/Patient/{0}";
        public const string GetPatientDetailsSTU3 = "api/FHIR/STU3/Patient/{0}";
        public const string SavePatientDetails = "api/BillerSync/SyncPatientDemographics";

        //Encounter Read
        public const string GetEncounter = "api/FHIR/STU3/Encounter/{0}";
        //Encounter Search
        public const string GetEncounterSearch = "api/FHIR/STU3/Encounter?patient={0}";

        //EncounterDiagnosis

        public const string GetEncounterDiagnosisSTU3 = "api/FHIR/STU3/Condition/{0}";

        //EncounterDiagnosisSearch
        public const string GetEncounterDiagnosisSearchSTU3 = "api/FHIR/STU3/Condition?patient={0}&category={1}&encounter={2}";

        public const string GetProcedure = "api/FHIR/STU3/Procedure/{0}";

        public const string GetProcedureSearchSTU3 = "api/FHIR/STU3/Procedure?patient={0}";





        //EPIC constants
        public const string EpicSettings = "EPICSettings";
        public const string EpicPrivateKeyUrl = "MIIEpgIBAAKCAQEA1ti5p9YOAgnwpj8aEDipUUIhZf0asnW43BZHAsb45m5gagNL\r\n1HtyjNf/1P/t01/lOLbzVPkUpILSwH8an/p7wJyvwFyst9w1IAH7jKxh4nI/dEGs\r\nwtHAc0kC58fu3Y3ohc11pDKu6y3RetNXUBBooG/1PLJQmVRRy+r2mEG+eRiTO6pr\r\nOWGOOO+A5Q4VnAtZWkUpZCCw+W5AAE1dNFlG9axQ8A57z//7jPRMwN828fNBK7Rh\r\nRIaoQCpnL3rNCid4X19l8fLTqvDEOGFChViyUeg59aCOM+npwGutLaBjIT+eW9BH\r\nX/7HQVl3MW7FMVD4VdfmIg/FH2fDJBz73JxeIQIDAQABAoIBAQCc/s3b2U1vK/hQ\r\nY3gWNnFz0ZE6R9QEaIXnPdgyLVegezO1BCebY4H3bbei3Enb1g1Yfkgd5c2x0W9T\r\n/w1jrdRUkarUNGR6Dk47z3cT+rukj7vSplMqIcAx/j5DRRRFjfdGHzdB/09Wx6p1\r\nyI3bEcKCyo04B01iXf1Pt6ju5cvcDEPXbL0LHFxrazh8w4OzIsnOkDLYUBhRzIFS\r\niJcp/n9Zc0EhFvLMYhCSoKYLKAadCLFZrdr5UbIceR4idk0XiWU3sqbnwvCOxL0J\r\nluBK0e96JWFW5Hedi0rAoJ9GtULhmhGYNLKKpVumt5d9Z/L9VfeAzBr+5MCUCIaY\r\ncrUGLmoBAoGBAPlBbuSfFGbgpFi/o1N5BAiNYg41V//0KrmOg4ZEwUH7NK21hVmu\r\nPChZbPo6Rx4qB/icQT2rYk2kXrxLVUQbncNC/OXExXcJ6GOEhjwzodK3DP3p084T\r\nvlGomULAR4K0Cfx8tN/W7gyQ3eRfh4bJPxDk3VePScQdqNGnJ9ENezpxAoGBANyo\r\n8clLiDQZw0tBi6RTjZzvhAsh8Fd2EpM0RZzj8/TQSZZwr59Dz8tDxcxHHsvJxbkr\r\nHg4lPEioPoT+RgRct+6aJUpgVdOBdGx4xtGqtNcuCX98CWYVp/EFyg5F2eOhHCuV\r\nPX6cRyVNIjytBZKPfmz1j97xtl2Wj57vuGw+t1axAoGBANV3e4Bi2TcuRrIXFcqE\r\nRrcIVqTyfHYhZ4HZEr0oHxbiDACFCDqA5NZtl85JoOStfHwnXhxxrdPu5I+AOPsG\r\nZ7t1oF8rgS3sl1C7i7b9RSbQTFkdK58++2y15uPrBpNim3bYWpOlX+P1IYPXaJs/\r\nuTo/t2yos7U47X74GDqKwDGRAoGBAMbeeHMb4Nhb87fKjgj+yJ2M/CtwXgTlRB5p\r\nOOgKRd75LakpTA609fzSytytqGKwKcQVyROkmW0+PIJuDDp4OckQIdWjdxaVEJGG\r\nVGG4gR2Bv0unRW08zUwbFJzCdXqCxDm/WlnWjQRgPSAELAaHzsBynESpAdvdCvmK\r\nQWNFLsUxAoGBAJJrfriqsdMMP/J7ijf4xDeCWJQl8xPV3+ZAGLtjsO2sbplxHFVj\r\n7EkvrVKzKDVCDHXXHxiqoJVx7l5o0C07PXCI+es2viFgVOvN7ZyNKm5Ij0kYkg5z\r\nc4AI/Gktl2JzegojYaYI6wKlq3H0WcNoPRjk1S2dDBlQJFab1SF19shY";
        public const string EpicPrivateKeyFileName = "privateKey.txt";
        public const string EpicHeaderGrantType = "grant_type";
        public const string EpicHeaderGrantTypeValue = "client_credentials";
        public const string EpicHeaderCleintAssertionType = "client_assertion_type";
        public const string EpicHeaderCleintAssertionTypeValue = "urn:ietf:params:oauth:client-assertion-type:jwt-bearer";
        public const string EpicHeaderCleintAssertion = "client_assertion";
        public const string EpicHeaderMediaType = "application/json";

        //Db Service urls

        //public const string BaseClient = "DbAPIClient";
        public const string AddUpdatePatient = "api/BillerSync/SyncPatientDemographics";
        public const string AddUpdatePcp = "api/BillerSync/SyncPractitionersData";
        public const string AddUpdateLocation = "api/BillerSync/SyncMasterLocationDetails";
        public const string AddUpdateOrganization = "api/BillerSync/SyncMasterOrganizationsDetails";
        public const string AddUpdateEncounter = "api/BillerSync/SyncEncounterData";
        public const string AddUpdateDiagnosis = "api/BillerSync/SyncEncounterDiagnosisData";
        public const string AddUpdateCoverage = "api/BillerSync/SyncMasterPayerDetails";
        public const string AddUpdateProcedure = "api/BillerSync/SyncPatientProcedureData";
        public const string SyncEpicPatientData = "api/BulkSync/SyncEpicPatientData";
        public const string GetAllClaimList = "api/Claim/GetAllClaims";
        public const string GetAllSubmittedClaims = "api/Claim/GetAllSubmittedClaims";
        public const string GetClaimReport = "api/Claim/GetClaimReport";
        public const string GetAllClaimHistory = "api/Claim/GetAllClaimHistory";
        public const string ClaimMDResponse = "api/Claim/ClaimMDResponse";
        public const string ERAResponseList = "api/Claim/ERAResponseList";
        public const string GetAllUsersOfPractice = "api/Claim/GetAllUsersOfPractice";
        public const string GetClaimDetailsById = "api/Claim/GetClaimDetailsById?claimId={0}&patientId={1}";
        public const string GetClaimResponses = "api/Claim/GetClaimResponses?claimId={0}";
        public const string GetEraDetailPdf = "api/Claim/GetEraDetailPdf?eraId={0}";
        public const string GetUsersByUserId = "api/Claim/GetUsersByUserId?userId={0}";
        public const string UploadBatchFiles = "api/Claim/UploadBatchFiles";
        public const string GetClaimResponseByLastResponseId = "api/Claim/GetClaimResponseByLastResponseId";
        public const string AddUpdateClaimServiceByClaimId = "api/Claim/AddUpdateClaimServiceByClaimId";
        public const string UpdateClaimDetailsByClaimId = "api/Claim/UpdateClaimDetailsByClaimId";
        public const string MultipleClaimsUploadReq = "api/Claim/UploadMultipleBatchFiles";
        public const string DeleteClaimServiceByClaimServiceId = "api/Claim/DeleteClaimServiceByClaimServiceId?id={0}";
        public const string SearchCptByPayerId = "api/Claim/SearchCptByPayerId";
        public const string GetClaimERAResponses = "api/Claim/GetClaimERAResponses";
        public const string SearchClaims = "api/Claim/SearchClaims";
        public const string SearchServiceCode = "api/Claim/SearchServiceCode";
        public const string GeneratePaperClaim = "api/Claim/GeneratePaperClaim";

        //SuperBill
        public const string SuperBill_SearchSuperBill = "api/SuperBill/SearchSuperBills";
        public const string SuperBill_GenerateClaim = "api/SuperBill/GenerateClaim";
        public const string SuperBill_GetClaimById = "api/SuperBill/GetAllClaimsById";
        public const string SuperBill_GetCodesByEncounterId = "api/SuperBill/GetCodesByEncounterId?EncounterId={0}";
        public const string SuperBill_GetNotesByRoundingId = "api/SuperBill/GetNotesByRoundingId?EncounterId={0}";
        public const string SuperBill_AddUpdateNotes = "api/SuperBill/AddUpdateNotes";
        public const string SuperBill_AddIcdCptPatient = "api/SuperBill/AddIcdCptPatient";
        public const string SuperBill_CopyPreviousCpts = "api/SuperBill/CopyPreviousCpts?EncounterId={0}";
        public const string SuperBill_CopyPreviousIcds = "api/SuperBill/CopyPreviousIcds?EncounterId={0}";

        //Payer urls
        public const string GetPayers = "api/Payer/GetPayers";
        public const string GetPayerById = "api/Payer/GetPayerById?id={0}";
        public const string AddUpdatePayer = "api/Payer/AddUpdatePayer";
        public const string DeletePayerById = "api/Payer/DeletePayerById?id={0}";

        //master insurance
        public const string GetAllInsuranceType = "api/Master/GetAllInsuranceType";
        public const string GetAllPlanType = "api/Master/GetAllPlanType";
        //PatientInsurance Controller
        public const string Biller_PatientInsurance_GetPatientInsurances = "api/PatientInsurance/GetPatientInsurances";
        public const string Biller_PatientInsurance_GetPatientInsuranceById = "api/PatientInsurance/GetPatientInsuranceById?id={0}";
        public const string Biller_PatientInsurance_AddUpdatePatientInsurance = "api/PatientInsurance/AddUpdatePatientInsurance";
        public const string Biller_PatientInsurance_DeletePatientInsurance = "api/PatientInsurance/DeletePatientInsurance?id={0}";

        //payer Service
        public const string GetAllPayerServiceByPayerId = "api/PayerService/GetAllPayerServiceByPayerId?payerId={0}";
        public const string AddUpdatePayerService = "api/PayerService/AddUpdatePayerService";
        public const string GetPayerServiceById = "api/PayerService/GetPayerServiceById?id={0}";

        //Service Codes
        public const string SC_GetAllServiceCodes = "api/ServiceCode/GetAllServiceCodes";
        public const string SC_SearchServiceCodes = "api/ServiceCode/SearchServiceCodes";
        public const string SC_GetServiceCodeById = "api/ServiceCode/GetServiceCodeById?id={0}";
        public const string SC_DeleteServiceCodeById = "api/ServiceCode/DeleteServiceCodeById?id={0}";
        public const string SC_AddUpdateServiceCode = "api/ServiceCode/AddUpdateServiceCode";

        //Patients

        public const string Biller_GetPatients = "api/Patient/GetPatients";
    }
}
