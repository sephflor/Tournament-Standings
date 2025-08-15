using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_32
{

    public class Team
    {
        public string Name { get; set; }
        public int Points { get; set; }
        public int GoalDifference { get; set; }

        public Team(string name)
        {
            Name = name;
            Points = 0;
            GoalDifference = 0;
        }

        public void UpdateStandings(int points, int goalDifference)
        {
            Points += points;
            GoalDifference += goalDifference;
        }
    }

    public class Program
    {
        public static void Main()
        {
            List<Team> teams = new List<Team>
        {
            new Team("Team A"),
            new Team("Team B"),
            new Team("Team C")
        };

            string[] matchResults = { "Team A,Team B,1,0", "Team B,Team C,2,2", "Team A,Team C,3,1" };

            foreach (var result in matchResults)
            {
                var parts = result.Split(',');
                var team1 = teams.First(t => t.Name == parts[0]);
                var team2 = teams.First(t => t.Name == parts[1]);
                int score1 = int.Parse(parts[2]);
                int score2 = int.Parse(parts[3]);

                if (score1 > score2)
                {
                    team1.UpdateStandings(3, score1 - score2);
                    team2.UpdateStandings(0, score2 - score1);
                }
                else if (score1 < score2)
                {
                    team1.UpdateStandings(0, score1 - score2);
                    team2.UpdateStandings(3, score2 - score1);
                }
                else
                {
                    team1.UpdateStandings(1, 0);
                    team2.UpdateStandings(1, 0);
                }
            }

            var sortedTeams = teams.OrderByDescending(t => t.Points)
                                   .ThenByDescending(t => t.GoalDifference)
                                   .ThenBy(t => t.Name);

            foreach (var team in sortedTeams)
            {
                Console.WriteLine($"{team.Name}: {team.Points} points, Goal Difference: {team.GoalDifference}");
            }

        }
    }

}