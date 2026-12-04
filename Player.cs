public class Player
{
    public int PlayerID { get; set; }
    public string PlayerName { get; set; }

    public Player(string pname)
    {
        PlayerName = pname;
    }

    public override string ToString()
    {
        return "Player ID: " + PlayerID + " | "
        + "Player Name: " + PlayerName;
    }
}