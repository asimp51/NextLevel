using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GRC.WorkManagement.Dtos
{
    public class GanttData
    {
       
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public DateTime BaselineStartDate { get; set; }
            public DateTime BaselineEndDate { get; set; }
            public decimal? Duration { get; set; }
            public int? Progress { get; set; }
            public bool IsManual { get; set; }
            public int Work { get; set; }
            public string Predecessor { get; set; }
            public List<GanttData> SubTasks { get; set; }
            public long[] ResourceId { get; set; }
            public List<GanttResources> Resources { get; set; }
            public string Notes { get; set; }
            public int? ParentId { get; set; }
            public string TaskType { get; set; }
        public int? Type { get; set; }

        public List<GanttIndicators> Indicators { get; set; }
            public List<GanttSegment> Segments { get; set; }
            public static List<GanttData> ProjectNewData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Product concept",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Child11 = new GanttData()
            {
                Id = 2,
                Name = "Defining the product and its usage",
                StartDate = new DateTime(2019, 04, 02),
                Progress = 30,
                Duration = 3,
            };

            GanttData Child12 = new GanttData()
            {
                Id = 3,
                Name = "Defining target audience",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 3,
            };

            GanttData Child13 = new GanttData()
            {
                Id = 4,
                Name = "Prepare product sketch and notes",
                StartDate = new DateTime(2019, 04, 02),
                Progress = 30,
                Duration = 2,
                Predecessor = "2"
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Concept approval",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Predecessor = "3, 4",
                Indicators = new List<GanttIndicators>(),
            };
            GanttIndicators indicator1 = new GanttIndicators()
            {
                date = new DateTime(2019, 04, 10),
                name = "Design Phase",
                tooltip = "Design phase completed",
                iconClass = "designPhase e-icons"
            };
            Record2.Indicators.Add(indicator1);
            GanttData Record3 = new GanttData()
            {
                Id = 6,
                Name = "Market research",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record6Child1 = new GanttData()
            {
                Id = 7,
                Name = "Demand analysis",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record7Child1 = new GanttData()
            {
                Id = 8,
                Name = "Customer strength",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "5",
                Progress = 30
            };

            GanttData Record7Child2 = new GanttData()
            {
                Id = 9,
                Name = "Market opportunity analysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "5",
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttData Record6Child2 = new GanttData()
            {
                Id = 10,
                Name = "Competitor analysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
            };
            GanttData Record6Child3 = new GanttData()
            {
                Id = 11,
                Name = "Product strength analsysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "9",
            };
            GanttData Record6Child4 = new GanttData()
            {
                Id = 12,
                Name = "Research complete",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 0,
                Predecessor = "10",
                Indicators = new List<GanttIndicators>(),
            };

            GanttIndicators indicator2 = new GanttIndicators()
            {
                date = new DateTime(2019, 04, 20),
                name = "Research completed",
                tooltip = "Research completed",
                iconClass = "researchPhase e-icons"
            };
            Record6Child4.Indicators.Add(indicator2);

            Record3.SubTasks.Add(Record6Child1);
            Record3.SubTasks.Add(Record6Child2);
            Record3.SubTasks.Add(Record6Child3);
            Record3.SubTasks.Add(Record6Child4);

            GanttData Record4 = new GanttData()
            {
                Id = 13,
                Name = "Product design and development",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record13Child1 = new GanttData()
            {
                Id = 14,
                Name = "Functionality design",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "12"
            };
            GanttData Record13Child2 = new GanttData()
            {
                Id = 15,
                Name = "Quality design",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "12"
            };
            GanttData Record13Child3 = new GanttData()
            {
                Id = 16,
                Name = "Define reliability",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "15"
            };
            GanttData Record13Child4 = new GanttData()
            {
                Id = 17,
                Name = "Identifying raw materials",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "15"
            };
            GanttData Record13Child5 = new GanttData()
            {
                Id = 18,
                Name = "Define cost plan",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record18Child1 = new GanttData()
            {
                Id = 19,
                Name = "Manufacturing cost",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "17",
                Progress = 30
            };
            GanttData Record18Child2 = new GanttData()
            {
                Id = 20,
                Name = "Selling cost",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "17",
            };
            Record13Child5.SubTasks.Add(Record18Child1);
            Record13Child5.SubTasks.Add(Record18Child2);

            GanttData Record13Child6 = new GanttData()
            {
                Id = 21,
                Name = "Development of the final design",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record21Child1 = new GanttData()
            {
                Id = 22,
                Name = "Defining dimensions and package volume",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "19, 20",
                Progress = 30
            };
            GanttData Record21Child2 = new GanttData()
            {
                Id = 23,
                Name = "Develop design to meet industry standards",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "22",
            };
            GanttData Record21Child3 = new GanttData()
            {
                Id = 24,
                Name = "Include all the details",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "23",
            };
            Record13Child6.SubTasks.Add(Record21Child1);
            Record13Child6.SubTasks.Add(Record21Child2);
            Record13Child6.SubTasks.Add(Record21Child3);
            GanttData Record13Child7 = new GanttData()
            {
                Id = 25,
                Name = "CAD computer-aided design",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "24"
            };
            GanttData Record13Child8 = new GanttData()
            {
                Id = 26,
                Name = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "25"
            };
            GanttData Record13Child9 = new GanttData()
            {
                Id = 27,
                Name = "Design complete",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 0,
                Predecessor = "26",
            };
            GanttData Record5 = new GanttData()
            {
                Id = 28,
                Name = "Prototype testing",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "27"
            };
            GanttData Record6 = new GanttData()
            {
                Id = 29,
                Name = "Include feedback",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "28ss",
                Indicators = new List<GanttIndicators>(),
            };

            GanttIndicators indicator3 = new GanttIndicators()
            {
                date = new DateTime(2019, 05, 24),
                name = "Production phase",
                tooltip = "Production phase completed",
                iconClass = "productionPhase e-icons"
            };
            Record6.Indicators.Add(indicator3);

            GanttData Record7 = new GanttData()
            {
                Id = 30,
                Name = "Manufacturing",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 5,
                Progress = 30,
                Predecessor = "28, 29"
            };
            GanttData Record8 = new GanttData()
            {
                Id = 31,
                Name = "Assembling materials to finsihed goods",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 5,
                Predecessor = "30"
            };
            Record4.SubTasks.Add(Record13Child1);
            Record4.SubTasks.Add(Record13Child2);
            Record4.SubTasks.Add(Record13Child3);
            Record4.SubTasks.Add(Record13Child4);
            Record4.SubTasks.Add(Record13Child5);
            Record4.SubTasks.Add(Record13Child6);
            Record4.SubTasks.Add(Record13Child7);
            Record4.SubTasks.Add(Record13Child8);
            Record4.SubTasks.Add(Record13Child9);

            GanttData Record9 = new GanttData()
            {
                Id = 32,
                Name = "Feedback and testing",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record9Child1 = new GanttData()
            {
                Id = 33,
                Name = "Internal testing and feedback",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 45,
                Predecessor = "31",
            };
            GanttData Record9Child2 = new GanttData()
            {
                Id = 34,
                Name = "Customer testing and feedback",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 50,
                Predecessor = "33",
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);
            GanttData Record10 = new GanttData()
            {
                Id = 35,
                Name = "Final product development",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record10Child1 = new GanttData()
            {
                Id = 36,
                Name = "Important improvements",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "34",
            };
            GanttData Record10Child2 = new GanttData()
            {
                Id = 37,
                Name = "Address any unforeseen issues",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "36ss",
                Indicators = new List<GanttIndicators>()
            };

            GanttIndicators indicator4 = new GanttIndicators()
            {
                date = new DateTime(2019, 06, 21),
                name = "Sales and marketing",
                tooltip = "Sales and marketing",
                iconClass = "salesPhase e-icons"
            };
            Record10Child2.Indicators.Add(indicator4);

            Record10.SubTasks.Add(Record10Child1);
            Record10.SubTasks.Add(Record10Child2);
            GanttData Record11 = new GanttData()
            {
                Id = 38,
                Name = "Final product",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record11Child1 = new GanttData()
            {
                Id = 39,
                Name = "Branding product",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "37",
            };
            GanttData Record11Child2 = new GanttData()
            {
                Id = 40,
                Name = "Marketing and presales",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "39",
            };
            Record11.SubTasks.Add(Record11Child1);
            Record11.SubTasks.Add(Record11Child2);
            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            //GanttDataCollection.Add(Record6);
            //GanttDataCollection.Add(Record7);
            //GanttDataCollection.Add(Record8);
            //GanttDataCollection.Add(Record9);
            //GanttDataCollection.Add(Record10);
            //GanttDataCollection.Add(Record11);
            return GanttDataCollection;
        }
            public static List<GanttData> TaskModeData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Parent Task 1",
                StartDate = new DateTime(2017, 02, 27),
                EndDate = new DateTime(2017, 03, 03),
                Progress = 40,
                IsManual = true,
                ResourceId = new long[] { 1 },
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Child Task 1",
                StartDate = new DateTime(2017, 02, 27),
                EndDate = new DateTime(2017, 03, 03),
                Progress = 40,
                ResourceId = new long[] { 2, 3 },
            };
            GanttData Record1Child2 = new GanttData()
            {
                Id = 3,
                Name = "Child Task 2",
                StartDate = new DateTime(2017, 02, 26),
                EndDate = new DateTime(2017, 03, 03),
                Progress = 40,
                IsManual = true
            };
            GanttData Record1Child3 = new GanttData()
            {
                Id = 4,
                Name = "Child Task 3",
                StartDate = new DateTime(2017, 02, 27),
                Duration = 5,
                Progress = 40,
                EndDate = new DateTime(2017, 03, 03)
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Parent Task 2",
                StartDate = new DateTime(2017, 03, 05),
                EndDate = new DateTime(2017, 03, 09),
                Progress = 40,
                IsManual = true,
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 6,
                Name = "Child Task 1",
                StartDate = new DateTime(2017, 03, 06),
                EndDate = new DateTime(2017, 03, 09),
                Progress = 40,
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 7,
                Name = "Child Task 2",
                StartDate = new DateTime(2017, 03, 06),
                EndDate = new DateTime(2017, 03, 09),
                Progress = 40
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 8,
                Name = "Child Task 3",
                StartDate = new DateTime(2017, 02, 28),
                EndDate = new DateTime(2017, 03, 05),
                Progress = 40,
                IsManual = true
            };
            GanttData Record2Child4 = new GanttData()
            {
                Id = 9,
                Name = "Child Task 4",
                StartDate = new DateTime(2017, 03, 04),
                EndDate = new DateTime(2017, 03, 09),
                Progress = 40,
                IsManual = true
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            GanttData Record3 = new GanttData()
            {
                Id = 10,
                Name = "Parent Task 3",
                StartDate = new DateTime(2017, 03, 13),
                EndDate = new DateTime(2017, 03, 17),
                Progress = 40,
                IsManual = true,
                SubTasks = new List<GanttData>(),
            };
            GanttData Record3Child1 = new GanttData()
            {
                Id = 11,
                Name = "Child Task 1",
                StartDate = new DateTime(2017, 03, 13),
                EndDate = new DateTime(2017, 03, 17),
                Progress = 40
            };
            GanttData Record3Child2 = new GanttData()
            {
                Id = 12,
                Name = "Child Task 2",
                StartDate = new DateTime(2017, 03, 13),
                EndDate = new DateTime(2017, 03, 17),
                Progress = 40
            };
            GanttData Record3Child3 = new GanttData()
            {
                Id = 13,
                Name = "Child Task 3",
                StartDate = new DateTime(2017, 03, 13),
                EndDate = new DateTime(2017, 03, 17),
                Progress = 40
            };
            GanttData Record3Child4 = new GanttData()
            {
                Id = 14,
                Name = "Child Task 4",
                StartDate = new DateTime(2017, 03, 12),
                EndDate = new DateTime(2017, 03, 17),
                Progress = 40,
                IsManual = true
            };
            GanttData Record3Child5 = new GanttData()
            {
                Id = 15,
                Name = "Child Task 5",
                StartDate = new DateTime(2017, 03, 13),
                EndDate = new DateTime(2017, 03, 17),
                Progress = 40,
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);
            Record3.SubTasks.Add(Record3Child5);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            return GanttDataCollection;
        }
        public static List<GanttData> TemplateData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Product concept",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Child11 = new GanttData()
            {
                Id = 2,
                Name = "Defining the product and its usage",
                StartDate = new DateTime(2019, 04, 02),
                Progress = 30,
                Duration = 3,
                ResourceId = new long[] { 2 }
            };

            GanttData Child12 = new GanttData()
            {
                Id = 3,
                Name = "Defining target audience",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 3,
                ResourceId = new long[] { 3 }
            };

            GanttData Child13 = new GanttData()
            {
                Id = 4,
                Name = "Prepare product sketch and notes",
                StartDate = new DateTime(2019, 04, 02),
                Progress = 30,
                Duration = 2,
                Predecessor = "2",
                ResourceId = new long[] { 4 }
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Concept approval",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Predecessor = "3, 4",
                ResourceId = new long[] { 1 }
            };

            GanttData Record3 = new GanttData()
            {
                Id = 6,
                Name = "Market research",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record6Child1 = new GanttData()
            {
                Id = 7,
                Name = "Demand analysis",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record7Child1 = new GanttData()
            {
                Id = 8,
                Name = "Customer strength",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "5",
                Progress = 30,
                ResourceId = new long[] { 5 }
            };

            GanttData Record7Child2 = new GanttData()
            {
                Id = 9,
                Name = "Market opportunity analysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "5",
                ResourceId = new long[] { 6 }
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttData Record6Child2 = new GanttData()
            {
                Id = 10,
                Name = "Competitor analysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
                ResourceId = new long[] { 4 }
            };
            GanttData Record6Child3 = new GanttData()
            {
                Id = 11,
                Name = "Product strength analsysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "9",
                ResourceId = new long[] { 8 }
            };
            Record3.SubTasks.Add(Record6Child1);
            Record3.SubTasks.Add(Record6Child2);
            Record3.SubTasks.Add(Record6Child3);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            return GanttDataCollection;
        }
        public static List<GanttData> ZoomingData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Product concept",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Child11 = new GanttData()
            {
                Id = 2,
                Name = "Defining the product and its usage",
                StartDate = new DateTime(2019, 04, 02),
                Progress = 30,
                Duration = 3,
            };

            GanttData Child12 = new GanttData()
            {
                Id = 3,
                Name = "Defining target audience",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 3,
            };

            GanttData Child13 = new GanttData()
            {
                Id = 4,
                Name = "Prepare product sketch and notes",
                StartDate = new DateTime(2019, 04, 02),
                Progress = 30,
                Duration = 2,
                Predecessor = "2"
            };
            Record1.SubTasks.Add(Child11);
            Record1.SubTasks.Add(Child12);
            Record1.SubTasks.Add(Child13);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Concept approval",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Predecessor = "3, 4",
            };

            GanttData Record3 = new GanttData()
            {
                Id = 6,
                Name = "Market research",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record6Child1 = new GanttData()
            {
                Id = 7,
                Name = "Demand analysis",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record7Child1 = new GanttData()
            {
                Id = 8,
                Name = "Customer strength",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "5",
                Progress = 30
            };

            GanttData Record7Child2 = new GanttData()
            {
                Id = 9,
                Name = "Market opportunity analysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "5",
            };
            Record6Child1.SubTasks.Add(Record7Child1);
            Record6Child1.SubTasks.Add(Record7Child2);

            GanttData Record6Child2 = new GanttData()
            {
                Id = 10,
                Name = "Competitor analysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "7, 8",
                Progress = 30,
            };
            GanttData Record6Child3 = new GanttData()
            {
                Id = 11,
                Name = "Product strength analsysis",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Predecessor = "9",
            };
            GanttData Record6Child4 = new GanttData()
            {
                Id = 12,
                Name = "Research complete",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 1,
                Predecessor = "10",
            };
            Record3.SubTasks.Add(Record6Child1);
            Record3.SubTasks.Add(Record6Child2);
            Record3.SubTasks.Add(Record6Child3);
            Record3.SubTasks.Add(Record6Child4);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            return GanttDataCollection;
        }
        public static List<GanttResources> EditingResources()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Fuller King"
            };
            GanttResources Record5 = new GanttResources()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller"
            };
            GanttResources Record6 = new GanttResources()
            {
                ResourceId = 6,
                ResourceName = "Van Jack"
            };
            GanttResources Record7 = new GanttResources()
            {
                ResourceId = 7,
                ResourceName = "Fuller Buchanan"
            };
            GanttResources Record8 = new GanttResources()
            {
                ResourceId = 8,
                ResourceName = "Jack Davolio"
            };
            GanttResources Record9 = new GanttResources()
            {
                ResourceId = 9,
                ResourceName = "Tamer Vinet"
            };
            GanttResources Record10 = new GanttResources()
            {
                ResourceId = 10,
                ResourceName = "Vinet Fuller"
            };
            GanttResources Record11 = new GanttResources()
            {
                ResourceId = 11,
                ResourceName = "Bergs Anton"
            };
            GanttResources Record12 = new GanttResources()
            {
                ResourceId = 12,
                ResourceName = "Construction Supervisor"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            GanttResourcesCollection.Add(Record6);
            GanttResourcesCollection.Add(Record7);
            GanttResourcesCollection.Add(Record8);
            GanttResourcesCollection.Add(Record9);
            GanttResourcesCollection.Add(Record10);
            GanttResourcesCollection.Add(Record11);
            GanttResourcesCollection.Add(Record12);
            return GanttResourcesCollection;
        }
        public static List<GanttData> EditingData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project initiation",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Identify site location",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Progress = 30,
                ResourceId = new long[] { 1 },
                Notes = "Measure the total property area alloted for construction"
            };
            GanttData Record1Child2 = new GanttData()
            {
                Id = 3,
                Name = "Perform soil test",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 4,
                Predecessor = "2",
                ResourceId = new long[] { 2, 3, 5 },
                Notes = "Obtain an engineered soil test of lot where construction is planned.From an engineer or company specializing in soil testing"
            };
            GanttData Record1Child3 = new GanttData()
            {
                Id = 4,
                Name = "Soil test approval",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Progress = 30,
                Predecessor = "3"
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Project estimation",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 6,
                Name = "Develop floor plan for estimation",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "4",
                ResourceId = new long[] { 4 },
                Notes = "Develop floor plans and obtain a materials list for estimations"
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 7,
                Name = "List materials",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "6",
                ResourceId = new long[] { 4, 8 },
                Notes = ""
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 8,
                Name = "Estimation approval",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 0,
                Predecessor = "7",
                ResourceId = new long[] { 12, 5 },
                Notes = ""
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttData Record3 = new GanttData()
            {
                Id = 9,
                Name = "Sign contract",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 1,
                Predecessor = "8",
                Progress = 30,
                ResourceId = new long[] { 12 },
                Notes = "If required obtain approval from HOA (homeowners association) or ARC (architectural review committee)"
            };

            GanttData Record4 = new GanttData()
            {
                Id = 10,
                Name = "Project approval and kick off",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                Duration = 0,
                Predecessor = "9",
            };

            GanttData Record5 = new GanttData()
            {
                Id = 11,
                Name = "Site work",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record5Child1 = new GanttData()
            {
                Id = 12,
                Name = "Clear the building site",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "9",
                ResourceId = new long[] { 6, 7 },
                Notes = "Clear the building site (demolition of existing home if necessary)"
            };
            GanttData Record5Child2 = new GanttData()
            {
                Id = 13,
                Name = "Install temporary power service",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "12",
                ResourceId = new long[] { 6, 7 },
                Notes = ""
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            GanttData Record6 = new GanttData()
            {
                Id = 14,
                Name = "Foundation",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record6Child1 = new GanttData()
            {
                Id = 15,
                Name = "Excavate for foundations",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "13",
                ResourceId = new long[] { 2, 8 },
                Notes = "Excavate the foundation and dig footers (Scope of work is dependent of foundation designed by engineer)"
            };
            GanttData Record6Child2 = new GanttData()
            {
                Id = 16,
                Name = "Dig footer",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "15FF",
                ResourceId = new long[] { 8 },
                Notes = ""
            };
            GanttData Record6Child3 = new GanttData()
            {
                Id = 17,
                Name = "Install plumbing grounds",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "15",
                ResourceId = new long[] { 9 },
                Notes = ""
            };
            GanttData Record6Child4 = new GanttData()
            {
                Id = 18,
                Name = "Pour a foundation and footer with concrete",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 1,
                Predecessor = "17",
                ResourceId = new long[] { 8, 9, 10 },
                Notes = ""
            };
            GanttData Record6Child5 = new GanttData()
            {
                Id = 19,
                Name = "Cure basement walls",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 4,
                Progress = 30,
                Predecessor = "18",
                ResourceId = new long[] { 10 },
                Notes = ""
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            Record6.SubTasks.Add(Record6Child3);
            Record6.SubTasks.Add(Record6Child4);
            Record6.SubTasks.Add(Record6Child5);


            GanttData Record7 = new GanttData()
            {
                Id = 20,
                Name = "Framing",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record7Child1 = new GanttData()
            {
                Id = 21,
                Name = "Add load-bearing structure",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "19",
                ResourceId = new long[] { 4, 5 },
                Notes = "Build the main load-bearing structure out of thick pieces of wood and possibly metal I-beams for large spans with few supports"
            };
            GanttData Record7Child2 = new GanttData()
            {
                Id = 22,
                Name = "Install floor joists",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "21",
                ResourceId = new long[] { 2, 3 },
                Notes = "Add floor and ceiling joists and install subfloor panels"
            };
            GanttData Record7Child3 = new GanttData()
            {
                Id = 23,
                Name = "Add ceiling joists",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "22SS",
                ResourceId = new long[] { 5 },
                Notes = ""
            };
            GanttData Record7Child4 = new GanttData()
            {
                Id = 24,
                Name = "Install subfloor panels",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "23",
                ResourceId = new long[] { 8, 9 },
                Notes = ""
            };
            GanttData Record7Child5 = new GanttData()
            {
                Id = 25,
                Name = "Frame floor walls",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "24",
                ResourceId = new long[] { 10 },
                Notes = ""
            };
            GanttData Record7Child6 = new GanttData()
            {
                Id = 26,
                Name = "Frame floor decking",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "25SS",
                ResourceId = new long[] { 4, 8 },
                Notes = ""
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);
            Record7.SubTasks.Add(Record7Child4);
            Record7.SubTasks.Add(Record7Child5);
            Record7.SubTasks.Add(Record7Child6);

            GanttData Record8 = new GanttData()
            {
                Id = 27,
                Name = "Exterior finishing",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record8Child1 = new GanttData()
            {
                Id = 28,
                Name = "Cover outer walls and roof in OSB",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "26",
                ResourceId = new long[] { 2, 8 },
                Notes = "Cover outer walls and roof in OSB or plywood and a water-resistive barrier"
            };
            GanttData Record8Child2 = new GanttData()
            {
                Id = 29,
                Name = "Add water resistive barrier",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "28",
                ResourceId = new long[] { 1, 10 },
                Notes = "Cover the walls with siding, typically vinyl, wood, or brick veneer but possibly stone or other materials"
            };
            GanttData Record8Child3 = new GanttData()
            {
                Id = 30,
                Name = "Install roof shingles",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "29",
                ResourceId = new long[] { 8, 9 },
                Notes = "Install roof shingles or other covering for flat roof"
            };
            GanttData Record8Child4 = new GanttData()
            {
                Id = 31,
                Name = "Install windows",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "29",
                ResourceId = new long[] { 7 },
                Notes = ""
            };
            Record8.SubTasks.Add(Record8Child1);
            Record8.SubTasks.Add(Record8Child2);
            Record8.SubTasks.Add(Record8Child3);
            Record8.SubTasks.Add(Record8Child4);

            GanttData Record9 = new GanttData()
            {
                Id = 32,
                Name = "Utilities",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record9Child1 = new GanttData()
            {
                Id = 33,
                Name = "Install internal plumbing",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "26",
                ResourceId = new long[] { 1, 10 },
            };
            GanttData Record9Child2 = new GanttData()
            {
                Id = 34,
                Name = "Install HVAC",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "33",
                ResourceId = new long[] { 4, 9 },
                Notes = "Add internal plumbing, HVAC, electrical, and natural gas utilities"
            };
            GanttData Record9Child3 = new GanttData()
            {
                Id = 35,
                Name = "Electrical utilities",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "34",
            };
            GanttData Record9Child4 = new GanttData()
            {
                Id = 36,
                Name = "Natural gas utilities",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "35",
                ResourceId = new long[] { 11 },
            };
            GanttData Record9Child5 = new GanttData()
            {
                Id = 37,
                Name = "Install bathroom fixtures",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "35",
                ResourceId = new long[] { 3, 7 },
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);
            Record9.SubTasks.Add(Record9Child3);
            Record9.SubTasks.Add(Record9Child4);
            Record9.SubTasks.Add(Record9Child5);

            GanttData Record10 = new GanttData()
            {
                Id = 38,
                Name = "Interior finsihing",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record10Child1 = new GanttData()
            {
                Id = 39,
                Name = "Install insulation",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "37",
                ResourceId = new long[] { 1, 8 },
                Notes = "Frame interior walls with wooden 2×4s"
            };
            GanttData Record10Child2 = new GanttData()
            {
                Id = 40,
                Name = "Install  drywall panels",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "39",
                ResourceId = new long[] { 5 },
                Notes = "Install insulation and interior drywall panels (cementboard for wet areas) and to complete walls and ceilings"
            };
            GanttData Record10Child3 = new GanttData()
            {
                Id = 41,
                Name = "Spackle",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "40",
                ResourceId = new long[] { 10 },
            };
            GanttData Record10Child4 = new GanttData()
            {
                Id = 42,
                Name = "Apply primer",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "41",
                ResourceId = new long[] { 10, 11 },
            };
            GanttData Record10Child5 = new GanttData()
            {
                Id = 43,
                Name = "Paint wall and ceilings",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "42",
                ResourceId = new long[] { 2, 9 },
            };
            GanttData Record10Child6 = new GanttData()
            {
                Id = 44,
                Name = "Install modular kitchen",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "43",
                ResourceId = new long[] { 5, 7 },
            };
            Record10.SubTasks.Add(Record10Child1);
            Record10.SubTasks.Add(Record10Child2);
            Record10.SubTasks.Add(Record10Child3);
            Record10.SubTasks.Add(Record10Child4);
            Record10.SubTasks.Add(Record10Child5);
            Record10.SubTasks.Add(Record10Child6);


            GanttData Record11 = new GanttData()
            {
                Id = 45,
                Name = "Flooring",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record11Child1 = new GanttData()
            {
                Id = 46,
                Name = "Tile kitchen, bathroom and entry walls",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "44",
                ResourceId = new long[] { 4, 9, 3 },
                Notes = "Additional tiling on top of cementboard for wet areas, such as the bathroom and kitchen backsplash"
            };
            GanttData Record11Child2 = new GanttData()
            {
                Id = 47,
                Name = "Tile floor",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "46SS",
                ResourceId = new long[] { 2, 8 },
                Notes = "Installation of final floor covering, such as floor tile, carpet, or wood flooring"
            };
            Record11.SubTasks.Add(Record11Child1);
            Record11.SubTasks.Add(Record11Child2);

            GanttData Record12 = new GanttData()
            {
                Id = 48,
                Name = "Final acceptance",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record12Child1 = new GanttData()
            {
                Id = 49,
                Name = "Final inspection",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "47",
                ResourceId = new long[] { 12 },
                Notes = "Ensure the contracted items"
            };
            GanttData Record12Child2 = new GanttData()
            {
                Id = 50,
                Name = "Cleanup for occupancy",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "49",
                ResourceId = new long[] { 1, 5 },
                Notes = "Installation of major appliances"
            };
            GanttData Record12Child3 = new GanttData()
            {
                Id = 51,
                Name = "Property handover",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 0,
                Predecessor = "50",
                Notes = "Ending the contract"
            };
            Record12.SubTasks.Add(Record12Child1);
            Record12.SubTasks.Add(Record12Child2);
            Record12.SubTasks.Add(Record12Child3);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            //GanttDataCollection.Add(Record7);
            //GanttDataCollection.Add(Record8);
            //GanttDataCollection.Add(Record9);
            //GanttDataCollection.Add(Record10);
            //GanttDataCollection.Add(Record11);
            //GanttDataCollection.Add(Record12);
            return GanttDataCollection;
        }
        public static List<GanttData> RemoteData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Germination",
                StartDate = new DateTime(2019, 03, 01),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Dry seed (caryopsis)",
                StartDate = new DateTime(2019, 03, 01),
                Duration = 0,
            };
            GanttData Record1Child2 = new GanttData()
            {
                Id = 3,
                Name = "Seed imbibition complete",
                StartDate = new DateTime(2019, 03, 01),
                Duration = 3,
                Predecessor = "2"
            };
            GanttData Record1Child3 = new GanttData()
            {
                Id = 4,
                Name = "Radicle emerged from caryopsis",
                StartDate = new DateTime(2019, 03, 04),
                Duration = 2,
                Predecessor = "3"
            };
            GanttData Record1Child4 = new GanttData()
            {
                Id = 5,
                Name = "Coleoptile emerged from caryopsis",
                StartDate = new DateTime(2019, 03, 06),
                Duration = 2,
                Predecessor = "4"
            };
            GanttData Record1Child5 = new GanttData()
            {
                Id = 6,
                Name = "Emergence: coleoptile penetrates soil surface (cracking stage)",
                StartDate = new DateTime(2019, 03, 08),
                Duration = 2,
                Predecessor = "5"
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);
            Record1.SubTasks.Add(Record1Child4);
            Record1.SubTasks.Add(Record1Child5);


            GanttData Record2 = new GanttData()
            {
                Id = 7,
                Name = "Leaf development",
                StartDate = new DateTime(2019, 03, 10),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 8,
                Name = "First leaf through coleoptile",
                StartDate = new DateTime(2019, 03, 10),
                Duration = 1,
                Predecessor = "6"
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 9,
                Name = "First leaf unfolded",
                StartDate = new DateTime(2019, 03, 11),
                Duration = 1,
                Predecessor = "8"
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 10,
                Name = "3 leaves unfolded",
                StartDate = new DateTime(2019, 03, 12),
                Duration = 2,
                Predecessor = "9"
            };
            GanttData Record2Child4 = new GanttData()
            {
                Id = 11,
                Name = "9 or more leaves unfolded",
                StartDate = new DateTime(2019, 03, 14),
                Duration = 5,
                Predecessor = "10"
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            GanttData Record3 = new GanttData()
            {
                Id = 12,
                Name = "Tillering",
                StartDate = new DateTime(2019, 03, 18),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record3Child1 = new GanttData()
            {
                Id = 13,
                Name = "Beginning of tillering: first tiller detectable",
                StartDate = new DateTime(2019, 03, 18),
                Duration = 0,
                Predecessor = "11"
            };
            GanttData Record3Child2 = new GanttData()
            {
                Id = 14,
                Name = "2 tillers detectable",
                StartDate = new DateTime(2019, 03, 19),
                Duration = 3,
                Predecessor = "13"
            };
            GanttData Record3Child3 = new GanttData()
            {
                Id = 15,
                Name = "3 tillers detectable",
                StartDate = new DateTime(2019, 03, 22),
                Duration = 3,
                Predecessor = "14"
            };
            GanttData Record3Child4 = new GanttData()
            {
                Id = 16,
                Name = "Maximum no. of tillers detectable",
                StartDate = new DateTime(2019, 03, 25),
                Duration = 6,
                Predecessor = "15"
            };
            GanttData Record3Child5 = new GanttData()
            {
                Id = 17,
                Name = "End of tillering",
                StartDate = new DateTime(2019, 03, 30),
                Duration = 0,
                Predecessor = "16"
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);
            Record3.SubTasks.Add(Record3Child5);

            GanttData Record4 = new GanttData()
            {
                Id = 18,
                Name = "Stem elongation",
                StartDate = new DateTime(2019, 03, 30),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record4Child1 = new GanttData()
            {
                Id = 19,
                Name = "Beginning of stem elongation: pseudostem and tillers erect, first internode begins to elongate, top of inflorescence at least 1 cm above tillering node",
                StartDate = new DateTime(2019, 03, 30),
                Duration = 0,
                Predecessor = "17"
            };
            GanttData Record4Child2 = new GanttData()
            {
                Id = 20,
                Name = "First node at least 1 cm above tillering node",
                StartDate = new DateTime(2019, 03, 31),
                Duration = 1,
                Predecessor = "19"
            };
            GanttData Record4Child3 = new GanttData()
            {
                Id = 21,
                Name = "Node 3 at least 2 cm above node 2",
                StartDate = new DateTime(2019, 04, 01),
                Duration = 2,
                Predecessor = "20"
            };
            GanttData Record4Child4 = new GanttData()
            {
                Id = 22,
                Name = "Flag leaf just visible, still rolled",
                StartDate = new DateTime(2019, 04, 03),
                Duration = 4,
                Predecessor = "21"
            };
            GanttData Record4Child5 = new GanttData()
            {
                Id = 23,
                Name = "Flag leaf stage: flag leaf fully unrolled, ligule just visible",
                StartDate = new DateTime(2019, 04, 07),
                Duration = 2,
                Predecessor = "22"
            };
            Record4.SubTasks.Add(Record4Child1);
            Record4.SubTasks.Add(Record4Child2);
            Record4.SubTasks.Add(Record4Child3);
            Record4.SubTasks.Add(Record4Child4);
            Record4.SubTasks.Add(Record4Child5);

            GanttData Record5 = new GanttData()
            {
                Id = 24,
                Name = "Booting",
                StartDate = new DateTime(2019, 04, 09),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record5Child1 = new GanttData()
            {
                Id = 25,
                Name = "Early boot stage: flag leaf sheath extending",
                StartDate = new DateTime(2019, 04, 09),
                Duration = 2,
                Predecessor = "23"
            };
            GanttData Record5Child2 = new GanttData()
            {
                Id = 26,
                Name = "Mid boot stage: flag leaf sheath just visibly swollen",
                StartDate = new DateTime(2019, 04, 11),
                Duration = 2,
                Predecessor = "25"
            };
            GanttData Record5Child3 = new GanttData()
            {
                Id = 27,
                Name = "Late boot stage: flag leaf sheath swollen",
                StartDate = new DateTime(2019, 04, 13),
                Duration = 2,
                Predecessor = "26"
            };
            GanttData Record5Child4 = new GanttData()
            {
                Id = 28,
                Name = "Flag leaf sheath opening",
                StartDate = new DateTime(2019, 04, 15),
                Duration = 2,
                Predecessor = "27"
            };
            GanttData Record5Child5 = new GanttData()
            {
                Id = 29,
                Name = "First awns visible (in awned forms only)",
                StartDate = new DateTime(2019, 04, 17),
                Duration = 2,
                Predecessor = "28"
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);
            Record5.SubTasks.Add(Record5Child3);
            Record5.SubTasks.Add(Record5Child4);
            Record5.SubTasks.Add(Record5Child5);


            GanttData Record6 = new GanttData()
            {
                Id = 30,
                Name = "Inflorescence emergence, heading",
                StartDate = new DateTime(2019, 04, 18),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record6Child1 = new GanttData()
            {
                Id = 31,
                Name = "Beginning of heading: tip of inflorescence emerged from sheath, first spikelet just visible",
                StartDate = new DateTime(2019, 04, 18),
                Duration = 0,
                Predecessor = "29"
            };
            GanttData Record6Child2 = new GanttData()
            {
                Id = 32,
                Name = "20% of inflorescence emerged",
                StartDate = new DateTime(2019, 04, 19),
                Duration = 3,
                Predecessor = "31"
            };
            GanttData Record6Child3 = new GanttData()
            {
                Id = 33,
                Name = "40% of inflorescence emerged",
                StartDate = new DateTime(2019, 04, 22),
                Duration = 2,
                Predecessor = "32"
            };
            GanttData Record6Child4 = new GanttData()
            {
                Id = 34,
                Name = "Middle of heading: half of inflorescence emerged",
                StartDate = new DateTime(2019, 04, 23),
                Duration = 0,
                Predecessor = "33"
            };
            GanttData Record6Child5 = new GanttData()
            {
                Id = 35,
                Name = "60% of inflorescence emerged",
                StartDate = new DateTime(2019, 04, 24),
                Duration = 2,
                Predecessor = "34"
            };
            GanttData Record6Child6 = new GanttData()
            {
                Id = 36,
                Name = "80% of inflorescence emerged",
                StartDate = new DateTime(2018, 04, 26),
                Duration = 3,
                Predecessor = "35"
            };
            GanttData Record6Child7 = new GanttData()
            {
                Id = 37,
                Name = "End of heading: inflorescence fully emerged",
                StartDate = new DateTime(2018, 04, 28),
                Duration = 0,
                Predecessor = "36"
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            Record6.SubTasks.Add(Record6Child3);
            Record6.SubTasks.Add(Record6Child4);
            Record6.SubTasks.Add(Record6Child5);
            Record6.SubTasks.Add(Record6Child6);
            Record6.SubTasks.Add(Record6Child7);

            GanttData Record7 = new GanttData()
            {
                Id = 38,
                Name = "Flowering, anthesis",
                StartDate = new DateTime(2019, 04, 28),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record7Child1 = new GanttData()
            {
                Id = 39,
                Name = "Beginning of flowering: first anthers visible",
                StartDate = new DateTime(2019, 04, 28),
                Duration = 0,
                Predecessor = "37"
            };
            GanttData Record7Child2 = new GanttData()
            {
                Id = 40,
                Name = "Full flowering: 50% of anthers mature",
                StartDate = new DateTime(2019, 04, 29),
                Duration = 5,
                Predecessor = "39"
            };
            GanttData Record7Child3 = new GanttData()
            {
                Id = 41,
                Name = "Spikelet have completed flowering",
                StartDate = new DateTime(2019, 05, 04),
                Duration = 5,
                Predecessor = "40"
            };
            GanttData Record7Child4 = new GanttData()
            {
                Id = 42,
                Name = "End of flowering",
                StartDate = new DateTime(2019, 05, 08),
                Duration = 0,
                Predecessor = "41"
            };
            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);
            Record7.SubTasks.Add(Record7Child4);

            GanttData Record8 = new GanttData()
            {
                Id = 43,
                Name = "Development of fruit",
                StartDate = new DateTime(2019, 05, 08),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record8Child1 = new GanttData()
            {
                Id = 44,
                Name = "Watery ripe: first grains have reached half their final size",
                StartDate = new DateTime(2019, 05, 08),
                Duration = 0,
                Predecessor = "42"
            };
            GanttData Record8Child2 = new GanttData()
            {
                Id = 45,
                Name = "Early milk",
                StartDate = new DateTime(2019, 05, 09),
                Duration = 3,
                Predecessor = "44"
            };
            GanttData Record8Child3 = new GanttData()
            {
                Id = 46,
                Name = "Medium milk: grain content milky, grains reached final size,still green",
                StartDate = new DateTime(2019, 05, 12),
                Duration = 3,
                Predecessor = "45"
            };
            GanttData Record8Child4 = new GanttData()
            {
                Id = 47,
                Name = "Late milk",
                StartDate = new DateTime(2019, 05, 15),
                Duration = 2,
                Predecessor = "46"
            };
            Record8.SubTasks.Add(Record8Child1);
            Record8.SubTasks.Add(Record8Child2);
            Record8.SubTasks.Add(Record8Child3);
            Record8.SubTasks.Add(Record8Child4);

            GanttData Record9 = new GanttData()
            {
                Id = 48,
                Name = "Ripening",
                StartDate = new DateTime(2019, 05, 17),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record9Child1 = new GanttData()
            {
                Id = 49,
                Name = "Early dough",
                StartDate = new DateTime(2019, 05, 17),
                Duration = 6,
                Predecessor = "47"
            };
            GanttData Record9Child2 = new GanttData()
            {
                Id = 50,
                Name = "Soft dough: grain content soft but dry. Fingernail impression not held",
                StartDate = new DateTime(2019, 05, 23),
                Duration = 2,
                Predecessor = "49"
            };
            GanttData Record9Child3 = new GanttData()
            {
                Id = 51,
                Name = "Hard dough: grain content solid. Fingernail impression held",
                StartDate = new DateTime(2019, 05, 25),
                Duration = 2,
                Predecessor = "50"
            };
            GanttData Record9Child4 = new GanttData()
            {
                Id = 52,
                Name = "Fully ripe: grain hard, difficult to divide with thumbnail",
                StartDate = new DateTime(2019, 05, 27),
                Duration = 2,
                Predecessor = "51"
            };
            Record9.SubTasks.Add(Record9Child1);
            Record9.SubTasks.Add(Record9Child2);
            Record9.SubTasks.Add(Record9Child3);
            Record9.SubTasks.Add(Record9Child4);
            GanttData Record10 = new GanttData()
            {
                Id = 53,
                Name = "Senescence",
                StartDate = new DateTime(2019, 05, 29),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record10Child1 = new GanttData()
            {
                Id = 54,
                Name = "Over-ripe: grain very hard, cannot be dented by thumbnail",
                StartDate = new DateTime(2019, 05, 29),
                Duration = 3,
                Predecessor = "52"
            };
            GanttData Record10Child2 = new GanttData()
            {
                Id = 55,
                Name = "Grains loosening in day-time",
                StartDate = new DateTime(2019, 06, 01),
                Duration = 1,
                Predecessor = "54"
            };
            GanttData Record10Child3 = new GanttData()
            {
                Id = 56,
                Name = "Plant dead and collapsing",
                StartDate = new DateTime(2019, 06, 02),
                Duration = 4,
                Predecessor = "55"
            };
            GanttData Record10Child4 = new GanttData()
            {
                Id = 57,
                Name = "Harvested product",
                StartDate = new DateTime(2019, 06, 06),
                Duration = 2,
                Predecessor = "56"
            };
            Record10.SubTasks.Add(Record10Child1);
            Record10.SubTasks.Add(Record10Child2);
            Record10.SubTasks.Add(Record10Child3);
            Record10.SubTasks.Add(Record10Child4);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            GanttDataCollection.Add(Record8);
            GanttDataCollection.Add(Record9);
            GanttDataCollection.Add(Record10);
            //GanttDataCollection.Add(Record11);
            return GanttDataCollection;
        }
        public static List<GanttResources> TimelineResources()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Project Manager"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Software Analyst"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Developer"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Testing Engineer"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            return GanttResourcesCollection;
        }
        public static List<GanttData> TimelineData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project schedule",
                StartDate = new DateTime(2019, 02, 08),
                EndDate = new DateTime(2019, 03, 15),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Planning",
                StartDate = new DateTime(2019, 02, 08),
                EndDate = new DateTime(2019, 02, 12),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 3,
                Name = "Plan timeline",
                StartDate = new DateTime(2019, 02, 08),
                EndDate = new DateTime(2019, 02, 12),
                Duration = 5,
                Progress = 100,
                ResourceId = new long[] { 1 }
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 4,
                Name = "Plan budget",
                StartDate = new DateTime(2019, 02, 08),
                EndDate = new DateTime(2019, 02, 12),
                Duration = 5,
                Progress = 100,
                ResourceId = new long[] { 1 }
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 5,
                Name = "Allocate resources",
                StartDate = new DateTime(2019, 02, 08),
                EndDate = new DateTime(2019, 02, 12),
                Duration = 5,
                Progress = 100,
                ResourceId = new long[] { 1 }
            };
            GanttData Record2Child4 = new GanttData()
            {
                Id = 6,
                Name = "Planning complete",
                StartDate = new DateTime(2019, 02, 10),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 0,
                Progress = 100,
                Predecessor = "3, 4, 5"
            };

            Record1Child1.SubTasks.Add(Record2Child1);
            Record1Child1.SubTasks.Add(Record2Child2);
            Record1Child1.SubTasks.Add(Record2Child3);
            Record1Child1.SubTasks.Add(Record2Child4);

            GanttData Record1Child2 = new GanttData()
            {
                Id = 7,
                Name = "Design",
                StartDate = new DateTime(2019, 02, 15),
                EndDate = new DateTime(2019, 02, 19),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record7Child1 = new GanttData()
            {
                Id = 8,
                Name = "Software specification",
                StartDate = new DateTime(2019, 02, 15),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 3,
                Progress = 60,
                Predecessor = "6",
                ResourceId = new long[] { 2 }
            };
            GanttData Record7Child2 = new GanttData()
            {
                Id = 9,
                Name = "Develop prototype",
                StartDate = new DateTime(2019, 02, 15),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 3,
                Progress = 100,
                Predecessor = "6",
                ResourceId = new long[] { 3 }
            };
            GanttData Record7Child3 = new GanttData()
            {
                Id = 10,
                Name = "Get approval from customer",
                StartDate = new DateTime(2019, 02, 18),
                EndDate = new DateTime(2019, 02, 19),
                Duration = 2,
                Progress = 100,
                Predecessor = "9",
                ResourceId = new long[] { 1 }
            };
            GanttData Record7Child4 = new GanttData()
            {
                Id = 11,
                Name = "Design complete",
                StartDate = new DateTime(2019, 02, 17),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 0,
                Predecessor = "10"
            };
            Record1Child2.SubTasks.Add(Record7Child1);
            Record1Child2.SubTasks.Add(Record7Child2);
            Record1Child2.SubTasks.Add(Record7Child3);
            Record1Child2.SubTasks.Add(Record7Child4);

            GanttData Record1Child3 = new GanttData()
            {
                Id = 12,
                Name = "Implementation phase",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 05),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record12Child1 = new GanttData()
            {
                Id = 13,
                Name = "Phase 1",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 07),
                SubTasks = new List<GanttData>(),
            };

            GanttData Record13Child1 = new GanttData()
            {
                Id = 14,
                Name = "Implementation module 1",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 07),
                SubTasks = new List<GanttData>(),
            };
            Record12Child1.SubTasks.Add(Record13Child1);
            GanttData Record14Child1 = new GanttData()
            {
                Id = 15,
                Name = "Development task 1",
                StartDate = new DateTime(2019, 02, 22),
                EndDate = new DateTime(2019, 02, 24),
                Duration = 3,
                Progress = 50,
                Predecessor = "11",
                ResourceId = new long[] { 3 }
            };
            GanttData Record14Child6 = new GanttData()
            {
                Id = 16,
                Name = "Development task 2",
                StartDate = new DateTime(2019, 02, 22),
                EndDate = new DateTime(2019, 02, 24),
                Duration = 3,
                Progress = 50,
                Predecessor = "11",
                ResourceId = new long[] { 3 }
            };
            GanttData Record14Child2 = new GanttData()
            {
                Id = 17,
                Name = "Testing",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 02, 26),
                Duration = 2,
                Progress = 0,
                Predecessor = "15, 16",
                ResourceId = new long[] { 4 }
            };
            GanttData Record14Child3 = new GanttData()
            {
                Id = 18,
                Name = "Bug fix",
                StartDate = new DateTime(2019, 03, 01),
                EndDate = new DateTime(2019, 03, 02),
                Duration = 2,
                Progress = 0,
                Predecessor = "17",
                ResourceId = new long[] { 3 }
            };
            GanttData Record14Child4 = new GanttData()
            {
                Id = 19,
                Name = "Customer review meeting",
                StartDate = new DateTime(2019, 03, 03),
                EndDate = new DateTime(2019, 03, 07),
                Duration = 2,
                Progress = 0,
                Predecessor = "18",
                ResourceId = new long[] { 1 }
            };
            GanttData Record14Child5 = new GanttData()
            {
                Id = 20,
                Name = "Phase 1 complete",
                StartDate = new DateTime(2019, 03, 05),
                EndDate = new DateTime(2019, 03, 05),
                Duration = 0,
                Predecessor = "19"
            };
            Record13Child1.SubTasks.Add(Record14Child1);
            Record13Child1.SubTasks.Add(Record14Child2);
            Record13Child1.SubTasks.Add(Record14Child3);
            Record13Child1.SubTasks.Add(Record14Child4);
            Record13Child1.SubTasks.Add(Record14Child5);

            GanttData Record12Child2 = new GanttData()
            {
                Id = 21,
                Name = "Phase 2",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 05),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record21 = new GanttData()
            {
                Id = 22,
                Name = "Implementation module 2",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 05),
                SubTasks = new List<GanttData>(),
            };
            Record12Child2.SubTasks.Add(Record21);

            GanttData Record22 = new GanttData()
            {
                Id = 23,
                Name = "Development task 1",
                StartDate = new DateTime(2019, 02, 22),
                EndDate = new DateTime(2019, 02, 25),
                Duration = 4,
                Progress = 50,
                ResourceId = new long[] { 3 }
            };
            GanttData Record22Child1 = new GanttData()
            {
                Id = 24,
                Name = "Development task 2",
                StartDate = new DateTime(2019, 02, 22),
                EndDate = new DateTime(2019, 02, 25),
                Duration = 4,
                Progress = 50,
                ResourceId = new long[] { 3 }
            };
            GanttData Record22Child2 = new GanttData()
            {
                Id = 25,
                Name = "Testing",
                StartDate = new DateTime(2019, 02, 26),
                EndDate = new DateTime(2019, 03, 01),
                Duration = 2,
                Progress = 0,
                Predecessor = "23, 24",
                ResourceId = new long[] { 4 }
            };
            GanttData Record22Child3 = new GanttData()
            {
                Id = 26,
                Name = "Bug fix",
                StartDate = new DateTime(2019, 03, 02),
                EndDate = new DateTime(2019, 03, 03),
                Duration = 2,
                Progress = 0,
                Predecessor = "25",
                ResourceId = new long[] { 4 }
            };
            GanttData Record22Child4 = new GanttData()
            {
                Id = 27,
                Name = "Customer review meeting",
                StartDate = new DateTime(2019, 03, 07),
                EndDate = new DateTime(2019, 03, 09),
                Duration = 2,
                Progress = 0,
                Predecessor = "26",
                ResourceId = new long[] { 1 }
            };
            GanttData Record22Child5 = new GanttData()
            {
                Id = 28,
                Name = "Phase 2 complete",
                StartDate = new DateTime(2019, 03, 03),
                EndDate = new DateTime(2019, 03, 03),
                Duration = 0,
                Predecessor = "27"
            };
            Record21.SubTasks.Add(Record22Child1);
            Record21.SubTasks.Add(Record22Child2);
            Record21.SubTasks.Add(Record22Child3);
            Record21.SubTasks.Add(Record22Child4);
            Record21.SubTasks.Add(Record22Child5);

            GanttData Record12Child3 = new GanttData()
            {
                Id = 29,
                Name = "Phase 3",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 07),
                SubTasks = new List<GanttData>(),
            };
            Record1Child3.SubTasks.Add(Record12Child1);
            Record1Child3.SubTasks.Add(Record12Child2);
            Record1Child3.SubTasks.Add(Record12Child3);

            GanttData Record30 = new GanttData()
            {
                Id = 30,
                Name = "Implementation module 3",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 07),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record30Child1 = new GanttData()
            {
                Id = 31,
                Name = "Development task 1",
                StartDate = new DateTime(2019, 02, 22),
                EndDate = new DateTime(2019, 02, 24),
                Duration = 3,
                Progress = 50,
                ResourceId = new long[] { 3 }
            };
            GanttData Record30Child2 = new GanttData()
            {
                Id = 32,
                Name = "Development task 2",
                StartDate = new DateTime(2019, 02, 22),
                EndDate = new DateTime(2019, 02, 24),
                Duration = 3,
                Progress = 50,
                ResourceId = new long[] { 3 }
            };
            GanttData Record30Child3 = new GanttData()
            {
                Id = 33,
                Name = "Testing",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 02, 26),
                Duration = 2,
                Progress = 0,
                Predecessor = "31, 32",
                ResourceId = new long[] { 4 }
            };
            GanttData Record30Child4 = new GanttData()
            {
                Id = 34,
                Name = "Bug fix",
                StartDate = new DateTime(2019, 03, 01),
                EndDate = new DateTime(2019, 03, 05),
                Duration = 2,
                Progress = 0,
                Predecessor = "33",
                ResourceId = new long[] { 3 }
            };
            GanttData Record30Child5 = new GanttData()
            {
                Id = 35,
                Name = "Customer review meeting",
                StartDate = new DateTime(2019, 03, 03),
                EndDate = new DateTime(2019, 03, 04),
                Duration = 2,
                Progress = 0,
                Predecessor = "34",
                ResourceId = new long[] { 1 }
            };
            GanttData Record30Child6 = new GanttData()
            {
                Id = 36,
                Name = "Phase 3 complete",
                StartDate = new DateTime(2019, 03, 02),
                EndDate = new DateTime(2019, 03, 02),
                Duration = 0,
                Predecessor = "35"
            };

            Record30.SubTasks.Add(Record30Child1);
            Record30.SubTasks.Add(Record30Child2);
            Record30.SubTasks.Add(Record30Child3);
            Record30.SubTasks.Add(Record30Child4);
            Record30.SubTasks.Add(Record30Child5);
            Record30.SubTasks.Add(Record30Child6);

            GanttData Record1Child4 = new GanttData()
            {
                Id = 37,
                Name = "Integration",
                StartDate = new DateTime(2019, 03, 08),
                EndDate = new DateTime(2019, 03, 10),
                Duration = 3,
                Progress = 0,
                Predecessor = "20, 28, 36",
                ResourceId = new long[] { 3 }
            };
            GanttData Record1Child5 = new GanttData()
            {
                Id = 38,
                Name = "Final testing",
                StartDate = new DateTime(2019, 03, 11),
                EndDate = new DateTime(2019, 03, 12),
                Duration = 2,
                Progress = 0,
                Predecessor = "37",
                ResourceId = new long[] { 4 }
            };
            GanttData Record1Child6 = new GanttData()
            {
                Id = 39,
                Name = "Final delivery",
                StartDate = new DateTime(2019, 03, 10),
                EndDate = new DateTime(2019, 03, 10),
                Duration = 0,
                Predecessor = "38",
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);
            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record13Child1);
            GanttDataCollection.Add(Record1Child4);
            GanttDataCollection.Add(Record1Child5);
            GanttDataCollection.Add(Record1Child6);
            return GanttDataCollection;
        }
        public static List<GanttData> BaselineData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Receive vehicle and create job card",
                BaselineStartDate = new DateTime(2018, 03, 05, 10, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 10, 0, 0),
                StartDate = new DateTime(2018, 03, 05, 10, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 10, 0, 0),
            };
            GanttData Record2 = new GanttData()
            {
                Id = 2,
                Name = "Allot mechanic and send vehicle to service bay",
                BaselineStartDate = new DateTime(2018, 03, 05, 10, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 10, 15, 0),
                StartDate = new DateTime(2018, 03, 05, 10, 15, 0),
                EndDate = new DateTime(2018, 03, 05, 10, 20, 0),
            };
            GanttData Record3 = new GanttData()
            {
                Id = 3,
                Name = "Change the receive vehicle and create job cardengine oil",
                BaselineStartDate = new DateTime(2018, 03, 05, 10, 15, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 10, 45, 0),
                StartDate = new DateTime(2018, 03, 05, 10, 20, 0),
                EndDate = new DateTime(2018, 03, 05, 10, 35, 0),
            };
            GanttData Record4 = new GanttData()
            {
                Id = 4,
                Name = "Replace the oil filter",
                BaselineStartDate = new DateTime(2018, 03, 05, 10, 45, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 11, 15, 0),
                StartDate = new DateTime(2018, 03, 05, 10, 35, 0),
                EndDate = new DateTime(2018, 03, 05, 11, 0, 0),
            };
            GanttData Record5 = new GanttData()
            {
                Id = 5,
                Name = "Replace the air filter",
                BaselineStartDate = new DateTime(2018, 03, 05, 10, 45, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 11, 15, 0),
                StartDate = new DateTime(2018, 03, 05, 10, 35, 0),
                EndDate = new DateTime(2018, 03, 05, 11, 0, 0),
            };
            GanttData Record6 = new GanttData()
            {
                Id = 6,
                Name = "Replace the fuel filter",
                BaselineStartDate = new DateTime(2018, 03, 05, 11, 15, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 11, 25, 0),
                StartDate = new DateTime(2018, 03, 05, 11, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 11, 20, 0),
            };
            GanttData Record7 = new GanttData()
            {
                Id = 7,
                Name = "Replace the cabin filter",
                BaselineStartDate = new DateTime(2018, 03, 05, 11, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 11, 30, 0),
                StartDate = new DateTime(2018, 03, 05, 11, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 11, 25, 0),
            };
            GanttData Record8 = new GanttData()
            {
                Id = 8,
                Name = "Replace the spark plugs",
                BaselineStartDate = new DateTime(2018, 03, 05, 11, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 11, 30, 0),
                StartDate = new DateTime(2018, 03, 05, 11, 25, 0),
                EndDate = new DateTime(2018, 03, 05, 11, 45, 0),
            };
            GanttData Record9 = new GanttData()
            {
                Id = 9,
                Name = "Check level and refill brake fluid/clutch fluid",
                BaselineStartDate = new DateTime(2018, 03, 05, 11, 20, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 11, 40, 0),
                StartDate = new DateTime(2018, 03, 05, 11, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 11, 50, 0),
            };
            GanttData Record10 = new GanttData()
            {
                Id = 10,
                Name = "Check Brake Pads/Liners, Brake Discs/Drums, and replace if worn out",
                BaselineStartDate = new DateTime(2018, 03, 05, 11, 40, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 12, 0, 0),
                StartDate = new DateTime(2018, 03, 05, 11, 50, 0),
                EndDate = new DateTime(2018, 03, 05, 12, 20, 0),
            };
            GanttData Record11 = new GanttData()
            {
                Id = 11,
                Name = "Check level and refill power steering fluid",
                BaselineStartDate = new DateTime(2018, 03, 05, 11, 40, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 12, 0, 0),
                StartDate = new DateTime(2018, 03, 05, 12, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 12, 15, 0),
            };
            GanttData Record12 = new GanttData()
            {
                Id = 12,
                Name = "Check level and refill Automatic/Manual Transmission Fluid",
                BaselineStartDate = new DateTime(2018, 03, 05, 12, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 12, 35, 0),
                StartDate = new DateTime(2018, 03, 05, 11, 50, 0),
                EndDate = new DateTime(2018, 03, 05, 12, 20, 0),
            };
            GanttData Record13 = new GanttData()
            {
                Id = 13,
                Name = "Grease and lubricate components",
                BaselineStartDate = new DateTime(2018, 03, 05, 12, 20, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 12, 35, 0),
                StartDate = new DateTime(2018, 03, 05, 12, 20, 0),
                EndDate = new DateTime(2018, 03, 05, 12, 45, 0),
            };
            GanttData Record14 = new GanttData()
            {
                Id = 14,
                Name = "Inspect and replace the timing belt or timing chain if needed",
                BaselineStartDate = new DateTime(2018, 03, 05, 12, 35, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 13, 0, 0),
                StartDate = new DateTime(2018, 03, 05, 12, 45, 0),
                EndDate = new DateTime(2018, 03, 05, 13, 0, 0),
            };
            GanttData Record15 = new GanttData()
            {
                Id = 15,
                Name = "Wheel balancing",
                BaselineStartDate = new DateTime(2018, 03, 05, 13, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 13, 20, 0),
                StartDate = new DateTime(2018, 03, 05, 13, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 13, 45, 0),
            };
            GanttData Record16 = new GanttData()
            {
                Id = 16,
                Name = "Wheel alignment",
                BaselineStartDate = new DateTime(2018, 03, 05, 13, 20, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 13, 45, 0),
                StartDate = new DateTime(2018, 03, 05, 13, 45, 0),
                EndDate = new DateTime(2018, 03, 05, 14, 45, 0),
            };
            GanttData Record17 = new GanttData()
            {
                Id = 17,
                Name = "Check for proper operation of all lights, wipers etc",
                BaselineStartDate = new DateTime(2018, 03, 05, 13, 50, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 14, 30, 0),
                StartDate = new DateTime(2018, 03, 05, 14, 45, 0),
                EndDate = new DateTime(2018, 03, 05, 15, 30, 0),
            };
            GanttData Record18 = new GanttData()
            {
                Id = 18,
                Name = "Check for any Error codes in the ECU and take corrective action",
                BaselineStartDate = new DateTime(2018, 03, 05, 14, 30, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 15, 30, 0),
                StartDate = new DateTime(2018, 03, 05, 15, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 16, 15, 0),
            };
            GanttData Record19 = new GanttData()
            {
                Id = 19,
                Name = "Use scan tool read trouble code",
                BaselineStartDate = new DateTime(2018, 03, 05, 15, 30, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 16, 45, 0),
                StartDate = new DateTime(2018, 03, 05, 16, 15, 0),
                EndDate = new DateTime(2018, 03, 05, 16, 45, 0),
            };
            GanttData Record20 = new GanttData()
            {
                Id = 20,
                Name = "Exterior washing",
                BaselineStartDate = new DateTime(2018, 03, 05, 16, 45, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 17, 15, 0),
                StartDate = new DateTime(2018, 03, 05, 16, 45, 0),
                EndDate = new DateTime(2018, 03, 05, 17, 30, 0),
            };
            GanttData Record21 = new GanttData()
            {
                Id = 21,
                Name = "Interior vacuuming",
                BaselineStartDate = new DateTime(2018, 03, 05, 17, 15, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 17, 45, 0),
                StartDate = new DateTime(2018, 03, 05, 17, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 0, 0),
            };
            GanttData Record22 = new GanttData()
            {
                Id = 21,
                Name = "Final service inspection",
                BaselineStartDate = new DateTime(2018, 03, 05, 17, 45, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 18, 0, 0),
                StartDate = new DateTime(2018, 03, 05, 18, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 30, 0),
            };
            GanttData Record23 = new GanttData()
            {
                Id = 23,
                Name = "Vehicle handover",
                BaselineStartDate = new DateTime(2018, 03, 05, 18, 0, 0),
                BaselineEndDate = new DateTime(2018, 03, 05, 18, 0, 0),
                StartDate = new DateTime(2018, 03, 05, 18, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 30, 0),
            };
            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            GanttDataCollection.Add(Record8);
            GanttDataCollection.Add(Record9);
            GanttDataCollection.Add(Record10);
            GanttDataCollection.Add(Record11);
            GanttDataCollection.Add(Record13);
            GanttDataCollection.Add(Record14);
            GanttDataCollection.Add(Record15);
            GanttDataCollection.Add(Record16);
            GanttDataCollection.Add(Record17);
            GanttDataCollection.Add(Record18);
            GanttDataCollection.Add(Record19);
            GanttDataCollection.Add(Record20);
            GanttDataCollection.Add(Record21);
            GanttDataCollection.Add(Record22);
            GanttDataCollection.Add(Record23);
            return GanttDataCollection;
        }
        public static List<TaskbarData> TaskbarTemplateData()
        {
            List<TaskbarData> GanttDataCollection = new List<TaskbarData>();

            TaskbarData Record2 = new TaskbarData()
            {
                Id = 1,
                Name = "Oscar moments",
                StartDate = new DateTime(2018, 03, 05, 18, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 15, 0),
                Winner = "",
                Performance = "90th Academy awards kicks-off and Jimmy kimmel hosts the show"
            };
            TaskbarData Record3 = new TaskbarData()
            {
                Id = 2,
                Name = "Actor in a supporting role",
                StartDate = new DateTime(2018, 03, 05, 18, 16, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 25, 0),
                Predecessor = "1",
                Winner = "Sam Rockwell",
                Movie = "Three Billboards Outside Ebbing, Missouri."
            };
            TaskbarData Record4 = new TaskbarData()
            {
                Id = 3,
                Name = "Hair and makeup",
                StartDate = new DateTime(2018, 03, 05, 18, 26, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 32, 0),
                Predecessor = "2",
                Movie = "Darkest Hour"
            };
            TaskbarData Record5 = new TaskbarData()
            {
                Id = 4,
                Name = "Costume design",
                StartDate = new DateTime(2018, 03, 05, 18, 33, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 40, 0),
                Predecessor = "3",
                Winner = "Mark Bridges",
                Movie = "Phantom Thread"
            };
            TaskbarData Record6 = new TaskbarData()
            {
                Id = 5,
                Name = "Documentary feature",
                StartDate = new DateTime(2018, 03, 05, 18, 41, 0),
                EndDate = new DateTime(2018, 03, 05, 18, 58, 0),
                Predecessor = "4",
                Winner = "Bryan Fogel",
                Movie = "Icarus"
            };
            TaskbarData Record7 = new TaskbarData()
            {
                Id = 6,
                Name = "Best sound editing and sound mixing",
                StartDate = new DateTime(2018, 03, 05, 18, 59, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 10, 0),
                Predecessor = "5",
                Winner = "Richard King and Alex Gibson",
                Movie = "Dunkirk"
            };
            TaskbarData Record8 = new TaskbarData()
            {
                Id = 7,
                Name = "Production design",
                StartDate = new DateTime(2018, 03, 05, 19, 11, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 15, 0),
                Predecessor = "6",
                Movie = "The Shape of Water"
            };
            TaskbarData Record9 = new TaskbarData()
            {
                Id = 8,
                Name = "Oscar performance",
                StartDate = new DateTime(2018, 03, 05, 19, 16, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 23, 0),
                Predecessor = "7",
                Performance = "Second performance of the night is 'Remember Me' from Coco",
            };
            TaskbarData Record10 = new TaskbarData()
            {
                Id = 9,
                Name = "Best foreign language film goes",
                StartDate = new DateTime(2018, 03, 05, 19, 24, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 29, 0),
                Predecessor = "8",
                Movie = "A Fantastic Woman"
            };
            TaskbarData Record11 = new TaskbarData()
            {
                Id = 10,
                Name = "Best supporting actress",
                StartDate = new DateTime(2018, 03, 05, 19, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 35, 0),
                Predecessor = "9",
                Winner = "Allison Janney",
                Movie = "I, Tonya"
            };
            TaskbarData Record12 = new TaskbarData()
            {
                Id = 11,
                Name = "Best animated short",
                StartDate = new DateTime(2018, 03, 05, 19, 36, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 45, 0),
                Predecessor = "10",
                Winner = "Kobe Bryant",
                Movie = "Dear Basketball"
            };
            TaskbarData Record13 = new TaskbarData()
            {
                Id = 12,
                Name = "Award for best animated feature.",
                StartDate = new DateTime(2018, 03, 05, 19, 46, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 52, 0),
                Predecessor = "11",
                Movie = "Coco"
            };
            TaskbarData Record14 = new TaskbarData()
            {
                Id = 13,
                Name = "Best visual effects.",
                StartDate = new DateTime(2018, 03, 05, 19, 53, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 56, 0),
                Predecessor = "12",
                Movie = "Blade Runner 2049"
            };
            TaskbarData Record15 = new TaskbarData()
            {
                Id = 14,
                Name = "Achievement in film editing",
                StartDate = new DateTime(2018, 03, 05, 19, 57, 0),
                EndDate = new DateTime(2018, 03, 05, 19, 59, 0),
                Predecessor = "13",
                Movie = "Dunkirk",
            };
            TaskbarData Record16 = new TaskbarData()
            {
                Id = 15,
                Name = "Oscar moments",
                StartDate = new DateTime(2018, 03, 05, 20, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 09, 0),
                Predecessor = "14",
                Performance = "Jimmy Kimmel surprises moviegoers along with celebrities"
            };
            TaskbarData Record17 = new TaskbarData()
            {
                Id = 16,
                Name = "Best documentary short",
                StartDate = new DateTime(2018, 03, 05, 20, 10, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 12, 0),
                Predecessor = "15",
                Movie = "Heaven is a traffic jam on the 405"
            };
            TaskbarData Record18 = new TaskbarData()
            {
                Id = 17,
                Name = "Best live action short film",
                StartDate = new DateTime(2018, 03, 05, 20, 13, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 15, 0),
                Predecessor = "16",
                Movie = "The Silent Child"
            };
            TaskbarData Record19 = new TaskbarData()
            {
                Id = 18,
                Name = "Oscar performance",
                StartDate = new DateTime(2018, 03, 05, 20, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 09, 0),
                Predecessor = "17",
                Performance = "Jimmy Kimmel surprCommon and Andra Day performs 'Stand Up for Something' by 'Marshall'"
            };
            TaskbarData Record20 = new TaskbarData()
            {
                Id = 19,
                Name = "Oscar moments",
                StartDate = new DateTime(2018, 03, 05, 20, 26, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 29, 0),
                Predecessor = "18",
                Performance = "The oscars are showcasing the #MeToo and #TimesUp movements with a montage and interviews with actors and filmmakers"
            };
            TaskbarData Record21 = new TaskbarData()
            {
                Id = 20,
                Name = "Oscar for best adapted screenplay",
                StartDate = new DateTime(2018, 03, 05, 20, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 35, 0),
                Predecessor = "19",
                Winner = "James Ivory",
                Movie = "Call Me By Your Name"
            };
            TaskbarData Record22 = new TaskbarData()
            {
                Id = 21,
                Name = "Oscar for best original screenplay",
                StartDate = new DateTime(2018, 03, 05, 20, 36, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 44, 0),
                Predecessor = "20",
                Winner = "Jordan Peele",
                Movie = "Get Out"
            };
            TaskbarData Record23 = new TaskbarData()
            {
                Id = 22,
                Name = "Oscar moments",
                StartDate = new DateTime(2018, 03, 05, 20, 40, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 45, 0),
                Predecessor = "21",
                Performance = "Who’s trending on Twitter at the Oscars? Actors Timothée Chalamet, Chadwick Boseman,Tom Holland, Lupita Nyong’o and Adam Rippon."
            };
            TaskbarData Record24 = new TaskbarData()
            {
                Id = 23,
                Name = "Best cinematography",
                StartDate = new DateTime(2018, 03, 05, 20, 46, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 48, 0),
                Predecessor = "22",
                Winner = "Roger A. Deakins",
                Movie = "Blade Runner 2049"
            };

            TaskbarData Record25 = new TaskbarData()
            {
                Id = 24,
                Name = "Oscar performance",
                StartDate = new DateTime(2018, 03, 05, 20, 49, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 54, 0),
                Predecessor = "23",
                Performance = "Keala Settle performs the nominated song 'This is Me' from 'The Greatest Showman'."
            };
            TaskbarData Record26 = new TaskbarData()
            {
                Id = 25,
                Name = "Best original score",
                StartDate = new DateTime(2018, 03, 05, 20, 55, 0),
                EndDate = new DateTime(2018, 03, 05, 20, 59, 0),
                Predecessor = "24",
                Movie = "The Shape of Water"
            };
            TaskbarData Record27 = new TaskbarData()
            {
                Id = 26,
                Name = "Award for original song",
                StartDate = new DateTime(2018, 03, 05, 21, 0, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 07, 0),
                Predecessor = "25",
                Winner = "Remember Me",
                Movie = "Coco"
            };
            TaskbarData Record28 = new TaskbarData()
            {
                Id = 27,
                Name = "Oscar moments",
                StartDate = new DateTime(2018, 03, 05, 21, 05, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 11, 0),
                Predecessor = "26",
                Performance = "Time to pay tribute to those in the cinema world we lost last year"
            };
            TaskbarData Record29 = new TaskbarData()
            {
                Id = 28,
                Name = "Oscar for best director",
                StartDate = new DateTime(2018, 03, 05, 21, 12, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 19, 0),
                Predecessor = "27",
                Winner = "Guillermo del Toro",
                Movie = "The Shape of Water"
            };
            TaskbarData Record30 = new TaskbarData()
            {
                Id = 29,
                Name = "Best actor in a leading role",
                StartDate = new DateTime(2018, 03, 05, 21, 20, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 29, 0),
                Predecessor = "28",
                Winner = "Gary Oldman",
                Movie = "The Shape of Water"
            };
            TaskbarData Record31 = new TaskbarData()
            {
                Id = 30,
                Name = "Best leading actress",
                StartDate = new DateTime(2018, 03, 05, 21, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 44, 0),
                Predecessor = "29",
                Winner = "Frances McDormand",
                Movie = "Three Billboards Outside Ebbing, Missouri"
            };
            TaskbarData Record32 = new TaskbarData()
            {
                Id = 31,
                Name = "Oscar for best picture.",
                StartDate = new DateTime(2018, 03, 05, 21, 20, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 29, 0),
                Predecessor = "30",
                Movie = "The Shape of Water"
            };
            TaskbarData Record33 = new TaskbarData()
            {
                Id = 32,
                Name = "90th Academy awards wind-up",
                StartDate = new DateTime(2018, 03, 05, 21, 30, 0),
                EndDate = new DateTime(2018, 03, 05, 21, 30, 0),
                Predecessor = "31",
                Duration = 0,
                Performance = "90th Academy awards wind-up"
            };


            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            GanttDataCollection.Add(Record8);
            GanttDataCollection.Add(Record9);
            GanttDataCollection.Add(Record10);
            GanttDataCollection.Add(Record11);
            GanttDataCollection.Add(Record12);
            GanttDataCollection.Add(Record13);
            GanttDataCollection.Add(Record14);
            GanttDataCollection.Add(Record15);
            GanttDataCollection.Add(Record16);
            GanttDataCollection.Add(Record17);
            GanttDataCollection.Add(Record18);
            GanttDataCollection.Add(Record19);
            GanttDataCollection.Add(Record20);
            GanttDataCollection.Add(Record21);
            GanttDataCollection.Add(Record22);
            GanttDataCollection.Add(Record23);
            GanttDataCollection.Add(Record24);
            GanttDataCollection.Add(Record25);
            GanttDataCollection.Add(Record26);
            GanttDataCollection.Add(Record27);
            GanttDataCollection.Add(Record28);
            GanttDataCollection.Add(Record29);
            GanttDataCollection.Add(Record30);
            GanttDataCollection.Add(Record31);
            GanttDataCollection.Add(Record32);
            GanttDataCollection.Add(Record33);
            return GanttDataCollection;
        }
        public static List<GanttData> FilteredData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();
            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Launch and flight to lunar orbit",
                StartDate = new DateTime(1969, 07, 16),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Apollo 11 blasts off from launch pad",
                StartDate = new DateTime(1969, 07, 16, 3, 32, 0),
                EndDate = new DateTime(1969, 07, 16, 3, 32, 0),
                Duration = 0
            };
            GanttData Record1Child2 = new GanttData()
            {
                Id = 3,
                Name = "Entry to earth’s orbit",
                StartDate = new DateTime(1969, 07, 16, 3, 32, 0),
                EndDate = new DateTime(1969, 07, 16, 3, 44, 0),
                Predecessor = "2"
            };
            GanttData Record1Child3 = new GanttData()
            {
                Id = 4,
                Name = "Travelling in earth’s orbit",
                StartDate = new DateTime(1969, 07, 16, 3, 44, 0),
                EndDate = new DateTime(1969, 07, 16, 4, 22, 13),
                Predecessor = "3"
            };
            GanttData Record1Child4 = new GanttData()
            {
                Id = 5,
                Name = "Trajectory change toward the Moon",
                StartDate = new DateTime(1969, 07, 16, 4, 22, 13),
                EndDate = new DateTime(1969, 07, 16, 4, 52, 0),
                Predecessor = "4"
            };
            GanttData Record1Child5 = new GanttData()
            {
                Id = 6,
                Name = "extraction maneuver performed",
                StartDate = new DateTime(1969, 07, 16, 4, 52, 0),
                EndDate = new DateTime(1969, 07, 16, 4, 52, 0),
                Predecessor = "5"
            };
            GanttData Record1Child6 = new GanttData()
            {
                Id = 7,
                Name = "Travelling toward moon and entering into lunar orbit",
                StartDate = new DateTime(1969, 07, 16, 4, 52, 0),
                EndDate = new DateTime(1969, 07, 16, 16, 21, 50),
                Predecessor = "6"
            };
            GanttData Record1Child7 = new GanttData()
            {
                Id = 8,
                Name = "Midcourse correction, sharpening the course and testing the engine",
                StartDate = new DateTime(1969, 07, 16, 23, 22, 0),
                EndDate = new DateTime(1969, 07, 17, 5, 21, 50)
            };
            GanttData Record1Child8 = new GanttData()
            {
                Id = 9,
                Name = "Reached half the distance spanning between earth and moon",
                StartDate = new DateTime(1969, 07, 17, 5, 22, 0),
                EndDate = new DateTime(1969, 07, 17, 08, 0, 50)
            };
            GanttData Record1Child9 = new GanttData()
            {
                Id = 10,
                Name = "Reached 3/4th distance spanning between earth and moon",
                StartDate = new DateTime(1969, 07, 17, 20, 02, 0),
                EndDate = new DateTime(1969, 07, 18, 16, 21, 50)
            };
            GanttData Record1Child10 = new GanttData()
            {
                Id = 11,
                Name = "Reached distance 45000 miles from moon",
                StartDate = new DateTime(1969, 07, 18, 23, 20, 0),
                EndDate = new DateTime(1969, 07, 19, 17, 21, 0)
            };

            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);
            Record1.SubTasks.Add(Record1Child4);
            Record1.SubTasks.Add(Record1Child5);
            Record1.SubTasks.Add(Record1Child6);
            Record1.SubTasks.Add(Record1Child7);
            Record1.SubTasks.Add(Record1Child8);
            Record1.SubTasks.Add(Record1Child9);
            Record1.SubTasks.Add(Record1Child10);

            GanttData Record2 = new GanttData()
            {
                Id = 12,
                Name = "Lunar descent",
                StartDate = new DateTime(1969, 07, 19, 17, 21, 50),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 13,
                Name = "Lunar orbiting (30 orbits)",
                StartDate = new DateTime(1969, 07, 19, 17, 21, 50),
                EndDate = new DateTime(1969, 07, 20, 12, 52, 0),
                Predecessor = "11"
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 14,
                Name = "Landing site identified",
                StartDate = new DateTime(1969, 07, 20, 12, 52, 0),
                EndDate = new DateTime(1969, 07, 20, 12, 52, 0),
                Predecessor = "13"
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 15,
                Name = "Eagle separated from Columbia",
                StartDate = new DateTime(1969, 07, 20, 17, 44, 0),
                EndDate = new DateTime(1969, 07, 20, 17, 44, 0)
            };
            GanttData Record2Child4 = new GanttData()
            {
                Id = 16,
                Name = "Eagle’s decent to Moon",
                StartDate = new DateTime(1969, 07, 20, 17, 44, 0),
                EndDate = new DateTime(1969, 07, 20, 20, 16, 40)
            };

            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            GanttData Record3 = new GanttData()
            {
                Id = 17,
                Name = "Landing",
                StartDate = new DateTime(1969, 07, 20, 20, 17, 40),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record3Child1 = new GanttData()
            {
                Id = 18,
                Name = "Eagle’s touch down",
                StartDate = new DateTime(1969, 07, 20, 20, 17, 40),
                EndDate = new DateTime(1969, 07, 20, 20, 17, 40)
            };
            GanttData Record3Child2 = new GanttData()
            {
                Id = 19,
                Name = "Radio communication and Performing post landing checklist",
                StartDate = new DateTime(1969, 07, 20, 20, 17, 40),
                EndDate = new DateTime(1969, 07, 20, 23, 43, 0)
            };
            GanttData Record3Child3 = new GanttData()
            {
                Id = 20,
                Name = "Preparations for EVA (Extra Vehicular Activity)",
                StartDate = new DateTime(1969, 07, 20, 23, 43, 0),
                EndDate = new DateTime(1969, 07, 21, 2, 39, 33)
            };
            GanttData Record3Child4 = new GanttData()
            {
                Id = 21,
                Name = "Hatch open and climbing down the moon",
                StartDate = new DateTime(1969, 07, 21, 2, 39, 33),
                EndDate = new DateTime(1969, 07, 21, 2, 56, 15)
            };
            GanttData Record3Child5 = new GanttData()
            {
                Id = 22,
                Name = "Armstrong stepped down on the moon",
                StartDate = new DateTime(1969, 07, 21, 2, 56, 15),
                EndDate = new DateTime(1969, 07, 21, 3, 11, 0)
            };
            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);
            Record3.SubTasks.Add(Record3Child5);

            GanttData Record4 = new GanttData()
            {
                Id = 23,
                Name = "Lunar surface operations",
                StartDate = new DateTime(1969, 07, 21, 2, 56, 15),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record4Child1 = new GanttData()
            {
                Id = 24,
                Name = "Soil sample collections",
                StartDate = new DateTime(1969, 07, 21, 2, 56, 15),
                EndDate = new DateTime(1969, 07, 21, 3, 11, 0)
            };
            GanttData Record4Child2 = new GanttData()
            {
                Id = 25,
                Name = "Aldrin joined Armstrong",
                StartDate = new DateTime(1969, 07, 21, 3, 11, 0),
                EndDate = new DateTime(1969, 07, 21, 3, 41, 0)
            };
            GanttData Record4Child3 = new GanttData()
            {
                Id = 26,
                Name = "planted the Lunar Flag Assembly",
                StartDate = new DateTime(1969, 07, 21, 3, 41, 0),
                EndDate = new DateTime(1969, 07, 21, 3, 46, 0)
            };
            GanttData Record4Child4 = new GanttData()
            {
                Id = 27,
                Name = "President Richard Nixon’s telephone-radio transmission",
                StartDate = new DateTime(1969, 07, 21, 3, 48, 0),
                EndDate = new DateTime(1969, 07, 21, 3, 51, 0)
            };
            GanttData Record4Child5 = new GanttData()
            {
                Id = 28,
                Name = "Collect rock samples, photos and other mission controls",
                StartDate = new DateTime(1969, 07, 21, 3, 52, 0),
                EndDate = new DateTime(1969, 07, 21, 4, 50, 0)
            };
            Record4.SubTasks.Add(Record4Child1);
            Record4.SubTasks.Add(Record4Child2);
            Record4.SubTasks.Add(Record4Child3);
            Record4.SubTasks.Add(Record4Child4);
            Record4.SubTasks.Add(Record4Child5);
            GanttData Record5 = new GanttData()
            {
                Id = 29,
                Name = "Lunar ascent",
                StartDate = new DateTime(1969, 07, 21, 4, 51, 0),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record5Child1 = new GanttData()
            {
                Id = 30,
                Name = "Climbing the eagle to ascent",
                StartDate = new DateTime(1969, 07, 21, 4, 51, 0),
                EndDate = new DateTime(1969, 07, 21, 5, 0, 0)
            };
            GanttData Record5Child2 = new GanttData()
            {
                Id = 31,
                Name = "Hatch closing",
                StartDate = new DateTime(1969, 07, 21, 5, 1, 0),
                EndDate = new DateTime(1969, 07, 21, 5, 1, 0)
            };
            GanttData Record5Child3 = new GanttData()
            {
                Id = 32,
                Name = "Final housekeeping",
                StartDate = new DateTime(1969, 07, 21, 5, 2, 0),
                EndDate = new DateTime(1969, 07, 21, 8, 0, 0)
            };
            GanttData Record5Child4 = new GanttData()
            {
                Id = 33,
                Name = "Resting of astronauts",
                StartDate = new DateTime(1969, 07, 21, 8, 0, 0),
                EndDate = new DateTime(1969, 07, 21, 15, 0, 0)
            };
            GanttData Record5Child5 = new GanttData()
            {
                Id = 34,
                Name = "Preparation for lift off and Ascent engine started",
                StartDate = new DateTime(1969, 07, 21, 15, 0, 0),
                EndDate = new DateTime(1969, 07, 21, 17, 54, 0)
            };
            GanttData Record5Child6 = new GanttData()
            {
                Id = 35,
                Name = "Eagle lifted off",
                StartDate = new DateTime(1969, 07, 21, 17, 54, 0),
                EndDate = new DateTime(1969, 07, 21, 21, 23, 0)
            };
            GanttData Record5Child7 = new GanttData()
            {
                Id = 36,
                Name = "Eagle’s travel toward Columbia",
                StartDate = new DateTime(1969, 07, 21, 21, 24, 0),
                EndDate = new DateTime(1969, 07, 21, 21, 35, 0)
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);
            Record5.SubTasks.Add(Record5Child3);
            Record5.SubTasks.Add(Record5Child4);
            Record5.SubTasks.Add(Record5Child5);
            Record5.SubTasks.Add(Record5Child6);
            Record5.SubTasks.Add(Record5Child7);

            GanttData Record6 = new GanttData()
            {
                Id = 37,
                Name = "Return",
                StartDate = new DateTime(1969, 07, 21, 21, 24, 0),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record6Child1 = new GanttData()
            {
                Id = 38,
                Name = "Eagle docked with Columbia",
                StartDate = new DateTime(1969, 07, 16, 21, 24, 0),
                EndDate = new DateTime(1969, 07, 16, 21, 35, 0)
            };
            GanttData Record6Child2 = new GanttData()
            {
                Id = 39,
                Name = "Eagle’s ascent stage jettisoned into lunar orbit",
                StartDate = new DateTime(1969, 07, 21, 21, 35, 0),
                EndDate = new DateTime(1969, 07, 21, 23, 41, 0)
            };
            Record6.SubTasks.Add(Record6Child1);
            Record6.SubTasks.Add(Record6Child2);
            GanttData Record7 = new GanttData()
            {
                Id = 40,
                Name = "Decent toward earth  and splashdown",
                StartDate = new DateTime(1969, 07, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record7Child1 = new GanttData()
            {
                Id = 41,
                Name = "Spacecraft reaches 1/4th distance spanning between moon and earth",
                StartDate = new DateTime(1969, 07, 21, 23, 50, 0),
                EndDate = new DateTime(1969, 07, 22, 16, 40, 0)
            };
            GanttData Record7Child2 = new GanttData()
            {
                Id = 42,
                Name = "Spacecraft travels to midway point of journey",
                StartDate = new DateTime(1969, 07, 22, 16, 0, 0),
                EndDate = new DateTime(1969, 07, 23, 16, 0, 0)
            };
            GanttData Record7Child3 = new GanttData()
            {
                Id = 43,
                Name = "Spacecraft travels to 3/4th point of journey",
                StartDate = new DateTime(1969, 07, 23, 16, 40, 0),
                EndDate = new DateTime(1969, 07, 24, 10, 0, 0)
            };
            GanttData Record7Child4 = new GanttData()
            {
                Id = 44,
                Name = "Crew prepares for splashdown",
                StartDate = new DateTime(1969, 07, 24, 11, 47, 0),
                EndDate = new DateTime(1969, 07, 24, 16, 20, 0)
            };
            GanttData Record7Child5 = new GanttData()
            {
                Id = 45,
                Name = "Command and service modules separates",
                StartDate = new DateTime(1969, 07, 24, 16, 20, 0),
                EndDate = new DateTime(1969, 07, 24, 16, 35, 0)
            };
            GanttData Record7Child6 = new GanttData()
            {
                Id = 46,
                Name = "Command module re-enters the Earth’s atmosphere",
                StartDate = new DateTime(1969, 07, 24, 16, 35, 0),
                EndDate = new DateTime(1969, 07, 24, 16, 50, 0)
            };
            GanttData Record7Child7 = new GanttData()
            {
                Id = 47,
                Name = "Spacecraft splashes near USS hornet",
                StartDate = new DateTime(1969, 07, 24, 16, 51, 0),
                EndDate = new DateTime(1969, 07, 24, 16, 51, 0)
            };

            Record7.SubTasks.Add(Record7Child1);
            Record7.SubTasks.Add(Record7Child2);
            Record7.SubTasks.Add(Record7Child3);
            Record7.SubTasks.Add(Record7Child4);
            Record7.SubTasks.Add(Record7Child5);
            Record7.SubTasks.Add(Record7Child6);
            Record7.SubTasks.Add(Record7Child7);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            return GanttDataCollection;
        }

        public static List<GanttData> UnscheduledData()
        {
            List<GanttData> ganttData = new List<GanttData>();
            GanttData record1 = new GanttData()
            {
                Id = 1,
                Name = "Task 1",
                StartDate = new DateTime(2019, 01, 03),
                EndDate = new DateTime(2019, 01, 08),
                Duration = 5,
                TaskType = "",
            };
            GanttData record2 = new GanttData()
            {
                Id = 2,
                Name = "Task 2",
                Duration = 5,
                TaskType = "Task with duration only",
            };
            GanttData record3 = new GanttData()
            {
                Id = 3,
                Name = "Task 3",
                StartDate = new DateTime(2019, 01, 03),
                TaskType = "Task with start date only",

            };
            GanttData record4 = new GanttData()
            {
                Id = 4,
                Name = "Task 4",
                EndDate = new DateTime(2019, 01, 08),
                TaskType = "Task with end date only",
            };
            ganttData.Add(record1);
            ganttData.Add(record2);
            ganttData.Add(record3);
            ganttData.Add(record4);
            return ganttData;
        }

        public static List<GanttData> SelfData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project schedule",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 03, 10)
            };
            GanttData Record2 = new GanttData()
            {
                Id = 2,
                Name = "Planning",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                ParentId = 1
            };
            GanttData Record3 = new GanttData()
            {
                Id = 3,
                Name = "Plan timeline",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 6,
                Progress = 60,
                ParentId = 2
            };
            GanttData Record4 = new GanttData()
            {
                Id = 4,
                Name = "Plan budget",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 6,
                Progress = 90,
                ParentId = 2
            };
            GanttData Record5 = new GanttData()
            {
                Id = 5,
                Name = "Allocate resources",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 6,
                Progress = 75,
                ParentId = 2
            };
            GanttData Record6 = new GanttData()
            {
                Id = 6,
                Name = "Planning complete",
                StartDate = new DateTime(2019, 02, 06),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 0,
                Predecessor = "3, 4, 5",
                ParentId = 2
            };
            GanttData Record7 = new GanttData()
            {
                Id = 7,
                Name = "Design",
                StartDate = new DateTime(2019, 02, 13),
                EndDate = new DateTime(2019, 02, 17),
                ParentId = 1
            };
            GanttData Record8 = new GanttData()
            {
                Id = 8,
                Name = "Software specification",
                StartDate = new DateTime(2019, 02, 13),
                EndDate = new DateTime(2019, 02, 15),
                Duration = 3,
                Progress = 60,
                Predecessor = "6",
                ParentId = 7
            };
            GanttData Record9 = new GanttData()
            {
                Id = 9,
                Name = "Develop prototype",
                StartDate = new DateTime(2019, 02, 13),
                EndDate = new DateTime(2019, 02, 15),
                Duration = 3,
                Progress = 100,
                Predecessor = "6",
                ParentId = 7
            };
            GanttData Record10 = new GanttData()
            {
                Id = 10,
                Name = "Get approval from customer",
                StartDate = new DateTime(2019, 02, 16),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 2,
                Progress = 100,
                Predecessor = "9",
                ParentId = 7
            };
            GanttData Record11 = new GanttData()
            {
                Id = 11,
                Name = "Design complete",
                StartDate = new DateTime(2019, 02, 17),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 0,
                Predecessor = "10",
                ParentId = 7
            };
            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            GanttDataCollection.Add(Record8);
            GanttDataCollection.Add(Record9);
            GanttDataCollection.Add(Record10);
            GanttDataCollection.Add(Record11);

            return GanttDataCollection;
        }

        public static List<GanttData> TempData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Product concept",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 29),
                ParentId = 0
            };
            GanttData Record2 = new GanttData()
            {
                Id = 2,
                Name = "Defining the product and its usage",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 3,
                Progress = 30,
                ParentId = 1,
            };
            GanttData Record3 = new GanttData()
            {
                Id = 3,
                Name = "Defining target audience",
                StartDate = new DateTime(2019, 04, 02),
                ParentId = 1,
                Duration = 3
            };
            GanttData Record4 = new GanttData()
            {
                Id = 4,
                Name = "Prepare product sketch and notes",
                StartDate = new DateTime(2019, 04, 05),
                Duration = 2,
                ParentId = 1,
                Predecessor = "2",
                Progress = 30
            };
            GanttData Record5 = new GanttData()
            {
                Id = 5,
                Name = "Concept approval",
                StartDate = new DateTime(2019, 04, 08),
                ParentId = 0,
                Duration = 0,
                Predecessor = "3,4"
            };
            GanttData Record6 = new GanttData()
            {
                Id = 6,
                Name = "Market research",
                StartDate = new DateTime(2019, 04, 02),
                ParentId = 0,
                EndDate = new DateTime(2019, 04, 21),
            };
            GanttData Record7 = new GanttData()
            {
                Id = 7,
                Name = "Demand analysis",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                ParentId = 6,
            };
            GanttData Record8 = new GanttData()
            {
                Id = 8,
                Name = "Customer strength",
                StartDate = new DateTime(2019, 04, 09),
                Duration = 4,
                Predecessor = "5",
                ParentId = 7,
                Progress = 30
            };
            GanttData Record9 = new GanttData()
            {
                Id = 9,
                Name = "Market opportunity analysis",
                StartDate = new DateTime(2019, 04, 9),
                Duration = 4,
                ParentId = 7,
                Predecessor = "5"
            };
            GanttData Record10 = new GanttData()
            {
                Id = 10,
                Name = "Competitor analysis",
                StartDate = new DateTime(2019, 04, 15),
                Duration = 4,
                Predecessor = "7, 8",
                ParentId = 6,
                Progress = 30
            };
            GanttData Record11 = new GanttData()
            {
                Id = 11,
                Name = "Product strength analsysis",
                StartDate = new DateTime(2019, 04, 15),
                Duration = 4,
                ParentId = 6,
                Predecessor = "9"
            };
            GanttData Record12 = new GanttData()
            {
                Id = 12,
                Name = "Research complete",
                StartDate = new DateTime(2019, 04, 18),
                Duration = 0,
                ParentId = 6,
                Predecessor = "10"
            };
            GanttData Record13 = new GanttData()
            {
                Id = 13,
                Name = "Product design and development",
                StartDate = new DateTime(2019, 04, 04),
                ParentId = 0,
                EndDate = new DateTime(2019, 04, 21),
            };
            GanttData Record14 = new GanttData()
            {
                Id = 14,
                Name = "Functionality design",
                StartDate = new DateTime(2019, 04, 19),
                Duration = 3,
                ParentId = 13,
                Progress = 30,
                Predecessor = "12"
            };
            GanttData Record15 = new GanttData()
            {
                Id = 15,
                Name = "Quality design",
                StartDate = new DateTime(2019, 04, 19),
                Duration = 3,
                ParentId = 13,
                Predecessor = "12"
            };
            GanttData Record16 = new GanttData()
            {
                Id = 16,
                Name = "Define reliability",
                StartDate = new DateTime(2019, 04, 24),
                Duration = 2,
                Progress = 30,
                ParentId = 13,
                Predecessor = "15"
            };
            GanttData Record17 = new GanttData()
            {
                Id = 17,
                Name = "Identifying raw materials",
                StartDate = new DateTime(2019, 04, 24),
                Duration = 2,
                ParentId = 13,
                Predecessor = "15"
            };
            GanttData Record18 = new GanttData()
            {
                Id = 18,
                Name = "Define cost plan",
                StartDate = new DateTime(2019, 04, 04),
                ParentId = 13,
                EndDate = new DateTime(2019, 04, 21),
            };
            GanttData Record19 = new GanttData()
            {
                Id = 19,
                Name = "Manufacturing cost",
                StartDate = new DateTime(2019, 04, 26),
                Duration = 2,
                Progress = 30,
                ParentId = 18,
                Predecessor = "17"
            };
            GanttData Record20 = new GanttData()
            {
                Id = 20,
                Name = "Selling cost",
                StartDate = new DateTime(2019, 04, 26),
                Duration = 2,
                ParentId = 18,
                Predecessor = "17"
            };
            GanttData Record21 = new GanttData()
            {
                Id = 21,
                Name = "Development of the final design",
                StartDate = new DateTime(2019, 04, 30),
                ParentId = 13,
                EndDate = new DateTime(2019, 04, 21),
            };
            GanttData Record22 = new GanttData()
            {
                Id = 22,
                Name = "Defining dimensions and package volume",
                StartDate = new DateTime(2019, 04, 30),
                Duration = 2,
                ParentId = 21,
                Progress = 30,
                Predecessor = "19,20"
            };
            GanttData Record23 = new GanttData()
            {
                Id = 23,
                Name = "Develop design to meet industry standards",
                StartDate = new DateTime(2019, 05, 02),
                Duration = 2,
                ParentId = 21,
                Predecessor = "22"
            };
            GanttData Record24 = new GanttData()
            {
                Id = 24,
                Name = "Include all the details",
                StartDate = new DateTime(2019, 05, 06),
                Duration = 3,
                ParentId = 21,
                Predecessor = "23"
            };
            GanttData Record25 = new GanttData()
            {
                Id = 25,
                Name = "CAD computer-aided design",
                StartDate = new DateTime(2019, 05, 09),
                Duration = 3,
                ParentId = 13,
                Progress = 30,
                Predecessor = "24"
            };
            GanttData Record26 = new GanttData()
            {
                Id = 26,
                Name = "CAM computer-aided manufacturing",
                StartDate = new DateTime(2019, 05, 14),
                Duration = 3,
                ParentId = 13,
                Predecessor = "25"
            };
            GanttData Record27 = new GanttData()
            {
                Id = 27,
                Name = "Design complete",
                StartDate = new DateTime(2019, 05, 16),
                Duration = 0,
                ParentId = 13,
                Predecessor = "26"
            };
            GanttData Record28 = new GanttData()
            {
                Id = 28,
                Name = "Prototype testing",
                StartDate = new DateTime(2019, 05, 17),
                Duration = 4,
                Progress = 30,
                ParentId = 0,
                Predecessor = "27"
            };
            GanttData Record29 = new GanttData()
            {
                Id = 29,
                Name = "Include feedback",
                StartDate = new DateTime(2019, 05, 17),
                Duration = 4,
                ParentId = 0,
                Predecessor = "28ss"
            };
            GanttData Record30 = new GanttData()
            {
                Id = 30,
                Name = "Manufacturing",
                StartDate = new DateTime(2019, 05, 23),
                Duration = 5,
                Progress = 30,
                ParentId = 0,
                Predecessor = "28,29"
            };
            GanttData Record31 = new GanttData()
            {
                Id = 31,
                Name = "Assembling materials to finsihed goods",
                StartDate = new DateTime(2019, 05, 30),
                Duration = 5,
                ParentId = 0,
                Predecessor = "30"
            };
            GanttData Record32 = new GanttData()
            {
                Id = 32,
                Name = "Feedback and testing",
                StartDate = new DateTime(2019, 05, 04),
                ParentId = 0,
                EndDate = new DateTime(2019, 05, 21),
            };
            GanttData Record33 = new GanttData()
            {
                Id = 33,
                Name = "Internal testing and feedback",
                StartDate = new DateTime(2019, 06, 06),
                Duration = 3,
                ParentId = 32,
                Progress = 45,
                Predecessor = "31"
            };
            GanttData Record34 = new GanttData()
            {
                Id = 34,
                Name = "Customer testing and feedback",
                StartDate = new DateTime(2019, 06, 11),
                Duration = 3,
                ParentId = 32,
                Progress = 50,
                Predecessor = "33"
            };
            GanttData Record35 = new GanttData()
            {
                Id = 35,
                Name = "Final product development",
                StartDate = new DateTime(2019, 06, 06),
                ParentId = 0,
                EndDate = new DateTime(2019, 06, 06),
            };
            GanttData Record36 = new GanttData()
            {
                Id = 36,
                Name = "Important improvements",
                StartDate = new DateTime(2019, 06, 14),
                Duration = 4,
                Progress = 30,
                ParentId = 35,
                Predecessor = "34"
            };
            GanttData Record37 = new GanttData()
            {
                Id = 37,
                Name = "Address any unforeseen issues",
                StartDate = new DateTime(2019, 06, 14),
                Duration = 4,
                Progress = 30,
                ParentId = 35,
                Predecessor = "36ss"
            };
            GanttData Record38 = new GanttData()
            {
                Id = 38,
                Name = "Final product",
                StartDate = new DateTime(2019, 06, 06),
                ParentId = 0,
                EndDate = new DateTime(2019, 06, 06),
            };
            GanttData Record39 = new GanttData()
            {
                Id = 39,
                Name = "Branding product",
                StartDate = new DateTime(2019, 06, 20),
                Duration = 4,
                ParentId = 38,
                Predecessor = "37"
            };
            GanttData Record40 = new GanttData()
            {
                Id = 40,
                Name = "Marketing and presales",
                StartDate = new DateTime(2019, 06, 26),
                Duration = 4,
                Progress = 30,
                ParentId = 38,
                Predecessor = "39"
            };
            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            GanttDataCollection.Add(Record8);
            GanttDataCollection.Add(Record9);
            GanttDataCollection.Add(Record10);
            GanttDataCollection.Add(Record11);
            GanttDataCollection.Add(Record12);
            GanttDataCollection.Add(Record13);
            GanttDataCollection.Add(Record14);
            GanttDataCollection.Add(Record15);
            GanttDataCollection.Add(Record16);
            GanttDataCollection.Add(Record17);
            GanttDataCollection.Add(Record18);
            GanttDataCollection.Add(Record19);
            GanttDataCollection.Add(Record20);
            GanttDataCollection.Add(Record21);
            GanttDataCollection.Add(Record22);
            GanttDataCollection.Add(Record23);
            GanttDataCollection.Add(Record24);
            GanttDataCollection.Add(Record25);
            GanttDataCollection.Add(Record26);
            GanttDataCollection.Add(Record27);
            GanttDataCollection.Add(Record28);
            GanttDataCollection.Add(Record29);
            GanttDataCollection.Add(Record30);
            GanttDataCollection.Add(Record31);
            GanttDataCollection.Add(Record32);
            GanttDataCollection.Add(Record33);
            GanttDataCollection.Add(Record34);
            GanttDataCollection.Add(Record35);
            GanttDataCollection.Add(Record36);
            GanttDataCollection.Add(Record37);
            GanttDataCollection.Add(Record38);
            GanttDataCollection.Add(Record39);
            GanttDataCollection.Add(Record40);
            return GanttDataCollection;
        }

        public static List<GanttData> VirtualData()
        {
            List<GanttData> list = new List<GanttData>();
            for (var i = 0; i < 50; i++)
            {
                var x = list.Count + 1;
                list.Add(new GanttData()
                {
                    Id = x,
                    Name = "Project " + (i + 1)
                });
                for (var j = 0; j < TempData().ToList().Count; j++)
                {
                    list.Add(new GanttData()
                    {
                        Id = TempData()[j].Id + x,
                        Name = TempData()[j].Name,
                        StartDate = TempData()[j].StartDate,
                        Duration = TempData()[j].Duration,
                        Progress = TempData()[j].Progress,
                        ParentId = TempData()[j].ParentId + x
                    });
                }
            }
            return list;
        }
        public static List<GanttData> LabelData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project initiation",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Identify Site location",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Progress = 30,
                ResourceId = new long[] { 1 },
                Notes = "Measure the total property area alloted for construction",
                BaselineStartDate = new DateTime(2019, 04, 02),
                BaselineEndDate = new DateTime(2019, 04, 02)
            };
            GanttData Record1Child2 = new GanttData()
            {
                Id = 3,
                Name = "Perform soil test",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 4,
                Predecessor = "2",
                ResourceId = new long[] { 2, 3, 5 },
                Notes = "Obtain an engineered soil test of lot where construction is planned.From an engineer or company specializing in soil testing",
                BaselineStartDate = new DateTime(2019, 04, 01),
                BaselineEndDate = new DateTime(2019, 04, 04)
            };
            GanttData Record1Child3 = new GanttData()
            {
                Id = 4,
                Name = "Soil test approval",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Progress = 30,
                Predecessor = "3",
                BaselineStartDate = new DateTime(2019, 04, 06),
                BaselineEndDate = new DateTime(2019, 04, 06)
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Project estimation",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 6,
                Name = "Develop floor plan for estimation",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "4",
                ResourceId = new long[] { 4 },
                Notes = "Develop floor plans and obtain a materials list for estimations",
                BaselineStartDate = new DateTime(2019, 04, 05),
                BaselineEndDate = new DateTime(2019, 04, 07)
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 7,
                Name = "List materials",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "6",
                ResourceId = new long[] { 4, 8 },
                Notes = "",
                BaselineStartDate = new DateTime(2019, 04, 09),
                BaselineEndDate = new DateTime(2019, 04, 12)
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 8,
                Name = "Estimation approval",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 0,
                Predecessor = "7",
                ResourceId = new long[] { 12, 5 },
                Notes = "",
                BaselineStartDate = new DateTime(2019, 04, 16),
                BaselineEndDate = new DateTime(2019, 04, 16)
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttData Record3 = new GanttData()
            {
                Id = 9,
                Name = "Sign contract",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 1,
                Predecessor = "8",
                Progress = 30,
                ResourceId = new long[] { 12 },
                Notes = "If required obtain approval from HOA (homeowners association) or ARC (architectural review committee)",
                BaselineStartDate = new DateTime(2019, 04, 16),
                BaselineEndDate = new DateTime(2019, 04, 17)
            };

            GanttData Record4 = new GanttData()
            {
                Id = 10,
                Name = "Project approval and kick off",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                Duration = 0,
                Predecessor = "9",
                BaselineStartDate = new DateTime(2019, 04, 17),
                BaselineEndDate = new DateTime(2019, 04, 17)
            };

            GanttData Record5 = new GanttData()
            {
                Id = 11,
                Name = "Site wwork",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record5Child1 = new GanttData()
            {
                Id = 12,
                Name = "Clear the building site",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "9",
                Notes = "Clear the building site (demolition of existing home if necessary)",
                BaselineStartDate = new DateTime(2019, 04, 16),
                BaselineEndDate = new DateTime(2019, 04, 18)
            };
            GanttData Record5Child2 = new GanttData()
            {
                Id = 13,
                Name = "Install temporary power service",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "12",
                Notes = "",
                BaselineStartDate = new DateTime(2019, 04, 17),
                BaselineEndDate = new DateTime(2019, 04, 19)
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);

            return GanttDataCollection;
        }

        public static List<GanttData> TooltipData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project initiation",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record1Child1 = new GanttData()
            {
                Id = 2,
                Name = "Identify Site location",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Progress = 30,
                ResourceId = new long[] { 1 },
                Notes = "Measure the total property area alloted for construction",
                BaselineStartDate = new DateTime(2019, 04, 02),
                BaselineEndDate = new DateTime(2019, 04, 02)
            };
            GanttData Record1Child2 = new GanttData()
            {
                Id = 3,
                Name = "Perform soil test",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 4,
                Predecessor = "2",
                ResourceId = new long[] { 2 },
                Notes = "Obtain an engineered soil test of lot where construction is planned.From an engineer or company specializing in soil testing",
                BaselineStartDate = new DateTime(2019, 04, 01),
                BaselineEndDate = new DateTime(2019, 04, 04)
            };
            GanttData Record1Child3 = new GanttData()
            {
                Id = 4,
                Name = "Soil test approval",
                StartDate = new DateTime(2019, 04, 02),
                Duration = 0,
                Progress = 30,
                Predecessor = "3",
                BaselineStartDate = new DateTime(2019, 04, 06),
                BaselineEndDate = new DateTime(2019, 04, 06)
            };
            Record1.SubTasks.Add(Record1Child1);
            Record1.SubTasks.Add(Record1Child2);
            Record1.SubTasks.Add(Record1Child3);

            GanttData Record2 = new GanttData()
            {
                Id = 5,
                Name = "Project estimation",
                StartDate = new DateTime(2019, 04, 02),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 6,
                Name = "Develop floor plan for estimation",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Progress = 30,
                Predecessor = "4",
                ResourceId = new long[] { 4 },
                Notes = "Develop floor plans and obtain a materials list for estimations",
                BaselineStartDate = new DateTime(2019, 04, 05),
                BaselineEndDate = new DateTime(2019, 04, 07)
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 7,
                Name = "List materials",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 3,
                Predecessor = "6",
                ResourceId = new long[] { 4 },
                Notes = "",
                BaselineStartDate = new DateTime(2019, 04, 09),
                BaselineEndDate = new DateTime(2019, 04, 12)
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 8,
                Name = "Estimation approval",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 0,
                Predecessor = "7",
                ResourceId = new long[] { 12 },
                Notes = "",
                BaselineStartDate = new DateTime(2019, 04, 16),
                BaselineEndDate = new DateTime(2019, 04, 16)
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);

            GanttData Record3 = new GanttData()
            {
                Id = 9,
                Name = "Sign contract",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 1,
                Predecessor = "8",
                Progress = 30,
                ResourceId = new long[] { 12 },
                Notes = "If required obtain approval from HOA (homeowners association) or ARC (architectural review committee)",
                BaselineStartDate = new DateTime(2019, 04, 16),
                BaselineEndDate = new DateTime(2019, 04, 17)
            };

            GanttData Record4 = new GanttData()
            {
                Id = 10,
                Name = "Project approval and kick off",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                Duration = 0,
                Predecessor = "9",
                BaselineStartDate = new DateTime(2019, 04, 17),
                BaselineEndDate = new DateTime(2019, 04, 17)
            };

            GanttData Record5 = new GanttData()
            {
                Id = 11,
                Name = "Site wwork",
                StartDate = new DateTime(2019, 04, 04),
                EndDate = new DateTime(2019, 04, 21),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record5Child1 = new GanttData()
            {
                Id = 12,
                Name = "Clear the building site",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Progress = 30,
                Predecessor = "9",
                Notes = "Clear the building site (demolition of existing home if necessary)",
                BaselineStartDate = new DateTime(2019, 04, 16),
                BaselineEndDate = new DateTime(2019, 04, 18)
            };
            GanttData Record5Child2 = new GanttData()
            {
                Id = 13,
                Name = "Install temporary power service",
                StartDate = new DateTime(2019, 04, 04),
                Duration = 2,
                Predecessor = "12",
                Notes = "",
                BaselineStartDate = new DateTime(2019, 04, 17),
                BaselineEndDate = new DateTime(2019, 04, 19)
            };
            Record5.SubTasks.Add(Record5Child1);
            Record5.SubTasks.Add(Record5Child2);

            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);

            return GanttDataCollection;
        }

        public static List<ResourceGroupCollection> GetResourceGroup()
        {
            List<ResourceGroupCollection> GanttResourcesCollection = new List<ResourceGroupCollection>();

            ResourceGroupCollection Record1 = new ResourceGroupCollection()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer",
                ResourceGroup = "Planning Team",
                isExpand = false
            };
            ResourceGroupCollection Record2 = new ResourceGroupCollection()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller",
                ResourceGroup = "Testing Team",
                isExpand = true
            };
            ResourceGroupCollection Record3 = new ResourceGroupCollection()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan",
                ResourceGroup = "Approval Team",
                isExpand = false
            };
            ResourceGroupCollection Record4 = new ResourceGroupCollection()
            {
                ResourceId = 4,
                ResourceName = "Fuller King",
                ResourceGroup = "Development Team",
                isExpand = true
            };
            ResourceGroupCollection Record5 = new ResourceGroupCollection()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller",
                ResourceGroup = "Approval Team",
                isExpand = false
            };
            ResourceGroupCollection Record6 = new ResourceGroupCollection()
            {
                ResourceId = 6,
                ResourceName = "Van Jack",
                ResourceGroup = "Development Team"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            GanttResourcesCollection.Add(Record6);
            return GanttResourcesCollection;
        }
        public static List<GanttResources> GetResources()
        {
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();

            GanttResources Record1 = new GanttResources()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer"
            };
            GanttResources Record2 = new GanttResources()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller"
            };
            GanttResources Record3 = new GanttResources()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan"
            };
            GanttResources Record4 = new GanttResources()
            {
                ResourceId = 4,
                ResourceName = "Fuller King"
            };
            GanttResources Record5 = new GanttResources()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller"
            };
            GanttResources Record6 = new GanttResources()
            {
                ResourceId = 6,
                ResourceName = "Van Jack"
            };
            GanttResources Record7 = new GanttResources()
            {
                ResourceId = 7,
                ResourceName = "Fuller Buchanan"
            };
            GanttResources Record8 = new GanttResources()
            {
                ResourceId = 8,
                ResourceName = "Jack Davolio"
            };
            GanttResources Record9 = new GanttResources()
            {
                ResourceId = 9,
                ResourceName = "Tamer Vinet"
            };
            GanttResources Record10 = new GanttResources()
            {
                ResourceId = 10,
                ResourceName = "Vinet Fuller"
            };
            GanttResources Record11 = new GanttResources()
            {
                ResourceId = 11,
                ResourceName = "Bergs Anton"
            };
            GanttResources Record12 = new GanttResources()
            {
                ResourceId = 12,
                ResourceName = "Construction Supervisor"
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            GanttResourcesCollection.Add(Record6);
            GanttResourcesCollection.Add(Record7);
            GanttResourcesCollection.Add(Record8);
            GanttResourcesCollection.Add(Record9);
            GanttResourcesCollection.Add(Record10);
            GanttResourcesCollection.Add(Record11);
            GanttResourcesCollection.Add(Record12);
            return GanttResourcesCollection;
        }
        //public static List<GanttData> ResourceData()
        //{
        //    List<GanttData> GanttResourceSampleCollection = new List<GanttData>();

        //    GanttData Record1 = new GanttData()
        //    {
        //        Id = 1,
        //        Name = "Project initiation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>(),
        //    };
        //    GanttData Record1Child1 = new GanttData()
        //    {
        //        Id = 2,
        //        Name = "Identify Site location",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 2,
        //        Progress = 30,
        //        Work = 16,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 1, ResourceUnit = 70 },
        //           new ResourceModel { ResourceId = 6 }
        //        }
        //    };
        //    GanttData Record1Child2 = new GanttData()
        //    {
        //        Id = 3,
        //        Name = "Perform soil test",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 4,
        //        Work = 96,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 2 },
        //            new ResourceModel{ ResourceId = 3 },
        //            new ResourceModel{ ResourceId = 5 }
        //        }
        //    };
        //    GanttData Record1Child3 = new GanttData()
        //    {
        //        Id = 4,
        //        Name = "Soil test approval",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 1,
        //        Progress = 30,
        //        Work = 16,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 8 },
        //        new ResourceModel { ResourceId = 9, ResourceUnit = 50 }
        //        }
        //    };
        //    Record1.SubTasks.Add(Record1Child1);
        //    Record1.SubTasks.Add(Record1Child2);
        //    Record1.SubTasks.Add(Record1Child3);

        //    GanttData Record2 = new GanttData()
        //    {
        //        Id = 5,
        //        Name = "Project estimation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>(),
        //    };
        //    GanttData Record2Child1 = new GanttData()
        //    {
        //        Id = 6,
        //        Name = "Develop floor plan for estimation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 3,
        //        Progress = 30,
        //        Work = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 4, ResourceUnit = 60 }
        //        }
        //    };
        //    GanttData Record2Child2 = new GanttData()
        //    {
        //        Id = 7,
        //        Name = "List materials",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 3,
        //        Work = 48,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 8 },
        //         new ResourceModel{ ResourceId = 4 }
        //        }
        //    };
        //    GanttData Record2Child3 = new GanttData()
        //    {
        //        Id = 8,
        //        Name = "Estimation approval",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 2,
        //        Work = 60,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 12 },
        //         new ResourceModel{ ResourceId = 5, ResourceUnit = 70 }
        //        }
        //    };
        //    Record2.SubTasks.Add(Record2Child1);
        //    Record2.SubTasks.Add(Record2Child2);
        //    Record2.SubTasks.Add(Record2Child3);

        //    GanttData Record3 = new GanttData()
        //    {
        //        Id = 9,
        //        Name = "Sign contract",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 1,
        //        Predecessor = "8",
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 12 }
        //    }
        //    };
        //    GanttResourceSampleCollection.Add(Record1);
        //    GanttResourceSampleCollection.Add(Record2);
        //    GanttResourceSampleCollection.Add(Record3);
        //    return GanttResourceSampleCollection;
        //}

        //public static List<GanttData> ResourceViewData()
        //{
        //    List<GanttData> GanttResourceSampleCollection = new List<GanttData>();

        //    GanttData Record1 = new GanttData()
        //    {
        //        Id = 1,
        //        Name = "Project initiation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>(),
        //    };
        //    GanttData Record1Child1 = new GanttData()
        //    {
        //        Id = 2,
        //        Name = "Identify Site location",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 3,
        //        Progress = 30,
        //        Work = 10,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel{  ResourceId = 1, ResourceUnit = 50 }
        //        }
        //    };
        //    GanttData Record1Child2 = new GanttData()
        //    {
        //        Id = 3,
        //        Name = "Perform soil test",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 4,
        //        Progress = 30,
        //        Work = 20,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel {  ResourceId = 2, ResourceUnit = 70 }
        //        }
        //    };
        //    GanttData Record1Child3 = new GanttData()
        //    {
        //        Id = 4,
        //        Name = "Soil test approval",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 4,
        //        Progress = 30,
        //        Work = 10,
        //        Resources = new List<ResourceModel> {
        //           new ResourceModel { ResourceId = 1, ResourceUnit = 75 },
        //        },
        //        Predecessor = "2"

        //    };
        //    Record1.SubTasks.Add(Record1Child1);
        //    Record1.SubTasks.Add(Record1Child2);
        //    Record1.SubTasks.Add(Record1Child3);

        //    GanttData Record2 = new GanttData()
        //    {
        //        Id = 5,
        //        Name = "Project estimation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>(),
        //    };
        //    GanttData Record2Child1 = new GanttData()
        //    {
        //        Id = 6,
        //        Name = "Develop floor plan for estimation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 3,
        //        Progress = 30,
        //        Work = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel{ ResourceId = 2, ResourceUnit = 70 }
        //        },
        //        Predecessor = "3FS+2"
        //    };
        //    GanttData Record2Child2 = new GanttData()
        //    {
        //        Id = 7,
        //        Name = "List materials",
        //        StartDate = new DateTime(2019, 04, 08),
        //        Duration = 12,
        //        Progress = 30,
        //        Work = 40,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel{ ResourceId = 6, ResourceUnit = 40 }
        //        }
        //    };
        //    GanttData Record2Child3 = new GanttData()
        //    {
        //        Id = 8,
        //        Name = "Estimation approval",
        //        StartDate = new DateTime(2019, 04, 03),
        //        Duration = 10,
        //        Progress = 30,
        //        Work = 60,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel{ ResourceId = 5, ResourceUnit = 75 }
        //        }
        //    };
        //    GanttData Record2Child4 = new GanttData()
        //    {
        //        Id = 9,
        //        Name = "Excavate for foundations",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 4,
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 4 }
        //        }
        //    };
        //    GanttData Record2Child5 = new GanttData()
        //    {
        //        Id = 10,
        //        Name = "Install Plumbing grounds",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 4,
        //        Progress = 30,
        //        Predecessor = "9SS",
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 3 }
        //        }
        //    };
        //    GanttData Record2Child6 = new GanttData()
        //    {
        //        Id = 11,
        //        Name = "Dig Footer",
        //        StartDate = new DateTime(2019, 04, 08),
        //        Duration = 3,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 2 }
        //        }
        //    };
        //    GanttData Record2Child7 = new GanttData()
        //    {
        //        Id = 12,
        //        Name = "Electrical Utilites",
        //        StartDate = new DateTime(2019, 04, 03),
        //        Duration = 4,
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 3 }
        //        }
        //    };
        //    Record2.SubTasks.Add(Record2Child1);
        //    Record2.SubTasks.Add(Record2Child2);
        //    Record2.SubTasks.Add(Record2Child3);
        //    Record2.SubTasks.Add(Record2Child4);
        //    Record2.SubTasks.Add(Record2Child5);
        //    Record2.SubTasks.Add(Record2Child6);
        //    Record2.SubTasks.Add(Record2Child7);

        //    GanttData Record3 = new GanttData()
        //    {
        //        Id = 13,
        //        Name = "Sign contract",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 1,
        //        Progress = 30,
        //    };
        //    GanttResourceSampleCollection.Add(Record1);
        //    GanttResourceSampleCollection.Add(Record2);
        //    GanttResourceSampleCollection.Add(Record3);
        //    return GanttResourceSampleCollection;
        //}
        //public static List<GanttData> MultiTaskbarData()
        //{
        //    List<GanttData> GanttDataCollection = new List<GanttData>();

        //    GanttData Record1 = new GanttData()
        //    {
        //        Id = 1,
        //        Name = "Project Initiation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>(),
        //    };
        //    GanttData Record1Child1 = new GanttData()
        //    {
        //        Id = 2,
        //        Name = "Identify Site Location",
        //        StartDate = new DateTime(2019, 03, 29),
        //        Duration = 3,
        //        Progress = 30,
        //        Work = 10,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 1, ResourceUnit = 50 }
        //        }
        //    };
        //    GanttData Record1Child2 = new GanttData()
        //    {
        //        Id = 3,
        //        Name = "Perform Soil Test",
        //        StartDate = new DateTime(2019, 04, 03),
        //        Duration = 4,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 1, ResourceUnit = 70 }
        //        },
        //        Predecessor = "2",
        //        Progress = 30,
        //        Work = 20
        //    };
        //    GanttData Record1Child3 = new GanttData()
        //    {
        //        Id = 4,
        //        Name = "Soil Test Approval",
        //        StartDate = new DateTime(2019, 04, 09),
        //        Duration = 4,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 1, ResourceUnit = 25 }
        //        },
        //        Predecessor = "3",
        //        Progress = 30,
        //        Work = 10
        //    };
        //    Record1.SubTasks.Add(Record1Child1);
        //    Record1.SubTasks.Add(Record1Child2);
        //    Record1.SubTasks.Add(Record1Child3);

        //    GanttData Record2 = new GanttData()
        //    {
        //        Id = 5,
        //        Name = "Project Estimation",
        //        StartDate = new DateTime(2019, 03, 29),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>()
        //    };
        //    GanttData Record2Child1 = new GanttData()
        //    {
        //        Id = 6,
        //        Name = "Develop Floor Plan for Estimation",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 5,
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //           new ResourceModel { ResourceId = 2, ResourceUnit = 50 }
        //        },
        //        Work = 50
        //    };
        //    GanttData Record2Child2 = new GanttData()
        //    {
        //        Id = 7,
        //        Name = "List Materials",
        //        StartDate = new DateTime(2019, 04, 04),
        //        Duration = 4,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 2, ResourceUnit = 40}
        //        },
        //        Predecessor = "6FS-2",
        //        Progress = 30,
        //        Work = 40
        //    };
        //    GanttData Record2Child3 = new GanttData()
        //    {
        //        Id = 8,
        //        Name = "Estimation Approval",
        //        StartDate = new DateTime(2019, 04, 09),
        //        Duration = 4,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 2, ResourceUnit = 75}
        //        },
        //        Predecessor = "7FS-1",
        //        Progress = 30,
        //        Work = 60
        //    };
        //    Record2.SubTasks.Add(Record2Child1);
        //    Record2.SubTasks.Add(Record2Child2);
        //    Record2.SubTasks.Add(Record2Child3);

        //    GanttData Record3 = new GanttData()
        //    {
        //        Id = 9,
        //        Name = "Site Work",
        //        StartDate = new DateTime(2019, 04, 04),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>()
        //    };
        //    GanttData Record3Child1 = new GanttData()
        //    {
        //        Id = 10,
        //        Name = "Install Temporary Power Service",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 14,
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 3, ResourceUnit = 75}
        //        },
        //    };
        //    GanttData Record3Child2 = new GanttData()
        //    {
        //        Id = 11,
        //        Name = "Clear the building site",
        //        StartDate = new DateTime(2019, 04, 08),
        //        Duration = 9,
        //        Progress = 30,
        //        Predecessor = "10FS-9",
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 3 }
        //        },
        //    };

        //    GanttData Record3Child3 = new GanttData()
        //    {
        //        Id = 12,
        //        Name = "Sign Contract",
        //        StartDate = new DateTime(2019, 04, 12),
        //        Duration = 5,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 3 }
        //        },
        //        Predecessor = "11FS-5"
        //    };
        //    Record3.SubTasks.Add(Record3Child1);
        //    Record3.SubTasks.Add(Record3Child2);
        //    Record3.SubTasks.Add(Record3Child3);

        //    GanttData Record4 = new GanttData()
        //    {
        //        Id = 13,
        //        Name = "Foundation",
        //        StartDate = new DateTime(2019, 04, 01),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>()
        //    };
        //    GanttData Record4Child1 = new GanttData()
        //    {
        //        Id = 14,
        //        Name = "Excavate for Foundations",
        //        StartDate = new DateTime(2019, 04, 01),
        //        Duration = 2,
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 4 }
        //        }
        //    };
        //    GanttData Record4Child2 = new GanttData()
        //    {
        //        Id = 15,
        //        Name = "Dig Footer",
        //        StartDate = new DateTime(2019, 04, 04),
        //        Duration = 2,
        //        Predecessor = "14FS+1",
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 4}
        //        }
        //    };
        //    GanttData Record4Child3 = new GanttData()
        //    {
        //        Id = 16,
        //        Name = "Install plumbing grounds",
        //        StartDate = new DateTime(2019, 04, 08),
        //        Duration = 2,
        //        Progress = 30,
        //        Predecessor = "15",
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 4 }
        //        }
        //    };
        //    Record4.SubTasks.Add(Record4Child1);
        //    Record4.SubTasks.Add(Record4Child2);
        //    Record4.SubTasks.Add(Record4Child3);

        //    GanttData Record5 = new GanttData()
        //    {
        //        Id = 17,
        //        Name = "Framing",
        //        StartDate = new DateTime(2019, 04, 04),
        //        EndDate = new DateTime(2019, 04, 21),
        //        SubTasks = new List<GanttData>()
        //    };
        //    GanttData Record5Child1 = new GanttData()
        //    {
        //        Id = 18,
        //        Name = "Add load-bearing structure",
        //        StartDate = new DateTime(2019, 04, 03),
        //        Duration = 2,
        //        Progress = 30,
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 5 }
        //        }
        //    };

        //    GanttData Record5Child2 = new GanttData()
        //    {
        //        Id = 19,
        //        Name = "Natural Gas Utilities",
        //        StartDate = new DateTime(2019, 04, 08),
        //        Duration = 4,
        //        Predecessor = "18",
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 5 }
        //        }
        //    };
        //    GanttData Record5Child3 = new GanttData()
        //    {
        //        Id = 20,
        //        Name = "Electrical utilitites",
        //        StartDate = new DateTime(2019, 04, 11),
        //        Duration = 2,
        //        Progress = 30,
        //        Predecessor = "19FS+1",
        //        Resources = new List<ResourceModel>
        //        {
        //            new ResourceModel { ResourceId = 5 }
        //        }
        //    };
        //    Record5.SubTasks.Add(Record5Child1);
        //    Record5.SubTasks.Add(Record5Child2);
        //    Record5.SubTasks.Add(Record5Child3);


        //    GanttDataCollection.Add(Record1);
        //    GanttDataCollection.Add(Record2);
        //    GanttDataCollection.Add(Record3);
        //    GanttDataCollection.Add(Record4);
        //    GanttDataCollection.Add(Record5);
        //    return GanttDataCollection;
        //}
        public static List<ResourceGroupCollection> MultitaskbarResource()
        {
            List<ResourceGroupCollection> GanttResourcesCollection = new List<ResourceGroupCollection>();

            ResourceGroupCollection Record1 = new ResourceGroupCollection()
            {
                ResourceId = 1,
                ResourceName = "Martin Tamer",
                ResourceGroup = "Planning Team",
                isExpand = false
            };
            ResourceGroupCollection Record2 = new ResourceGroupCollection()
            {
                ResourceId = 2,
                ResourceName = "Rose Fuller",
                ResourceGroup = "Testing Team",
                isExpand = true
            };
            ResourceGroupCollection Record3 = new ResourceGroupCollection()
            {
                ResourceId = 3,
                ResourceName = "Margaret Buchanan",
                ResourceGroup = "Approval Team",
                isExpand = false
            };
            ResourceGroupCollection Record4 = new ResourceGroupCollection()
            {
                ResourceId = 4,
                ResourceName = "Fuller King",
                ResourceGroup = "Development Team",
                isExpand = false
            };
            ResourceGroupCollection Record5 = new ResourceGroupCollection()
            {
                ResourceId = 5,
                ResourceName = "Davolio Fuller",
                ResourceGroup = "Approval Team",
                isExpand = true
            };
            GanttResourcesCollection.Add(Record1);
            GanttResourcesCollection.Add(Record2);
            GanttResourcesCollection.Add(Record3);
            GanttResourcesCollection.Add(Record4);
            GanttResourcesCollection.Add(Record5);
            return GanttResourcesCollection;
        }
        public static List<GanttData> SplitTasksData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project Schedule",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 03, 10),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2 = new GanttData()
            {
                Id = 2,
                Name = "Planning",
                StartDate = new DateTime(2019, 02, 04),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record2Child1 = new GanttData()
            {
                Id = 3,
                Name = "Plan timeline",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 10,
                Progress = 60,
                Segments = new List<GanttSegment>
                {
                    new GanttSegment {StartDate = new DateTime(2019,02,04), Duration = 2},
                    new GanttSegment {StartDate = new DateTime(2019,02,05), Duration = 5},
                    new GanttSegment {StartDate = new DateTime(2019,02,08), Duration = 3}
                }
            };
            GanttData Record2Child2 = new GanttData()
            {
                Id = 4,
                Name = "Plan budget",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 10,
                Progress = 90
            };
            GanttData Record2Child3 = new GanttData()
            {
                Id = 5,
                Name = "Allocate resources",
                StartDate = new DateTime(2019, 02, 04),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 10,
                Progress = 75,
                Segments = new List<GanttSegment>
                {
                    new GanttSegment {StartDate = new DateTime(2019,02,04), Duration = 4},
                    new GanttSegment {StartDate = new DateTime(2019,02,09), Duration = 5},
                }
            };
            GanttData Record2Child4 = new GanttData()
            {
                Id = 6,
                Name = "Planning complete",
                StartDate = new DateTime(2019, 02, 21),
                EndDate = new DateTime(2019, 02, 21),
                Duration = 0,
                Predecessor = "3FS, 5FS"
            };
            Record2.SubTasks.Add(Record2Child1);
            Record2.SubTasks.Add(Record2Child2);
            Record2.SubTasks.Add(Record2Child3);
            Record2.SubTasks.Add(Record2Child4);

            GanttData Record3 = new GanttData()
            {
                Id = 7,
                Name = "Design",
                StartDate = new DateTime(2019, 02, 25),
                SubTasks = new List<GanttData>(),
            };
            GanttData Record3Child1 = new GanttData()
            {
                Id = 8,
                Name = "Software Specification",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 02),
                Duration = 5,
                Progress = 60,
                Predecessor = "6FS"
            };
            GanttData Record3Child2 = new GanttData()
            {
                Id = 9,
                Name = "Develop prototype",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 02),
                Duration = 10,
                Progress = 100,
                Predecessor = "6FS",
                Segments = new List<GanttSegment>
                {
                    new GanttSegment {StartDate = new DateTime(2019,02,25), Duration = 2},
                    new GanttSegment {StartDate = new DateTime(2019,02,28), Duration = 3},
                }
            };
            GanttData Record3Child3 = new GanttData()
            {
                Id = 10,
                Name = "Get approval from customer",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 03, 01),
                Duration = 4,
                Progress = 100,
                Predecessor = "9FS"
            };
            GanttData Record3Child4 = new GanttData()
            {
                Id = 11,
                Name = "Design complete",
                StartDate = new DateTime(2019, 02, 25),
                EndDate = new DateTime(2019, 02, 25),
                Duration = 0,
                Predecessor = "10FS"
            };

            Record3.SubTasks.Add(Record3Child1);
            Record3.SubTasks.Add(Record3Child2);
            Record3.SubTasks.Add(Record3Child3);
            Record3.SubTasks.Add(Record3Child4);

            Record1.SubTasks.Add(Record2);
            Record1.SubTasks.Add(Record3);

            GanttDataCollection.Add(Record1);
            return GanttDataCollection;
        }
        public static List<GanttData> TimezoneData()
        {
            List<GanttData> GanttDataCollection = new List<GanttData>();

            GanttData Record1 = new GanttData()
            {
                Id = 1,
                Name = "Project schedule",
                StartDate = new DateTime(2019, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2019, 03, 10)
            };
            GanttData Record2 = new GanttData()
            {
                Id = 2,
                Name = "Planning",
                StartDate = new DateTime(2019, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 10),
                ParentId = 1
            };
            GanttData Record3 = new GanttData()
            {
                Id = 3,
                Name = "Plan timeline",
                StartDate = new DateTime(2019, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 6,
                Progress = 60,
                ParentId = 2
            };
            GanttData Record4 = new GanttData()
            {
                Id = 4,
                Name = "Plan budget",
                StartDate = new DateTime(2019, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 6,
                Progress = 90,
                ParentId = 2
            };
            GanttData Record5 = new GanttData()
            {
                Id = 5,
                Name = "Allocate resources",
                StartDate = new DateTime(2019, 02, 04, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 6,
                Progress = 75,
                ParentId = 2
            };
            GanttData Record6 = new GanttData()
            {
                Id = 6,
                Name = "Planning complete",
                StartDate = new DateTime(2019, 02, 06, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 10),
                Duration = 0,
                Predecessor = "3, 4, 5",
                ParentId = 2
            };
            GanttData Record7 = new GanttData()
            {
                Id = 7,
                Name = "Design",
                StartDate = new DateTime(2019, 02, 13, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 17),
                ParentId = 1
            };
            GanttData Record8 = new GanttData()
            {
                Id = 8,
                Name = "Software specification",
                StartDate = new DateTime(2019, 02, 13, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 15),
                Duration = 3,
                Progress = 60,
                Predecessor = "6",
                ParentId = 7
            };
            GanttData Record9 = new GanttData()
            {
                Id = 9,
                Name = "Develop prototype",
                StartDate = new DateTime(2019, 02, 13, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 15),
                Duration = 3,
                Progress = 100,
                Predecessor = "6",
                ParentId = 7
            };
            GanttData Record10 = new GanttData()
            {
                Id = 10,
                Name = "Get approval from customer",
                StartDate = new DateTime(2019, 02, 16, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 2,
                Progress = 100,
                Predecessor = "9",
                ParentId = 7
            };
            GanttData Record11 = new GanttData()
            {
                Id = 11,
                Name = "Design complete",
                StartDate = new DateTime(2019, 02, 17, 08, 00, 00),
                EndDate = new DateTime(2019, 02, 17),
                Duration = 0,
                Predecessor = "10",
                ParentId = 7
            };
            GanttDataCollection.Add(Record1);
            GanttDataCollection.Add(Record2);
            GanttDataCollection.Add(Record3);
            GanttDataCollection.Add(Record4);
            GanttDataCollection.Add(Record5);
            GanttDataCollection.Add(Record6);
            GanttDataCollection.Add(Record7);
            GanttDataCollection.Add(Record8);
            GanttDataCollection.Add(Record9);
            GanttDataCollection.Add(Record10);
            GanttDataCollection.Add(Record11);

            return GanttDataCollection;
        }

    }

    public class ResourceModel
        {
            public long ResourceId { get; set; }
            public Nullable<int> ResourceUnit { get; set; }
        }
        public class GanttResources
        {
            public long ResourceId { get; set; }
            public string ResourceName { get; set; }
            //public Nullable<int> Unit { get; set; }
        }

        public class ResourceGroupCollection
        {
            public long ResourceId { get; set; }
            public string ResourceName { get; set; }
            public string ResourceGroup { get; set; }
            public bool isExpand { get; set; }
        }
        public class GanttIndicators
        {
            public DateTime date { get; set; }
            public string name { get; set; }
            public string tooltip { get; set; }
            public string iconClass { get; set; }
        }
        public class GanttSegment
        {
            public int? Duration { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public class TaskbarData : GanttData
        {
            public string Performance { get; set; }
            public string Winner { get; set; }
            public string Movie { get; set; }

        }

   
}


