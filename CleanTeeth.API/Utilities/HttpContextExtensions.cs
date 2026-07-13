namespace CleanTeeth.API.Utilities
{
    public static class HttpContextExtensions
    {
        public static void InsertPaginationInformationInHeader(this HttpContext context, int totalAmountOfRecords) 
        {
            context.Response.Headers.Append("X-Total-Count", totalAmountOfRecords.ToString());
        }
    }
}
