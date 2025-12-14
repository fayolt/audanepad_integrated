using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using AUDANEPAD_Integrated.Interfaces;
using AUDANEPAD_Integrated.Models;
using AUDANEPAD_Integrated.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NodaTime;
using System.Threading;
using iText.IO.Image;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Pdf;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf.Action;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Kernel.Pdf.Canvas;
//using iText.Kernel
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Borders;
using iText.Layout.Properties;

using iText.Barcodes;
using GemBox.Spreadsheet;
using System.Globalization;

using Microsoft.AspNetCore.SignalR;
using AUDANEPAD_Integrated.Hubs;
//using Microsoft.AspNetCore.Cors;

namespace AUDANEPAD_Integrated.Controllers
{
    public class NEPADProcurementController: Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        
        private readonly UserManager<ApplicationUser> userManager;

      
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly ILkUp_ActivityTypeRepository _lkupActivityTypeRepository;
        private readonly ILkUp_DSATypeRepository _lkupDSATypeRepository;
        private readonly ILkUp_CostCatelogueRepository _lkupCostCatelogueRepository ;
        private readonly ILkUp_CommsChannelRepository _lkupCommsChannelRepository ;
        private readonly ILkUp_CountryRepository _lkupCountryRepository ;
        private readonly ILkUp_ExtParticipantTypeRepository _lkupExtParticipantTypeRepository ;
        private readonly ILkUp_FiscalYearRepository _lkupFiscalYearRepository ;
        private readonly ILkUp_ImplementationTypeRepository _lkupImplementationTypeRepository  ;
        private readonly ILkUp_LeadershipStatusRepository _lkupLeadershipStatusRepository ;
        private readonly ILkUp_ParticipantTypeRepository _lkupParticipantTypeRepository ;
        private readonly ILkUp_ProcurementTypeRepository _lkupProcurementTypeRepository ;
        private readonly ILkUp_RiskCategoryRepository _lkupRiskCategoryRepository ;
        private readonly ILkUp_RiskImpactRepository _lkupRiskImpactRepository ;
        private readonly ILkUp_RiskProbabilityRepository _lkupRiskProbabilityRepository ;
        private readonly ILkUp_RiskRTimeframeRepository _lkupRiskRTimeframeRepository ;
        private readonly ILkUp_PeopleTypeRepository _lkupPeopleTypeRepository ;
        private readonly ILkUp_ProcurementLTimeRepository _lkupProcurementLTimeRepository ;
        private readonly ILkUp_ProjectScopeRepository _lkupProjectScopeRepository ;
        private readonly ILkUp_RegionScopeRepository _lkupRegionScopeRepository ;
        private readonly ILkUp_MobilityLimitsRepository _lkupMobilityLimitsRepository ;
        private readonly IStrategy_PriorityRepository _strategyPriorityRepository ;
        private readonly IStrategy_MTPRepository _strategyMTPRepository;
        private readonly IStrategy_MTPPriorityMappingRepository _strategyMTPPriorityMappingRepository ;
        private readonly IStrategy_KeyPerformanceAreaRepository _strategyKeyPerformanceAreaRepository;
        private readonly IStrategy_OutputIndicatorsRepository _strategyOutputIndicatorsRepository ;
        private readonly IStrategy_OutputIndicatorsPriorityMappingRepository _strategyOutputIndicatorsPriorityMappingRepository;
        private readonly IStruc_DirectorateRepository _strucDirectorateRepository ;
        private readonly IStruc_DivisionRepository _strucDivisionRepository;
        private readonly IStruc_DirDivIndicatorsRepository _strucDirDivIndicatorsRepository;
        private readonly ILkUp_ProgrammeRepository _lkupProgrammeRepository;
        private readonly ILkUp_ProjectRepository _lkupProjectRepository;
        private readonly ILkUp_PeriodRepository _lkupPeriodRepository;
        private readonly ILkUp_IndicatorTypeRepository _lkupIndicatorTypeRepository;


        private readonly ITrans_ActivityTypeRepository _transActivityTypeRepository;
        private readonly ITrans_DSATypeRepository _transDSATypeRepository;
        private readonly ITrans_CostCatelogueRepository _transCostCatelogueRepository;
        private readonly ITrans_CommsChannelRepository _transCommsChannelRepository;
        private readonly ITrans_CountryRepository _transCountryRepository;
        private readonly ITrans_ExtParticipantTypeRepository _transExtParticipantTypeRepository ;
        private readonly ITrans_FiscalYearRepository _transFiscalYearRepository ;
        private readonly ITrans_ImplementationTypeRepository _transImplementationTypeRepository  ;
        private readonly ITrans_LeadershipStatusRepository _transLeadershipStatusRepository ;
        private readonly ITrans_ParticipantTypeRepository _transParticipantTypeRepository ;
        private readonly ITrans_ProcurementTypeRepository _transProcurementTypeRepository ;
        private readonly ITrans_RiskCategoryRepository _transRiskCategoryRepository  ;
        private readonly ITrans_RiskImpactRepository _transRiskImpactRepository;
        private readonly ITrans_RiskProbabilityRepository _transRiskProbabilityRepository ;
        private readonly ITrans_RiskRTimeframeRepository _transRiskRTimeframeRepository ;
        private readonly ITrans_PeopleTypeRepository _transPeopleTypeRepository ;
        private readonly ITrans_ProcurementLTimeRepository _transProcurementLTimeRepository;
        private readonly ITrans_ProjectScopeRepository _transProjectScopeRepository ;
        private readonly ITrans_RegionScopeRepository _transRegionScopeRepository ;
        private readonly ITrans_MobilityLimitsRepository _transMobilityLimitsRepository ;
        private readonly ITrans_StrategyPriorityRepository _transStrategyPriorityRepository ;
        private readonly ITrans_StrategyMTPRepository _transStrategyMTPRepository ;
        private readonly ITrans_StrategyKeyPerformanceAreaRepository _transStrategyKeyPerformanceAreaRepository  ;
        private readonly ITrans_StrategyOutputIndicators _transStrategyOutputIndicators  ;
        private readonly ITrans_StrucDirectorateRepository _transStrucDirectorateRepository  ;
        private readonly ITrans_StrucDivisionRepository _transStrucDivisionRepository  ;
        private readonly ITrans_StrucDirDivIndicatorsRepository _transStrucDirDivIndicatorsRepository  ;
        private readonly ITrans_ProgrammeRepository _transProgrammeRepository ;
        private readonly ITrans_ProjectRepository _transProjectRepository  ;
        private readonly ITrans_PeriodRepository _transPeriodRepository ;
        private readonly ITrans_IndicatorTypeRepository _transIndicatorTypeRepository ;
        private readonly ISystem_AuditRepository _sysSystemAuditRepository;

        


        private readonly IStruc_DirStaffMappingRepository _strucDirStaffMappingRepository  ;
        private readonly IStruc_DivStaffMappingRepository _strucDivStaffMappingRepository  ;
        private readonly IStruc_DivProgrammeMappingRepository _strucDivProgrammeMappingRepository;
        private readonly IStruc_DirectorRepository _strucDirectorRepository   ;
        private readonly IStruc_DirectorOICRepository _strucDirectorOICRepository   ;
        private readonly IStruc_DivHeadRepository _strucDivHeadRepository   ;
        private readonly IStruc_DivHeadOICRepository _strucDivHeadOICRepository  ;
        private readonly IEmailSender _emailSender  ;

        //Workplans
        private readonly IWP_DispatchCycleRepository _wpDispatchCycleRepository;
        private readonly IWP_MainRecordRepository _wpMainRecordRepository;
        private readonly IWP_OutcomesRepository _wpOutcomesRepository;
        private readonly IWP_MTPRepository _wpMTPRepository;
        private readonly IWP_AUDAPriorityRepository _wpAUDAPriorityRepository;
        private readonly IWP_ApprovalStatusRepository _wpApprovalStatusRepository;
        private readonly IWP_RegionScopeRepository _wpRegionScopeRepository;
        private readonly IWP_CountryScopeRepository _wpCountryScopeRepository ;
        private readonly IWP_OutputsRepository _wpOutputsRepository ;
        private readonly IWP_OutcomeIndicatorsRepository _wpOutcomeIndicatorsRepository ;
        private readonly IWP_OutputIndicatorsRepository _wpOutputIndicatorsRepository ;
        private readonly IWP_OutputActivitiesRepository _wpOutputActivitiesRepository ;
        private readonly IWP_SAPLinkRepository _wpSAPLinkRepository  ;
        private readonly IWP_OutputBudgetRepository _wpOutputBudgetRepository ;
        private readonly IWP_OutputActivityCountriesRepository _wpOutputActivityCountriesRepository;
        private readonly IWP_MobilityRepository _wpMobilityRepository;
        private readonly IWP_MobilityInternalTeamRepository _wpMobilityInternalTeamRepository;
        private readonly IWP_MobilityExternalTeamRepository _wpMobilityExternalTeamRepository;
        private readonly IWP_MobilityLimitRepository _wpMobilityLimitRepository;
        private readonly IWP_BarCodeIdentsRepository _wpBarCodeIdentsRepository;
        private readonly IWP_CommunicationRepository _wpCommunicationRepository;
        private readonly IWP_PRCBudgetLimitsRepository _wpPRCBudgetLimitsRepository;
        private readonly IWP_ProcurementRepository _wpProcurementRepository;
        private readonly IWP_RiskProfileRepository _wpRiskProfileRepository;
        private readonly IWP_RiskProfileCountriesRepository _wpRiskProfileCountriesRepository;
        private readonly IWP_DispatchCycleStrategyMTPRepository _wpDispatchCycleStrategyMTPRepository;
        private readonly IWP_DispatchCycleStrategyPriorityRepository _wpDispatchCycleStrategyPriorityRepository;

