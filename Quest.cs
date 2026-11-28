public class Quest : ITrackable
{
    public int QuestID { get; set; }
    public int CampaignID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }

    public Quest(int qID, int campID, string title, string desc, string status)
    {
        QuestID = qID;
        CampaignID = campID;
        Title = title;
        Description = desc;
        Status = status;
    }

    public string GetProgress()
    {
        return "Quest: " + Title + "\n"
        + "Quest Status: " + Status;
    }

    public bool UpdateStatus(string newStatus)
    {
        if (newStatus == "Not Started" ||
            newStatus == "In Progress" ||
            newStatus == "Completed" ||
            newStatus == "Failed")
        {
            Status = newStatus;
            return true;
        }
        else
        {
            return false;
        }
    }
}