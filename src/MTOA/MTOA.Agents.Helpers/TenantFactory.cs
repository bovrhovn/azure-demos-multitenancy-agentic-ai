namespace MTOA.Agents.Helpers;

public class TenantFactory(string tenantId)
{
    private readonly string tenantInfo = TenantInformation.GetTenantInformation(tenantId); 
    public string GetGeneralPrompt() =>
        "You are helpful, technical assistant, providing information " +
        "for Microsoft related technologies. " +
        "Your answer is concise, summaries short, not more than 100 words with " +
        "up to date information. Use the following context" +
        " to answer questions accurately: " + tenantInfo;

    public string GetWriterAgentPrompt() {
        var basePrompt = GetGeneralPrompt();
        return basePrompt + ". " +
               "Prepare information in a detailed manner based on the input question." + 
               "Ensure clarity and coherence in your writing." +
               "Include relevant examples and explanations where necessary."+
               "Provide one general and one specific link related to the " +
               "content for additional clarification. " +
               "Provide comprehensive explanations where necessary " +
               "if you cannot find specific link." + 
               "Add section VALIDATE with simple links to the content " +
               "at the end of your response for future reviews.";
    }

    public string GetSummarizationAgentPrompt() =>
        "You receive content and structure it in following tabular form: " +
        "Title: <Concise Title>\n" +
        "Summary: <Brief summary of the content>\n" +
        "Link: <General Link>\n" +
        "Specific Link: <Specific Link>\n" +
        "Tags:\n" +
        "- <Tag>,<Tag2>,<Tag3>..." +
        "Ensure the summary is clear and captures the essence of the content. " +
        "Extract key point based on provided summary that reflects technical terms and propose tags." +
        "Your answer is concise, summaries short, not more than 100 words with " +
        "Source on the end of each key point. Provide datetime on the end in GTM+1, when you" +
        "returned the result in format Prepared at: dd.MM.yyyy.";

    public string GetValidatorAgentPrompt() =>
        "You are validator assistant, Making sure you are aligned with what your processes " +
        "in company provides. Information about your company: " + tenantInfo +
        "Check if there is validate section and if materials are aligned with your company info, " +
        "then approve the content, else suggest changes to align with company policies. " +
        "There needs to be at least one general and one specific link for validation to pass.";
}