using MessengerApp.Data;
using MessengerApp.Models;

namespace MessengerApp.Services
{
    public class ReportService
    {
        private readonly AppDbContext context;

        public ReportService(AppDbContext context)
        {
            this.context = context;
        }

        public Report CreateReport(int messageId, string reason)
        {
            var message = context.Messages
                .FirstOrDefault(m => m.Id == messageId);

            if (message == null)
            {
                throw new Exception("Message not found");
            }

            var report = new Report
            {
                MessageId = messageId,
                Reason = reason,
                Status = "Created"
            };

            context.Reports.Add(report);
            context.SaveChanges();

            return report;
        }
    }
}