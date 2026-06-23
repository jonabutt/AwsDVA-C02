using System.Net;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;

namespace ExamMemoryCoach;

public class UpdateCardFunction
{
    public async Task<APIGatewayProxyResponse> Handler(
        APIGatewayProxyRequest request,
        ILambdaContext context
    )
    {
        return new APIGatewayProxyResponse
        {
            StatusCode = (int)HttpStatusCode.OK,
            Headers = new Dictionary<string, string> { ["Content-Type"] = "application/json" },
            Body = """
                 { "message": "get cards" }
                """,
        };
    }
}