        //Procurement Automation
        private readonly ILkUp_ProcurementApprovalAuthorityRepository _lkupProcurementApprovalAuthorityRepository ;
        private readonly ILkUp_ProcurementSelectionMethodRepository _lkupProcurementSelectionMethodRepository ;
        private readonly ILkUp_ProcurementPaymentTypeRepository _lkupProcurementPaymentTypeRepository ;
        private readonly ITrans_ProcurementApprovalAuthorityRepository _transProcurementApprovalAuthorityRepository;
        private readonly ITrans_ProcurementSelectionMethodRepository _transProcurementSelectionMethodRepository;
        private readonly ITrans_ProcurementPaymentTypeRepository _transProcurementPaymentTypeRepository;
        private readonly IWP_ProcurementWorkLoadAssignmentRepository _wpProcurementWorkLoadAssignmentRepository;
        private readonly IWP_ProcurementProcessRepository _wpProcurementProcessRepository;
        private readonly IWP_TasksRepository _wpTasksRepository;
        private readonly ILkUp_ProcurementProcessStepsRepository _lkupProcurementProcessStepsRepository;
        private readonly ITrans_ProcurementProcessStepsRepository _transProcurementProcessStepsReposity;
        private readonly IWP_ProcurementProcessStepsRepository _wpProcurementProcessStepsRepository;
        private readonly IWP_ProcurementTORDocsRepository _wpProcurementTORDocsRepository;



        private readonly IHubContext<NotificationHub> _notificationHubContext;




        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment hostingEnvironment;

