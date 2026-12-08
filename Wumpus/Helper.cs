namespace Wumpus
{
    public class Helper
    {
        public static void FillRules(FolKnowledgeBase kb)
        {
            kb.TellRule(new FolRule(
                new[] { new Predicate("NoBreeze", "x", "y"), new Predicate("Adjacent", "x", "y", "nx", "ny") },
                new Predicate("NotPit", "nx", "ny"),
                weight: 3.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("Breeze", "x", "y"), new Predicate("Adjacent", "x", "y", "nx", "ny") },
                new Predicate("PossiblePit", "nx", "ny"),
                weight: 2.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("NoStench", "x", "y"), new Predicate("Adjacent", "x", "y", "nx", "ny") },
                new Predicate("NotWumpus", "nx", "ny"),
                weight: 3.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("Stench", "x", "y"), new Predicate("Adjacent", "x", "y", "nx", "ny") },
                new Predicate("PossibleWumpus", "nx", "ny"),
                weight: 2.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("Light", "x", "y"), new Predicate("Adjacent", "x", "y", "nx", "ny") },
                new Predicate("PossibleExit", "nx", "ny"),
                weight: 2.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("NoLight", "x", "y"), new Predicate("Adjacent", "x", "y", "nx", "ny") },
                new Predicate("NotExit", "nx", "ny"),
                weight: 3.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("Visited", "x", "y") },
                new Predicate("NotPit", "x", "y"),
                weight: 5.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("Visited", "x", "y") },
                new Predicate("NotWumpus", "x", "y"),
                weight: 5.0
            ));

            kb.TellRule(new FolRule(
                new[] { new Predicate("NotPit", "x", "y"), new Predicate("NotWumpus", "x", "y") },
                new Predicate("Safe", "x", "y"),
                weight: 1.5
            ));

            kb.TellRule(new FolRule(
                new[]
                {
                    new Predicate("Breeze", "x", "y"),
                    new Predicate("Adjacent", "x", "y", "nx", "ny"),
                    new Predicate("PossiblePit", "nx", "ny"),
                    new Predicate("AllOtherNeighborsNotPit", "x", "y", "nx", "ny")
                },
                new Predicate("Pit", "nx", "ny"),
                weight: 4.0
            ));

            kb.TellRule(new FolRule(
                new[]
                {
                    new Predicate("Stench", "x", "y"),
                    new Predicate("Adjacent", "x", "y", "nx", "ny"),
                    new Predicate("PossibleWumpus", "nx", "ny"),
                    new Predicate("AllOtherNeighborsNotWumpus", "x", "y", "nx", "ny")
                },
                new Predicate("Wumpus", "nx", "ny"),
                weight: 4.0
            ));
        }
    }
}
