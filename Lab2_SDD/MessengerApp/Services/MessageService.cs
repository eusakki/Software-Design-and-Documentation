using MessengerApp.Data;
using MessengerApp.Models;

namespace MessengerApp.Services
{
    public class MessageService
    {
        private readonly AppDbContext context;

        public MessageService(AppDbContext context)
        {
            this.context = context;
        }

        public Message SendMessage(int conversationId, int senderId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new Exception("Message cannot be empty");
            }

            var conversation = context.Conversations
                .FirstOrDefault(c => c.Id == conversationId);

            if (conversation == null)
            {
                throw new Exception("Conversation not found");
            }

            var sender = context.Users
                .FirstOrDefault(u => u.Id == senderId);

            if (sender == null)
            {
                throw new Exception("Sender not found");
            }

            var message = new Message
            {
                ConversationId = conversationId,
                SenderId = senderId,
                Text = text,
                CreatedAt = DateTime.UtcNow
            };

            context.Messages.Add(message);
            context.SaveChanges();

            return message;
        }

        public List<Message> GetMessages(
            int conversationId)
        {
            return context.Messages
                .Where(m =>
                    m.ConversationId == conversationId &&
                    !m.Hidden)
                .ToList();
        }
    }
}