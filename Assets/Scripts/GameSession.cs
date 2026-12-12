namespace LanternHollow
{
    public enum GamePhase
    {
        Intro,
        Playing,
        Won,
        Lost
    }

    public class GameSession
    {
        public GamePhase Phase { get; private set; }
        public float Elapsed { get; private set; }
        public RestorationJob Job { get; }
        public float Patience { get; private set; }
        public CustomerAction CustomerAction { get; private set; }

        public GameSession()
        {
            Phase = GamePhase.Intro;
            Elapsed = 0f;
            Patience = Tuning.MaxPatience;
            CustomerAction = CustomerAction.Wait;
            Job = new RestorationJob();
        }

        public void Start()
        {
            if (Phase == GamePhase.Intro)
            {
                Phase = GamePhase.Playing;
            }
        }

        public void Restart()
        {
            Phase = GamePhase.Intro;
            Elapsed = 0f;
            Patience = Tuning.MaxPatience;
            CustomerAction = CustomerAction.Wait;
            Job.Restart();
        }

        public void Tick(float dt)
        {
            if (Phase != GamePhase.Playing)
            {
                return;
            }

            Elapsed += dt;

            var decision = CustomerBrain.Decide(Elapsed, Job.Mistakes, Job.Progress, CustomerAction);
            Patience = decision.Patience;
            CustomerAction = decision.Action;

            if (CustomerAction == CustomerAction.Thank)
            {
                Phase = GamePhase.Won;
            }
            else if (CustomerAction == CustomerAction.Leave)
            {
                Phase = GamePhase.Lost;
            }
        }

        public bool ApplyTool(Tool tool, Target target)
        {
            if (Phase != GamePhase.Playing)
            {
                return false;
            }

            bool result = Job.ApplyTool(tool, target);
            Tick(0f);
            return result;
        }
    }
}
