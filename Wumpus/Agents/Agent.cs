namespace Wumpus.Agents
{
    public class Agent : StrategyAgent
    {
        private readonly FogOfWarService fog;
        private readonly VisualizationService viz;
        private readonly SingleCandidateService singleCandidate;

        private int stepCounter = 0;

        public Agent(World world, FolKnowledgeBase kb, int startX, int startY, int vision = 10)
            : base(world, kb, startX, startY, vision)
        {
            fog = new FogOfWarService(world, kb, vision);
            viz = new VisualizationService(world, kb, vision);
            singleCandidate = new SingleCandidateService(world, kb);

            if (IsFatal(Position))
                throw new ArgumentException(
                    $"Start cell {Position} contains {world.Map[Position.x, Position.y]}.");

            fog.UpdateAdjacency(Position);
            Perceive();
            Infer();
        }

        public bool Step()
        {
            var next = ChooseNextMove();
            if (next == null)
                return false;

            if (IsFatal(next.Value))
            {
                Console.WriteLine(
                    $"Agent died: {world.Map[next.Value.x, next.Value.y]} at ({next.Value.x}, {next.Value.y})");
                return false;
            }

            MoveTo(next.Value);

            Perceive();
            Infer();

            stepCounter++;
            if (stepCounter % 10 == 0)
            {
                int maxDist = visionRadius * 2;
                kb.CleanupFarCells(Position, maxDist);
            }

            viz.DrawWorld(Position);

            if (world.Map[next.Value.x, next.Value.y] == CellContent.Exit)
            {
                Console.WriteLine("Agent reached EXIT");
                return false;
            }

            return true;
        }

        private void Infer()
        {
            bool grounded;

            do
            {
                kb.Infer();
                grounded = singleCandidate.Ground();
            } while (grounded);
        }

        private bool IsFatal((int x, int y) cell)
            => world.Map[cell.x, cell.y] is CellContent.Pit or CellContent.Wumpus;

        protected override void MoveTo((int x, int y) next)
        {
            base.MoveTo(next);

            if (HasFact("Safe", next))
                kb.RemoveAllFactsExceptSafeAndVisited(next.x, next.y);

            fog.UpdateAdjacency(next);
        }
    }
}