using System.Linq;
using Abp;
using Abp.Authorization;
using Abp.Authorization.Roles;
using Abp.Authorization.Users;
using Abp.MultiTenancy;
using Abp.Notifications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.EntityFrameworkCore;
using GRC.Notifications;
using Castle.MicroKernel.Registration;
using GRC.RiskManagement;
using System.Collections.Generic;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Http;
using System;

namespace GRC.Migrations.Seed.Tenants
{
    public class TenantRoleAndUserBuilder
    {
        private readonly GRCDbContext _context;
        private readonly int _tenantId;

        public TenantRoleAndUserBuilder(GRCDbContext context, int tenantId)
        {
            _context = context;
            _tenantId = tenantId;
        }

        public void Create()
        {
            CreateRolesAndUsers();
        }



        private void CreateRolesAndUsers()
        {
            //Admin role

            var adminRole = _context.Roles.IgnoreQueryFilters().FirstOrDefault(r => r.TenantId == _tenantId && r.Name == StaticRoleNames.Tenants.Admin);
            if (adminRole == null)
            {
                adminRole = _context.Roles.Add(new Role(_tenantId, StaticRoleNames.Tenants.Admin, StaticRoleNames.Tenants.Admin) { IsStatic = true }).Entity;
                _context.SaveChanges();
            }

            //User role

            var userRole = _context.Roles.IgnoreQueryFilters().FirstOrDefault(r => r.TenantId == _tenantId && r.Name == StaticRoleNames.Tenants.User);
            if (userRole == null)
            {
                _context.Roles.Add(new Role(_tenantId, StaticRoleNames.Tenants.User, StaticRoleNames.Tenants.User) { IsStatic = true, IsDefault = true });
                _context.SaveChanges();
            }

            //admin user

            var adminUser = _context.Users.IgnoreQueryFilters().FirstOrDefault(u => u.TenantId == _tenantId && u.UserName == AbpUserBase.AdminUserName);
            if (adminUser == null)
            {
                adminUser = User.CreateTenantAdminUser(_tenantId, "admin@defaulttenant.com");
                adminUser.Password = new PasswordHasher<User>(new OptionsWrapper<PasswordHasherOptions>(new PasswordHasherOptions())).HashPassword(adminUser, "123qwe");
                adminUser.IsEmailConfirmed = true;
                adminUser.ShouldChangePasswordOnNextLogin = false;
                adminUser.IsActive = true;

                _context.Users.Add(adminUser);
                _context.SaveChanges();

                //Assign Admin role to admin user
                _context.UserRoles.Add(new UserRole(_tenantId, adminUser.Id, adminRole.Id));
                _context.SaveChanges();

                //User account of admin user
                if (_tenantId == 1)
                {
                    _context.UserAccounts.Add(new UserAccount
                    {
                        TenantId = _tenantId,
                        UserId = adminUser.Id,
                        UserName = AbpUserBase.AdminUserName,
                        EmailAddress = adminUser.EmailAddress
                    });
                    _context.SaveChanges();
                }

                //Notification subscription
                _context.NotificationSubscriptions.Add(new NotificationSubscriptionInfo(SequentialGuidGenerator.Instance.Create(), _tenantId, adminUser.Id, AppNotificationNames.NewUserRegistered));
                _context.SaveChanges();
            }
        }
    }


    public class TenantSetupBuilder
    {
        private readonly GRCDbContext _context;
       
        public TenantSetupBuilder(GRCDbContext context)
        {
           
            _context = context;
           
        }

        public void Create()
        {
            var tenant = _context.Tenants.OrderByDescending(c => c.Id).FirstOrDefault();
            var user = _context.Users.OrderByDescending(c => c.Id).FirstOrDefault();

            var oU = _context.OrganizationUnits.OrderByDescending(c => c.Id).FirstOrDefault();

            CreateRiskAppetite(_context.AbpSession.TenantId, oU.Id);
        }


        public void CreateRiskAppetite(int? _tenantId,long oUId)
        {

            var checkRiskType = _context.RiskTypes.IgnoreQueryFilters().FirstOrDefault(u => u.TenantId == _tenantId && u.OrganizationUnitId == oUId);

            if (checkRiskType == null)
            {
                // Risk Type ///////////////////////////////
                var RiskType = new List<RiskType>();

                var riskType = new RiskType
                {
                    Title = "Strategic Risk",
                    Description = "Risks related to achieving long-term objectives and the alignment of business strategies with goals.",
                    IsStatic = true,
                    TenantId = _tenantId,
                    OrganizationUnitId= oUId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Strongly prefers stability, avoiding significant strategic risks, and maintaining a conservative approach to business strategies to ensure long-term objectives are met with minimal deviation",
                    LowAppetiteExample = "A well-established financial institution remains focused on conservative investment strategies, avoiding high-risk ventures.",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers stability but is open to cautiously exploring new strategic opportunities, ensuring that risk mitigation strategies align with the organization's long-term goals.",
                    LowMediumAppetiteExample = "An automotive manufacturer cautiously explores diversification into electric vehicle production while maintaining a strong risk mitigation strategy.",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing strategic risks before pursuing new opportunities, with a commitment to risk management that aligns with the organization's long-term objectives.",
                    ModerateAppetiteExample = "A technology company expands into new markets through acquisitions, conducting a thorough strategic risk analysis to ensure alignment with long-term goals.",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue strategic growth opportunities while maintaining comprehensive risk assessment and mitigation strategies that align with the organization's long-term objectives.",
                    ModerateHighAppetiteExample = "A global retail giant aggressively expands into e-commerce and international markets, with a robust strategic risk management framework to ensure alignment with long-term goals.",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial strategic risks to aggressively pursue transformative opportunities that align with long-term objectives, prioritizing potential high returns while managing associated risks.",
                    HighAppetiteExample = "A pharmaceutical company takes high strategic risks by investing heavily in research and development for groundbreaking therapies that align with its long-term mission and goals."
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Willing to accept only minimal strategic risk, prioritizing stability over innovation.\r\n",
                        Quantitative = "Quantitative: Accepts no more than a 0% variation in annual revenue due to strategic initiatives.\r\n",
                        RiskTypeId = riskType.Id
                    });

                //2
                riskType.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to withstand moderate strategic uncertainties with a focus on stable growth.\r\n",
                         Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                         RiskTypeId = riskType.Id
                     });