        public NEPADProcurementController(IEmployeeRepository employeeRepository,
                                UserManager<ApplicationUser> userManager,
                                RoleManager<IdentityRole> roleManager,
                                SignInManager<ApplicationUser> signInManager,
                                AppDbContext context,
                                IWebHostEnvironment hostingEnvironment,
                                ILkUp_ActivityTypeRepository lkupActivityTypeRepository,
                                ILkUp_DSATypeRepository lkupDSATypeRepository,
                                ILkUp_CostCatelogueRepository lkupCostCatelogueRepository,
                                ILkUp_CommsChannelRepository lkupCommsChannelRepository,
                                ILkUp_CountryRepository lkupCountryRepository,
                                ILkUp_ExtParticipantTypeRepository lkupExtParticipantTypeRepository,
                                ILkUp_FiscalYearRepository lkupFiscalYearRepository,
                                ILkUp_ImplementationTypeRepository lkupImplementationTypeRepository,
                                ILkUp_LeadershipStatusRepository lkupLeadershipStatusRepository,
                                ILkUp_ParticipantTypeRepository lkupParticipantTypeRepository,
                                ILkUp_ProcurementTypeRepository lkupProcurementTypeRepository, 
                                ILkUp_RiskCategoryRepository lkupRiskCategoryRepository, 
                                ILkUp_RiskImpactRepository lkupRiskImpactRepository, 
                                ILkUp_RiskProbabilityRepository lkupRiskProbabilityRepository,
                                ILkUp_RiskRTimeframeRepository lkupRiskRTimeframeRepository,
                                ILkUp_PeopleTypeRepository lkupPeopleTypeRepository ,
                                ILkUp_ProcurementLTimeRepository lkupProcurementLTimeRepository ,
                                ILkUp_ProjectScopeRepository lkupProjectScopeRepository,
                                ILkUp_RegionScopeRepository lkupRegionScopeRepository ,
                                ILkUp_MobilityLimitsRepository lkupMobilityLimitsRepository ,
                                IStrategy_PriorityRepository strategyPriorityRepository,
                                IStrategy_MTPRepository strategyMTPRepository,
                                IStrategy_MTPPriorityMappingRepository strategyMTPPriorityMappingRepository,
                                IStrategy_KeyPerformanceAreaRepository strategyKeyPerformanceAreaRepository,
                                IStrategy_OutputIndicatorsRepository strategyOutputIndicatorsRepository,
                                IStrategy_OutputIndicatorsPriorityMappingRepository strategyOutputIndicatorsPriorityMappingRepository,
                                IStruc_DirectorateRepository strucDirectorateRepository,
                                IStruc_DivisionRepository strucDivisionRepository,
                                IStruc_DirDivIndicatorsRepository strucDirDivIndicatorsRepository,
                                ILkUp_ProgrammeRepository lkupProgrammeRepository,
                                ILkUp_ProjectRepository lkupProjectRepository,
                                ILkUp_PeriodRepository lkupPeriodRepository,
                                ILkUp_IndicatorTypeRepository lkupIndicatorTypeRepository,

                                ITrans_ActivityTypeRepository transActivityTypeRepository,
                                ITrans_DSATypeRepository transDSATypeRepository,
                                ITrans_CostCatelogueRepository transCostCatelogueRepository,
                                ITrans_CommsChannelRepository transCommsChannelRepository,
                                ITrans_CountryRepository transCountryRepository,
                                ITrans_ExtParticipantTypeRepository transExtParticipantTypeRepository,
                                ITrans_FiscalYearRepository transFiscalYearRepository,
                                ITrans_ImplementationTypeRepository transImplementationTypeRepository,
                                ITrans_LeadershipStatusRepository transLeadershipStatusRepository,
                                ITrans_ParticipantTypeRepository transParticipantTypeRepository,
                                ITrans_ProcurementTypeRepository transProcurementTypeRepository,
                                ITrans_RiskCategoryRepository transRiskCategoryRepository,
                                ITrans_RiskImpactRepository transRiskImpactRepository,
                                ITrans_RiskProbabilityRepository transRiskProbabilityRepository,
                                ITrans_RiskRTimeframeRepository transRiskRTimeframeRepository,
                                ITrans_PeopleTypeRepository transPeopleTypeRepository ,
                                ITrans_ProcurementLTimeRepository transProcurementLTimeRepository,
                                ITrans_ProjectScopeRepository transProjectScopeRepository,
                                ITrans_RegionScopeRepository transRegionScopeRepository,
                                ITrans_MobilityLimitsRepository transMobilityLimitsRepository,
                                ITrans_StrategyPriorityRepository transStrategyPriorityRepository,
                                ITrans_StrategyMTPRepository transStrategyMTPRepository,
                                ITrans_StrategyKeyPerformanceAreaRepository transStrategyKeyPerformanceAreaRepository,
                                ITrans_StrategyOutputIndicators transStrategyOutputIndicators,
                                ITrans_StrucDirectorateRepository transStrucDirectorateRepository,
                                ITrans_StrucDivisionRepository transStrucDivisionRepository,   
                                ITrans_StrucDirDivIndicatorsRepository transStrucDirDivIndicatorsRepository ,
                                ITrans_ProgrammeRepository transProgrammeRepository, 
                                ITrans_ProjectRepository transProjectRepository, 
                                ITrans_PeriodRepository transPeriodRepository,
                                ITrans_IndicatorTypeRepository transIndicatorTypeRepository,
                                ISystem_AuditRepository sysSystemAuditRepository,
                                IStruc_DirStaffMappingRepository strucDirStaffMappingRepository,
                                IStruc_DivStaffMappingRepository strucDivStaffMappingRepository,
                                IStruc_DivProgrammeMappingRepository strucDivProgrammeMappingRepository,
                                IStruc_DirectorRepository strucDirectorRepository,
                                IStruc_DirectorOICRepository strucDirectorOICRepository,
                                IStruc_DivHeadRepository strucDivHeadRepository,
                                IStruc_DivHeadOICRepository strucDivHeadOICRepository,
                                IEmailSender emailSender,
                                //workplans
                                IWP_DispatchCycleRepository wpDispatchCycleRepository,
                                IWP_MainRecordRepository wpMainRecordRepository,
                                IWP_OutcomesRepository wpOutcomesRepository,
                                IWP_MTPRepository wpMTPRepository,
                                IWP_AUDAPriorityRepository wpAUDAPriorityRepository,
                                IWP_ApprovalStatusRepository wpApprovalStatusRepository,
                                IWP_RegionScopeRepository wpRegionScopeRepository,
                                IWP_CountryScopeRepository wpCountryScopeRepository,
                                IWP_OutputsRepository wpOutputsRepository,
                                IWP_OutcomeIndicatorsRepository wpOutcomeIndicatorsRepository,
                                IWP_OutputIndicatorsRepository wpOutputIndicatorsRepository,
                                IWP_OutputActivitiesRepository wpOutputActivitiesRepository,
                                IWP_SAPLinkRepository wpSAPLinkRepository,
                                IWP_OutputBudgetRepository wpOutputBudgetRepository,
                                IWP_OutputActivityCountriesRepository wpOutputActivityCountriesRepository,
                                IWP_MobilityRepository wpMobilityRepository,
                                IWP_MobilityInternalTeamRepository wpMobilityInternalTeamRepository,
                                IWP_MobilityExternalTeamRepository wpMobilityExternalTeamRepository,
                                IWP_MobilityLimitRepository wpMobilityLimitRepository,
                                IWP_BarCodeIdentsRepository wpBarCodeIdentsRepository,
                                IWP_CommunicationRepository wpCommunicationRepository,
                                IWP_PRCBudgetLimitsRepository wpPRCBudgetLimitsRepository,
                                IWP_ProcurementRepository wpProcurementRepository,
                                IWP_RiskProfileRepository wpRiskProfileRepository,
                                IWP_RiskProfileCountriesRepository wpRiskProfileCountriesRepository,
                                IWP_DispatchCycleStrategyMTPRepository wpDispatchCycleStrategyMTPRepository,
                                IWP_DispatchCycleStrategyPriorityRepository wpDispatchCycleStrategyPriorityRepository,
                                
                                //Procurement Automation
                                ILkUp_ProcurementApprovalAuthorityRepository lkupProcurementApprovalAuthorityRepository,
                                ILkUp_ProcurementSelectionMethodRepository lkupProcurementSelectionMethodRepository,
                                ILkUp_ProcurementPaymentTypeRepository lkupProcurementPaymentTypeRepository,
                                ITrans_ProcurementApprovalAuthorityRepository transProcurementApprovalAuthorityRepository,
                                ITrans_ProcurementSelectionMethodRepository transProcurementSelectionMethodRepository,
                                ITrans_ProcurementPaymentTypeRepository transProcurementPaymentTypeRepository,
                                IWP_ProcurementWorkLoadAssignmentRepository wpProcurementWorkLoadAssignmentRepository,
                                IWP_ProcurementProcessRepository wpProcurementProcessRepository,
                                IWP_TasksRepository wpTasksRepository,
                                ILkUp_ProcurementProcessStepsRepository lkupProcurementProcessStepsRepository,
                                ITrans_ProcurementProcessStepsRepository transProcurementProcessStepsReposity,
                                IWP_ProcurementProcessStepsRepository wpProcurementProcessStepsRepository,
                                IWP_ProcurementTORDocsRepository wpProcurementTORDocsRepository,
                                
                                //Signal R
                                IHubContext<NotificationHub> notificationHubContext)
        {
            this._employeeRepository = employeeRepository;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.signInManager = signInManager;
            this.hostingEnvironment = hostingEnvironment;

            _lkupActivityTypeRepository=lkupActivityTypeRepository;
            _lkupDSATypeRepository=lkupDSATypeRepository;
            _lkupCostCatelogueRepository=lkupCostCatelogueRepository;
            _lkupCommsChannelRepository=lkupCommsChannelRepository;
            _lkupCountryRepository=lkupCountryRepository;
            _lkupExtParticipantTypeRepository=lkupExtParticipantTypeRepository;
            _lkupFiscalYearRepository=lkupFiscalYearRepository;
            _lkupImplementationTypeRepository=lkupImplementationTypeRepository;
            _lkupLeadershipStatusRepository=lkupLeadershipStatusRepository;
            _lkupParticipantTypeRepository=lkupParticipantTypeRepository;
            _lkupProcurementTypeRepository=lkupProcurementTypeRepository; 
            _lkupRiskCategoryRepository=lkupRiskCategoryRepository; 
            _lkupRiskImpactRepository=lkupRiskImpactRepository;
            _lkupRiskProbabilityRepository=lkupRiskProbabilityRepository;
            _lkupRiskRTimeframeRepository=lkupRiskRTimeframeRepository;
            _lkupPeopleTypeRepository =lkupPeopleTypeRepository;
            _lkupProcurementLTimeRepository =lkupProcurementLTimeRepository;
            _lkupProjectScopeRepository = lkupProjectScopeRepository;
            _lkupRegionScopeRepository= lkupRegionScopeRepository;
            _lkupProgrammeRepository=lkupProgrammeRepository;
            _lkupProjectRepository=lkupProjectRepository;
            _lkupPeriodRepository=lkupPeriodRepository;
            _lkupIndicatorTypeRepository=lkupIndicatorTypeRepository;
            _lkupMobilityLimitsRepository=lkupMobilityLimitsRepository;
            _strategyPriorityRepository=strategyPriorityRepository;
            _strategyMTPRepository=strategyMTPRepository;
            _strategyMTPPriorityMappingRepository=strategyMTPPriorityMappingRepository;
            _strategyKeyPerformanceAreaRepository=strategyKeyPerformanceAreaRepository;
            _strategyOutputIndicatorsRepository=strategyOutputIndicatorsRepository;
            _strategyOutputIndicatorsPriorityMappingRepository=strategyOutputIndicatorsPriorityMappingRepository;
            _strucDirectorateRepository=strucDirectorateRepository;
            _strucDivisionRepository=strucDivisionRepository;
            _strucDirDivIndicatorsRepository=strucDirDivIndicatorsRepository;


            _transActivityTypeRepository=transActivityTypeRepository;
            _transDSATypeRepository=transDSATypeRepository;
            _transCostCatelogueRepository=transCostCatelogueRepository;
            _transCommsChannelRepository=transCommsChannelRepository;
            _transCountryRepository=transCountryRepository;
            _transExtParticipantTypeRepository=transExtParticipantTypeRepository;
            _transFiscalYearRepository=transFiscalYearRepository;
            _transImplementationTypeRepository=transImplementationTypeRepository;
            _transLeadershipStatusRepository=transLeadershipStatusRepository;
            _transParticipantTypeRepository=transParticipantTypeRepository;
            _transProcurementTypeRepository =transProcurementTypeRepository ;
            _transRiskCategoryRepository =transRiskCategoryRepository  ;
            _transRiskImpactRepository =transRiskImpactRepository;
            _transRiskProbabilityRepository =transRiskProbabilityRepository ;
            _transRiskRTimeframeRepository =transRiskRTimeframeRepository ;
            _transPeopleTypeRepository =transPeopleTypeRepository;
            _transProcurementLTimeRepository=transProcurementLTimeRepository;
            _transProjectScopeRepository =transProjectScopeRepository;
            _transRegionScopeRepository= transRegionScopeRepository;
            _transMobilityLimitsRepository= transMobilityLimitsRepository;
            _transStrategyPriorityRepository=transStrategyPriorityRepository;
            _transStrategyMTPRepository=transStrategyMTPRepository;
            _transStrategyKeyPerformanceAreaRepository=transStrategyKeyPerformanceAreaRepository;
            _transStrategyOutputIndicators=transStrategyOutputIndicators;
            _transStrucDirectorateRepository=transStrucDirectorateRepository;
            _transStrucDivisionRepository=transStrucDivisionRepository;
            _transStrucDirDivIndicatorsRepository=transStrucDirDivIndicatorsRepository;
            _transProgrammeRepository=transProgrammeRepository;
            _transProjectRepository=transProjectRepository;
            _transPeriodRepository=transPeriodRepository;
            _transIndicatorTypeRepository=transIndicatorTypeRepository;
            _sysSystemAuditRepository=sysSystemAuditRepository;
            _strucDirStaffMappingRepository=strucDirStaffMappingRepository;
            _strucDivStaffMappingRepository=strucDivStaffMappingRepository;
            _strucDivProgrammeMappingRepository=strucDivProgrammeMappingRepository;
            _strucDirectorRepository=strucDirectorRepository;
            _strucDirectorOICRepository=strucDirectorOICRepository;
            _strucDivHeadRepository=strucDivHeadRepository;
            _strucDivHeadOICRepository=strucDivHeadOICRepository;
            _emailSender=emailSender;

            //workplans
            _wpDispatchCycleRepository=wpDispatchCycleRepository;
            _wpMainRecordRepository=wpMainRecordRepository;
            _wpOutcomesRepository=wpOutcomesRepository;
            _wpMTPRepository=wpMTPRepository;
            _wpAUDAPriorityRepository=wpAUDAPriorityRepository;
            _wpApprovalStatusRepository=wpApprovalStatusRepository;
            _wpRegionScopeRepository=wpRegionScopeRepository;
            _wpCountryScopeRepository=wpCountryScopeRepository;
            _wpOutputsRepository=wpOutputsRepository;
            _wpOutcomeIndicatorsRepository=wpOutcomeIndicatorsRepository;
            _wpOutputIndicatorsRepository=wpOutputIndicatorsRepository;
            _wpOutputActivitiesRepository=wpOutputActivitiesRepository;
            _wpSAPLinkRepository=wpSAPLinkRepository;
            _wpOutputBudgetRepository=wpOutputBudgetRepository;
            _wpOutputActivityCountriesRepository=wpOutputActivityCountriesRepository;
            _wpMobilityRepository=wpMobilityRepository;
            _wpMobilityInternalTeamRepository=wpMobilityInternalTeamRepository;
            _wpMobilityExternalTeamRepository=wpMobilityExternalTeamRepository;
            _wpMobilityLimitRepository=wpMobilityLimitRepository;
            _wpBarCodeIdentsRepository=wpBarCodeIdentsRepository;
            _wpCommunicationRepository=wpCommunicationRepository;
            _wpPRCBudgetLimitsRepository=wpPRCBudgetLimitsRepository;
            _wpProcurementRepository=wpProcurementRepository;
            _wpRiskProfileRepository=wpRiskProfileRepository;
            _wpRiskProfileCountriesRepository=wpRiskProfileCountriesRepository;
            _wpDispatchCycleStrategyMTPRepository=wpDispatchCycleStrategyMTPRepository;
            _wpDispatchCycleStrategyPriorityRepository=wpDispatchCycleStrategyPriorityRepository;

            //Procurement Automation
            _lkupProcurementApprovalAuthorityRepository =lkupProcurementApprovalAuthorityRepository;
            _lkupProcurementSelectionMethodRepository =lkupProcurementSelectionMethodRepository;
            _lkupProcurementPaymentTypeRepository =lkupProcurementPaymentTypeRepository;
            _transProcurementApprovalAuthorityRepository=transProcurementApprovalAuthorityRepository;
            _transProcurementSelectionMethodRepository=transProcurementSelectionMethodRepository;
            _transProcurementPaymentTypeRepository=transProcurementPaymentTypeRepository;
            _wpProcurementWorkLoadAssignmentRepository=wpProcurementWorkLoadAssignmentRepository;
            _wpProcurementProcessRepository=wpProcurementProcessRepository;
            _wpTasksRepository=wpTasksRepository;
            _lkupProcurementProcessStepsRepository=lkupProcurementProcessStepsRepository;
            _transProcurementProcessStepsReposity=transProcurementProcessStepsReposity;
            _wpProcurementProcessStepsRepository=wpProcurementProcessStepsRepository;
            _wpProcurementTORDocsRepository=wpProcurementTORDocsRepository;

            //Signal R
            _notificationHubContext = notificationHubContext;
        



            _context = context;
            
        }

        public async Task<ActionResult> SystemMessage(string sysmessage, string currentcycleid )
        {
            var user = await userManager.GetUserAsync(HttpContext.User);

            string profilepicpath = "";



            Employee employee = _employeeRepository.GetEmployeeByLoginIdentAndStaffNumber(user.Id, user.Staff_Number);

            if (employee.PhotoPath == null)
            {
                if (employee.Gender == 1)
                    profilepicpath = "/appdirectory/profilepics/male_null_profile.jpg";
                else
                    profilepicpath = "/appdirectory/profilepics/female_null_profile.jpg";
            }
            else
            {
                profilepicpath = "/appdirectory/profilepics/" + employee.Staff_Number + "/" + employee.PhotoPath;

            }

            EmployeeViewModel emp_view = new EmployeeViewModel
            {
                Id = employee.Id,
                IdentityUserId = employee.IdentityUserId,
                Staff_Number = employee.Staff_Number,
                Address_Street = employee.Address_Street,
                Address_City = employee.Address_City,
                Address_PostCode = employee.Address_PostCode,
                Address_State = employee.Address_State,
                RankStep = employee.RankStep,
                Country = employee.Country,
                Directorate_Id = employee.Directorate_Id,
                Department_Id = employee.Department_Id,
                //DOB=employee.DOB,
                DOB = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day),
                Email = employee.Email,
                First_Name = employee.First_Name,
                Last_Name = employee.Last_Name,
                Gender = employee.Gender,
                PhotoPath = profilepicpath,
                Rank = employee.Rank,
                DispatchCycle_Id=currentcycleid
            };

