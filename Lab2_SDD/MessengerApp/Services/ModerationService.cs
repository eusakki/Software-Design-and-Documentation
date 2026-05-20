using MessengerApp.Data;

namespace MessengerApp.Services
{
    public class ModerationService
    {
        private readonly AppDbContext context;

        public ModerationService(AppDbContext context)
        {
            this.context = context;
        }

        public void HideMessage(int messageId)
        {
            var message = context.Messages
                .FirstOrDefault(m => m.Id == messageId);

            if (message == null)
            {
                throw new Exception("Message not found");
            }

            message.Hidden = true;
            context.SaveChanges();
        }
    }
}