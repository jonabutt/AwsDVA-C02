using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using System.Net;

namespace ExamMemoryCoach;

public class DeleteCardFunction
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
             { "message": "delete card jon" }
            """,
        };
    }
}