            if (await userManager.IsInRoleAsync(user, "PIPD"))
                emp_view.PIPD=true;
            if (await userManager.IsInRoleAsync(user, "Procurement"))
                emp_view.Procurement=true;
            if (await userManager.IsInRoleAsync(user, "Travel"))
                emp_view.Travel=true;
            if (await userManager.IsInRoleAsync(user, "Division Head"))
                emp_view.Division_Head=true;
            if (await userManager.IsInRoleAsync(user, "Director"))
                emp_view.Director=true;
            if (await userManager.IsInRoleAsync(user, "CEO"))
                emp_view.CEO=true;
            if (await userManager.IsInRoleAsync(user, "Finance"))
                emp_view.Finance=true;

            
            emp_view=await GetTaskIndicators(emp_view);
            emp_view.SystemMessageContent=sysmessage;
            


            //Populate Output Link Types Default Values (Delete When Done!)
            /*
            var DB_Records = _wpOutputsRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records)
            {
                if(rec_set.WPOutputLinkType_Id==0)
                {
                    rec_set.WPOutputLinkType_Id=1;
                    _wpOutputsRepository.Update(rec_set);
                }
            }

            var DB_Records_1 = _wpOutputActivitiesRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records_1)
            {

                rec_set.MobilityLink=false;
                rec_set.ProcurementLink=false;
                rec_set.CommunicationLink=false;
                _wpOutputActivitiesRepository.Update(rec_set);
                
            }

            var DB_Records_2 = _wpMobilityRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records_2)
            {

                rec_set.ActivityType_Id=6;
                _wpMobilityRepository.Update(rec_set);
                
            }

            var DB_Records_3 = _wpCommunicationRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records_3)
            {

                rec_set.ActivityType_Id=14;
                _wpCommunicationRepository.Update(rec_set);
                
            }*/
            

