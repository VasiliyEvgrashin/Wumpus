Wumpus World Agent

<img width="547" height="597" alt="image" src="https://github.com/user-attachments/assets/53be42b8-6d3a-4c3e-a7f0-c000625f0f8c" />

A logical agent for the classic Wumpus World. The agent explores an unknown grid, reads sensors, updates a first-order-logic knowledge base, and decides where to move using logical inference and weighted risk estimates. The project includes a world generator, a sensor model, a forward-chaining reasoning engine, single-candidate inference, a rule-based risk estimate, and console visualization.

Project Overview

The project includes:
- generation of an N×N world with pits, the Wumpus, and an Exit
- a guaranteed safe corridor from the start cell to the Exit
- a sensor model (Breeze, Stench, Light)
- an agent with a dynamic knowledge base of ground facts
- inference of safe, possible and confirmed dangerous cells with FOL-style Horn rules
- exact inference of a Pit or the Wumpus when only one candidate is left
- risk estimation from weighted logical rules
- step-by-step exploration with hypothesis updates
- fog-of-war console visualization of the world inside the agent's vision radius

The agent sequentially:
- reads percepts for the cell it stands on
- adds them to the knowledge base together with visited cells and adjacency facts
- runs forward chaining to a fixpoint, then grounds the single-candidate conditions
- estimates the risk of the frontier cells
- selects the next target: an Exit candidate, a cell with Light, a known-safe cell, or the least risky frontier cell
- checks the real content of the target cell and stops if it is a Pit or the Wumpus
- moves

The project demonstrates how a logical agent operates under uncertainty and can serve as a foundation for experimenting with reasoning algorithms, probabilistic models, and extended behavior rules.

World and Sensors

The generator builds an N×N grid, creates a monotone path from (0,0) to a random cell in the lower-right quadrant, clears that path and its neighbours, and places the Exit at the end of the path. Pits and Wumpus instances are placed only in cells that are neither on the path nor adjacent to it, so a safe route to the Exit always exists. The seed comes from a new Guid, so every run generates a different world.

| Percept | Meaning |
| --- | --- |
| Breeze | a Pit is in an adjacent cell |
| Stench | the Wumpus is in an adjacent cell |
| Light | the Exit is in an adjacent cell |

The agent perceives only the cell it stands on. Adjacency facts are generated for pairs of cells that are both within the vision radius (10 by default) around the agent, and they are rebuilt on every move.

Knowledge Base and Rules

Predicates are Name(arg1, arg2, …) with string arguments; an argument that starts with a lowercase letter is a variable, everything else is a constant. The rule set is defined in Wumpus/Helper.cs:

| Premises | Conclusion | Weight |
| --- | --- | --- |
| NoBreeze(x,y) ∧ Adjacent(x,y,nx,ny) | NotPit(nx,ny) | 3.0 |
| Breeze(x,y) ∧ Adjacent(x,y,nx,ny) | PossiblePit(nx,ny) | 2.0 |
| NoStench(x,y) ∧ Adjacent(x,y,nx,ny) | NotWumpus(nx,ny) | 3.0 |
| Stench(x,y) ∧ Adjacent(x,y,nx,ny) | PossibleWumpus(nx,ny) | 2.0 |
| Light(x,y) ∧ Adjacent(x,y,nx,ny) | PossibleExit(nx,ny) | 2.0 |
| NoLight(x,y) ∧ Adjacent(x,y,nx,ny) | NotExit(nx,ny) | 3.0 |
| Visited(x,y) | NotPit(x,y) | 5.0 |
| Visited(x,y) | NotWumpus(x,y) | 5.0 |
| NotPit(x,y) ∧ NotWumpus(x,y) | Safe(x,y) | 1.5 |
| Breeze(x,y) ∧ Adjacent(x,y,nx,ny) ∧ PossiblePit(nx,ny) ∧ AllOtherNeighborsNotPit(x,y,nx,ny) | Pit(nx,ny) | 4.0 |
| Stench(x,y) ∧ Adjacent(x,y,nx,ny) ∧ PossibleWumpus(nx,ny) ∧ AllOtherNeighborsNotWumpus(x,y,nx,ny) | Wumpus(nx,ny) | 4.0 |

Single-Candidate Inference

The engine cannot express "all other neighbours are not pits" with Horn rules, so SingleCandidateService materializes that condition as ground facts:

Breeze(x,y) ∧ Adjacent(x,y,nx,ny) ∧ PossiblePit(nx,ny) ∧ AllOtherNeighborsNotPit(x,y,nx,ny) ⇒ Pit(nx,ny)

When every neighbour of a Breeze cell except one is known to be NotPit, the remaining cell is inferred to be a Pit. The same rule exists for Stench and the Wumpus. A cell the agent has visited is never a candidate, because Visited ⇒ NotPit ∧ NotWumpus.

