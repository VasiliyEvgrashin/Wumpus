namespace Wumpus
{
    public class FolKnowledgeBase
    {
        private readonly List<Predicate> facts = new();
        private readonly List<FolRule> rules = new();

        public IEnumerable<Predicate> Facts => facts;

        public bool TellFact(Predicate fact)
        {
            if (facts.Any(f => f.ToString() == fact.ToString()))
                return false;

            facts.Add(fact);
            return true;
        }

        public void TellRule(FolRule rule)
        {
            rules.Add(rule);
        }

        public bool Ask(Predicate query)
        {
            return facts.Any(f => f.ToString() == query.ToString());
        }

        public void RemoveFactsByName(string name)
        {
            facts.RemoveAll(f => f.Name == name);
        }

        public void Infer()
        {
            bool added;

            do
            {
                added = false;

                foreach (var rule in rules)
                {
                    var substitutions = UnifyPremises(rule);

                    if (substitutions.Count > 0)
                    {
                        if (ApplyConclusion(rule, substitutions))
                            added = true;
                    }
                }

            } while (added);
        }

        private List<Dictionary<string, string>> UnifyPremises(FolRule rule)
        {
            var substitutions = InitialSubstitutions();

            foreach (var premise in rule.Premises)
            {
                substitutions = UnifyPremiseWithFacts(premise, substitutions);

                if (substitutions.Count == 0)
                    break;
            }

            return substitutions;
        }

        private List<Dictionary<string, string>> UnifyPremiseWithFacts(
            Predicate premise,
            List<Dictionary<string, string>> current)
        {
            var result = new List<Dictionary<string, string>>();

            foreach (var subst in current)
            {
                var appliedPremise = ApplySubst(premise, subst);

                foreach (var fact in facts)
                {
                    var unified = Unifier.Unify(
                        appliedPremise,
                        fact,
                        new Dictionary<string, string>(subst));

                    if (unified != null)
                        result.Add(unified);
                }
            }

            return result;
        }

        private bool ApplyConclusion(FolRule rule, List<Dictionary<string, string>> substitutions)
        {
            bool added = false;

            foreach (var subst in substitutions)
            {
                var concl = ApplySubst(rule.Conclusion, subst);

                if (!facts.Any(f => f.ToString() == concl.ToString()))
                {
                    facts.Add(concl);
                    added = true;
                }
            }

            return added;
        }

        private static Predicate ApplySubst(Predicate p, Dictionary<string, string> subst)
        {
            var newArgs = p.Args
                .Select(a => subst.TryGetValue(a, out var v) ? v : a)
                .ToArray();

            return new Predicate(p.Name, newArgs);
        }

        private List<Dictionary<string, string>> InitialSubstitutions()
        {
            return new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>()
        };
        }

        public void RemoveAllFactsExceptSafeAndVisited(int x, int y)
        {
            string xs = x.ToString();
            string ys = y.ToString();

            facts.RemoveAll(f =>
                f.Args.Count == 2 &&
                f.Args[0] == xs &&
                f.Args[1] == ys &&
                f.Name != "Safe" &&
                f.Name != "Visited"
            );
        }

        public void CleanupFarCells((int x, int y) agentPos, int maxDistance)
        {
            facts.RemoveAll(f =>
                f.Args.Count == 2 &&
                f.Name != "Safe" && f.Name != "Visited" &&
                (Math.Abs(int.Parse(f.Args[0]) - agentPos.x) +
                 Math.Abs(int.Parse(f.Args[1]) - agentPos.y)) > maxDistance
            );

            facts.RemoveAll(f =>
                f.Args.Count == 2 &&
                (f.Name == "Safe" || f.Name == "Visited") &&
                (Math.Abs(int.Parse(f.Args[0]) - agentPos.x) +
                 Math.Abs(int.Parse(f.Args[1]) - agentPos.y)) > maxDistance
            );
        }

        public double EstimateProbability(Predicate query)
        {
            double score = 0.0;

            foreach (var rule in rules)
            {
                if (rule.Conclusion.Name != query.Name ||
                    rule.Conclusion.Args.Count != query.Args.Count)
                    continue;

                bool derivesQuery = UnifyPremises(rule).Any(subst =>
                {
                    var conclusion = ApplySubst(rule.Conclusion, subst);
                    return conclusion.ToString() == query.ToString();
                });

                if (derivesQuery)
                    score += rule.Weight;
            }

            if (score == 0.0)
                return 0.0;

            return 1.0 / (1.0 + Math.Exp(-score));
        }
    }
}