            return View(emp_view);
        }


        public async Task<ActionResult> ProcurementProcessTaskList()
        {
            var user = await userManager.GetUserAsync(HttpContext.User);

            string profilepicpath = "";



            Employee employee = _employeeRepository.GetEmployeeByLoginIdentAndStaffNumber(user.Id, user.Staff_Number);

            if (employee.PhotoPath == null)
            {
                if (employee.Gender == 1)
                    profilepicpath = "/appdirectory/profilepics/male_null_profile.jpg";
                else
                    profilepicpath = "/appdirectory/profilepics/female_null_profile.jpg";
            }
            else
            {
                profilepicpath = "/appdirectory/profilepics/" + employee.Staff_Number + "/" + employee.PhotoPath;

            }

            EmployeeViewModel emp_view = new EmployeeViewModel
            {
                Id = employee.Id,
                IdentityUserId = employee.IdentityUserId,
                Staff_Number = employee.Staff_Number,
                Address_Street = employee.Address_Street,
                Address_City = employee.Address_City,
                Address_PostCode = employee.Address_PostCode,
                Address_State = employee.Address_State,
                RankStep = employee.RankStep,
                Country = employee.Country,
                Directorate_Id = employee.Directorate_Id,
                Department_Id = employee.Department_Id,
                //DOB=employee.DOB,
                DOB = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day),
                Email = employee.Email,
                First_Name = employee.First_Name,
                Last_Name = employee.Last_Name,
                Gender = employee.Gender,
                PhotoPath = profilepicpath,
                Rank = employee.Rank
            };

            if (await userManager.IsInRoleAsync(user, "PIPD"))
                emp_view.PIPD=true;
            if (await userManager.IsInRoleAsync(user, "Procurement"))
                emp_view.Procurement=true;
            if (await userManager.IsInRoleAsync(user, "Travel"))
                emp_view.Travel=true;
            if (await userManager.IsInRoleAsync(user, "Division Head"))
                emp_view.Division_Head=true;
            if (await userManager.IsInRoleAsync(user, "Director"))
                emp_view.Director=true;
            if (await userManager.IsInRoleAsync(user, "CEO"))
                emp_view.CEO=true;
            if (await userManager.IsInRoleAsync(user, "Finance"))
                emp_view.Finance=true;

            emp_view=await GetTaskIndicators(emp_view);
            
            PopulatePeriodType();

            return View(emp_view);
        }



        private void PopulatePeriodType()
        {


            var _recs =  _transPeriodRepository.GetAllRecords().ToList();

            List<CategoryViewModel> categories = new List<CategoryViewModel>();

            foreach (var rec in _recs)
            {
                if(rec.Record_Id!=8)
                {
                    CategoryViewModel srec = new CategoryViewModel
                    {
                            CategoryID = rec.Record_Id,
                            CategoryName = _lkupPeriodRepository.GetRecord(rec.Record_Id).Record_Name
                    };
                    categories.Add(srec);
                }
  
            }
            ViewData["periodtypes"] = categories.OrderBy(e => e.CategoryName).ToList();
            ViewData["defaultPeriodType"] = categories.OrderBy(e => e.CategoryName).First();

        }

        public async Task<ActionResult> InstitutionalProcurementPlanDraftList()
        {
            var user = await userManager.GetUserAsync(HttpContext.User);

            string profilepicpath = "";



            Employee employee = _employeeRepository.GetEmployeeByLoginIdentAndStaffNumber(user.Id, user.Staff_Number);

            if (employee.PhotoPath == null)
            {
                if (employee.Gender == 1)
                    profilepicpath = "/appdirectory/profilepics/male_null_profile.jpg";
                else
                    profilepicpath = "/appdirectory/profilepics/female_null_profile.jpg";
            }
            else
            {
                profilepicpath = "/appdirectory/profilepics/" + employee.Staff_Number + "/" + employee.PhotoPath;

            }

            EmployeeViewModel emp_view = new EmployeeViewModel
            {
                Id = employee.Id,
                IdentityUserId = employee.IdentityUserId,
                Staff_Number = employee.Staff_Number,
                Address_Street = employee.Address_Street,
                Address_City = employee.Address_City,
                Address_PostCode = employee.Address_PostCode,
                Address_State = employee.Address_State,
                RankStep = employee.RankStep,
                Country = employee.Country,
                Directorate_Id = employee.Directorate_Id,
                Department_Id = employee.Department_Id,
                //DOB=employee.DOB,
                DOB = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day),
                Email = employee.Email,
                First_Name = employee.First_Name,
                Last_Name = employee.Last_Name,
                Gender = employee.Gender,
                PhotoPath = profilepicpath,
                Rank = employee.Rank
            };

            if (await userManager.IsInRoleAsync(user, "PIPD"))
                emp_view.PIPD=true;
            if (await userManager.IsInRoleAsync(user, "Procurement"))
                emp_view.Procurement=true;
            if (await userManager.IsInRoleAsync(user, "Travel"))
                emp_view.Travel=true;
            if (await userManager.IsInRoleAsync(user, "Division Head"))
                emp_view.Division_Head=true;
            if (await userManager.IsInRoleAsync(user, "Director"))
                emp_view.Director=true;
            if (await userManager.IsInRoleAsync(user, "CEO"))
                emp_view.CEO=true;
            if (await userManager.IsInRoleAsync(user, "Finance"))
                emp_view.Finance=true;

            emp_view=await GetTaskIndicators(emp_view);
            
            PopulatePeriodType();

            return View(emp_view);
        }

        public async Task<ActionResult> InstitutionalProcurementPlanGrid(string cycleid, string periodid)
        {

            var user = await userManager.GetUserAsync(HttpContext.User);

            string profilepicpath = "";

            

            Employee employee = _employeeRepository.GetEmployeeByLoginIdentAndStaffNumber(user.Id, user.Staff_Number);
            if (employee.PhotoPath == null)
            {
                if (employee.Gender == 1)
                    profilepicpath = "/appdirectory/profilepics/male_null_profile.jpg";
                else
                    profilepicpath = "/appdirectory/profilepics/female_null_profile.jpg";
            }
            else
            {
                profilepicpath = "/appdirectory/profilepics/" + employee.Staff_Number + "/" + employee.PhotoPath;

            }

            // DateTime test = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day);

            EmployeeViewModel emp_view = new EmployeeViewModel
            {
                Id = employee.Id,
                IdentityUserId = employee.IdentityUserId,
                Staff_Number = employee.Staff_Number,
                Address_Street = employee.Address_Street,
                Address_City = employee.Address_City,
                Address_PostCode = employee.Address_PostCode,
                Address_State = employee.Address_State,
                RankStep = employee.RankStep,
                Country = employee.Country,
                Directorate_Id = employee.Directorate_Id,
                Department_Id = employee.Department_Id,
                // DOB=employee.DOB,
                DOB = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day),
                Email = employee.Email,
                First_Name = employee.First_Name,
                Last_Name = employee.Last_Name,
                Gender = employee.Gender,
                PhotoPath = profilepicpath,
                Rank = employee.Rank,
                ExistingPhotoPath = employee.PhotoPath,
                CurrentYear=DateTime.Now.Year.ToString(),
                DispatchCycle_Id=cycleid,
                DirectorateName=_strucDirectorateRepository.GetRecord(_strucDirStaffMappingRepository.GetRecordByEmployeeAndPrimaryDirectorate(employee.Id).Directorate_Id).Record_Name

            };

            Struc_DivStaffMapping chkrec=_strucDivStaffMappingRepository.GetRecordByEmployeeAndPrimaryDivision(employee.Id);

            if (chkrec==null)
            {
                return RedirectToAction("systemmessage", "nepadstaff");
            }

            if (await userManager.IsInRoleAsync(user, "PIPD"))
                emp_view.PIPD=true;
            if (await userManager.IsInRoleAsync(user, "Procurement"))
                emp_view.Procurement=true;
            if (await userManager.IsInRoleAsync(user, "Travel"))
                emp_view.Travel=true;
            if (await userManager.IsInRoleAsync(user, "Division Head"))
                emp_view.Division_Head=true;
            if (await userManager.IsInRoleAsync(user, "Director"))
                emp_view.Director=true;
            if (await userManager.IsInRoleAsync(user, "CEO"))
                emp_view.CEO=true;
            if (await userManager.IsInRoleAsync(user, "Finance"))
                emp_view.Finance=true;

            emp_view=await GetTaskIndicators(emp_view);


             WP_DispatchCycle currentcyclerec=_wpDispatchCycleRepository.GetRecord(cycleid);

            emp_view.InstitutionalRepPeriodIdent=periodid;

            if(currentcyclerec.Period_Id==8)
            {
                DateTime pstart=new DateTime(currentcyclerec.PeriodStartDate.Year, currentcyclerec.PeriodStartDate.Month, currentcyclerec.PeriodStartDate.Day);
                DateTime pend=new DateTime(currentcyclerec.PeriodEndDate.Year, currentcyclerec.PeriodEndDate.Month, currentcyclerec.PeriodEndDate.Day);
                emp_view.InstitutionalRepPeriod=pstart.Date.ToString("MMM d, yy") + " - "+ pend.Date.ToString("MMM d, yy");

            }
            else
            {
                emp_view.InstitutionalRepPeriod=_lkupPeriodRepository.GetRecord(Int32.Parse(periodid)).Record_Name;

            }

            emp_view.InstitutionalWPYear=_lkupFiscalYearRepository.GetRecord(currentcyclerec.FiscalYear_Id).Record_Name;

            return View(emp_view);

        }


        public async Task<ActionResult> InstitutionalProcurementPlanRangeGrid(string cycleid, string periodid)
        {

            var user = await userManager.GetUserAsync(HttpContext.User);

            string profilepicpath = "";

            

            Employee employee = _employeeRepository.GetEmployeeByLoginIdentAndStaffNumber(user.Id, user.Staff_Number);
            if (employee.PhotoPath == null)
            {
                if (employee.Gender == 1)
                    profilepicpath = "/appdirectory/profilepics/male_null_profile.jpg";
                else
                    profilepicpath = "/appdirectory/profilepics/female_null_profile.jpg";
            }
            else
            {
                profilepicpath = "/appdirectory/profilepics/" + employee.Staff_Number + "/" + employee.PhotoPath;

            }

            // DateTime test = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day);

            EmployeeViewModel emp_view = new EmployeeViewModel
            {
                Id = employee.Id,
                IdentityUserId = employee.IdentityUserId,
                Staff_Number = employee.Staff_Number,
                Address_Street = employee.Address_Street,
                Address_City = employee.Address_City,
                Address_PostCode = employee.Address_PostCode,
                Address_State = employee.Address_State,
                RankStep = employee.RankStep,
                Country = employee.Country,
                Directorate_Id = employee.Directorate_Id,
                Department_Id = employee.Department_Id,
                // DOB=employee.DOB,
                DOB = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day),
                Email = employee.Email,
                First_Name = employee.First_Name,
                Last_Name = employee.Last_Name,
                Gender = employee.Gender,
                PhotoPath = profilepicpath,
                Rank = employee.Rank,
                ExistingPhotoPath = employee.PhotoPath,
                CurrentYear=DateTime.Now.Year.ToString(),
                DispatchCycle_Id=cycleid,
                DirectorateName=_strucDirectorateRepository.GetRecord(_strucDirStaffMappingRepository.GetRecordByEmployeeAndPrimaryDirectorate(employee.Id).Directorate_Id).Record_Name

            };

            Struc_DivStaffMapping chkrec=_strucDivStaffMappingRepository.GetRecordByEmployeeAndPrimaryDivision(employee.Id);

            if (chkrec==null)
            {
                return RedirectToAction("systemmessage", "nepadstaff");
            }

            if (await userManager.IsInRoleAsync(user, "PIPD"))
                emp_view.PIPD=true;
            if (await userManager.IsInRoleAsync(user, "Procurement"))
                emp_view.Procurement=true;
            if (await userManager.IsInRoleAsync(user, "Travel"))
                emp_view.Travel=true;
            if (await userManager.IsInRoleAsync(user, "Division Head"))
                emp_view.Division_Head=true;
            if (await userManager.IsInRoleAsync(user, "Director"))
                emp_view.Director=true;
            if (await userManager.IsInRoleAsync(user, "CEO"))
                emp_view.CEO=true;
            if (await userManager.IsInRoleAsync(user, "Finance"))
                emp_view.Finance=true;

            emp_view=await GetTaskIndicators(emp_view);


             WP_DispatchCycle currentcyclerec=_wpDispatchCycleRepository.GetRecord(cycleid);

            emp_view.InstitutionalRepPeriodIdent=periodid;

            if(currentcyclerec.Period_Id==8)
            {
                DateTime pstart=new DateTime(currentcyclerec.PeriodStartDate.Year, currentcyclerec.PeriodStartDate.Month, currentcyclerec.PeriodStartDate.Day);
                DateTime pend=new DateTime(currentcyclerec.PeriodEndDate.Year, currentcyclerec.PeriodEndDate.Month, currentcyclerec.PeriodEndDate.Day);
                emp_view.InstitutionalRepPeriod=pstart.Date.ToString("MMM d, yy") + " - "+ pend.Date.ToString("MMM d, yy");

            }
            else
            {
                emp_view.InstitutionalRepPeriod=_lkupPeriodRepository.GetRecord(Int32.Parse(periodid)).Record_Name;

            }



            //Range Name
            string periodnameinst="";
            if(periodid=="8")
            {
                DateTime pstart=new DateTime(currentcyclerec.PeriodStartDate.Year, currentcyclerec.PeriodStartDate.Month, currentcyclerec.PeriodStartDate.Day);
                DateTime pend=new DateTime(currentcyclerec.PeriodEndDate.Year, currentcyclerec.PeriodEndDate.Month, currentcyclerec.PeriodEndDate.Day);
                periodnameinst=pstart.Date.ToString("MMM d, yy") + " - "+ pend.Date.ToString("MMM d, yy");

            }
            else
            {
                periodnameinst=_lkupPeriodRepository.GetRecord(Int32.Parse(periodid)).Record_Name;
            }



            string rangnameinst=periodnameinst+", "+_lkupFiscalYearRepository.GetRecord(currentcyclerec.FiscalYear_Id).Record_Name;
            string rangnameinstupper=rangnameinst.ToUpper();


            string rangnameinst_short="";
            if(periodid=="1")
                rangnameinst_short="Q1";
            else if (periodid=="2")
                rangnameinst_short="Q2";
            else if (periodid=="3")
                rangnameinst_short="Q3";
            else if (periodid=="4")
                rangnameinst_short="Q4";
            else if (periodid=="5")
                rangnameinst_short="Semester 1"; 
            else if (periodid=="6")
                rangnameinst_short="Semester 2";
            else if (periodid=="7")
                rangnameinst_short=_lkupFiscalYearRepository.GetRecord(currentcyclerec.FiscalYear_Id).Record_Name+ " (Annual)";
            else
                rangnameinst_short=_lkupFiscalYearRepository.GetRecord(currentcyclerec.FiscalYear_Id).Record_Name+ " ("+periodnameinst+")";



            emp_view.InstitutionalWPYear=_lkupFiscalYearRepository.GetRecord(currentcyclerec.FiscalYear_Id).Record_Name;
            emp_view.InstitutionalRepPeriodShort=rangnameinst_short;

            return View(emp_view);

        }

        public async Task<ActionResult> Index(string currentcycleid)
        {
            var user = await userManager.GetUserAsync(HttpContext.User);

            string profilepicpath = "";



            Employee employee = _employeeRepository.GetEmployeeByLoginIdentAndStaffNumber(user.Id, user.Staff_Number);

            if (employee.PhotoPath == null)
            {
                if (employee.Gender == 1)
                    profilepicpath = "/appdirectory/profilepics/male_null_profile.jpg";
                else
                    profilepicpath = "/appdirectory/profilepics/female_null_profile.jpg";
            }
            else
            {
                profilepicpath = "/appdirectory/profilepics/" + employee.Staff_Number + "/" + employee.PhotoPath;

            }

            EmployeeViewModel emp_view = new EmployeeViewModel
            {
                Id = employee.Id,
                IdentityUserId = employee.IdentityUserId,
                Staff_Number = employee.Staff_Number,
                Address_Street = employee.Address_Street,
                Address_City = employee.Address_City,
                Address_PostCode = employee.Address_PostCode,
                Address_State = employee.Address_State,
                RankStep = employee.RankStep,
                Country = employee.Country,
                Directorate_Id = employee.Directorate_Id,
                Department_Id = employee.Department_Id,
                //DOB=employee.DOB,
                DOB = new DateTime(employee.DOB.Year, employee.DOB.Month, employee.DOB.Day),
                Email = employee.Email,
                First_Name = employee.First_Name,
                Last_Name = employee.Last_Name,
                Gender = employee.Gender,
                PhotoPath = profilepicpath,
                Rank = employee.Rank,
                DispatchCycle_Id=currentcycleid
            };

            if (await userManager.IsInRoleAsync(user, "PIPD"))
                emp_view.PIPD=true;
            if (await userManager.IsInRoleAsync(user, "Procurement"))
                emp_view.Procurement=true;
            if (await userManager.IsInRoleAsync(user, "Travel"))
                emp_view.Travel=true;
            if (await userManager.IsInRoleAsync(user, "Division Head"))
                emp_view.Division_Head=true;
            if (await userManager.IsInRoleAsync(user, "Director"))
                emp_view.Director=true;
            if (await userManager.IsInRoleAsync(user, "CEO"))
                emp_view.CEO=true;
            if (await userManager.IsInRoleAsync(user, "Finance"))
                emp_view.Finance=true;

            
            emp_view=await GetTaskIndicators(emp_view);
            


            //Populate Output Link Types Default Values (Delete When Done!)
            /*
            var DB_Records = _wpOutputsRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records)
            {
                if(rec_set.WPOutputLinkType_Id==0)
                {
                    rec_set.WPOutputLinkType_Id=1;
                    _wpOutputsRepository.Update(rec_set);
                }
            }

            var DB_Records_1 = _wpOutputActivitiesRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records_1)
            {

                rec_set.MobilityLink=false;
                rec_set.ProcurementLink=false;
                rec_set.CommunicationLink=false;
                _wpOutputActivitiesRepository.Update(rec_set);
                
            }

            var DB_Records_2 = _wpMobilityRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records_2)
            {

                rec_set.ActivityType_Id=6;
                _wpMobilityRepository.Update(rec_set);
                
            }

            var DB_Records_3 = _wpCommunicationRepository.GetAllRecords().ToList();
            foreach (var rec_set in DB_Records_3)
            {

                rec_set.ActivityType_Id=14;
                _wpCommunicationRepository.Update(rec_set);
                
            }*/
            

            return View(emp_view);
        }

        public async Task<ActionResult> ProcurementProcessTaskInitiate(string procurementid, string taskid)
        {
           // WP_Outputs rec = _wpOutputsRepository.GetRecord(transid);

            WP_Procurement rec=_wpProcurementRepository.GetRecord(procurementid);
            var user = await userManager.GetUserAsync(HttpContext.User);

            WP_MainRecord mainrecord=_wpMainRecordRepository.GetRecord(rec.WPMainRecord_id);
            string periodinmain="";
            if(mainrecord.Period_Id==8)
            {
                DateTime pstart=new DateTime(mainrecord.PeriodStartDate.Year, mainrecord.PeriodStartDate.Month, mainrecord.PeriodStartDate.Day);
                DateTime pend=new DateTime(mainrecord.PeriodEndDate.Year, mainrecord.PeriodEndDate.Month, mainrecord.PeriodEndDate.Day);
                periodinmain=pstart.Date.ToString("MMMM dd, yyyy") + " - "+ pend.Date.ToString("MMMM dd, yyyy"); 

            }
            else
            {
                periodinmain=_lkupPeriodRepository.GetRecord(mainrecord.Period_Id).Record_Name;

            }  

           
            string approveauthority="";

            if(rec.WPProcurementCost<=15000)
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(5).Record_Name ;
            }
            else if(rec.WPProcurementCost>=15001 && rec.WPProcurementCost<=50000)
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(4).Record_Name ;
            }
            else if(rec.WPProcurementCost>=50001 && rec.WPProcurementCost<=100000)
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(3).Record_Name ;
            }
            else if(rec.WPProcurementCost>10000 )
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(2).Record_Name ;
            }

            string rtnval="";

            var f = new NumberFormatInfo {NumberGroupSeparator = " "};
              
            rtnval=rec.WPProcurementCost.ToString("N0", f);


            
            WP_OutputProcurementVMWindow model = new WP_OutputProcurementVMWindow
            {
                Transaction_IdOPVMMain=rec.Transaction_Id,
                WPMainRecord_idOPVMMain=rec.WPMainRecord_id,
                WPOutput_IdOPVMMain=rec.WPOutput_Id,
                Employee_IdOPVMMain = user.Employee_Id,
                FiscalYear_IdOPVMMain=rec.FiscalYear_Id,
                Period_IdOPVMMain =rec.Period_Id,
                Project_IdOPVMMain=rec.Project_Id,
                WPProcurement_DescriptionOPVMMain=rec.WPProcurement_Description+ ". Procurement Cost = (USD "+rtnval+")",
                WPProcurement_ApprovalAuthorityOPVMMain=approveauthority,
                MicroProcurement=rec.MicroProcurement,
                FisYearOPVMMain=_lkupFiscalYearRepository.GetRecord(rec.FiscalYear_Id).Record_Name

            };

            WP_ProcurementProcess fetchedprocurementprocess=_wpProcurementProcessRepository.GetRecordByProcurementId(model.Transaction_IdOPVMMain);

            if(fetchedprocurementprocess!=null)
            {
                model.SelectionMethod_Id=fetchedprocurementprocess.ProcurementSelectionMethod_Id;
            }

            //Selected Employees
            List<DropDownListViewModel> collection_recs = new List<DropDownListViewModel>();

            var DB_Recs =  _wpProcurementWorkLoadAssignmentRepository.GetRecordsByProcurementId(procurementid);

            int _count =  DB_Recs.Count();

            if (_count > 0)
            {
                foreach (var recordset in DB_Recs)
                {
                    Employee emp=_employeeRepository.GetEmployee(recordset.Employee_Id);
                   
                    DropDownListViewModel srec = new DropDownListViewModel
                    {
                            DropDown_IntId = recordset.Employee_Id,
                            DropDown_Name = emp.First_Name+" "+emp.Last_Name
                    };
                    // EmployeeDropDownViewModel me = DB_Employees[_count];
                    collection_recs.Add(srec);
                }
            }

            model.SelectedEmployees=collection_recs;

            WP_Tasks taskrecord=_wpTasksRepository.GetRecord(taskid);

            if(taskrecord!=null)
            {
                if(taskrecord.TaskNotes==null)
                {
                    model.TaskNoteToBeForwarded="";
                }
                else
                {
                    model.TaskNoteToBeForwarded=taskrecord.TaskNotes;
                }
                                 
            }

           // PopulateProcurementProcessSteps();


            return PartialView("_ProcurementProcessTaskInitiate", model);
        }


        public async Task<ActionResult> ProcurementProgrammeSubmitDocs(string procurementid, string taskid)
        {
           // WP_Outputs rec = _wpOutputsRepository.GetRecord(transid);

            WP_Procurement rec=_wpProcurementRepository.GetRecord(procurementid);
            WP_Outputs outputrec=_wpOutputsRepository.GetRecord(rec.WPOutput_Id);
            var user = await userManager.GetUserAsync(HttpContext.User);

            WP_MainRecord mainrecord=_wpMainRecordRepository.GetRecord(rec.WPMainRecord_id);
            string periodinmain="";
            if(mainrecord.Period_Id==8)
            {
                DateTime pstart=new DateTime(mainrecord.PeriodStartDate.Year, mainrecord.PeriodStartDate.Month, mainrecord.PeriodStartDate.Day);
                DateTime pend=new DateTime(mainrecord.PeriodEndDate.Year, mainrecord.PeriodEndDate.Month, mainrecord.PeriodEndDate.Day);
                periodinmain=pstart.Date.ToString("MMMM dd, yyyy") + " - "+ pend.Date.ToString("MMMM dd, yyyy"); 

            }
            else
            {
                periodinmain=_lkupPeriodRepository.GetRecord(mainrecord.Period_Id).Record_Name;

            }  

           
            string approveauthority="";

            if(rec.WPProcurementCost<=15000)
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(5).Record_Name ;
            }
            else if(rec.WPProcurementCost>=15001 && rec.WPProcurementCost<=50000)
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(4).Record_Name ;
            }
            else if(rec.WPProcurementCost>=50001 && rec.WPProcurementCost<=100000)
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(3).Record_Name ;
            }
            else if(rec.WPProcurementCost>10000 )
            {
                approveauthority=_lkupProcurementApprovalAuthorityRepository.GetRecord(2).Record_Name ;
            }

            string rtnval="";

            var f = new NumberFormatInfo {NumberGroupSeparator = " "};
              
            rtnval=rec.WPProcurementCost.ToString("N0", f);


            
            WP_OutputProcurementVMWindow model = new WP_OutputProcurementVMWindow
            {
                Transaction_IdOPVMMain=rec.Transaction_Id,
                WPMainRecord_idOPVMMain=rec.WPMainRecord_id,
                WPOutput_IdOPVMMain=rec.WPOutput_Id,
                Employee_IdOPVMMain = user.Employee_Id,
                FiscalYear_IdOPVMMain=rec.FiscalYear_Id,
                Period_IdOPVMMain =rec.Period_Id,
                Project_IdOPVMMain=rec.Project_Id,
                WPProcurement_DescriptionOPVMMain=rec.WPProcurement_Description+ ". Procurement Cost = (USD "+rtnval+")",
                WPProcurement_ApprovalAuthorityOPVMMain=approveauthority,
                SAP_WBS=outputrec.WPSAP_WBS,
                SAP_PR=rec.WPSAP_PR,
                SAP_PO=rec.WPSAP_PO,
                FisYearOPVMMain=_lkupFiscalYearRepository.GetRecord(rec.FiscalYear_Id).Record_Name

            };

            //Selected Employees
            List<ProcurementStepListViewModel> collection_recs = new List<ProcurementStepListViewModel>();

            var DB_Recs =  _wpProcurementProcessStepsRepository.GetRecordsByProcurementId(procurementid);

            int _count =  DB_Recs.Count();

            if (_count > 0)
            {
                foreach (var recordset in DB_Recs)
                {
                    
                    DateTime planneddate=new DateTime(recordset.WPPlannedDate.Year, recordset.WPPlannedDate.Month, recordset.WPPlannedDate.Day);
                    ProcurementStepListViewModel srec = new ProcurementStepListViewModel
                    {
                            Transaction_IdVM = recordset.Transaction_Id,
                            StepNumberVM=recordset.WPStepNumber,
                            StepNameVM = "Step "+recordset.WPStepNumber.ToString(),
                            StepActionDescriptionVM=_lkupProcurementProcessStepsRepository.GetRecord(recordset.WPStepType_Id).Record_Name,
                            StepPlannedDateVM=planneddate.ToString("dd/MM/yyyy"),
                            StepStatusVM=recordset.WPStep_Status
                    };
                    // EmployeeDropDownViewModel me = DB_Employees[_count]; .OrderBy(e => e.CategoryName).ToList()
                    collection_recs.Add(srec);
                }
            }

            collection_recs=collection_recs.OrderBy(e => e.StepNumberVM).ToList();

            model.ProcurementSteps=collection_recs;

            WP_Tasks taskrecord=_wpTasksRepository.GetRecord(taskid);

            if(taskrecord!=null)
            {
                if(taskrecord.TaskNotes==null)
                {
                    model.TaskNoteToBeForwarded="";
                }
                else
                {
                    model.TaskNoteToBeForwarded=taskrecord.TaskNotes;
                }
                                 
            }


            return PartialView("_ProcurementProgrammeSubmitDocs", model);
        }

        public async Task<EmployeeViewModel> GetTaskIndicators(EmployeeViewModel inputmodel)
        {
            var user = await userManager.GetUserAsync(HttpContext.User);
            Employee emp=_employeeRepository.GetEmployee(user.Employee_Id);

            int dirid=_strucDirStaffMappingRepository.GetRecordByEmployeeAndPrimaryDirectorate(user.Employee_Id).Directorate_Id;
            int divid=_strucDivStaffMappingRepository.GetRecordByEmployeeAndPrimaryDivision(user.Employee_Id).Division_Id;

            Struc_Division division=_strucDivisionRepository.GetRecord(divid);
            Struc_Directorate directorate=_strucDirectorateRepository.GetRecord(dirid);

            int maindivisiontask=0;
            int divisionprocurementtask=0;
            int divisionprocurementtask1=0;
            int divisionworkplantask=0;
            int divisionheadworkplantask=0;

            int oceoheadworkplantask=0;
            int directorateheadworkplantask=0;


            int procurementcategorymain=0;
            int procurementprocessing=0;

             //PIPD Strategic Alignment
            int strategicalignworkplantask=0;

             //Financial Strategic Alignment
            int financealignworkplantask=0;

             //Procurement Strategic Alignment
            int procurementalignworkplantask=0;

            //Mobility Strategic Alignment
            int mobilityalignworkplantask=0;

            //TOTAL
            int taskstotal=0;

           var _user = await userManager.GetUserAsync(HttpContext.User);
            //var usersOfRolePIPD = await userManager.GetUsersInRoleAsync("PIPD");
            var isInRolePIPD = await userManager.IsInRoleAsync(_user, "PIPD");
            if(isInRolePIPD)
            {
                var AllPIPDStraAlignWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusPIPDStrategicAlign("Workplan", "PIPD Programme Development Division", "Active", "Programme Innovation and Planning").ToList();
                strategicalignworkplantask=AllPIPDStraAlignWorkplanTasks_DB.Count();
            }

            var isInRoleFinance= await userManager.IsInRoleAsync(_user, "Finance");
            if(isInRoleFinance)
            {
                var AllFinanceAlignWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDOOFinanceAlign("Workplan", "DOO Finance Division", "Active", "Finance").ToList();
                financealignworkplantask=AllFinanceAlignWorkplanTasks_DB.Count();
            }

            var isInRoleProcurement= await userManager.IsInRoleAsync(_user, "Procurement");
            if(isInRoleProcurement)
            {
                var AllProcurementAlignWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDOOProcurementAlign("Workplan", "DOO Procurement Division", "Active", "Procurement").ToList();
                procurementalignworkplantask=AllProcurementAlignWorkplanTasks_DB.Count();
            }

            var isInRoleTravel= await userManager.IsInRoleAsync(_user, "Travel");
            if(isInRoleTravel)
            {
                var AllMobilityAlignWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDOOMobilityAlign("Workplan", "DOO Administration Unit", "Active", "Mobility").ToList();
                mobilityalignworkplantask=AllMobilityAlignWorkplanTasks_DB.Count();
            }




            if (await userManager.IsInRoleAsync(user, "CEO") && await userManager.IsInRoleAsync(user, "Director"))
            {
                //*******DIRECTORATE TASKS*************

                 //OCEO Head Workplan Specific Tasks
                var AllOCEOHeadWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDeptTypeAndStatusOCEOHead("Workplan", dirid,  "Programme OCEO", "Active",  "Bureau of the CEO").ToList();
                oceoheadworkplantask=AllOCEOHeadWorkplanTasks_DB.Count(); 
             
                 //Directorate Head Workplan Specific Tasks
                var AllDirectorateHeadWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDeptTypeAndStatusDirectorateHead("Workplan", dirid,  "Programme Directorate", "Active",  directorate.Record_Name).ToList();
                directorateheadworkplantask=AllDirectorateHeadWorkplanTasks_DB.Count(); 


                //*******DIVISION TASKS*************
                //Division Procurement Tasks
                var AllDivisionProcurementTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivision("Procurement", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                divisionprocurementtask=AllDivisionProcurementTasks_DB.Count();//Check before you count

                


                //Division Head Workplan Specific Tasks
                var AllDivisionHeadWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivisionHead("Workplan", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                divisionheadworkplantask=AllDivisionHeadWorkplanTasks_DB.Count(); 

                divisionworkplantask=divisionheadworkplantask+directorateheadworkplantask+oceoheadworkplantask+strategicalignworkplantask+financealignworkplantask+procurementalignworkplantask+mobilityalignworkplantask;//Keep adding here //Division (OoD) tasks plus directors tasks//Division (OCEO) tasks plus Head of OCEO tasks

                maindivisiontask=divisionprocurementtask+divisionworkplantask;


                //******PROCUREMENT TASKS**********
                var DB_ProcurementActive=_wpProcurementWorkLoadAssignmentRepository.GetRecordsByEmployeeIdAndStatus(user.Employee_Id, "Active").ToList();
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurement=_wpTasksRepository.GetRecordByCategoryReferenceIdDirDivDeptTypeAndStatus("Procurement",record.WPProcurement_Id, dirid, divid, "Procurement Division", "Active");

                    if(procurement!=null)
                        procurementcategorymain=procurementcategorymain+1;

                }

                

                //Procurement Planning


                //Procurement Processing
                
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurementprocessingrec=_wpTasksRepository.GetRecordBySubcategory1ReferenceIdDirDivDeptTypeAndStatus("Procurement Process",record.WPProcurement_Id, dirid, divid, "Procurement Division",   "Active");

                    if(procurementprocessingrec!=null)
                        procurementprocessing=procurementprocessing+1;

                }

                //Procurement Contracting

                //Procurement Evaluation

                



                //**************UPDATE MODEL*************

                //Division
                if(maindivisiontask==0)
                    inputmodel.ProgrammeCategoryMain="";
                else
                    inputmodel.ProgrammeCategoryMain=maindivisiontask.ToString();

                if(divisionprocurementtask==0)
                    inputmodel.ProcurementTasksforProgrammeDept="";
                else
                    inputmodel.ProcurementTasksforProgrammeDept=divisionprocurementtask.ToString();

                if(divisionworkplantask==0)
                    inputmodel.WorkplanTasksforProgrammeDept="";
                else
                    inputmodel.WorkplanTasksforProgrammeDept=divisionworkplantask.ToString();



                //Procurement
                if(procurementcategorymain==0)
                    inputmodel.ProcurementCategoryMain="";
                else
                    inputmodel.ProcurementCategoryMain=procurementcategorymain.ToString();

                
                if(procurementprocessing==0)
                    inputmodel.ProcurementProcessingforProcurementDept="";
                else
                    inputmodel.ProcurementProcessingforProcurementDept=procurementprocessing.ToString();

                taskstotal=maindivisiontask+procurementcategorymain;
             
                if(taskstotal==0)
                    inputmodel.TaskTotalMain="";
                else
                    inputmodel.TaskTotalMain=taskstotal.ToString();


                //********INDICATORS FILTERING***********
                inputmodel.IdentityUserId=emp.IdentityUserId;
                inputmodel.SysAdminIndicator="";
                inputmodel.OCEOIndicator=directorate.Record_Name;
                inputmodel.DirectorIndicator="";
                inputmodel.DivisionHeadIndicator="";
                inputmodel.DivisionIndicator=division.Record_Name;
                inputmodel.NEPADStaffIndicator=emp.IdentityUserId;
                inputmodel.PIPDIndicator="";
                inputmodel.ERPIndicator="";
                inputmodel.ProcurementIndicator="";
                inputmodel.FinanceIndicator="";
                inputmodel.AUDAAdminIndicator="";
            } 
            else if (await userManager.IsInRoleAsync(user, "Director"))
            {
                //*******DIRECTORATE TASKS*************
             
                 //Directorate Head Workplan Specific Tasks
                var AllDirectorateHeadWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDeptTypeAndStatusDirectorateHead("Workplan", dirid,  "Programme Directorate", "Active",  directorate.Record_Name).ToList();
                directorateheadworkplantask=AllDirectorateHeadWorkplanTasks_DB.Count(); 


                //*******DIVISION TASKS*************
                //Division Procurement Tasks
                var AllDivisionProcurementTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivision("Procurement", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                divisionprocurementtask=AllDivisionProcurementTasks_DB.Count();//Check before you count

                


                //Division Head Workplan Specific Tasks
                var AllDivisionHeadWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivisionHead("Workplan", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                divisionheadworkplantask=AllDivisionHeadWorkplanTasks_DB.Count(); 

                divisionworkplantask=divisionheadworkplantask+directorateheadworkplantask+strategicalignworkplantask+financealignworkplantask+procurementalignworkplantask+mobilityalignworkplantask;//Keep adding here //Division (OoD) tasks plus directors tasks

                maindivisiontask=divisionprocurementtask+divisionworkplantask;


                //******PROCUREMENT TASKS**********
                var DB_ProcurementActive=_wpProcurementWorkLoadAssignmentRepository.GetRecordsByEmployeeIdAndStatus(user.Employee_Id, "Active").ToList();
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurement=_wpTasksRepository.GetRecordByCategoryReferenceIdDirDivDeptTypeAndStatus("Procurement",record.WPProcurement_Id, dirid, divid, "Procurement Division", "Active");

                    if(procurement!=null)
                        procurementcategorymain=procurementcategorymain+1;

                }

                

                //Procurement Planning


                //Procurement Processing
                
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurementprocessingrec=_wpTasksRepository.GetRecordBySubcategory1ReferenceIdDirDivDeptTypeAndStatus("Procurement Process",record.WPProcurement_Id, dirid, divid, "Procurement Division",   "Active");

                    if(procurementprocessingrec!=null)
                        procurementprocessing=procurementprocessing+1;

                }

                //Procurement Contracting

                //Procurement Evaluation

                



                //**************UPDATE MODEL*************

                //Division
                if(maindivisiontask==0)
                    inputmodel.ProgrammeCategoryMain="";
                else
                    inputmodel.ProgrammeCategoryMain=maindivisiontask.ToString();

                if(divisionprocurementtask==0)
                    inputmodel.ProcurementTasksforProgrammeDept="";
                else
                    inputmodel.ProcurementTasksforProgrammeDept=divisionprocurementtask.ToString();

                if(divisionworkplantask==0)
                    inputmodel.WorkplanTasksforProgrammeDept="";
                else
                    inputmodel.WorkplanTasksforProgrammeDept=divisionworkplantask.ToString();



                //Procurement
                if(procurementcategorymain==0)
                    inputmodel.ProcurementCategoryMain="";
                else
                    inputmodel.ProcurementCategoryMain=procurementcategorymain.ToString();

                
                if(procurementprocessing==0)
                    inputmodel.ProcurementProcessingforProcurementDept="";
                else
                    inputmodel.ProcurementProcessingforProcurementDept=procurementprocessing.ToString();

                taskstotal=maindivisiontask+procurementcategorymain;
             
                if(taskstotal==0)
                    inputmodel.TaskTotalMain="";
                else
                    inputmodel.TaskTotalMain=taskstotal.ToString();


                //********INDICATORS FILTERING***********
                inputmodel.IdentityUserId=emp.IdentityUserId;
                inputmodel.SysAdminIndicator="";
                inputmodel.OCEOIndicator="";
                inputmodel.DirectorIndicator=directorate.Record_Name;
                inputmodel.DivisionHeadIndicator="";
                inputmodel.DivisionIndicator=division.Record_Name;
                inputmodel.NEPADStaffIndicator=emp.IdentityUserId;
                inputmodel.PIPDIndicator="";
                inputmodel.ERPIndicator="";
                inputmodel.ProcurementIndicator="";
                inputmodel.FinanceIndicator="";
                inputmodel.AUDAAdminIndicator="";

            }
            else if (await userManager.IsInRoleAsync(user, "Division Head"))
            {
                //*******DIVISION TASKS*************
                //Division Procurement Tasks
                var AllDivisionProcurementTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivision("Procurement", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                
                divisionprocurementtask=AllDivisionProcurementTasks_DB.Count();//Check before you count

                var AllDivisionProcurementTasks_DB1=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivision("Procurement", dirid, divid, "Programme Division", "Active", null).ToList();
                divisionprocurementtask1=AllDivisionProcurementTasks_DB1.Count();
              
               
   

                


                //Division Head Workplan Specific Tasks
                var AllDivisionHeadWorkplanTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivisionHead("Workplan", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                divisionheadworkplantask=AllDivisionHeadWorkplanTasks_DB.Count(); 

                divisionworkplantask=divisionheadworkplantask+strategicalignworkplantask+financealignworkplantask+procurementalignworkplantask+mobilityalignworkplantask;//Keep adding here

                maindivisiontask=divisionprocurementtask+divisionworkplantask;

                procurementcategorymain=procurementcategorymain+ divisionprocurementtask1;


                //******PROCUREMENT TASKS**********
                var DB_ProcurementActive=_wpProcurementWorkLoadAssignmentRepository.GetRecordsByEmployeeIdAndStatus(user.Employee_Id, "Active").ToList();
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurement=_wpTasksRepository.GetRecordByCategoryReferenceIdDirDivDeptTypeAndStatus("Procurement",record.WPProcurement_Id, dirid, divid, "Procurement Division", "Active");

                    if(procurement!=null)
                        procurementcategorymain=procurementcategorymain+1;

                }

                

                //Procurement Planning


                //Procurement Processing

                
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurementprocessingrec=_wpTasksRepository.GetRecordBySubcategory1ReferenceIdDirDivDeptTypeAndStatus("Procurement Process",record.WPProcurement_Id, dirid, divid, "Procurement Division",   "Active");

                    if(procurementprocessingrec!=null)
                        procurementprocessing=procurementprocessing+1;

                }

                //Procurement Contracting

                //Procurement Evaluation

                

                

                //**************UPDATE MODEL*************

                //Division
                if(maindivisiontask==0)
                    inputmodel.ProgrammeCategoryMain="";
                else
                    inputmodel.ProgrammeCategoryMain=maindivisiontask.ToString();

                if(divisionprocurementtask==0)
                    inputmodel.ProcurementTasksforProgrammeDept="";
                else
                    inputmodel.ProcurementTasksforProgrammeDept=divisionprocurementtask.ToString();

                if(divisionworkplantask==0)
                    inputmodel.WorkplanTasksforProgrammeDept="";
                else
                    inputmodel.WorkplanTasksforProgrammeDept=divisionworkplantask.ToString();



                //Procurement
                if(procurementcategorymain==0)
                    inputmodel.ProcurementCategoryMain="";
                else
                    inputmodel.ProcurementCategoryMain=procurementcategorymain.ToString();

                
                if(procurementprocessing==0)
                    inputmodel.ProcurementProcessingforProcurementDept="";
                else
                    inputmodel.ProcurementProcessingforProcurementDept=procurementprocessing.ToString();


                taskstotal=maindivisiontask+procurementcategorymain;
             
                if(taskstotal==0)
                    inputmodel.TaskTotalMain="";
                else
                    inputmodel.TaskTotalMain=taskstotal.ToString();


                //********INDICATORS FILTERING***********
                inputmodel.IdentityUserId=emp.IdentityUserId;
                inputmodel.SysAdminIndicator="";
                inputmodel.OCEOIndicator="";
                inputmodel.DirectorIndicator="";
                inputmodel.DivisionHeadIndicator=division.Record_Name;
                inputmodel.DivisionIndicator=division.Record_Name;
                inputmodel.NEPADStaffIndicator=emp.IdentityUserId;
                inputmodel.PIPDIndicator="";
                inputmodel.ERPIndicator="";
                inputmodel.ProcurementIndicator="";
                inputmodel.FinanceIndicator="";
                inputmodel.AUDAAdminIndicator="";


            }
            else
            {

                //*******DIVISION TASKS*************
                //Division Procurement Tasks
                var AllDivisionProcurementTasks_DB=_wpTasksRepository.GetRecordsByCategoryDirDivDeptTypeAndStatusDivision("Procurement", dirid, divid, "Programme Division", "Active", division.Record_Name).ToList();
                divisionprocurementtask=AllDivisionProcurementTasks_DB.Count();//Check before you count


                //Keep adding here

                maindivisiontask=divisionprocurementtask+divisionworkplantask;


                //******PROCUREMENT TASKS**********
                var DB_ProcurementActive=_wpProcurementWorkLoadAssignmentRepository.GetRecordsByEmployeeIdAndStatus(user.Employee_Id, "Active").ToList();
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurement=_wpTasksRepository.GetRecordByCategoryReferenceIdDirDivDeptTypeAndStatus("Procurement",record.WPProcurement_Id, dirid, divid, "Procurement Division", "Active");

                    if(procurement!=null)
                        procurementcategorymain=procurementcategorymain+1;

                }

                

                //Procurement Planning


                //Procurement Processing
                
                //Rework this check...
                foreach(var record in DB_ProcurementActive)
                {
                    WP_Tasks procurementprocessingrec=_wpTasksRepository.GetRecordBySubcategory1ReferenceIdDirDivDeptTypeAndStatus("Procurement Process",record.WPProcurement_Id, dirid, divid, "Procurement Division",   "Active");

                    if(procurementprocessingrec!=null)
                        procurementprocessing=procurementprocessing+1;

                }

                //Procurement Contracting

                //Procurement Evaluation

                



                //**************UPDATE MODEL*************

                //Division
                if(maindivisiontask==0)
                    inputmodel.ProgrammeCategoryMain="";
                else
                    inputmodel.ProgrammeCategoryMain=maindivisiontask.ToString();

                if(divisionprocurementtask==0)
                    inputmodel.ProcurementTasksforProgrammeDept="";
                else
                    inputmodel.ProcurementTasksforProgrammeDept=divisionprocurementtask.ToString();

                if(divisionworkplantask==0)
                    inputmodel.WorkplanTasksforProgrammeDept="";
                else
                    inputmodel.WorkplanTasksforProgrammeDept=divisionworkplantask.ToString();



                //Procurement
                if(procurementcategorymain==0)
                    inputmodel.ProcurementCategoryMain="";
                else
                    inputmodel.ProcurementCategoryMain=procurementcategorymain.ToString();

                
                if(procurementprocessing==0)
                    inputmodel.ProcurementProcessingforProcurementDept="";
                else
                    inputmodel.ProcurementProcessingforProcurementDept=procurementprocessing.ToString();

                taskstotal=maindivisiontask+procurementcategorymain;
             
                if(taskstotal==0)
                    inputmodel.TaskTotalMain="";
                else
                    inputmodel.TaskTotalMain=taskstotal.ToString();


                //********INDICATORS FILTERING***********
                inputmodel.IdentityUserId=emp.IdentityUserId;
                inputmodel.SysAdminIndicator="";
                inputmodel.OCEOIndicator="";
                inputmodel.DirectorIndicator="";
                inputmodel.DivisionHeadIndicator="";
                inputmodel.DivisionIndicator=division.Record_Name;
                inputmodel.NEPADStaffIndicator=emp.IdentityUserId;
                inputmodel.PIPDIndicator="";
                inputmodel.ERPIndicator="";
                inputmodel.ProcurementIndicator="";
                inputmodel.FinanceIndicator="";
                inputmodel.AUDAAdminIndicator="";

            }
            

       


            return inputmodel;

        }

        
        


    }
}