Risk Evaluation via Weighted Logical Rules

For a query, the engine takes every rule with the same conclusion predicate, enumerates the substitutions that satisfy its premises, and adds the rule's weight if one of them yields exactly the query. The sum is passed through a sigmoid; if no rule derives the query, the rule-based value is 0.

RiskAgent scores every frontier cell — unvisited neighbours of visited cells that are not known to be Safe, Pit, Wumpus or Light:
- a known Pit or Wumpus gives 1.0, a known NotPit or NotWumpus gives 0.0
- otherwise max(Pit, 0.8 × PossiblePit) and max(Wumpus, 0.8 × PossibleWumpus) are used
- if no rule applies, a fallback based on adjacent Breeze or Stench is used: 0.5 / 0.1 for pits and 0.5 / 0.05 for the Wumpus
- the risk of a cell is the sum of both parts, clamped to [0, 1]

Decision Order

StrategyAgent.ChooseNextMove returns the first step it can find:
1. Exit candidates — PossibleExit cells that are unvisited, not NotExit and not known to be a Pit or the Wumpus, ordered by risk
2. cells with a Light fact, nearest first
3. known-safe unvisited neighbours, preferring cells with more unvisited neighbours
4. the nearest known-safe unvisited cell
5. the least risky frontier cell

Steps to Exit candidates, to cells with Light and to distant safe cells are found with a breadth-first search through cells known to be Safe; the target itself may be entered even if it is not Safe, and adjacent safe neighbours are taken directly. The last option is a calculated risk: the agent may step into a cell it cannot prove safe, and the run stops if that cell is a Pit or the Wumpus.

FOL Engine Capability Constraints

- Predicates: Name(arg1, arg2, …) with string arguments.
- Variables: arguments starting with a lowercase letter; constants are all other strings.
- Facts: ground predicates stored explicitly.
- Horn Rules: P1 ∧ P2 ∧ … ∧ Pn ⇒ Q (single head, conjunctive body).
- Forward Chaining: deterministic, iterative, until fixpoint.
- Unification: simple positional matching, no occurs-check, no types.
- Ground Reasoning: all inference over ground predicates only.
- Explicit Negation: only via named predicates (NotX, NoY).
- No functions, no nested terms.
- Grounding happens outside the engine: Adjacent facts come from FogOfWarService, AllOtherNeighbors* facts from SingleCandidateService.

Running

Requires the .NET 10 SDK.

dotnet run --project Wumpus/Wumpus.csproj

Program.cs generates a 30×30 world with 10 pits and 10 Wumpus instances, starts the agent at (0,0) with vision radius 10 and runs at most size × size steps. The run ends when the agent reaches the Exit, steps into a Pit or the Wumpus, or has no move left.

Visualization

VisualizationService redraws the world after every step and shows only the cells inside the agent's vision radius. It displays the real state of the world, not the contents of the knowledge base, and percepts are drawn in preference to the cell content.

| Symbol | Meaning |
| --- | --- |
| A | agent |
| ? | outside the vision radius |
| . | empty cell |
| B | Breeze |
| S | Stench |
| L | Light |
| BS | Breeze, Stench and Light in the same cell |
| P | Pit |
| W | Wumpus |
| E | Exit |

Drawing is skipped when the output is redirected.

Project Structure

Wumpus/
├── Program.cs                     # entry point and run configuration
├── World.cs                       # grid state and sensor checks
├── WorldGenerator.cs              # safe corridor, Exit, pits, Wumpus
├── CellContent.cs                 # Empty, Pit, Wumpus, Exit
├── Predicate.cs                   # FOL predicate
├── FolRule.cs                     # weighted Horn rule
├── Unifier.cs                     # positional unification
├── FolKnowledgeBase.cs            # facts, rules, forward chaining, risk scoring
├── Helper.cs                      # Wumpus World rule set
└── Agents/
    ├── BaseAgent.cs               # grid helpers and movement
    ├── PerceptionAgent.cs         # percepts and visited facts
    ├── FogOfWarService.cs         # adjacency facts inside the vision radius
    ├── SingleCandidateService.cs  # grounding of single-candidate conditions
    ├── RiskAgent.cs               # frontier cell risk assessment
    ├── StrategyAgent.cs           # target selection and step search
    ├── VisualizationService.cs    # console rendering
    └── Agent.cs                   # exploration loop

Limitations

- there is no gold and no Glitter: the goal is the Exit, and Light marks its neighbourhood
- the risk estimate is a deterministic heuristic, not a probabilistic model
- the least risky frontier cell is a last resort and may turn out to be a Pit or the Wumpus
- the knowledge base is a flat list scanned linearly, so the cost of a step grows with the number of facts and with the vision radius
- every 10 steps, facts farther than twice the vision radius are dropped
- the repository contains no automated tests
