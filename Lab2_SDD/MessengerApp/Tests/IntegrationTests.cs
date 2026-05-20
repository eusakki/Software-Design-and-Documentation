using Xunit;
using System.Net.Http.Json;

namespace MessengerApp.Tests
{
    public class IntegrationTests
    {
        [Fact]
        public async Task FullMessengerFlow()
        {
            var client = new HttpClient();

            // Create users
            await client.PostAsJsonAsync(
                "http://localhost:7161/users",
                new
                {
                    name = "Alice"
                });

            await client.PostAsJsonAsync(
                "http://localhost:7161/users",
                new
                {
                    name = "Bob"
                });

            // Create conversation
            await client.PostAsJsonAsync(
                "http://localhost:7161/conversations",
                new { });

            // Send message
            var response =
                await client.PostAsJsonAsync(
                    "http://localhost:7161/messages",
                    new
                    {
                        conversationId = 1,
                        senderId = 1,
                        text = "Hello"
                    });

            Assert.True(
                response.IsSuccessStatusCode);

            // Get messages
            var history =
                await client.GetAsync(
                    "http://localhost:7161/conversations/1/messages");

            Assert.True(
                history.IsSuccessStatusCode);
        }
    }
}