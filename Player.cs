public class Player
{
    public int PlayerID { get; set; }
    public string PlayerName { get; set; }

    public Player(int pID, string pname)
    {
        PlayerID = pID;
        PlayerName = pname;
    }

    public override string ToString()
    {
        return "Player ID: " + PlayerID + " | "
        + "Player Name: " + PlayerName;
    }
}