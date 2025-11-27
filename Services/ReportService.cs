using System.Data;
using Stimulsoft.Report;
using Stimulsoft.Report.Components;

namespace RadzendDemo.Services
{
    /// <summary>
    /// Service for handling Stimulsoft report generation and data binding
    /// </summary>
    public class ReportService
    {
        private readonly IWebHostEnvironment _environment;

        public ReportService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        /// <summary>
        /// Generates a student attendance report using Stimulsoft
        /// </summary>
        /// <param name="attendanceData">Collection of attendance records</param>
        /// <returns>Rendered report as byte array</returns>
        public async Task<byte[]> GenerateAttendanceReportAsync<T>(IEnumerable<T> attendanceData)
        {
            try
            {
                Console.WriteLine("Starting Stimulsoft report generation...");
                
                // Load the report template
                var report = new StiReport();
                var reportPath = Path.Combine(_environment.WebRootPath, "..", "Reports", "StudentAttendanceReport.mrt");
                
                if (!File.Exists(reportPath))
                {
                    throw new FileNotFoundException($"Report template not found at: {reportPath}");
                }
                
                report.Load(reportPath);
                
                // Convert data to DataTable
                var dataTable = ConvertToDataTable(attendanceData);
                
                // Clear existing data sources and add new one
                report.Dictionary.DataSources.Clear();
                report.RegData("Attendance", dataTable);
                
                // Compile and render the report
                report.Compile();
                report.Render();
                
                Console.WriteLine("Stimulsoft report generated successfully");
                
                // Export to PDF
                var pdfStream = new MemoryStream();
                report.ExportDocument(StiExportFormat.Pdf, pdfStream);
                
                return pdfStream.ToArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating Stimulsoft report: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Generates a student attendance report as HTML using Stimulsoft
        /// </summary>
        /// <param name="attendanceData">Collection of attendance records</param>
        /// <returns>HTML report as string</returns>
        public async Task<string> GenerateAttendanceReportHtmlAsync<T>(IEnumerable<T> attendanceData)
        {
            try
            {
                Console.WriteLine("Starting Stimulsoft HTML report generation...");
                
                // Load the report template
                var report = new StiReport();
                var reportPath = Path.Combine(_environment.WebRootPath, "..", "Reports", "StudentAttendanceReport.mrt");
                
                if (!File.Exists(reportPath))
                {
                    throw new FileNotFoundException($"Report template not found at: {reportPath}");
                }
                
                report.Load(reportPath);
                
                // Convert data to DataTable
                var dataTable = ConvertToDataTable(attendanceData);
                
                // Clear existing data sources and add new one
                report.Dictionary.DataSources.Clear();
                report.RegData("Attendance", dataTable);
                
                // Compile and render the report
                report.Compile();
                report.Render();
                
                Console.WriteLine("Stimulsoft HTML report generated successfully");
                
                // Export to HTML
                var htmlStream = new MemoryStream();
                report.ExportDocument(StiExportFormat.HtmlTable, htmlStream);
                
                htmlStream.Position = 0;
                using var reader = new StreamReader(htmlStream);
                return await reader.ReadToEndAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating Stimulsoft HTML report: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Converts a collection to DataTable for Stimulsoft
        /// </summary>
        private DataTable ConvertToDataTable<T>(IEnumerable<T> data)
        {
            var dataTable = new DataTable("Attendance");
            
            // Add columns
            dataTable.Columns.Add("Date", typeof(string));
            dataTable.Columns.Add("DayOfWeek", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("TimeIn", typeof(string));
            dataTable.Columns.Add("Remarks", typeof(string));

            // Add rows
            foreach (var item in data)
            {
                var row = dataTable.NewRow();
                row["Date"] = GetPropertyValue(item, "Date")?.ToString() ?? "";
                row["DayOfWeek"] = GetPropertyValue(item, "DayOfWeek")?.ToString() ?? "";
                row["Status"] = GetPropertyValue(item, "Status")?.ToString() ?? "";
                row["TimeIn"] = GetPropertyValue(item, "TimeIn")?.ToString() ?? "";
                row["Remarks"] = GetPropertyValue(item, "Remarks")?.ToString() ?? "";
                dataTable.Rows.Add(row);
            }

            Console.WriteLine($"Converted {dataTable.Rows.Count} records to DataTable");
            return dataTable;
        }

        private object? GetPropertyValue(object obj, string propertyName)
        {
            return obj.GetType().GetProperty(propertyName)?.GetValue(obj);
        }

        /// <summary>
        /// Creates sample attendance data for demonstration purposes
        /// </summary>
        /// <returns>Collection of sample attendance records</returns>
        public IEnumerable<AttendanceReportData> GetSampleAttendanceData()
        {
            var sampleData = new List<AttendanceReportData>();
            var random = new Random();

            for (int i = 0; i < 15; i++)
            {
                var date = DateTime.Now.AddDays(-i);
                
                // Skip weekends
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                var statusRand = random.Next(100);
                string status;
                string timeIn;
                string remarks;

                if (statusRand < 80) // 80% present
                {
                    status = "Present";
                    timeIn = "08:00 AM";
                    remarks = "On time";
                }
                else if (statusRand < 90) // 10% late
                {
                    status = "Late";
                    timeIn = $"08:{random.Next(15, 45):00} AM";
                    remarks = "Arrived late";
                }
                else if (statusRand < 95) // 5% absent
                {
                    status = "Absent";
                    timeIn = "-";
                    remarks = "Unexcused absence";
                }
                else // 5% excused
                {
                    status = "Excused";
                    timeIn = "-";
                    remarks = "Doctor's appointment";
                }

                sampleData.Add(new AttendanceReportData
                {
                    Date = date,
                    DayOfWeek = date.ToString("dddd"),
                    Status = status,
                    TimeIn = timeIn,
                    Remarks = remarks
                });
            }

            return sampleData.OrderByDescending(r => r.Date);
        }
    }

    /// <summary>
    /// Data model for attendance report
    /// </summary>
    public class AttendanceReportData
    {
        public DateTime Date { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string TimeIn { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}