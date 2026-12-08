namespace Wumpus.Agents
{
    public class SingleCandidateService
    {
        private readonly World world;
        private readonly FolKnowledgeBase kb;

        public SingleCandidateService(World world, FolKnowledgeBase kb)
        {
            this.world = world;
            this.kb = kb;
        }

        public bool Ground()
        {
            var facts = kb.Facts.ToList();

            bool added = Ground(facts, "Breeze", "PossiblePit", "NotPit", "AllOtherNeighborsNotPit");
            added |= Ground(facts, "Stench", "PossibleWumpus", "NotWumpus", "AllOtherNeighborsNotWumpus");

            return added;
        }

        private bool Ground(
            List<Predicate> facts,
            string sensor,
            string possible,
            string not,
            string helper)
        {
            bool added = false;

            foreach (var fact in facts.Where(f => f.Name == sensor && f.Args.Count == 2))
            {
                if (!int.TryParse(fact.Args[0], out int x) || !int.TryParse(fact.Args[1], out int y))
                    continue;

                var neighbors = world.Adjacent(x, y).ToList();

                foreach (var candidate in neighbors)
                {
                    if (!Has(facts, possible, candidate) || Has(facts, not, candidate))
                        continue;

                    bool othersAreNot = neighbors
                        .Where(n => n != candidate)
                        .All(n => Has(facts, not, n));

                    if (!othersAreNot)
                        continue;

                    added |= kb.TellFact(new Predicate(
                        helper,
                        x.ToString(), y.ToString(),
                        candidate.x.ToString(), candidate.y.ToString()));
                }
            }

            return added;
        }

        private static bool Has(List<Predicate> facts, string name, (int x, int y) cell)
        {
            string xs = cell.x.ToString();
            string ys = cell.y.ToString();

            return facts.Any(f =>
                f.Name == name &&
                f.Args.Count == 2 &&
                f.Args[0] == xs &&
                f.Args[1] == ys);
        }
    }
}
