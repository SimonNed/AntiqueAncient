
public class HighScoreState
{
    public int finalScore { get; set; }
    public List<int> Scores { get; } = new();

}
/* high score service which will track the high score
this was originally going to be a leaderboard service  until i realised id have to fight statefulness in a wasm application which demands a server from me */