                //3
                riskType.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate strategic risks while actively managing potential challenges.\r\n",
                        Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                        RiskTypeId = riskType.Id
                    });

                //4
                riskType.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Strongly motivated to pursue strategic innovation while maintaining comprehensive risk management.\r\n",
                        Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                        RiskTypeId = riskType.Id
                    });

                //5
                riskType.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts substantial strategic risks to aggressively innovate and disrupt.\r\n",
                        Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                        RiskTypeId = riskType.Id
                    });

                // RiskType Example

                //1
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Market Entry Risk: Entering a new international market with uncertainty.",
                       RiskTypeId = riskType.Id
                   });


                //2
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Product Launch Risk: New product failing to gain market acceptance.",
                       RiskTypeId = riskType.Id
                   });


                //3
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Competitive Risk: Losing market share due to increased competition.",
                       RiskTypeId = riskType.Id
                   });


                //4
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Technological Disruption Risk: Emerging technology making current products obsolete.",
                       RiskTypeId = riskType.Id
                   });


                //5
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "New Technology Adoption Risk: Failing to adopt disruptive technologies in a timely manner.",
                       RiskTypeId = riskType.Id
                   });


                //6
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Brand Dilution Risk: Overextending the brand into unrelated markets, diluting brand value.",
                       RiskTypeId = riskType.Id
                   });

                //7
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Market Saturation Risk: Market becoming saturated with competitors, limiting growth opportunities.",
                       RiskTypeId = riskType.Id
                   });

                //8
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Regulatory Uncertainty Risk: Unclear or changing regulations affecting strategic planning.",
                       RiskTypeId = riskType.Id
                   });

                //9
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Resource Scarcity Risk: Shortages of critical resources impacting production.",
                       RiskTypeId = riskType.Id
                   });

                //10
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Political Instability Risk: Political instability in key markets impacting business stability.",
                       RiskTypeId = riskType.Id
                   });

                //11
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Talent Attraction and Retention Risk: Difficulty in attracting and retaining top talent.",
                       RiskTypeId = riskType.Id
                   });

                //12
                riskType.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = " Regulatory Change Risk: Frequent changes in regulations affecting strategic planning.",
                       RiskTypeId = riskType.Id
                   });

                RiskType.Add(riskType);


                // Risk Type ///////////////////////////////

                var riskType1 = new RiskType
                {
                    Title = "Financial Risk",
                    Description = "Risks associated with financial stability, including market fluctuations, credit, liquidity, and solvency.",
                    IsStatic = true,
                    TenantId = _tenantId,
                    OrganizationUnitId = oUId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a conservative financial approach, avoiding significant financial risks to ensure financial stability and long-term solvency.",
                    LowAppetiteExample = "A conservative investment firm prioritizes low-risk assets to maintain financial stability and solvency.",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers financial stability but is open to cautiously exploring moderate financial risks with a focus on risk management to preserve solvency.",
                    LowMediumAppetiteExample = "A bank diversifies its investment portfolio with a focus on moderate-risk assets while actively managing risk exposure to maintain financial stability.",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing financial risks before making strategic financial decisions, with a commitment to financial risk management.",
                    ModerateAppetiteExample = "An insurance company explores new markets for investment, conducting thorough risk assessments to maintain financial stability and solvency.",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue financial growth opportunities while maintaining comprehensive financial risk assessment and mitigation strategies.",
                    ModerateHighAppetiteExample = "A hedge fund aggressively invests in high-yield financial instruments with a robust risk management framework to maximize financial returns while managing risks.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial financial risks to aggressively pursue transformative financial opportunities, prioritizing potential high financial returns while managing associated risks.",
                    HighAppetiteExample = "A venture capital firm invests heavily in startups and high-risk assets to maximize financial gains while acknowledging and managing potential financial losses."
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType1.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers minimal financial risks, prioritizing capital preservation and financial stability.",
                        Quantitative = "Quantitative: Accepts no more than a 0% variation in annual revenue due to financial market fluctuations.",
                        RiskTypeId = riskType1.Id
                    });

                //2
                riskType1.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate financial risks while ensuring overall financial health.",
                         Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to financial market fluctuations.",
                         RiskTypeId = riskType1.Id
                     });

                //3
                riskType1.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate financial risks with a focus on prudent financial management.",
                        Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to financial market fluctuations.",
                        RiskTypeId = riskType1.Id
                    });

                //4
                riskType1.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively manage substantial financial risks to seize financial opportunities.",
                        Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to financial market fluctuations.",
                        RiskTypeId = riskType1.Id
                    });

                //5
                riskType1.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant financial risks to pursue high-reward financial opportunities.",
                        Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to financial market fluctuations.",
                        RiskTypeId = riskType1.Id
                    });

                // RiskType Example

                //1
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Currency Exchange Rate Risk: Fluctuations in exchange rates impacting revenue.",
                       RiskTypeId = riskType1.Id
                   });


                //2
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Credit Risk: Customers or clients defaulting on payments.",
                       RiskTypeId = riskType1.Id
                   });


                //3
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Investment Risk: Losses from investments in volatile financial markets.",
                       RiskTypeId = riskType1.Id
                   });


                //4
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Liquidity Risk: Inability to meet short-term financial obligations.",
                       RiskTypeId = riskType1.Id
                   });


                //5
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Credit Rating Downgrade Risk: Credit rating agencies downgrading the organization's creditworthiness.",
                       RiskTypeId = riskType1.Id
                   });


                //6
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Interest Rate Fluctuation Risk: Sudden and unexpected interest rate fluctuations affecting finances.",
                       RiskTypeId = riskType1.Id
                   });

                //7
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Inadequate Capitalization Risk: Insufficient capital reserves for unexpected financial challenges.",
                       RiskTypeId = riskType1.Id
                   });

                //8
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Pension Liability Risk: Unfunded or underfunded pension liabilities impacting financial stability.",
                       RiskTypeId = riskType1.Id
                   });

                //9
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Market Volatility Risk: Sudden and extreme fluctuations in financial markets.",
                       RiskTypeId = riskType1.Id
                   });

                //10
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Tax Policy Risk: Changes in tax policies impacting financial performance.",
                       RiskTypeId = riskType1.Id
                   });

                //11
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Asset Valuation Risk: Changes in the valuation of assets affecting financial statements.",
                       RiskTypeId = riskType1.Id
                   });

                //12
                riskType1.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Sovereign Debt Risk: Investments in government bonds facing default risk.",
                       RiskTypeId = riskType1.Id
                   });



                RiskType.Add(riskType1);

                // Risk Type ///////////////////////////////

                var riskType2 = new RiskType
                {
                    Title = "Operational Risk",
                    Description = "Risks stemming from day-to-day operations, processes, systems, and personnel, often leading to disruptions.",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Strongly prefers stability, avoiding significant strategic risks, and maintaining a conservative approach to business strategies to ensure long-term objectives are met with minimal deviation",
                    LowAppetiteExample = "A well-established financial institution remains focused on conservative investment strategies, avoiding high-risk ventures.",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers operational stability but is open to cautiously exploring moderate operational risks with a focus on risk management to prevent significant disruptions.",
                    LowMediumAppetiteExample = "An airline introduces a new route with thorough operational risk assessments to minimize potential flight disruptions.",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing operational risks before implementing new processes or systems, with a commitment to operational risk management.",
                    ModerateAppetiteExample = "A technology company upgrades its IT infrastructure with a focus on risk management to prevent operational disruptions.",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue operational efficiencies and improvements while maintaining comprehensive operational risk assessment and mitigation strategies.",
                    ModerateHighAppetiteExample = "An e-commerce platform aggressively adopts automation in its logistics processes with robust risk management to maximize efficiency while managing potential operational disruptions.",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial operational risks to aggressively innovate and transform operations, prioritizing potential operational gains while managing associated disruptions.\r\n",
                    HighAppetiteExample = "A tech startup rapidly adopts cutting-edge technologies to disrupt the market, accepting high operational risks while actively managing potential disruptions.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType2.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers stringent operational controls to minimize disruptions and ensure operational stability.",
                        Quantitative = "Quantitative: Accepts no more than a 0% disruption in daily operations due to operational issues.",
                        RiskTypeId = riskType2.Id
                    });

                //2
                riskType2.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate operational risks while maintaining operational efficiency.",
                         Quantitative = "Quantitative: Accepts up to a 0% disruption in daily operations due to operational issues.",
                         RiskTypeId = riskType2.Id
                     });

                //3
                riskType2.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate operational risks with a focus on operational resilience and adaptation.",
                        Quantitative = "Quantitative: Accepts up to a 0% disruption in daily operations due to operational issues.",
                        RiskTypeId = riskType2.Id
                    });

                //4
                riskType2.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial operational risks to improve operational effectiveness.",
                        Quantitative = "Quantitative: Accepts up to a 0% disruption in daily operations due to operational issues.",
                        RiskTypeId = riskType2.Id
                    });

                //5
                riskType2.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant operational risks to aggressively innovate and transform operations.",
                        Quantitative = "Quantitative: Accepts up to a 0% disruption in daily operations due to operational issues.",
                        RiskTypeId = riskType2.Id
                    });

                // RiskType Example

                //1
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "IT System Downtime Risk: Critical systems experiencing extended downtime.",
                       RiskTypeId = riskType2.Id
                   });


                //2
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Supply Chain Disruption Risk: Interruptions in the supply chain due to unforeseen events.",
                       RiskTypeId = riskType2.Id
                   });


                //3
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Process Failure Risk: Key processes failing, leading to operational disruptions.",
                       RiskTypeId = riskType2.Id
                   });


                //4
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employee Fraud Risk: Employees engaging in fraudulent activities.",
                       RiskTypeId = riskType2.Id
                   });


                //5
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property Theft Risk: Theft of intellectual property or trade secrets by competitors.",
                       RiskTypeId = riskType2.Id
                   });


                //6
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Business Interruption Risk: Extended interruptions due to unforeseen events (e.g., natural disasters).",
                       RiskTypeId = riskType2.Id
                   });

                //7
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Cyber Supply Chain Risk: Cyberattacks targeting supply chain partners impacting operations.",
                       RiskTypeId = riskType2.Id
                   });

                //8
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workforce Productivity Risk: Declining workforce productivity affecting operational efficiency.",
                       RiskTypeId = riskType2.Id
                   });

                //9
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Security Risk: Breach of sensitive customer or company data.",
                       RiskTypeId = riskType2.Id
                   });

                //10
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property Theft: Theft of intellectual property by competitors.",
                       RiskTypeId = riskType2.Id
                   });

                //11
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Distribution Network Risk: Disruptions in the distribution network affecting deliveries.",
                       RiskTypeId = riskType2.Id
                   });

                //12
                riskType2.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Technology Obsolescence Risk: Rapid obsolescence of key technologies impacting operations.",
                       RiskTypeId = riskType2.Id
                   });


                RiskType.Add(riskType2);


                // Risk Type ///////////////////////////////

                var riskType3 = new RiskType
                {
                    Title = "Compliance Risk",
                    Description = "Risks arising from non-compliance with laws, regulations, and industry standards, leading to legal issues.",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a conservative approach to compliance, avoiding significant compliance risks to ensure strict adherence to laws and regulations, minimizing the likelihood of legal issues.",
                    LowAppetiteExample = "A financial institution strictly follows regulatory guidelines to minimize compliance risks and legal issues.",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers compliance stability but is open to cautiously exploring moderate compliance risks, with a strong focus on comprehensive risk management and mitigation to maintain a strong legal standing.",
                    LowMediumAppetiteExample = "An e-commerce company implements new data privacy practices, conducting thorough compliance assessments and risk management to avoid legal issues.",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing compliance risks before making decisions or changes, with a commitment to proactive compliance risk management to maintain legal compliance.",
                    ModerateAppetiteExample = "A pharmaceutical company introduces new drug testing procedures, ensuring strict compliance with regulatory requirements to avoid legal issues.",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue operational efficiencies and improvements while maintaining comprehensive compliance risk assessment and mitigation strategies.",
                    ModerateHighAppetiteExample = "An energy company aggressively adopts environmental regulations, proactively managing compliance risks to avoid legal issues and penalties.",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial compliance risks to aggressively innovate and transform, prioritizing potential gains while actively managing associated legal risks.",
                    HighAppetiteExample = "A tech startup rapidly introduces disruptive technologies, actively navigating complex regulatory environments and legal risks for potential market leadership."
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType3.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers strict compliance measures to minimize legal and regulatory issues.",
                        Quantitative = "Quantitative: Accepts no more than a 0% deviation from compliance standards in annual assessments.",
                        RiskTypeId = riskType3.Id
                    });

                //2
                riskType3.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate compliance risks while maintaining a strong commitment to adherence.",
                         Quantitative = "Quantitative: Accepts up to a 0% deviation from compliance standards in annual assessments.",
                         RiskTypeId = riskType3.Id
                     });

                //3
                riskType3.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate compliance risks with a focus on continuous improvement and legal compliance.",
                        Quantitative = "Quantitative: Accepts up to a 0% deviation from compliance standards in annual assessments.",
                        RiskTypeId = riskType3.Id
                    });

                //4
                riskType3.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial compliance risks to improve overall compliance effectiveness.",
                        Quantitative = "Quantitative: Accepts up to a 0% deviation from compliance standards in annual assessments.",
                        RiskTypeId = riskType3.Id
                    });

                //5
                riskType3.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant compliance risks to aggressively pursue innovation while actively managing and improving compliance practices.",
                        Quantitative = "Quantitative: Accepts up to a 0% deviation from compliance standards in annual assessments.",
                        RiskTypeId = riskType3.Id
                    });

                // RiskType Example

                //1
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Regulatory Change Risk: Laws or regulations changing, requiring costly compliance adjustments.",
                       RiskTypeId = riskType3.Id
                   });


                //2
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Privacy Compliance Risk: Failing to meet data privacy regulations and facing legal penalties.",
                       RiskTypeId = riskType3.Id
                   });


                //3
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Anti-money Laundering (AML) Risk: Inadequate AML controls leading to regulatory fines.",
                       RiskTypeId = riskType3.Id
                   });


                //4
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Tax Compliance Risk: Violating tax laws and facing penalties or audits.",
                       RiskTypeId = riskType3.Id
                   });


                //5
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Security Regulation Risk: Compliance with evolving data security regulations (e.g., GDPR).",
                       RiskTypeId = riskType3.Id
                   });


                //6
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Export Control Risk: Violating export controls or sanctions in international markets.",
                       RiskTypeId = riskType3.Id
                   });

                //7
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Tax Policy Changes Risk: Changing tax policies impacting financial reporting and tax liabilities.",
                       RiskTypeId = riskType3.Id
                   });

                //8
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Vendor Compliance Risk: Supplier non-compliance with regulatory requirements.",
                       RiskTypeId = riskType3.Id
                   });

                //9
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Supply Chain Compliance Risk: Non-compliance among suppliers affecting operations.",
                       RiskTypeId = riskType3.Id
                   });

                //10
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Product Labeling Compliance Risk: Violations related to product labeling and packaging.",
                       RiskTypeId = riskType3.Id
                   });

                //11
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Export Compliance Risk: Violation of export control regulations when selling internationally.",
                       RiskTypeId = riskType3.Id
                   });

                //12
                riskType3.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Regulatory Reporting Risk: Errors or omissions in regulatory reporting.",
                       RiskTypeId = riskType3.Id
                   });


                RiskType.Add(riskType3);


                // Risk Type ///////////////////////////////

                var riskType4 = new RiskType
                {
                    Title = "Reputational Risk",
                    Description = "Risks impacting an organization's reputation and brand image, often due to negative public perception.",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a conservative approach to protect the organization's reputation, avoiding significant actions that may risk negative public perception.",
                    LowAppetiteExample = "A long-established luxury brand maintains a cautious marketing strategy to avoid any actions that could tarnish its pristine reputation.",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers reputation preservation but is open to cautiously exploring moderate initiatives while actively managing risks to maintain a positive public image.",
                    LowMediumAppetiteExample = "A tech company engages in responsible corporate social responsibility (CSR) initiatives while actively monitoring public sentiment to prevent negative backlash.",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing reputational risks before making decisions, with a commitment to reputation management and public perception.",
                    ModerateAppetiteExample = "An automotive manufacturer launches an ambitious sustainability campaign while actively monitoring public response to maintain a positive reputation.",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue initiatives that enhance reputation while maintaining comprehensive reputational risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A global restaurant chain aggressively invests in sustainable practices and community engagement, actively addressing and mitigating any potential reputational risks.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial reputational risks to aggressively innovate and make bold moves, prioritizing potential reputation gains while actively managing potential negative public perception.\r\n",
                    HighAppetiteExample = "A tech startup disrupts an industry with innovative yet controversial technology, accepting the risk of negative public sentiment while actively addressing and managing reputation risks.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType4.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers conservative reputation management to avoid any potential harm to the organization's image.",
                        Quantitative = "Quantitative: Accepts no more than a 0% decline in reputation scores based on public perception surveys.",
                        RiskTypeId = riskType4.Id
                    });

                //2
                riskType4.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate reputational risks while actively protecting and enhancing the organization's image.",
                         Quantitative = "Quantitative: Accepts up to a 0% decline in reputation scores based on public perception surveys.",
                         RiskTypeId = riskType4.Id
                     });

                //3
                riskType4.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate reputational risks with a focus on proactive reputation management and recovery.",
                        Quantitative = "Quantitative: Accepts up to a 0% decline in reputation scores based on public perception surveys.",
                        RiskTypeId = riskType4.Id
                    });

                //4
                riskType4.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to address substantial reputational risks to actively rebuild and strengthen the organization's image.",
                        Quantitative = "Quantitative: Accepts up to a 0% decline in reputation scores based on public perception surveys.",
                        RiskTypeId = riskType4.Id
                    });

                //5
                riskType4.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant reputational risks to aggressively innovate and disrupt, with a strong focus on reputation restoration.",
                        Quantitative = "Quantitative: Accepts up to a 0% decline in reputation scores based on public perception surveys.",
                        RiskTypeId = riskType4.Id
                    });

                // RiskType Example

                //1
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "PR Crisis Risk: Negative media coverage and public backlash due to a PR crisis.",
                       RiskTypeId = riskType4.Id
                   });


                //2
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Customer Data Breach Risk: Data breach resulting in reputational damage.",
                       RiskTypeId = riskType4.Id
                   });


                //3
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Product Safety Risk: Products causing harm to consumers, damaging the brand.",
                       RiskTypeId = riskType4.Id
                   });


                //4
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Social Media Backlash Risk: Negative social media sentiment impacting reputation.",
                       RiskTypeId = riskType4.Id
                   });


                //5
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Ethical Misconduct Risk: Scandals or unethical behavior damaging the organization's reputation.",
                       RiskTypeId = riskType4.Id
                   });


                //6
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Product Recall Risk: Recalling products due to safety or quality issues affecting brand trust.",
                       RiskTypeId = riskType4.Id
                   });

                //7
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Social Responsibility Risk: Failing to meet social responsibility expectations of stakeholders.",
                       RiskTypeId = riskType4.Id
                   });

                //8
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Environmental Scandals Risk: Negative publicity related to environmental practices.",
                       RiskTypeId = riskType4.Id
                   });

                //9
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Social Media Crisis Risk: Negative social media trends affecting brand reputation.",
                       RiskTypeId = riskType4.Id
                   });

                //10
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Sustainability Disclosure Risk: Failing to meet sustainability reporting standards.",
                       RiskTypeId = riskType4.Id
                   });

                //11
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Stakeholder Activism Risk: Activist groups targeting the organization's practices.",
                       RiskTypeId = riskType4.Id
                   });

                //12
                riskType4.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Product Recall Communications Risk: Mishandling product recall communications.",
                       RiskTypeId = riskType4.Id
                   });



                RiskType.Add(riskType4);

                // Risk Type ///////////////////////////////

                var riskType5 = new RiskType
                {
                    Title = "Market Risk",
                    Description = "Risks tied to market dynamics, such as changes in prices, interest rates, exchange rates, and demand.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a conservative approach, avoiding significant exposure to market fluctuations and minimizing financial risks associated with market dynamics.\r\n",
                    LowAppetiteExample = "A conservative investment fund focuses on low-risk assets to minimize exposure to market volatility.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers stability but is open to cautiously exploring moderate market risks with a focus on risk management to mitigate potential financial impacts.\r\n",
                    LowMediumAppetiteExample = "A financial institution invests in a diversified portfolio, actively managing risk exposure to balance potential returns with market stability.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing market risks before making investment decisions, with a commitment to financial risk management in alignment with market dynamics.\r\n",
                    ModerateAppetiteExample = "A manufacturing company manages currency exchange risk with hedging strategies while actively monitoring market trends.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue market opportunities while maintaining comprehensive market risk assessment and mitigation strategies to optimize returns.\r\n",
                    ModerateHighAppetiteExample = "A hedge fund actively engages in high-yield investments with a robust risk management framework to maximize financial gains while managing market risks.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial market risks to aggressively pursue market opportunities, prioritizing potential high returns while actively managing financial risks associated with market dynamics.\r\n",
                    HighAppetiteExample = "A venture capital firm invests heavily in emerging markets, accepting high market risks for the prospect of substantial returns.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType5.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers minimal exposure to market fluctuations, prioritizing capital preservation and stability.",
                        Quantitative = "Quantitative: Accepts no more than a 0% variation in annual revenue due to market fluctuations.",
                        RiskTypeId = riskType5.Id
                    });

                //2
                riskType5.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate market risks while safeguarding overall financial health.",
                         Quantitative = "Quantitative: Accepts up to a 0% variation in annual revenue due to market fluctuations.",
                         RiskTypeId = riskType5.Id
                     });

                //3
                riskType5.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate market risks with a focus on prudent risk management and adaptation to market changes.",
                        Quantitative = "Quantitative: Accepts up to a 0% variation in annual revenue due to market fluctuations.",
                        RiskTypeId = riskType5.Id
                    });

                //4
                riskType5.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial market risks to seize market opportunities.",
                        Quantitative = "Quantitative: Accepts up to a 0% variation in annual revenue due to market fluctuations.",
                        RiskTypeId = riskType5.Id
                    });

                //5
                riskType5.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant market risks to aggressively pursue high-reward market opportunities.",
                        Quantitative = "Quantitative: Accepts up to a 0% variation in annual revenue due to market fluctuations.",
                        RiskTypeId = riskType5.Id
                    });

                // RiskType Example

                //1
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Economic Downturn Risk: Economic recession affecting consumer spending.",
                       RiskTypeId = riskType5.Id
                   });


                //2
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Interest Rate Risk: Changes in interest rates impacting borrowing costs.",
                       RiskTypeId = riskType5.Id
                   });


                //3
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Commodity Price Risk: Volatility in commodity prices affecting production costs.",
                       RiskTypeId = riskType5.Id
                   });


                //4
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Market Competition Risk: Intense competition leading to price erosion.",
                       RiskTypeId = riskType5.Id
                   });


                //5
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Political Risk: Political instability in key markets impacting market stability.",
                       RiskTypeId = riskType5.Id
                   });


                //6
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Natural Resource Price Risk: Price fluctuations in essential resources impacting costs.",
                       RiskTypeId = riskType5.Id
                   });

                //7
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Brand Imitation Risk: Competitors imitating the organization's brand or products.",
                       RiskTypeId = riskType5.Id
                   });

                //8
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Geopolitical Risk: International conflicts affecting global market conditions.",
                       RiskTypeId = riskType5.Id
                   });

                //9
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Consumer Behavior Shift Risk: Sudden changes in consumer preferences affecting demand.",
                       RiskTypeId = riskType5.Id
                   });

                //10
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Geopolitical Trade Risk: Trade disputes and tariffs impacting international markets.",
                       RiskTypeId = riskType5.Id
                   });

                //11
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Market Innovation Risk: Competitors introducing innovative products or services.",
                       RiskTypeId = riskType5.Id
                   });

                //12
                riskType5.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Natural Resource Availability Risk: Limited access to critical natural resources.",
                       RiskTypeId = riskType5.Id
                   });


                RiskType.Add(riskType5);


                // Risk Type ///////////////////////////////

                var riskType6 = new RiskType
                {
                    Title = "Cybersecurity Risk",
                    Description = "Risks arising from cyber threats and vulnerabilities, including data breaches and system compromises.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a highly conservative approach to cybersecurity, avoiding significant cybersecurity risks to ensure data protection and system integrity.\r\n",
                    LowAppetiteExample = "A financial institution maintains stringent cybersecurity measures to safeguard sensitive customer data and prevent any breaches.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers robust cybersecurity practices while cautiously exploring moderate innovations, with a focus on risk management to maintain data security and system reliability.\r\n",
                    LowMediumAppetiteExample = "A healthcare organization adopts advanced medical technology while actively managing cybersecurity risks to protect patient data and systems.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing cybersecurity risks before implementing new technologies or practices, with a commitment to cybersecurity risk management.\r\n",
                    ModerateAppetiteExample = "A retail company enhances its e-commerce platform while actively monitoring and addressing cybersecurity vulnerabilities to protect customer information.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to stay at the forefront of cybersecurity, actively pursuing innovative security solutions while maintaining comprehensive cybersecurity risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A technology company invests heavily in cutting-edge cybersecurity technologies to protect sensitive data and actively addresses emerging threats to maintain system integrity.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial cybersecurity risks to aggressively leverage emerging technologies and digital transformation, prioritizing potential benefits while actively managing and mitigating cybersecurity threats.\r\n",
                    HighAppetiteExample = "A tech startup embraces highly innovative but potentially risky technologies, actively addressing and managing cybersecurity threats while pushing the boundaries of digital innovation.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType6.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers a highly conservative approach to cybersecurity, prioritizing data security and system integrity.",
                        Quantitative = "Quantitative: Accepts no more than a 0% risk of data breach incidents annually.",
                        RiskTypeId = riskType6.Id
                    });

                //2
                riskType6.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate cybersecurity risks while maintaining robust data protection practices.",
                         Quantitative = "Quantitative: Accepts up to a 0% risk of data breach incidents annually.",
                         RiskTypeId = riskType6.Id
                     });

                //3
                riskType6.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate cybersecurity risks with a focus on comprehensive cybersecurity measures and proactive threat detection.",
                        Quantitative = "Quantitative: Accepts up to a 0% risk of data breach incidents annually.",
                        RiskTypeId = riskType6.Id
                    });

                //4
                riskType6.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial cybersecurity risks to enhance cybersecurity capabilities and protect sensitive data.",
                        Quantitative = "Quantitative: Accepts up to a 0% risk of data breach incidents annually.",
                        RiskTypeId = riskType6.Id
                    });

                //5
                riskType6.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant cybersecurity risks to aggressively pursue advanced digital capabilities and digital transformation.",
                        Quantitative = "Quantitative: Accepts up to a 0% risk of data breach incidents annually.",
                        RiskTypeId = riskType6.Id
                    });

                // RiskType Example

                //1
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Breach Risk: Unauthorized access to sensitive data by hackers.",
                       RiskTypeId = riskType6.Id
                   });


                //2
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Ransomware Attack Risk: Cybercriminals encrypting data and demanding a ransom.",
                       RiskTypeId = riskType6.Id
                   });


                //3
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Phishing Risk: Employees falling victim to phishing scams.",
                       RiskTypeId = riskType6.Id
                   });


                //4
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Insider Threat Risk: Malicious actions or data breaches by employees or insiders.",
                       RiskTypeId = riskType6.Id
                   });


                //5
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Advanced Persistent Threat Risk: Sustained, targeted cyberattacks by skilled adversaries.",
                       RiskTypeId = riskType6.Id
                   });


                //6
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Insider Data Theft Risk: Employees stealing sensitive data for malicious purposes.",
                       RiskTypeId = riskType6.Id
                   });

                //7
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Zero-Day Vulnerability Risk: Exploitation of unpatched software vulnerabilities.",
                       RiskTypeId = riskType6.Id
                   });

                //8
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Social Engineering Risk: Manipulation of employees into divulging sensitive information.",
                       RiskTypeId = riskType6.Id
                   });

                //9
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Insider Threat Risk: Malicious actions or data breaches by employees or insiders.",
                       RiskTypeId = riskType6.Id
                   });

                //10
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Third-Party Vendor Cyber Risk: Cyberattacks originating from third-party vendors.",
                       RiskTypeId = riskType6.Id
                   });

                //11
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Mobile Device Security Risk: Security vulnerabilities in mobile devices used by employees.",
                       RiskTypeId = riskType6.Id
                   });

                //12
                riskType6.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "IoT Device Vulnerability Risk: Vulnerabilities in internet of things (IoT) devices used in operations.",
                       RiskTypeId = riskType6.Id
                   });


                RiskType.Add(riskType6);

                // Risk Type ///////////////////////////////

                var riskType7 = new RiskType
                {
                    Title = "Environmental Risk",
                    Description = "Risks linked to environmental factors, such as pollution, climate change, and resource depletion.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a highly conservative environmental approach, avoiding significant environmental risks to minimize ecological impact and ensure sustainability.\r\n",
                    LowAppetiteExample = "A manufacturing company adopts stringent environmental standards to reduce emissions and minimize its carbon footprint.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers strong environmental practices while cautiously exploring moderate sustainability initiatives, with a focus on risk management to balance ecological impact and business goals.\r\n",
                    LowMediumAppetiteExample = "A mining company implements eco-friendly mining practices while actively managing environmental risks to ensure long-term sustainability.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing environmental risks before implementing sustainable practices, with a commitment to environmental risk management.\r\n",
                    ModerateAppetiteExample = "An energy company invests in renewable energy projects while actively monitoring and addressing ecological impacts to support environmental sustainability.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to lead in environmental sustainability, actively pursuing innovative green solutions while maintaining comprehensive environmental risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "An automotive manufacturer aggressively transitions to electric vehicles and sustainable materials while actively addressing ecological risks to promote environmental conservation.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial environmental risks to aggressively drive green innovations and sustainability, prioritizing potential ecological benefits while actively managing environmental impact.\r\n",
                    HighAppetiteExample = "A tech startup pioneers innovative, yet environmentally risky, technologies to address urgent environmental challenges while actively managing and mitigating environmental consequences.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType7.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to environmental risk management, prioritizing strict environmental compliance and sustainability.",
                        Quantitative = "Quantitative: Accepts no more than a 0% increase in greenhouse gas emissions annually.",
                        RiskTypeId = riskType7.Id
                    });

                //2
                riskType7.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate environmental risks while actively pursuing sustainable practices and reducing environmental impact.",
                         Quantitative = "Quantitative: Accepts up to a 0% increase in greenhouse gas emissions annually, with a commitment to reduction.",
                         RiskTypeId = riskType7.Id
                     });

                //3
                riskType7.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate environmental risks with a focus on responsible environmental management and adaptation to changing environmental conditions.",
                        Quantitative = "Quantitative: Accepts up to a 0% increase in greenhouse gas emissions annually while actively implementing sustainability measures.",
                        RiskTypeId = riskType7.Id
                    });

                //4
                riskType7.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial environmental risks to enhance environmental sustainability and resilience.",
                        Quantitative = "Quantitative: Accepts up to a 0% increase in greenhouse gas emissions annually while actively investing in sustainability initiatives.",
                        RiskTypeId = riskType7.Id
                    });

                //5
                riskType7.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant environmental risks to aggressively pursue eco-friendly innovation and contribute to environmental solutions.",
                        Quantitative = "Quantitative: Accepts up to a 0% increase in greenhouse gas emissions annually while actively driving sustainability innovations.",
                        RiskTypeId = riskType7.Id
                    });

                // RiskType Example

                //1
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = " Ntural Disaster Risk: Damage to facilities or operations from hurricanes, earthquakes, etc.",
                       RiskTypeId = riskType7.Id
                   });


                //2
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Climate Change Risk: Impact of climate change on operations, supply chain, or infrastructure.",
                       RiskTypeId = riskType7.Id
                   });


                //3
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Environmental Regulations Risk: Compliance challenges with environmental laws.",
                       RiskTypeId = riskType7.Id
                   });


                //4
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Resource Scarcity Risk: Shortages of critical resources affecting production.",
                       RiskTypeId = riskType7.Id
                   });


                //5
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Regulatory Non-compliance Risk: Failing to meet evolving environmental regulations.",
                       RiskTypeId = riskType7.Id
                   });


                //6
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Water Scarcity Risk: Limited access to water resources impacting operations.",
                       RiskTypeId = riskType7.Id
                   });

                //7
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Biodiversity Impact Risk: Negative impacts on local ecosystems affecting reputation.",
                       RiskTypeId = riskType7.Id
                   });

                //8
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Carbon Emission Risk: Failing to reduce carbon emissions in line with sustainability goals.",
                       RiskTypeId = riskType7.Id
                   });

                //9
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Pollution Liability Risk: Legal actions related to environmental pollution or contamination.",
                       RiskTypeId = riskType7.Id
                   });

                //10
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Renewable Energy Transition Risk: Challenges in transitioning to renewable energy sources.",
                       RiskTypeId = riskType7.Id
                   });

                //11
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Ecosystem Disruption Risk: Disruption of ecosystems affecting operations or reputation.",
                       RiskTypeId = riskType7.Id
                   });

                //12
                riskType7.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Greenwashing Risk: Misleading claims about environmental efforts leading to reputational damage.",
                       RiskTypeId = riskType7.Id
                   });


                RiskType.Add(riskType7);

                // Risk Type ///////////////////////////////

                var riskType8 = new RiskType
                {
                    Title = "Legal and Regulatory Risk",
                    Description = "Risks associated with legal actions, disputes, or liabilities that may result in financial losses.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a highly conservative legal approach, avoiding significant legal risks to minimize the likelihood of litigation and financial losses.\r\n",
                    LowAppetiteExample = "A pharmaceutical company maintains stringent compliance practices to minimize legal actions and liabilities.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers strong legal practices while cautiously exploring moderate business initiatives, with a focus on risk management to prevent potential legal disputes and losses.\r\n",
                    LowMediumAppetiteExample = "A tech company expands its product offerings while actively managing legal compliance to reduce the risk of legal actions.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing legal risks before making business decisions, with a commitment to legal risk management and dispute resolution.\r\n",
                    ModerateAppetiteExample = "An e-commerce platform introduces new features while actively monitoring legal compliance to prevent potential legal disputes.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue innovative business opportunities while maintaining comprehensive legal risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A global consulting firm aggressively expands into new markets while actively addressing and mitigating potential legal challenges.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial legal risks to aggressively innovate and disrupt industries, prioritizing potential business gains while actively managing legal disputes and liabilities.\r\n",
                    HighAppetiteExample = "A tech startup embraces groundbreaking technologies with the acceptance of high legal risks while actively addressing and managing legal challenges to disrupt established markets.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType8.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to legal risk management, prioritizing strict adherence to all laws and regulations.",
                        Quantitative = "Quantitative: Accepts no more than a 0% probability of facing a significant legal dispute annually.",
                        RiskTypeId = riskType8.Id
                    });

                //2
                riskType8.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate legal risks while maintaining strong legal compliance and proactive dispute resolution practices.",
                         Quantitative = "Quantitative: Accepts up to a 0% probability of facing a significant legal dispute annually, with a focus on quick resolution.",
                         RiskTypeId = riskType8.Id
                     });

                //3
                riskType8.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate legal risks with a focus on comprehensive legal risk management and strategic legal defense capabilities.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of facing a significant legal dispute annually, with active legal risk mitigation efforts.",
                        RiskTypeId = riskType8.Id
                    });

                //4
                riskType8.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial legal risks to enhance legal risk management and protect against potential liabilities.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of facing a significant legal dispute annually, while actively investing in legal risk prevention.",
                        RiskTypeId = riskType8.Id
                    });

                //5
                riskType8.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant legal risks to aggressively pursue innovative strategies, with a strong legal defense posture.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of facing a significant legal dispute annually, with a focus on legal risk mitigation and innovation defense.",
                        RiskTypeId = riskType8.Id
                    });

                // RiskType Example

                //1
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Antitrust Investigation Risk: Legal actions for anti-competitive practices.",
                       RiskTypeId = riskType8.Id
                   });


                //2
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property (IP) Lawsuit Risk: Lawsuits over IP infringement.",
                       RiskTypeId = riskType8.Id
                   });


                //3
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employment Law Compliance Risk: Violation of labor laws leading to legal action.",
                       RiskTypeId = riskType8.Id
                   });


                //4
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Product Liability Risk: Legal claims due to product-related injuries or defects.",
                       RiskTypeId = riskType8.Id
                   });


                //5
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property Infringement Risk: Lawsuits for infringing on others' intellectual property.",
                       RiskTypeId = riskType8.Id
                   });


                //6
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Breach Notification Risk: Complying with notification requirements after a data breach.",
                       RiskTypeId = riskType8.Id
                   });

                //7
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Labor Law Litigation Risk: Employee lawsuits related to labor law violations.",
                       RiskTypeId = riskType8.Id
                   });

                //8
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Environmental Liability Risk: Legal actions for environmental damage or pollution.",
                       RiskTypeId = riskType8.Id
                   });

                //9
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Privacy Regulation Risk: Non-compliance with evolving data privacy regulations.",
                       RiskTypeId = riskType8.Id
                   });

                //10
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Import and Export Compliance Risk: Violations related to import and export regulations.",
                       RiskTypeId = riskType8.Id
                   });

                //11
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Cybersecurity Regulation Risk: Non-compliance with cybersecurity regulations and standards.",
                       RiskTypeId = riskType8.Id
                   });

                //12
                riskType8.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employment Discrimination Risk: Legal actions related to workplace discrimination.",
                       RiskTypeId = riskType8.Id
                   });



                RiskType.Add(riskType8);


                // Risk Type ///////////////////////////////

                var riskType9 = new RiskType
                {
                    Title = "Supply Chain Risk",
                    Description = "Risks related to disruptions in the supply chain, affecting the availability of goods or services.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a highly conservative approach to supply chain management, avoiding significant supply chain risks to ensure continuous availability of goods or services.\r\n",
                    LowAppetiteExample = "A retail company maintains a robust inventory system to prevent stockouts and supply chain disruptions.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers strong supply chain practices while cautiously exploring moderate supply chain optimizations, with a focus on risk management to ensure the availability of goods or services.\r\n",
                    LowMediumAppetiteExample = "An automotive manufacturer adopts lean supply chain practices while actively managing supply chain risks to maintain product availability.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing supply chain risks before implementing supply chain improvements, with a commitment to supply chain risk management.\r\n",
                    ModerateAppetiteExample = "A tech company optimizes its global supply chain while actively monitoring and addressing potential supply chain disruptions to ensure timely product delivery.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to lead in supply chain efficiency and innovation while maintaining comprehensive supply chain risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A pharmaceutical company aggressively adopts advanced supply chain technologies while actively addressing and mitigating supply chain risks to improve product availability.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial supply chain risks to aggressively drive supply chain innovation and transformation, prioritizing potential supply chain benefits while actively managing supply chain disruptions.\r\n",
                    HighAppetiteExample = "A tech startup embraces disruptive supply chain technologies with the acceptance of high supply chain risks while actively addressing and managing potential supply chain challenges to revolutionize the industry.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType9.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers a highly conservative approach to supply chain risk management, prioritizing supply chain stability and redundancy.",
                        Quantitative = "Quantitative: Accepts no more than a 0% probability of supply chain disruptions annually.",
                        RiskTypeId = riskType9.Id
                    });

                //2
                riskType9.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate supply chain risks while maintaining strong supplier relationships and alternative sourcing options.",
                         Quantitative = "Quantitative: Accepts up to a 0% probability of supply chain disruptions annually, with contingency plans in place.",
                         RiskTypeId = riskType9.Id
                     });

                //3
                riskType9.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate supply chain risks with a focus on supply chain resilience and adaptation to changing market conditions.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of supply chain disruptions annually, with active risk mitigation measures.",
                        RiskTypeId = riskType9.Id
                    });

                //4
                riskType9.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial supply chain risks to enhance supply chain efficiency and responsiveness.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of supply chain disruptions annually, with investments in supply chain optimization.",
                        RiskTypeId = riskType9.Id
                    });

                //5
                riskType9.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant supply chain risks to aggressively pursue supply chain innovation and global expansion.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of supply chain disruptions annually, with a focus on innovation and supply chain resilience.",
                        RiskTypeId = riskType9.Id
                    });

                // RiskType Example

                //1
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Supplier Bankruptcy Risk: Key supplier going out of business.",
                       RiskTypeId = riskType9.Id
                   });


                //2
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Inventory Shortage Risk: Running out of critical inventory items.",
                       RiskTypeId = riskType9.Id
                   });


                //3
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Transportation Disruption Risk: Shipping disruptions affecting timely deliveries.",
                       RiskTypeId = riskType9.Id
                   });


                //4
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Demand Fluctuation Risk: Rapid shifts in customer demand.",
                       RiskTypeId = riskType9.Id
                   });


                //5
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Political Instability Risk: Political instability in supplier countries impacting the supply chain.",
                       RiskTypeId = riskType9.Id
                   });


                //6
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Single-Source Supplier Risk: Overreliance on a single supplier for critical components.",
                       RiskTypeId = riskType9.Id
                   });

                //7
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Inventory Obsolescence Risk: Rapid obsolescence of inventory items due to changing technology.",
                       RiskTypeId = riskType9.Id
                   });

                //8
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Transportation Capacity Risk: Insufficient transportation capacity affecting timely deliveries.",
                       RiskTypeId = riskType9.Id
                   });

                //9
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Supplier Quality Risk: Quality issues with products or components from suppliers.",
                       RiskTypeId = riskType9.Id
                   });

                //10
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Raw Material Price Risk: Fluctuations in the prices of key raw materials.",
                       RiskTypeId = riskType9.Id
                   });

                //11
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Inventory Management Risk: Inadequate inventory management leading to excess or shortage.",
                       RiskTypeId = riskType9.Id
                   });

                //12
                riskType9.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Transportation Cost Risk: Unexpected increases in transportation costs impacting logistics.",
                       RiskTypeId = riskType9.Id
                   });



                RiskType.Add(riskType9);

                // Risk Type ///////////////////////////////

                var riskType10 = new RiskType
                {
                    Title = "Human Resources Risk",
                    Description = "Risks related to workforce issues, including talent acquisition, retention, and labor disputes.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a highly conservative approach to HR management, avoiding significant HR risks to ensure workforce stability and minimize labor-related issues.\r\n",
                    LowAppetiteExample = "A long-established healthcare institution maintains stringent HR policies to minimize turnover and labor disputes.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers strong HR practices while cautiously exploring moderate HR strategies, with a focus on risk management to maintain a stable workforce and prevent labor disputes.\r\n",
                    LowMediumAppetiteExample = "A manufacturing company introduces flexible work arrangements while actively managing HR risks to retain talent and minimize labor issues.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing HR risks before implementing HR initiatives, with a commitment to HR risk management and talent development.\r\n",
                    ModerateAppetiteExample = "A technology company launches diversity and inclusion programs while actively monitoring and addressing HR-related challenges to improve workforce diversity and retention.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to lead in HR innovation and talent development while maintaining comprehensive HR risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A global financial institution aggressively invests in leadership development programs while actively addressing HR challenges to groom future leaders and enhance talent retention.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial HR risks to aggressively pursue transformative HR initiatives, prioritizing potential workforce benefits while actively managing HR-related disruptions and labor disputes.\r\n",
                    HighAppetiteExample = "A tech startup embraces unconventional HR practices, accepting high HR risks while actively addressing and managing HR challenges to disrupt traditional workforce models.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType10.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to HR risk management, prioritizing workforce stability and low turnover.",
                        Quantitative = "Quantitative: Accepts no more than a 0% annual employee turnover rate as a measure of workforce stability.",
                        RiskTypeId = riskType10.Id
                    });

                //2
                riskType10.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate HR risks while actively enhancing talent acquisition and retention strategies.",
                         Quantitative = "Quantitative: Accepts up to a 0% annual employee turnover rate while investing in employee engagement programs.",
                         RiskTypeId = riskType10.Id
                     });

                //3
                riskType10.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate HR risks with a focus on HR optimization and proactive resolution of labor disputes.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual employee turnover rate while implementing efficient talent acquisition practices.",
                        RiskTypeId = riskType10.Id
                    });

                //4
                riskType10.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial HR risks to enhance workforce diversity and productivity.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual employee turnover rate while investing in diversity and inclusion initiatives.",
                        RiskTypeId = riskType10.Id
                    });

                //5
                riskType10.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant HR risks to aggressively pursue innovative HR strategies and talent acquisition in highly competitive markets.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual employee turnover rate while actively pursuing talent acquisition in competitive markets.",
                        RiskTypeId = riskType10.Id
                    });

                // RiskType Example

                //1
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Key Employee Turnover Risk: Loss of critical talent and knowledge.",
                       RiskTypeId = riskType10.Id
                   });


                //2
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Skills Gap Risk: Inadequate workforce skills for future needs.",
                       RiskTypeId = riskType10.Id
                   });


                //3
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workforce Health and Safety Risk: Workplace accidents or health issues.",
                       RiskTypeId = riskType10.Id
                   });


                //4
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Labor Union Dispute Risk: Labor disputes affecting operations.",
                       RiskTypeId = riskType10.Id
                   });


                //5
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Succession Planning Risk: Lack of a suitable succession plan for key leadership positions.",
                       RiskTypeId = riskType10.Id
                   });


                //6
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employee Training and Development Risk: Inadequate training leading to skills gaps.",
                       RiskTypeId = riskType10.Id
                   });

                //7
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workforce Diversity Risk: Inability to attract and retain a diverse and inclusive workforce.",
                       RiskTypeId = riskType10.Id
                   });

                //8
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employee Engagement Risk: Declining employee engagement affecting productivity and morale.",
                       RiskTypeId = riskType10.Id
                   });

                //9
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Succession Planning Risk: Lack of a suitable succession plan for key leadership positions.",
                       RiskTypeId = riskType10.Id
                   });

                //10
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employee Training and Development Risk: Inadequate training leading to skills gaps.",
                       RiskTypeId = riskType10.Id
                   });

                //11
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workforce Diversity Risk: Inability to attract and retain a diverse and inclusive workforce.",
                       RiskTypeId = riskType10.Id
                   });

                //12
                riskType10.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Employee Engagement Risk: Declining employee engagement affecting productivity and morale.",
                       RiskTypeId = riskType10.Id
                   });


                RiskType.Add(riskType10);

                // Risk Type ///////////////////////////////

                var riskType11 = new RiskType
                {
                    Title = "Political Risk",
                    Description = "Risks stemming from political instability, government actions, trade disputes, and geopolitical events that can impact global operations.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers a highly conservative approach to political risk management, avoiding significant exposure to political risks to ensure operational stability and minimize disruptions.\r\n",
                    LowAppetiteExample = "A multinational corporation avoids entering markets with a history of political instability to minimize political risk exposure.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers prudent political risk management while cautiously exploring opportunities in regions with moderate political risk, with a focus on risk mitigation to protect global operations.\r\n",
                    LowMediumAppetiteExample = "A global logistics company expands into emerging markets while actively managing political risk through careful market assessments and government relations.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing political risks before entering new markets or regions, with a commitment to political risk management and adaptation to geopolitical changes.\r\n",
                    ModerateAppetiteExample = "A technology conglomerate enters markets with some political complexity while actively monitoring and addressing political risk factors to safeguard global operations.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to seize opportunities in politically complex regions while maintaining comprehensive political risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "An energy company aggressively invests in politically sensitive markets, actively engaging with governments and addressing political risks to support global growth.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial political risks to aggressively pursue international expansion and opportunities in politically turbulent regions, prioritizing potential global market gains while actively managing political challenges and geopolitical uncertainties.\r\n",
                    HighAppetiteExample = "A tech startup actively enters markets with significant political complexity, accepting high political risks while actively addressing and managing geopolitical challenges to expand its global footprint.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType11.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to political risk management, prioritizing stable political environments and avoiding politically unstable regions.",
                        Quantitative = "Quantitative: Accepts no more than a 0% probability of significant political disruptions affecting global operations annually.",
                        RiskTypeId = riskType11.Id
                    });

                //2
                riskType11.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate political risks while actively monitoring political developments and diversifying geographic presence.",
                         Quantitative = "Quantitative: Accepts up to a 0% probability of political disruptions affecting global operations annually, with contingency plans in place.",
                         RiskTypeId = riskType11.Id
                     });

                //3
                riskType11.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate political risks with a focus on political risk assessment and engagement with local governments and stakeholders.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of political disruptions affecting global operations annually, with active government relations efforts.",
                        RiskTypeId = riskType11.Id
                    });

                //4
                riskType11.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial political risks through diplomatic engagement and political risk mitigation strategies.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of political disruptions affecting global operations annually, with investments in political risk management.",
                        RiskTypeId = riskType11.Id
                    });

                //5
                riskType11.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant political risks to aggressively pursue opportunities in politically dynamic regions, with a strong focus on diplomatic relations and conflict resolution.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of political disruptions affecting global operations annually, with a proactive approach to political engagement and resolution.",
                        RiskTypeId = riskType11.Id
                    });

                // RiskType Example

                //1
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Trade Tariffs: The imposition of tariffs affecting international trade.",
                       RiskTypeId = riskType11.Id
                   });


                //2
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Political Instability: Sudden political upheavals leading to uncertainty and potential disruptions.",
                       RiskTypeId = riskType11.Id
                   });


                //3
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Economic Sanctions: The enforcement of sanctions restricting financial transactions and trade.",
                       RiskTypeId = riskType11.Id
                   });


                //4
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Geopolitical Tensions: Heightened global tensions impacting cross-border operations and diplomacy.",
                       RiskTypeId = riskType11.Id
                   });


                //5
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Regulatory Changes: Alterations in laws and regulations affecting business operations.",
                       RiskTypeId = riskType11.Id
                   });


                //6
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Sovereign Default: Governments defaulting on their debt obligations impacting financial markets.",
                       RiskTypeId = riskType11.Id
                   });

                //7
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property Theft: State-sponsored theft of intellectual property, affecting innovation and competitiveness.",
                       RiskTypeId = riskType11.Id
                   });

                //8
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Geopolitical Conflicts: Escalating conflicts between countries or regions disrupting international business activities.",
                       RiskTypeId = riskType11.Id
                   });

                //9
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Nationalization of Assets: Governments taking control of private assets or industries.",
                       RiskTypeId = riskType11.Id
                   });

                //10
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Export Restrictions: Limits on the export of certain goods or technologies.",
                       RiskTypeId = riskType11.Id
                   });

                //11
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Regulatory Compliance Challenges: Difficulty in complying with complex and evolving regulatory requirements.",
                       RiskTypeId = riskType11.Id
                   });

                //12
                riskType11.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Cross-Border Conflicts: Disputes over borders or territorial claims affecting operations in border regions.",
                       RiskTypeId = riskType11.Id
                   });



                RiskType.Add(riskType11);


                // Risk Type ///////////////////////////////

                var riskType12 = new RiskType
                {
                    Title = "Health and Safety Risk",
                    Description = "Risks related to the well-being of employees, customers, or stakeholders, including physical injuries, illnesses, safety incidents, or adverse health impacts resulting from organizational activities or environments.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers an extremely conservative approach to health and safety risk management, avoiding any significant safety or health risks to ensure the utmost well-being of all stakeholders.\r\n",
                    LowAppetiteExample = "A chemical manufacturing company implements strict safety protocols to minimize the risk of workplace accidents and ensure the health and safety of employees.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers robust health and safety practices while cautiously exploring moderate process improvements, with a focus on risk management to maintain a safe environment for all stakeholders.\r\n",
                    LowMediumAppetiteExample = "A construction company adopts advanced safety equipment and procedures while actively managing health and safety risks to protect workers and stakeholders.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing health and safety risks before making changes or implementing new processes, with a commitment to health and safety risk management.\r\n",
                    ModerateAppetiteExample = "A healthcare organization introduces innovative patient care practices while actively monitoring and addressing health and safety risks to improve patient well-being.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to lead in health and safety innovations while maintaining comprehensive health and safety risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A mining company aggressively invests in state-of-the-art safety technology while actively addressing health and safety risks to create a safer working environment.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial health and safety risks to aggressively pursue breakthrough innovations and transformative changes, prioritizing potential benefits while actively managing health and safety challenges.\r\n",
                    HighAppetiteExample = "A tech startup adopts advanced yet risky technologies in the healthcare sector, accepting high health and safety risks while actively addressing and managing potential health and safety issues to revolutionize the industry.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType12.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to health and safety risk management, prioritizing the utmost safety measures and minimizing any risk to stakeholders.",
                        Quantitative = "Quantitative: Accepts no more than a 0% annual incident rate of work-related injuries or illnesses within the organization.",
                        RiskTypeId = riskType12.Id
                    });

                //2
                riskType12.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate health and safety risks while actively enhancing safety protocols and promoting a culture of safety within the organization.",
                         Quantitative = "Quantitative: Accepts up to a 0% annual incident rate of work-related injuries or illnesses with a strong focus on safety improvement initiatives.",
                         RiskTypeId = riskType12.Id
                     });

                //3
                riskType12.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate health and safety risks with a focus on comprehensive safety management and proactive safety incident response.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual incident rate of work-related injuries or illnesses while maintaining robust safety training programs.",
                        RiskTypeId = riskType12.Id
                    });

                //4
                riskType12.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial health and safety risks through continuous safety improvement and readiness for emergencies.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual incident rate of work-related injuries or illnesses with investments in safety equipment and preparedness.",
                        RiskTypeId = riskType12.Id
                    });

                //5
                riskType12.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant health and safety risks to aggressively pursue innovative initiatives, with a strong focus on real-time safety incident response and recovery.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual incident rate of work-related injuries or illnesses while actively innovating safety measures and response systems.",
                        RiskTypeId = riskType12.Id
                    });

                // RiskType Example

                //1
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workplace Accidents: Incidents leading to injuries or fatalities among employees.",
                       RiskTypeId = riskType12.Id
                   });


                //2
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Occupational Hazard Exposure: Exposure to hazardous materials or conditions at work.",
                       RiskTypeId = riskType12.Id
                   });


                //3
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Non-Compliance with Regulations: Failure to meet health and safety regulatory requirements.",
                       RiskTypeId = riskType12.Id
                   });


                //4
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Infectious Disease Outbreaks: Outbreaks of contagious diseases affecting the workforce.",
                       RiskTypeId = riskType12.Id
                   });


                //5
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workplace Violence: Acts of violence in the workplace posing risks to employee safety.",
                       RiskTypeId = riskType12.Id
                   });


                //6
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Pandemics and Epidemics: Widespread disease outbreaks affecting workforce health and continuity.",
                       RiskTypeId = riskType12.Id
                   });

                //7
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Chemical Spills and Hazmat Incidents: Accidental release of hazardous materials endangering employees.",
                       RiskTypeId = riskType12.Id
                   });

                //8
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Non-Compliance with Safety Procedures: Failure to follow established safety protocols.",
                       RiskTypeId = riskType12.Id
                   });

                //9
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Occupational Diseases: Employees contracting illnesses due to workplace conditions.",
                       RiskTypeId = riskType12.Id
                   });

                //10
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Inadequate Safety Training: Lack of proper training leading to increased accident risks.",
                       RiskTypeId = riskType12.Id
                   });

                //11
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Workforce Fatigue: Employee exhaustion affecting safety and performance.",
                       RiskTypeId = riskType12.Id
                   });

                //12
                riskType12.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Ergonomic Hazards: Poorly designed workspaces leading to physical strain and injuries.",
                       RiskTypeId = riskType12.Id
                   });



                RiskType.Add(riskType12);

                // Risk Type ///////////////////////////////

                var riskType13 = new RiskType
                {
                    Title = "Technology Risk",
                    Description = "Risks associated with technology, including system failures, data breaches, and obsolete infrastructure.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers an extremely conservative approach to technology risk management, avoiding significant technological risks to ensure stable and secure technology operations.\r\n",
                    LowAppetiteExample = "A financial institution maintains robust cybersecurity measures to prevent data breaches and system failures, prioritizing technology stability and security.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers strong technology practices while cautiously exploring moderate technological advancements, with a focus on risk management to maintain technology reliability and security.\r\n",
                    LowMediumAppetiteExample = "A retail company adopts innovative customer-facing technologies while actively managing technology risks to ensure data security and system reliability.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing technology risks before adopting new technologies or processes, with a commitment to technology risk management and adaptation to digital changes.\r\n",
                    ModerateAppetiteExample = "A technology company embraces emerging technologies while actively monitoring and addressing technology risks to maintain a competitive edge and ensure data security.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to lead in technological innovation while maintaining comprehensive technology risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A pharmaceutical company aggressively invests in digital transformation while actively addressing and mitigating technology risks to enhance research and development capabilities.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial technology risks to aggressively drive disruptive technological advancements, prioritizing potential technological benefits while actively managing and addressing technology challenges.\r\n",
                    HighAppetiteExample = "A tech startup pioneers cutting-edge, yet high-risk, technologies, accepting significant technology risks while actively addressing and managing potential technology issues to revolutionize the industry.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType13.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to technology risk management, prioritizing robust cybersecurity and avoiding any system downtime.",
                        Quantitative = "Quantitative: Accepts no more than a 0% annual risk of system downtime or cybersecurity breaches.",
                        RiskTypeId = riskType13.Id
                    });

                //2
                riskType13.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate technology risks while actively enhancing cybersecurity measures and ensuring reliable technology infrastructure.",
                         Quantitative = "Quantitative: Accepts up to a 0% annual risk of system downtime or cybersecurity breaches, with continuous improvement efforts.",
                         RiskTypeId = riskType13.Id
                     });

                //3
                riskType13.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate technology risks with a focus on technology innovation and proactive response to system failures or data breaches.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual risk of system downtime or cybersecurity breaches while actively investing in technology upgrades.",
                        RiskTypeId = riskType13.Id
                    });

                //4
                riskType13.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial technology risks through innovative technology solutions and rapid response to incidents.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual risk of system downtime or cybersecurity breaches with investments in advanced technology defenses.",
                        RiskTypeId = riskType13.Id
                    });

                //5
                riskType13.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant technology risks to aggressively pursue cutting-edge technology solutions, with a strong focus on innovation and immediate incident response.",
                        Quantitative = "Quantitative: Accepts up to a 0% annual risk of system downtime or cybersecurity breaches while actively driving technology innovation and rapid incident resolution.",
                        RiskTypeId = riskType13.Id
                    });

                // RiskType Example

                //1
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Cybersecurity Breaches: Unauthorized access to data or systems, compromising security.",
                       RiskTypeId = riskType13.Id
                   });


                //2
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "IT System Downtime: Unplanned system outages and infrastructure failures.",
                       RiskTypeId = riskType13.Id
                   });


                //3
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Rapid Technological Obsolescence: Swift obsolescence of technology impacting competitiveness.",
                       RiskTypeId = riskType13.Id
                   });


                //4
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Privacy Violations: Breaches of data privacy laws leading to legal and reputational issues.",
                       RiskTypeId = riskType13.Id
                   });


                //5
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Data Breach and Customer Data Exposure: Unauthorized access leading to exposure of sensitive customer data.",
                       RiskTypeId = riskType13.Id
                   });


                //6
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Software Vulnerabilities: Weaknesses in software that can be exploited by cyberattacks.",
                       RiskTypeId = riskType13.Id
                   });

                //7
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Cloud Service Outages: Disruptions in cloud service availability impacting business operations.",
                       RiskTypeId = riskType13.Id
                   });

                //8
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Legacy System Compatibility: Challenges in integrating older technology with new systems.",
                       RiskTypeId = riskType13.Id
                   });

                //9
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Insider Threats: Malicious actions or data breaches initiated by employees or insiders.",
                       RiskTypeId = riskType13.Id
                   });

                //10
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Third-Party Data Breaches: Data breaches in third-party systems used by the organization.",
                       RiskTypeId = riskType13.Id
                   });

                //11
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Ransomware Attacks: Cyberattacks that encrypt data and demand a ransom for its release.",
                       RiskTypeId = riskType13.Id
                   });

                //12
                riskType13.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Technology Integration Failures: Challenges in integrating new technologies with existing systems.",
                       RiskTypeId = riskType13.Id
                   });



                RiskType.Add(riskType13);

                // Risk Type ///////////////////////////////

                var riskType14 = new RiskType
                {
                    Title = "Strategic Partnership Risk",
                    Description = "Risks associated with collaborations or alliances with external entities, impacting strategic objectives, operational efficiency, or reputational aspects of the organization.\r\n",
                    IsStatic = true,
                    TenantId = _tenantId,
                    LowAppetiteTitle = "Low",
                    LowAppetiteDescription = "Prefers an extremely conservative approach to strategic partnership risk management, avoiding significant collaborative risks to ensure strategic objectives and reputation remain unharmed.\r\n",
                    LowAppetiteExample = "A multinational corporation carefully selects partners and maintains strict contractual terms to minimize risks and protect its reputation in strategic alliances.\r\n",
                    LowMediumAppetiteTitle = "Low-Medium",
                    LowMediumAppetiteDescription = "Prefers prudent strategic partnership practices while cautiously exploring moderate collaborative opportunities, with a focus on risk management to safeguard strategic goals and operational efficiency.\r\n",
                    LowMediumAppetiteExample = "A technology company engages in joint ventures while actively managing partnership risks to ensure shared objectives and protect its reputation in the collaboration.\r\n",
                    ModerateAppetiteTitle = "Medium",
                    ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing strategic partnership risks before entering collaborations, with a commitment to risk management and maintaining efficient partnerships.\r\n",
                    ModerateAppetiteExample = "An automotive manufacturer forms alliances with suppliers while actively monitoring and addressing partnership risks to enhance supply chain efficiency and reputation.\r\n",
                    ModerateHighAppetiteTitle = "Medium-High",
                    ModerateHighAppetiteDescription = "Demonstrates a strong desire to lead in collaborative innovation while maintaining comprehensive strategic partnership risk assessment and mitigation strategies.\r\n",
                    ModerateHighAppetiteExample = "A pharmaceutical company aggressively seeks research partnerships while actively addressing and mitigating partnership risks to accelerate drug development and maintain its reputation.\r\n",
                    HighAppetiteTitle = "High",
                    HighAppetiteDescription = "Willingly accepts substantial partnership risks to aggressively pursue transformative partnerships, prioritizing potential strategic benefits while actively managing and addressing partnership challenges and reputational aspects.\r\n",
                    HighAppetiteExample = "A tech startup actively engages in high-risk collaborations with industry disruptors, accepting significant partnership risks while actively addressing and managing challenges to drive innovation and market leadership.\r\n"
                };

                // Risk Appetite ////////////////////////////

                //1
                riskType14.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 1,
                        Qualitative = "Qualitative: Prefers an extremely conservative approach to strategic partnership risk management, prioritizing due diligence and minimal external collaborations.",
                        Quantitative = "Quantitative: Accepts no more than a 0% probability of negative impacts on strategic objectives due to strategic partnerships annually.",
                        RiskTypeId = riskType14.Id
                    });

                //2
                riskType14.RiskAppetites.Add(
                     new RiskAppetite
                     {
                         TenantId = _tenantId,
                         AppetiteId = 2,
                         Qualitative = "Qualitative: Prepared to manage moderate strategic partnership risks while actively assessing potential partners and monitoring collaborations closely.",
                         Quantitative = "Quantitative: Accepts up to a 0% probability of negative impacts on strategic objectives due to strategic partnerships annually, with rigorous monitoring.",
                         RiskTypeId = riskType14.Id
                     });

                //3
                riskType14.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 3,
                        Qualitative = "Qualitative: Open to moderate strategic partnership risks with a focus on balanced collaborations and proactive issue resolution with partners.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of negative impacts on strategic objectives due to strategic partnerships annually, with effective issue resolution mechanisms.",
                        RiskTypeId = riskType14.Id
                    });

                //4
                riskType14.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 4,
                        Qualitative = "Qualitative: Willing to actively address substantial strategic partnership risks through strategic alignment and investments in partner relationships.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of negative impacts on strategic objectives due to strategic partnerships annually, with investments in partner relationships.",
                        RiskTypeId = riskType14.Id
                    });

                //5
                riskType14.RiskAppetites.Add(
                    new RiskAppetite
                    {
                        TenantId = _tenantId,
                        AppetiteId = 5,
                        Qualitative = "Qualitative: Willingly accepts significant strategic partnership risks to aggressively pursue transformative alliances, with a strong focus on strategic alignment and innovation.",
                        Quantitative = "Quantitative: Accepts up to a 0% probability of negative impacts on strategic objectives due to strategic partnerships annually, with a focus on innovation and strategic alignment.",
                        RiskTypeId = riskType14.Id
                    });

                // RiskType Example

                //1
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Financial Instability of Key Partner: Financial struggles or insolvency of a critical strategic partner.",
                       RiskTypeId = riskType14.Id
                   });


                //2
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Supplier Disruptions: Interruptions in the supply chain affecting production schedules.",
                       RiskTypeId = riskType14.Id
                   });


                //3
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Partner Disputes: Disagreements between partners that may lead to contract terminations.",
                       RiskTypeId = riskType14.Id
                   });


                //4
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Dependence on a Single Partner: Heavy reliance on one partner for essential resources or services.",
                       RiskTypeId = riskType14.Id
                   });


                //5
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property Disputes: Disagreements with partners over ownership of intellectual property.",
                       RiskTypeId = riskType14.Id
                   });


                //6
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Quality Control Issues with Suppliers: Supplier-related quality problems affecting product quality.",
                       RiskTypeId = riskType14.Id
                   });

                //7
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Partner's Regulatory Non-Compliance: Partners failing to adhere to industry regulations.",
                       RiskTypeId = riskType14.Id
                   });

                //8
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Strategic Partner's Reputation Damage: Actions of a partner harming the reputation of the organization.",
                       RiskTypeId = riskType14.Id
                   });

                //9
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Supplier Dependency: Heavy reliance on a single supplier for critical materials or components.",
                       RiskTypeId = riskType14.Id
                   });

                //10
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Intellectual Property Infringement Claims: Legal claims related to the infringement of intellectual property rights.",
                       RiskTypeId = riskType14.Id
                   });

                //11
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Joint Venture Dissolution: Disagreements leading to the dissolution of joint ventures.",
                       RiskTypeId = riskType14.Id
                   });

                //12
                riskType14.RiskTypeExamples.Add(
                   new RiskTypeExample
                   {
                       TenantId = _tenantId,
                       Example = "Change in Ownership or Leadership: Leadership changes within strategic partners impacting relationships.",
                       RiskTypeId = riskType14.Id
                   });

                RiskType.Add(riskType14);

                _context.AddRange(RiskType);
                _context.SaveChanges();
            }
        }

    }

}
